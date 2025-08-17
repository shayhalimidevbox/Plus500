using AutoMapper;
using System;
using System.Globalization;
using IVS.BonusServices.IvsMediator.Client.ClientApi.BllCacheApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.BonusServices.IvsMediator.Models.CfdBonuses;
using IVS.BonusServices.IvsMediator.Models.Notifications;

namespace IVS.BonusServices.IvsMediator.Common
{
    public class ApiMapper : Mapper
    {
        public static ApiMapper GetMapper()
        {
            var config = new MapperConfiguration(CreateMaps);
            return new ApiMapper(config);
        }

        private static void CreateMaps(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<SendGeneralEmailFromAdminRequestApi, SendGeneralEmailFromAdminRequest>();
            cfg.CreateMap<SendExpiryNotificationRequestApi, SendExpiryNotificationRequest>();
            cfg.CreateMap<SendAllocationNotificationRequestApi, SendAllocationNotificationRequest>();
            cfg.CreateMap<SendPreExpiryNotificationRequestApi, SendPreExpiryNotificationRequest>();
            cfg.CreateMap<UserRoleNotificationInfoApi, UserRoleNotificationInfo>()
            .ForMember(dest => dest.CultureInfo, opt => opt.MapFrom(src => new CultureInfo(src.CultureInfoName)));;
            
            cfg.CreateMap<BllCacheBonusInfo, BllCacheBonusInfoApi>();
            cfg.CreateMap<BllCacheBonusTableRecord, BllCacheBonusTableRecordApi>();
            cfg.CreateMap<BonusGrantedResult, BonusGrantedInfoApi>();
            
            cfg.CreateMap<EligibleForBonusRequestApi, EligibleForBonusRequest>();
        }
        private ApiMapper(IConfigurationProvider configurationProvider) : base(configurationProvider)
        {
        }

        public ApiMapper(IConfigurationProvider configurationProvider, Func<Type, object> serviceCtor) : base(configurationProvider, serviceCtor)
        {
        }
    }
}