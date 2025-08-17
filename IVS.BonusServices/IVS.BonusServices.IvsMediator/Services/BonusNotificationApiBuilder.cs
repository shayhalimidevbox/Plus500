using System;
using IVS.BonusServices.IvsMediator.Models.Notifications;
using System.Collections.Generic;
using IVS.BLL.Web.ClientPagesResolver;
using IVS.BonusServices.IvsMediator.Extensions;
using IVS.BLL.MainSite;
using IVS.BLL.Common;
using IVS.NotificationService.Client.SDK.Builders;
using IVS.NotificationService.Client.SDK.Entities;
using IVS.NotificationService.Client.SDK.Enums;

namespace IVS.BonusServices.IvsMediator.Services
{
    public interface IBonusNotificationApiBuilder
    {
        CompositeNotificationApi BuildBonusExpiryNotification(SendExpiryNotificationRequest request);
        CompositeNotificationApi BuildBonusAllocationNotification(SendAllocationNotificationRequest request);
        CompositeNotificationApi BuildBonusPreExpiryNotification(SendPreExpiryNotificationRequest request);
    }

    public class BonusNotificationApiBuilder : IBonusNotificationApiBuilder
    {
        public CompositeNotificationApi BuildBonusExpiryNotification(SendExpiryNotificationRequest request)
        {
            const string resourceSet = "Email_And_SMS";
            var resourceKey = $"{request.UserRoleNotificationInfo.ProductType}_{request.NotificationTypeName}";

            var builder = NotificationsBuilder.Initialize(request.UserRoleNotificationInfo.UserId, resourceSet, resourceKey)
                .WithCategory(ENotificationCategoryApi.Other)
                .WithType(ENotificationTypeApi.Bonus)
                .WithId(request.NotificationId)
                .WithDeliveryPriority(ENotificationDeliveryPriorityApi.High);


            //InApp
            builder = builder.WithInAppChannel(new NotificationChannelActionApi { ActionType = ENotificationChannelActionTypeApi.PresentRichText, }, (int)request.UserRoleNotificationInfo.UserRoleId);

            //SMS
            builder = builder.WithSmsChannel(ENotificationChannelDeliveryTypeApi.Immediate);

            //Email
            builder = builder.WithEmailChannel(ENotificationChannelDeliveryTypeApi.Immediate);

            //Push
            if (!Enum.TryParse<Enums.EProductType>(request.UserRoleNotificationInfo.ProductType.ToString(), out var productType))
            {
                throw new InvalidCastException("Invalid product type");
            }
            builder = builder.WithPushChannel(ENotificationChannelDeliveryTypeApi.Immediate, null, new NotificationChannelActionApi { ActionType = ENotificationChannelActionTypeApi.PresentRichText }, productType);

            //Substitutions
            var substitutions = BuildExpirySubstitutions(request);
            builder = builder.WithSubstitutions(substitutions);

            return builder.Build();
        }

       

        public CompositeNotificationApi BuildBonusAllocationNotification(SendAllocationNotificationRequest request)
        {
            const string resourceSet = "Email_And_SMS";
            var resourceKey = $"{request.UserRoleNotificationInfo.ProductType}_{request.NotificationTypeName}";

            var builder = NotificationsBuilder.Initialize(request.UserRoleNotificationInfo.UserId, resourceSet, resourceKey)
                .WithCategory(ENotificationCategoryApi.Other)
                .WithType(ENotificationTypeApi.Bonus)
                .WithId(request.NotificationId)
                .WithDeliveryPriority(ENotificationDeliveryPriorityApi.High);


            //InApp
            builder = builder.WithInAppChannel(new NotificationChannelActionApi { ActionType = ENotificationChannelActionTypeApi.PresentRichText, }, (int)request.UserRoleNotificationInfo.UserRoleId);

            //SMS
            builder = builder.WithSmsChannel(ENotificationChannelDeliveryTypeApi.Immediate);

            //Email
            builder = builder.WithEmailChannel(ENotificationChannelDeliveryTypeApi.Immediate);

            //Push
            if (!Enum.TryParse<Enums.EProductType>(request.UserRoleNotificationInfo.ProductType.ToString(), out var productType))
            {
                throw new InvalidCastException("Invalid product type");
            }
            builder = builder.WithPushChannel(ENotificationChannelDeliveryTypeApi.Immediate, null, new NotificationChannelActionApi { ActionType = ENotificationChannelActionTypeApi.PresentRichText }, productType);

            //Substitutions
            var substitutions = BuildAllocationSubstitutions(request);
            builder = builder.WithSubstitutions(substitutions);

            return builder.Build();
        }

