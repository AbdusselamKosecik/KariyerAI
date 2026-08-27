using FluentValidation;
using KariyerAI.Application.Common.Behaviours;
using KariyerAI.Application.DomainEvents;
using KariyerAI.Application.Services;
using KariyerAI.Application.Services.QualityRules;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace KariyerAI.Application;

public static class DependencyInjection
{
    private static int _mapsterInitialized;

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IQualityRule, WorkTypeRule>();
        services.AddScoped<IQualityRule, SalaryRule>();
        services.AddScoped<IQualityRule, BenefitsRule>();
        services.AddScoped<IQualityRule, ProhibitedWordsRule>();
        services.AddScoped<QualityScoreCalculator>();
        services.AddScoped<ProhibitedWordScanService>();

        // Mapster - scan only once to avoid "TypeAdapter.Adapt was already called" in parallel tests
        if (Interlocked.Exchange(ref _mapsterInitialized, 1) == 0)
        {
            TypeAdapterConfig.GlobalSettings.Scan(typeof(DependencyInjection).Assembly);
        }
        services.AddSingleton(TypeAdapterConfig.GlobalSettings);
        services.AddScoped<IMapper, ServiceMapper>();


        DomainEventRegistry.Instance.Register<Company>(EntityAction.Created, x => new CompanyInsertEvent(x.Id)); 

        DomainEventRegistry.Instance.Register<AiCreditTransaction>(EntityAction.Created, x => new AiCreditTransactionEvent(x));
        DomainEventRegistry.Instance.Register<AiCreditTransaction>(EntityAction.Modified, x => new AiCreditTransactionEvent(x));
        DomainEventRegistry.Instance.Register<AiCreditTransaction>(EntityAction.Deleted, x => new AiCreditTransactionEvent(x));

        DomainEventRegistry.Instance.Register<ListingCreditTransaction>(EntityAction.Created, x => new ListingCreditTransactionEvent(x));
        DomainEventRegistry.Instance.Register<ListingCreditTransaction>(EntityAction.Modified, x => new ListingCreditTransactionEvent(x));
        DomainEventRegistry.Instance.Register<ListingCreditTransaction>(EntityAction.Deleted, x => new ListingCreditTransactionEvent(x));

        DomainEventRegistry.Instance.Register<Job>(EntityAction.Created, x => new JobUpdatedEvent(x));
        DomainEventRegistry.Instance.Register<Job>(EntityAction.Modified, x => new JobUpdatedEvent(x));
        DomainEventRegistry.Instance.Register<Job>(EntityAction.Deleted, x => new JobDeactivatedEvent(x.Id));
 
        DomainEventRegistry.Instance.Register<ProhibitedWord>(EntityAction.Created, _ => new ProhibitedWordChangedEvent());
        DomainEventRegistry.Instance.Register<ProhibitedWord>(EntityAction.Modified, _ => new ProhibitedWordChangedEvent());
        DomainEventRegistry.Instance.Register<ProhibitedWord>(EntityAction.Deleted, _ => new ProhibitedWordChangedEvent());
 
        DomainEventRegistry.Instance.Register<Province>(EntityAction.Created, _ => new LookupDataChangedEvent(CacheKeys.Provinces));
        DomainEventRegistry.Instance.Register<Province>(EntityAction.Modified, _ => new LookupDataChangedEvent(CacheKeys.Provinces));

        DomainEventRegistry.Instance.Register<District>(EntityAction.Created, _ => new LookupDataChangedEvent(CacheKeys.Districts));
        DomainEventRegistry.Instance.Register<District>(EntityAction.Modified, _ => new LookupDataChangedEvent(CacheKeys.Districts));

        DomainEventRegistry.Instance.Register<Position>(EntityAction.Created, _ => new LookupDataChangedEvent(CacheKeys.Positions));
        DomainEventRegistry.Instance.Register<Position>(EntityAction.Modified, _ => new LookupDataChangedEvent(CacheKeys.Positions));

        DomainEventRegistry.Instance.Register<Benefit>(EntityAction.Created, _ => new LookupDataChangedEvent(CacheKeys.Benefits));
        DomainEventRegistry.Instance.Register<Benefit>(EntityAction.Modified, _ => new LookupDataChangedEvent(CacheKeys.Benefits));

        DomainEventRegistry.Instance.Register<WorkType>(EntityAction.Created, _ => new LookupDataChangedEvent(CacheKeys.WorkTypes));
        DomainEventRegistry.Instance.Register<WorkType>(EntityAction.Modified, _ => new LookupDataChangedEvent(CacheKeys.WorkTypes));

        return services;
    }
    
}
