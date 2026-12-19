using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobFlow.Core.Enums;

namespace JobFlow.Core.Models;

[Table("batch_job")]
public class BatchJob
{
    [Key]
    [Column("batch_job_id")]
    public int Id { get; set; }

    [Column("scheduled_job_id")]
    public int ScheduledJobId { get; set; }

    [Column("status")]
    public JobExecutionStatus Status { get; set; }

    [Column("started_at")]
    public DateTime? StartedAt { get; set; }

    [Column("completed_at")]
    public DateTime? CompletedAt { get; set; }

    [Column("error_message")]
    public string? ErrorMessage { get; set; }

    [Column("retry_count")]
    public int RetryCount { get; set; }

    [ForeignKey(nameof(ScheduledJobId))]
    public ScheduledJob ScheduledJob { get; set; } = null!;
}