        public CompositeNotificationApi BuildBonusPreExpiryNotification(SendPreExpiryNotificationRequest request)
        {
            const string resourceSet = "Email_And_SMS";
            var resourceKey = $"{request.UserRoleNotificationInfo.ProductType}_{request.NotificationTypeName}";

            var builder = NotificationsBuilder.Initialize(request.UserRoleNotificationInfo.UserId, resourceSet, resourceKey)
                .WithCategory(ENotificationCategoryApi.Other)
                .WithType(ENotificationTypeApi.Bonus)
                .WithId(request.NotificationId)
                .WithDeliveryPriority(ENotificationDeliveryPriorityApi.High);


            //InApp
            builder = builder.WithInAppChannel(new NotificationChannelActionApi { ActionType = ENotificationChannelActionTypeApi.PresentRichText, }, (int)request.UserRoleNotificationInfo.UserRoleId);

            //SMS
            builder = builder.WithSmsChannel(ENotificationChannelDeliveryTypeApi.Immediate);

            //Email
            builder = builder.WithEmailChannel(ENotificationChannelDeliveryTypeApi.Immediate);

            //Push
            if (!Enum.TryParse<Enums.EProductType>(request.UserRoleNotificationInfo.ProductType.ToString(), out var productType))
            {
                throw new InvalidCastException("Invalid product type");
            }
            builder = builder.WithPushChannel(ENotificationChannelDeliveryTypeApi.Immediate, null, new NotificationChannelActionApi { ActionType = ENotificationChannelActionTypeApi.PresentRichText }, productType);

            //Substitutions
            var substitutions = BuildPreExpirySubstitutions(request);
            builder = builder.WithSubstitutions(substitutions);

            return builder.Build();
        }

        private List<SubstitutionApi> BuildPreExpirySubstitutions(SendPreExpiryNotificationRequest request)
        {
            var bonusUrlWithTracking = CreateBonusPageUrl(request.UserRoleNotificationInfo);
            var defaultPage = NotificationChannelIdApi.AddToUrl(request.NotificationId, request.UserRoleNotificationInfo.UserId,
                ENotificationChannelTypeApi.Email, new ClientPagesDeepLinksBuilder(request.UserRoleNotificationInfo.ProductType).ResolveDefaultPage());
            Culturalization.GetCulturalTimeFormat(request.ExpiryDate, request.UserRoleNotificationInfo.UserTimeZone, out var dateUserExpiryTimeZone, out var dateUserExpiryLocalTime, request.UserRoleNotificationInfo.CultureInfo);

            var results = new List<SubstitutionApi>
            {
                new SubstitutionApi
                {
                    SubstitutionsType = ESubstitutionTypeApi.FirstName
                },
                new SubstitutionApi
                {
                    Key = "expiry_date",
                    Arguments = new[] { $"{dateUserExpiryTimeZone} {dateUserExpiryLocalTime}" },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "BonusBalanceInDollars",
                    Arguments = new[]
                    {
                        request.RemainingAmountInUserCurrency.ToString(),
                        request.UserRoleNotificationInfo.CurrencyId
                    },
                    SubstitutionsType = ESubstitutionTypeApi.LocalizedCurrency
                },
                new SubstitutionApi
                {
                    Key = "bonus_page_url",
                    Arguments = new[] { bonusUrlWithTracking },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "start_trading_url",
                    Arguments = new[] { defaultPage },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "deposit_url",
                    Arguments = new[] { bonusUrlWithTracking },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "margin_account_details",
                    Arguments = new[] { defaultPage },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                }
            };
            return results;
        }

        private static string CreateBonusPageUrl(UserRoleNotificationInfo info)
        {
            var bonusUrlWithTracking = MainSiteClient.Instance.PagesResolver.ResolveBonus(
                new ResolvePageDefaultArgs
                {
                    CountryCode = info.AddressCountryCode,
                    TwoLettersLanguageCode = BLLCache.GetLanguageData(info.LanguageCode).TwoLettersLanguageCode,
                    ProductType = info.ProductType,
                    IsInAppView = false
                });
            return bonusUrlWithTracking;
        }

        private static string CreateInviteAFriendTermsAndConditionsPageUrl(UserRoleNotificationInfo info)
        {
            var termsAndConditionsUrlWithTracking = MainSiteClient.Instance.PagesResolver.ResolveFuturesInviteTermsAndConditions(
                new ResolvePageDefaultArgs
                {
                    CountryCode = info.AddressCountryCode,
                    TwoLettersLanguageCode = BLLCache.GetLanguageData(info.LanguageCode).TwoLettersLanguageCode,
                    ProductType = info.ProductType,
                    IsInAppView = true
                });
            return termsAndConditionsUrlWithTracking;
        }

