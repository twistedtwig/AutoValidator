using System;
using System.Reflection;
using AutoValidator.Extensions.DependencyInjection;
using AutoValidator.Impl;
using AutoValidator.Interfaces;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAutoValidator(this IServiceCollection services, params Assembly[] assemblies)
        {
            if (assemblies == null || assemblies.Length == 0)
            {
                throw new ArgumentException("At least one assembly to scan for profiles must be provided", nameof(assemblies));
            }

            return services.AddAutoValidator(configuration => configuration.AddProfiles(assemblies));
        }

        public static IServiceCollection AddAutoValidator(this IServiceCollection services, Action<IValidatorConfigurationExpression> configure)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var autoValidation = new AutoValidation(configure);

            services.TryAddSingleton(autoValidation);
            services.TryAddSingleton<IConfigurationProvider>(serviceProvider => serviceProvider.GetRequiredService<AutoValidation>());
            services.TryAddSingleton(serviceProvider => serviceProvider.GetRequiredService<AutoValidation>().CreateFactory());
            services.TryAddTransient(serviceProvider => serviceProvider.GetRequiredService<IValidatorFactory>().Create());
            services.TryAdd(ServiceDescriptor.Singleton(typeof(IClassValidator<>), typeof(FactoryClassValidator<>)));

            return services;
        }
    }
}
