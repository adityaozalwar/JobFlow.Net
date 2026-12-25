using System.ComponentModel.DataAnnotations;
using JobFlow.Core.Enums;

namespace JobFlow.Application.DTOs;

public record CreateScheduleJobRequest(
    string JobName,
    ScheduleJob JobType,
    TriggerType TriggerType,
    DateTime? ScheduledAt,
    string? CronExpression
);

public record UpdateScheduleJobRequest(
    int Id,
    string JobName,
    ScheduleJob JobType,
    TriggerType TriggerType,
    DateTime? ScheduledAt,
    string? CronExpression,
    bool IsActive
);

public record UpdateScheduleJobStatusRequest(
    int Id,
    bool IsActive
);