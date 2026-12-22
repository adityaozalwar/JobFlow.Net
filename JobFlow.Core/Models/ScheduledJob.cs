using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobFlow.Core.Enums;

namespace JobFlow.Core.Models;

[Table("scheduled_jobs")]
public class ScheduledJob
{
    [Key]
    [Column("scheduled_job_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("job_name", TypeName = "varchar(200)")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    [Column("job_type")]
    public ScheduleJob JobType { get; set; }
    
    [Required]
    [Column("trigger_type")]
    public TriggerType TriggerType { get; set; }

    [Column("scheduled_at")]
    public DateTime? ScheduledAt { get; set; }

    [MaxLength(200)]
    [Column("cron_expression", TypeName = "varchar(200)")]
    public string? CronExpression { get; set; }

    [Required]
    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Required]
    [MaxLength(450)]
    [Column("user_id", TypeName = "text")]
    public string UserId { get; set; } = string.Empty;

    public ICollection<BatchJob> BatchJobs { get; set; } = new List<BatchJob>();
}