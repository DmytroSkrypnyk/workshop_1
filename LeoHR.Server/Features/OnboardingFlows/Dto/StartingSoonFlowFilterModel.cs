using System.ComponentModel.DataAnnotations;

using LeoHR.Server.Shared.Models.Filter;

namespace LeoHR.Server.Features.OnboardingFlows.Dto;

/// <remarks><c>Today</c> is HR's local date; the server runs in UTC.</remarks>
public record StartingSoonFlowFilterModel(
    [Required] DateOnly? Today = null
) : BaseFilterModel;
