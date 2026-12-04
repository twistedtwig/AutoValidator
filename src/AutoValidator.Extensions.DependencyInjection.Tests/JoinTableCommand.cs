using System;
using AutoValidator.Impl;

namespace AutoValidator.Extensions.DependencyInjection.Tests
{
    public class JoinTableCommand
    {
        public Guid TableId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public decimal BuyIn { get; set; }
    }

    public class UnmappedCommand
    {
        public string Name { get; set; } = string.Empty;
    }

    public class JoinTableCommandProfile : ClassValidationProfile
    {
        public JoinTableCommandProfile()
        {
            CreateMap<JoinTableCommand>()
                .ForMember(command => command.TableId, (tableId, validator) => validator.IsNotEmpty(tableId, null))
                .ForMember(command => command.PlayerName, (playerName, validator) => validator.LengthBetween(playerName, 3, 20, null))
                .ForMember(command => command.BuyIn, (buyIn, validator) => validator.MinValue(buyIn, 1m, null));
        }
    }
}
