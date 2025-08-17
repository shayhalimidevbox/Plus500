using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.Enums;
using Microsoft.EntityFrameworkCore;

namespace IVS.BonusServices.BonusService.Services;

public interface IBonusConfigurationService
{
    Task<CreateBonusConfigurationResult> CreateAsync(CreateBonusConfigurationRequest createRequest,
        CancellationToken token);

    Task<UpdateBonusConfigurationResult> UpdateAsync(UpdateBonusConfigurationRequest updateRequest,
        CancellationToken token);

    Task<List<BonusConfiguration>> GetFilteredAsync(GetBonusConfigurationsFilteredRequest request, CancellationToken token);

    Task<List<BonusConfiguration>> GetEligibleAsync(bool preFirstDeposit, EProductType productType,
        ERegulationType regulationType, CancellationToken token);
}

public class BonusConfigurationService : IBonusConfigurationService
{
    private readonly IMapper _mapper;
    private readonly IBonusConfigurationRepository _bonusConfigurationRepository;
    private readonly IBonusConfigurationRequestValidator _requestValidator;
    private readonly IEventsPublisher _eventsPublisher;
    public BonusConfigurationService(IMapper mapper, IBonusConfigurationRepository bonusConfigurationRepository, IBonusConfigurationRequestValidator requestValidator, IEventsPublisher eventsPublisher)
    {
        _mapper = mapper;
        _bonusConfigurationRepository = bonusConfigurationRepository;
        _requestValidator = requestValidator;
        _eventsPublisher = eventsPublisher;
    }

    public async Task<CreateBonusConfigurationResult> CreateAsync(CreateBonusConfigurationRequest createRequest, CancellationToken token)
    {
        var (isValid, errorMessage) = await _requestValidator.IsValidRequestAsync(_mapper.Map<BonusConfigurationValidationParams>(createRequest), token);
        if (!isValid)
        {
            return new CreateBonusConfigurationResult()
            {
                IsSuccess = false,
                ErrorType = ECreateBonusConfigurationErrorType.ValidationError,
                ErrorMessage = errorMessage
            };
        }
        var bonusConfiguration =_mapper.Map<BonusConfiguration>(createRequest);
        var utcNow = DateTime.UtcNow;
        bonusConfiguration.CreationDate = utcNow;
        bonusConfiguration.ModifiedDate = utcNow;
        bonusConfiguration.Revision = 0;
        bonusConfiguration.BonusConfigurationId = (await _bonusConfigurationRepository.GetMaxBonusConfigurationIdAsync(token) ?? 0) + 1;
        await _bonusConfigurationRepository.InsertAsync(bonusConfiguration, token);
        return new CreateBonusConfigurationResult()
        {
            IsSuccess = true,
            Output = bonusConfiguration
        };
    }

    public async Task<UpdateBonusConfigurationResult> UpdateAsync(UpdateBonusConfigurationRequest updateRequest,
        CancellationToken token)
    {
        var (isValid, errorMessage) = await _requestValidator.IsValidRequestAsync(_mapper.Map<BonusConfigurationValidationParams>(updateRequest), token);
        if (!isValid)
        {
            return new UpdateBonusConfigurationResult()
            {
                IsSuccess = false,
                ErrorType = EUpdateBonusConfigurationErrorType.ValidationError,
                ErrorMessage = errorMessage
            };
        }
        var existBonusConfiguration = await _bonusConfigurationRepository.GetByIdAsync(updateRequest.BonusConfigurationId, token);
        if (existBonusConfiguration == null)
        {
            return new UpdateBonusConfigurationResult()
            {
                IsSuccess = false,
                ErrorType = EUpdateBonusConfigurationErrorType.NotFound,
                ErrorMessage = $"bonus configurationId not exist {updateRequest.BonusConfigurationId}"
            };
        }

        if (existBonusConfiguration.Revision != updateRequest.CurrentRevision)
        {
            return new UpdateBonusConfigurationResult()
            {
                IsSuccess = false,
                ErrorType = EUpdateBonusConfigurationErrorType.ConcurrencyError,
                ErrorMessage = "record was modified"
            };
        }
        
        if (existBonusConfiguration.EventType != updateRequest.EventType)
        {
            return new UpdateBonusConfigurationResult()
            {
                IsSuccess = false,
                ErrorType = EUpdateBonusConfigurationErrorType.ValidationError,
                ErrorMessage = "Event event type is not supposed to be changed"
            };
        }
        
        if (existBonusConfiguration.BonusType != updateRequest.BonusType)
        {
            return new UpdateBonusConfigurationResult()
            {
                IsSuccess = false,
                ErrorType = EUpdateBonusConfigurationErrorType.ValidationError,
                ErrorMessage = "Bonus type is not supposed to be changed"
            };
        }
        
        var modifiedBonusConfiguration = _mapper.Map<BonusConfiguration>(updateRequest);
        modifiedBonusConfiguration.CreationDate = existBonusConfiguration.CreationDate;
        modifiedBonusConfiguration.ModifiedDate = DateTime.UtcNow;
        modifiedBonusConfiguration.Revision = updateRequest.CurrentRevision + 1;
        try
        {
            await _bonusConfigurationRepository.UpdateAsync(existBonusConfiguration, modifiedBonusConfiguration, token);
        }
        catch (DbUpdateConcurrencyException e)
        {
            return new UpdateBonusConfigurationResult()
            {
                IsSuccess = false,
                ErrorType = EUpdateBonusConfigurationErrorType.ConcurrencyError,
                ErrorMessage = e.Message
            };
        }
        await _eventsPublisher.PublishBonusConfigurationChange(modifiedBonusConfiguration, token);
        return new UpdateBonusConfigurationResult()
        {
            IsSuccess = true,
            Output = modifiedBonusConfiguration
        };
    }

    public async Task<List<BonusConfiguration>> GetFilteredAsync(GetBonusConfigurationsFilteredRequest request, CancellationToken token)
    {
        if ((request.ProductType != null && request.ProductType != EProductType.Futures) ||
            (request.RegulationType != null && request.RegulationType != ERegulationType.CFTC))
        {
            return new List<BonusConfiguration>();
        }
        return await _bonusConfigurationRepository.GetFilteredAsync(request, token);
    }

    public async Task<List<BonusConfiguration>> GetEligibleAsync(bool preFirstDeposit, EProductType productType,
        ERegulationType regulationType, CancellationToken token)
    {
        return await GetFilteredAsync(new GetBonusConfigurationsFilteredRequest()
        {
            IsEnabled = true,
            EventType = preFirstDeposit
                ? new[] { EBonusEventType.InitialDeposit, EBonusEventType.OngoingDeposit }
                : new[] { EBonusEventType.OngoingDeposit },
            RegulationType = regulationType,
            ProductType = productType,
            HasBonusCode = false,
        }, token);
    }

    
}