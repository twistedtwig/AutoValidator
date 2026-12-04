using System.Text.Json;
using AutoValidator.Impl;
using AutoValidator.Interfaces;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddAutoValidator(configuration =>
{
    configuration.AddProfiles(typeof(CreateTableCommandProfile).Assembly);
    configuration.Settings.UseCamelCase = true;
});

using var provider = services.BuildServiceProvider();

provider.GetRequiredService<IConfigurationProvider>().AssertExpressionsAreValid();

var validator = provider.GetRequiredService<IClassValidator<CreateTableCommand>>();
var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };

var validCommand = new CreateTableCommand(Guid.NewGuid(), "High Rollers", 6, 10m, "host@example.com");
var invalidCommand = new CreateTableCommand(Guid.Empty, "HR", 12, 0m, "not-an-email");

Console.WriteLine("Valid command:");
Console.WriteLine(JsonSerializer.Serialize(validator.Validate(validCommand), jsonOptions));

Console.WriteLine("Invalid command:");
Console.WriteLine(JsonSerializer.Serialize(validator.Validate(invalidCommand), jsonOptions));

var adHocResult = provider.GetRequiredService<IValidator>()
    .IsNotEmpty(Guid.Empty, "playerId")
    .MaxValue(250L, 100L, "chips")
    .Validate();

Console.WriteLine("Ad hoc validation:");
Console.WriteLine(JsonSerializer.Serialize(adHocResult, jsonOptions));

public record CreateTableCommand(Guid TableId, string Name, int Seats, decimal BigBlind, string HostEmail);

public class CreateTableCommandProfile : ClassValidationProfile
{
    public CreateTableCommandProfile()
    {
        CreateMap<CreateTableCommand>()
            .ForMember(command => command.TableId, (tableId, validator) => validator.IsNotEmpty(tableId, null))
            .ForMember(command => command.Name, (name, validator) => validator.LengthBetween(name, 3, 30, null))
            .ForMember(command => command.Seats, (seats, validator) => validator.MinValue(seats, 2, null))
            .ForMember(command => command.Seats, (seats, validator) => validator.MaxValue(seats, 10, "{1} must be {0} or fewer"))
            .ForMember(command => command.BigBlind, (bigBlind, validator) => validator.MinValue(bigBlind, 0.02m, null))
            .ForMember(command => command.HostEmail, (email, validator) => validator.IsEmailAddress(email, null));
    }
}
