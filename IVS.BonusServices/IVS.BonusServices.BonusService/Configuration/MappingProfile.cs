using AutoMapper;
using IVS.BonusServices.BonusService.Client.ClientApi;
using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;
using IVS.BonusServices.BonusService.Client.ClientApi.Configuration;
using IVS.BonusServices.BonusService.Clients;
using IVS.BonusServices.BonusService.Model;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.CfdBonuses;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.IvsMediator.Client.ClientApi.BllCacheApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.Enums;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.Trade.Commissions;
using IVS.UserManagementService.Client;
using BonusAllocation = IVS.BonusServices.BonusService.Model.Allocation.BonusAllocation;
using BonusConfiguration = IVS.BonusServices.BonusService.Model.Configuration.BonusConfiguration;
using BonusConfigurationLog = IVS.BonusServices.BonusService.Model.Configuration.BonusConfigurationLog;

namespace IVS.BonusServices.BonusService.Configuration
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<GetAllocationsLogReportByFilterRequestApi, GetAllocationsLogReportByFilterRequest>();
            CreateMap<GetAllocationsLogReportByFilterResult, GetAllocationsLogReportByFilterResultApi>();
            CreateMap<AllocationsLogRecord, AllocationsLogRecordApi>();
                
            CreateMap<Repositories.Dal.BonusAllocationLog, AllocationsLogRecord>()
                .ForMember(dest => dest.TradeId, opt => opt.Ignore())
                .ForMember(dest => dest.CommissionType, opt => opt.Ignore());

            CreateMap<GetAllocationsTotalAllocatedAmountByFilterRequestApi, GetAllocationsTotalAmountByFilterRequest>()
                .ForMember(dest => dest.BonusAllocationStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.GetRemainingAmount, opt => opt.Ignore());
            CreateMap<GetAllocationsTotalRemainingAmountByFilterRequestApi, GetAllocationsTotalAmountByFilterRequest>()
                .ForMember(dest => dest.BonusAllocationStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.GetRemainingAmount, opt => opt.Ignore())
                .ForMember(dest => dest.From, opt => opt.Ignore())
                .ForMember(dest => dest.To, opt => opt.Ignore())
                .ForMember(dest => dest.BonusType, opt => opt.Ignore());
            
            CreateMap<BonusAllocationRequestApi, GetBonusAllocationsFilteredRequest>();
            CreateMap<GetBonusAllocationsFilteredResult, BonusAllocationResultApi>();
            
            CreateMap<BonusAllocationSnapshotRequestApi, GetBonusAllocationSnapshotRequest>();

            CreateMap<BonusAllocationCalcTotal, BonusAllocationCalcTotalApi>();
            CreateMap<CreateOngoingBonusAllocationRequestApi, CreateOngoingBonusAllocationRequest>()
                .ForMember(dest => dest.BonusCode, opt => opt.Ignore());
            CreateMap<CreateInitialDepositBonusAllocationRequestApi, CreateDepositBasedAllocationRequest>();
            CreateMap<CreateCashBonusAllocationRequestApi, CreateCashBonusAllocationRequest>()
                .ForMember(dest => dest.BonusCode, opt => opt.Ignore());
            
            CreateMap<CommissionApi, FuturesCommission>();
            CreateMap<Web.CashierService.Client.Events.DepositEventApi, DepositEvent>()
                .ForMember(src=>src.RegulationType,opt=>opt.Ignore());
            CreateMap<CreateBonusConfigurationRequestApi, CreateBonusConfigurationRequest>();
            CreateMap<CreateBonusConfigurationResult, CreateBonusConfigurationResultApi>();
            CreateMap<CreateBonusConfigurationRequest, BonusConfiguration>()
                .ForMember(dest => dest.BonusConfigurationId, opt => opt.Ignore())
                .ForMember(dest => dest.Revision, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore());
            CreateMap<BonusConfiguration, Repositories.Dal.BonusConfiguration>()
                .ForMember(dest => dest.BonusConfigurationLog, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<BonusConfiguration, Repositories.Dal.BonusConfigurationLog>()
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.ModifiedDate));
            CreateMap<Repositories.Dal.BonusConfigurationLog, BonusConfigurationLog>();
            CreateMap<BonusConfiguration, BonusConfigurationApi>()
                .ForMember(dest => dest.ProductType, opt => opt.MapFrom(_ => EProductType.Futures))
                .ForMember(dest => dest.RegulationType, opt => opt.MapFrom(_ => ERegulationType.CFTC));
            CreateMap<UpdateBonusConfigurationRequestApi, UpdateBonusConfigurationRequest>();
            CreateMap<UpdateBonusConfigurationResult, UpdateBonusConfigurationResultApi>();
            CreateMap<UpdateBonusConfigurationRequest, BonusConfiguration>()
                .ForMember(dest => dest.Revision, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore());
            CreateMap<GetBonusConfigurationsFilteredRequestApi, GetBonusConfigurationsFilteredRequest>();
            CreateMap<CreateBonusAllocationResult, CreateBonusAllocationResultApi>();
            CreateMap<GetEligibleForBonusResult, GetCfdEligibleForBonusResultApi>();
            CreateMap<IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses.GetEligibleForBonusRequestApi, IVS.BonusServices.BonusService.Model.CfdBonuses.GetEligibleForBonusRequest>();
            CreateMap< IVS.BonusServices.BonusService.Model.CfdBonuses.GetEligibleForBonusRequest,  IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi.EligibleForBonusRequestApi>();
            CreateMap<BonusAllocation, BonusAllocation>();
            CreateMap<BonusAllocation, Repositories.Dal.BonusAllocation>()
                .ForMember(dest => dest.BonusConfigurationLog, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<BonusAllocation, Repositories.Dal.BonusAllocationLog>()
                .ForMember(dest => dest.AmountInUserCurrency, opt => opt.Ignore())
                .ForMember(dest => dest.BonusAllocation, opt => opt.Ignore())
                .ForMember(dest => dest.BonusAllocationLogId, opt => opt.Ignore())
                .ForMember(dest => dest.TriggerId, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.LastUpdateDate));
            CreateMap<GetBonusAllocationsLogRequestApi, GetBonusAllocationsLogRequest>();
            CreateMap<Repositories.Dal.BonusAllocationLog, BonusAllocationLog>();
            CreateMap<Repositories.Dal.BonusAllocationLog, BonusAllocationLogBundle>()
                .ForMember(dest => dest.BonusAllocationLog, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.BonusConfigurationLog,
                    opt => opt.MapFrom(src => src.BonusAllocation.BonusConfigurationLog));
            CreateMap<BonusAllocationLogBundle, BonusAllocationLogApi>()
                .ForMember(dest => dest.BonusAllocationId,
                    opt => opt.MapFrom(src => src.BonusAllocationLog.BonusAllocationId))
                .ForMember(dest => dest.BonusAllocationLogId,
                    opt => opt.MapFrom(src => src.BonusAllocationLog.BonusAllocationLogId))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.BonusAllocationLog.CreationDate))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.BonusAllocationLog.Status))
                .ForMember(dest => dest.AmountInUserCurrency,
                    opt => opt.MapFrom(src => src.BonusAllocationLog.AmountInUserCurrency))
                .ForMember(dest => dest.TriggerId, opt => opt.MapFrom(src => src.BonusAllocationLog.TriggerId))
                .ForMember(dest => dest.BonusType, opt => opt.MapFrom(src => src.BonusConfigurationLog.BonusType))
                .ForMember(dest => dest.BonusEventType, opt => opt.MapFrom(src => src.BonusConfigurationLog.EventType));
            CreateMap<Repositories.Dal.BonusAllocation, BonusAllocationBundle>()
                .ForMember(dest => dest.BonusAllocation, opt => opt.MapFrom(src => src));
            CreateMap<BonusSummaryRequestApi, BonusSummaryRequest>();
            CreateMap<BonusSummaryResponse, BonusSummaryResponseApi>();
            CreateMap<BonusTypeSummary, BonusTypeSummaryApi>();
            CreateMap<BonusHealthResult, BonusHealthResultApi>();
            CreateMap<CreateOngoingBonusAllocationRequest, BonusAllocation>()
                .ForMember(dest => dest.BonusAmountInUserCurrency, opt => opt.Ignore())
                .ForMember(dest => dest.RemainingAmountInUserCurrency, opt => opt.Ignore())
                .ForMember(dest => dest.BonusAllocationId, opt => opt.Ignore())
                .ForMember(dest => dest.BonusConfigurationId, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.LastUpdateDate, opt => opt.Ignore())
                .ForMember(dest => dest.ExpiryDate, opt => opt.Ignore())
                .ForMember(dest => dest.Revision, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());
            CreateMap<CreateBonusAllocationRequest, BonusAllocation>()
                .ForMember(dest => dest.BonusAmountInUserCurrency, opt => opt.Ignore())
                .ForMember(dest => dest.RemainingAmountInUserCurrency, opt => opt.Ignore())
                .ForMember(dest => dest.BonusAllocationId, opt => opt.Ignore())
                .ForMember(dest => dest.BonusConfigurationId, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.LastUpdateDate, opt => opt.Ignore())
                .ForMember(dest => dest.ExpiryDate, opt => opt.Ignore())
                .ForMember(dest => dest.Revision, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedByAdminId, opt => opt.Ignore())
                .ForMember(dest => dest.Comment, opt => opt.Ignore());
            CreateMap<BonusAllocationBundle, BonusAllocationApi>()
                .ForMember(dest => dest.AssignedByAdminId,
                    opt => opt.MapFrom(src => src.BonusAllocation.AssignedByAdminId))
                .ForMember(dest => dest.MaxBonusCountPerUser,
                    opt => opt.MapFrom(src => src.BonusConfigurationLog.MaxBonusCountPerUser))
                .ForMember(dest => dest.BonusConfigurationId,
                    opt => opt.MapFrom(src => src.BonusAllocation.BonusConfigurationId))
                .ForMember(dest => dest.BonusAllocationId,
                    opt => opt.MapFrom(src => src.BonusAllocation.BonusAllocationId))
                .ForMember(dest => dest.Remaining,
                    opt => opt.MapFrom(src => src.BonusAllocation.RemainingAmountInUserCurrency))
                .ForMember(dest => dest.Accumulated,
                    opt => opt.MapFrom(src => src.BonusAllocation.BonusAmountInUserCurrency - src.BonusAllocation.RemainingAmountInUserCurrency))
                .ForMember(dest => dest.BonusAmountInUserCurrency,
                    opt => opt.MapFrom(src => src.BonusAllocation.BonusAmountInUserCurrency))
                .ForMember(dest => dest.CreationDate,
                    opt => opt.MapFrom(src => src.BonusAllocation.CreationDate))
                .ForMember(dest => dest.ExpiryDate,
                    opt => opt.MapFrom(src => src.BonusAllocation.ExpiryDate))
                .ForMember(dest => dest.LastUpdateDate,
                    opt => opt.MapFrom(src => src.BonusAllocation.LastUpdateDate))
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.BonusAllocation.Status))
                .ForMember(dest => dest.UserRoleId,
                    opt => opt.MapFrom(src => src.BonusAllocation.UserRoleId))
                .ForMember(dest => dest.BonusType,
                    opt => opt.MapFrom(src => src.BonusConfigurationLog.BonusType))
                .ForMember(dest => dest.BonusCode,
                    opt => opt.MapFrom(src => src.BonusConfigurationLog.BonusCode))
                .ForMember(dest => dest.BonusEventType,
                    opt => opt.MapFrom(src => src.BonusConfigurationLog.EventType));
            CreateMap<TaskRun, Repositories.Dal.TaskRun>()
                .ReverseMap();
            CreateMap<UserRoleInfo, IvsUserRoleInfo>();
            CreateMap<IUserManagementResponse<UserRoleInfo>, IvsUserRoleInfoResult>();
            CreateMap<UserRoleCommissionsApi, FuturesUserRoleCommissions>();
            CreateMap<FuturesUserRoleCommissions, FuturesUserRoleCommissions>();
            CreateMap<FuturesCommission, FuturesCommission>();
            CreateMap<CreateBonusConfigurationRequest, BonusConfigurationValidationParams>();
            CreateMap<UpdateBonusConfigurationRequest, BonusConfigurationValidationParams>();
            
            CreateMap<BllCacheBonusInfoApi, BonusInfoApi>();
            CreateMap<BllCacheBonusTableRecordApi, BonusTableRecordApi>();
        }
    }
}