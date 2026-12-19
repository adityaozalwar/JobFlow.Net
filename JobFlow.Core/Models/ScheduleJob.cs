using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobFlow.Core.Enums;

namespace JobFlow.Core.Models;

[Table("scheduled_job")]
public class ScheduledJob
{
    [Key]
    [Column("scheduled_job_id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("trigger_type")]
    public TriggerType TriggerType { get; set; }

    [Column("scheduled_at")]
    public DateTime? ScheduledAt { get; set; }

    [Column("cron_expression")]
    public string? CronExpression { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("modified_at")]
    public DateTime ModifiedAt { get; set; }

    [Column("user_id")]
    public string UserId { get; set; } = string.Empty;

    public ICollection<BatchJob> BatchJobs { get; set; }
        = new List<BatchJob>();
}