        private List<SubstitutionApi> BuildAllocationSubstitutions(SendAllocationNotificationRequest request)
        {
            var bonusUrlWithTracking = CreateBonusPageUrl(request.UserRoleNotificationInfo);
            var termsAndConditionsUrlWithTracking = CreateInviteAFriendTermsAndConditionsPageUrl(request.UserRoleNotificationInfo);
            var defaultPage = NotificationChannelIdApi.AddToUrl(request.NotificationId, request.UserRoleNotificationInfo.UserId,
                ENotificationChannelTypeApi.Email, new ClientPagesDeepLinksBuilder(request.UserRoleNotificationInfo.ProductType).ResolveDefaultPage());

            var results = new List<SubstitutionApi>
            {
                new SubstitutionApi
                {
                    SubstitutionsType = ESubstitutionTypeApi.FirstName
                },
                new SubstitutionApi
                {
                    Key = "BonusAmountInDollars",
                    Arguments = new[]
                    {
                        request.BonusAmountInUserCurrency.ToString(),
                        request.UserRoleNotificationInfo.CurrencyId
                    },
                    SubstitutionsType = ESubstitutionTypeApi.LocalizedCurrency
                },
                new SubstitutionApi
                {
                    Key = "BonusBalanceInDollars",
                    Arguments = new[]
                    {
                        request.BonusAmountInUserCurrency.ToString(),
                        request.UserRoleNotificationInfo.CurrencyId
                    },
                    SubstitutionsType = ESubstitutionTypeApi.LocalizedCurrency
                },
                new SubstitutionApi
                {
                    Key = "BonusBalanceInDollarsFixed",
                    Arguments = new[]
                    {
                        ((int)Math.Round(request.BonusAmountInUserCurrency)).ToString(),
                        request.UserRoleNotificationInfo.CurrencyId,
                        0.ToString()
                    },
                    SubstitutionsType = ESubstitutionTypeApi.LocalizedCurrency
                },
                new SubstitutionApi
                {
                    Key = "bonus_page_url",
                    Arguments = new[] { bonusUrlWithTracking },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "start_trading_url",
                    Arguments = new[] { defaultPage },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "deposit_url",
                    Arguments = new[] { bonusUrlWithTracking },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "TC_url",
                    Arguments = new[] { termsAndConditionsUrlWithTracking },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "margin_account_details",
                    Arguments = new[] { defaultPage },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                }
            };

            if (request.ExpiryDate.HasValue)
            {
                Culturalization.GetCulturalTimeFormat(request.ExpiryDate.Value, request.UserRoleNotificationInfo.UserTimeZone, out var dateUserExpiryTimeZone, out var dateUserExpiryLocalTime, request.UserRoleNotificationInfo.CultureInfo);
                results.Add(new SubstitutionApi
                    {
                        Key = "ExpiryDate_90DaysAfterAllocation",
                        Arguments = new[] { $"{dateUserExpiryTimeZone} {dateUserExpiryLocalTime}" },
                        SubstitutionsType = ESubstitutionTypeApi.Text
                    });
                results.Add(new SubstitutionApi
                {
                    Key = "expiry_date",
                    Arguments = new[] { $"{dateUserExpiryTimeZone} {dateUserExpiryLocalTime}" },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                });
            }

            return results;
        }
        private List<SubstitutionApi> BuildExpirySubstitutions(SendExpiryNotificationRequest request)
        {
            var bonusUrlWithTracking = CreateBonusPageUrl(request.UserRoleNotificationInfo);
            var defaultPage = NotificationChannelIdApi.AddToUrl(request.NotificationId, request.UserRoleNotificationInfo.UserId,
                ENotificationChannelTypeApi.Email, new ClientPagesDeepLinksBuilder(request.UserRoleNotificationInfo.ProductType).ResolveDefaultPage());
            Culturalization.GetCulturalTimeFormat(request.ExpiryDate, request.UserRoleNotificationInfo.UserTimeZone, out var dateUserExpiryTimeZone, out var dateUserExpiryLocalTime, request.UserRoleNotificationInfo.CultureInfo);
            var results = new List<SubstitutionApi>
            {
                new SubstitutionApi
                {
                    SubstitutionsType = ESubstitutionTypeApi.FirstName
                },
                new SubstitutionApi
                {
                    Key = "BonusBalanceInDollars",
                    Arguments = new[]
                    {
                        request.RemainingAmountInUserCurrency.ToString(),
                        request.UserRoleNotificationInfo.CurrencyId
                    },
                    SubstitutionsType = ESubstitutionTypeApi.LocalizedCurrency
                },
                new SubstitutionApi
                {
                    Key = "expiry_date",
                    Arguments = new[] { $"{dateUserExpiryTimeZone} {dateUserExpiryLocalTime}" },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "bonus_page_url",
                    Arguments = new[] { bonusUrlWithTracking },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "start_trading_url",
                    Arguments = new[] { defaultPage },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "deposit_url",
                    Arguments = new[] { bonusUrlWithTracking },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                },
                new SubstitutionApi
                {
                    Key = "margin_account_details",
                    Arguments = new[] { defaultPage },
                    SubstitutionsType = ESubstitutionTypeApi.Text
                }
            };
            return results;
        }
    }
}