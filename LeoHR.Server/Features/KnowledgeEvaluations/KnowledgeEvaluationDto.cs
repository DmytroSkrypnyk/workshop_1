using System.ComponentModel.DataAnnotations;

using LeoHR.Server.Models.Entities.LeoHr;
using LeoHR.Server.Shared.Models.Filter;

namespace LeoHR.Server.Features.KnowledgeEvaluations;

public record KnowledgeEvaluationDto(
    int Id,
    int PromotionId,
    string EmployeeId,
    string EmployeeName,
    DateOnly RequestedDate,
    KnowledgeEvaluationOption RequestedOption,
    string? Comment,
    string? ConductedById,
    string? ConductedByName,
    DateOnly? EvaluationDate,
    KnowledgeEvaluationStatus Status,
    string? Link
);

public record OverdueKnowledgeEvaluationDto(int Id, string EmployeeName, DateTime EvaluationDate);

/// <remarks><c>Today</c> is HR's local date; the server runs in UTC.</remarks>
public record OverdueKnowledgeEvaluationFilterModel(
    [Required] DateOnly? Today = null
) : BaseFilterModel;

public record RequestKnowledgeEvaluationRequest(
    DateOnly RequestedDate,
    KnowledgeEvaluationOption RequestedOption,
    [MaxLength(KnowledgeEvaluationEntity.CommentMaxLength)] string? Comment = null
);

public record UpdateKnowledgeEvaluationRequest(
    KnowledgeEvaluationStatus Status,
    [MaxLength(100)] string? ConductedById = null,
    DateOnly? EvaluationDate = null,
    [MaxLength(KnowledgeEvaluationEntity.LinkMaxLength)] string? Link = null
);
