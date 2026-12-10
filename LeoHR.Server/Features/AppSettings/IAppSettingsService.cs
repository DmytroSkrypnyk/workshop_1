using System.Security.Claims;

using FluentResults;

using LeoHR.Server.Features.AppSettings.Dto;

namespace LeoHR.Server.Features.AppSettings;

public interface IAppSettingsService
{
    Task<Result<EmployeeHistorySettingsDto>> GetEmployeeHistorySettings(ClaimsPrincipal user);
    Task<Result> SaveEmployeeHistorySettings(ClaimsPrincipal user, SaveEmployeeHistorySettingsRequest request);
    Task<Result<PromotionDefaultHolderDto>> GetPromotionDefaultHolder(ClaimsPrincipal user);
    Task<Result> SavePromotionDefaultHolder(ClaimsPrincipal user, SavePromotionDefaultHolderRequest request);
}
