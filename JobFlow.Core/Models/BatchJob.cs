using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobFlow.Core.Enums;

namespace JobFlow.Core.Models;

[Table("batch_jobs")]
public class BatchJob
{
    [Key]
    [Column("batch_job_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("scheduled_job_id")]
    public int? ScheduledJobId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("job_name", TypeName = "varchar(200)")]
    public string JobName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    [Column("job_type", TypeName = "varchar(500)")]
    public string JobType { get; set; } = string.Empty;

    [Required]
    [MaxLength(450)]
    [Column("user_id", TypeName = "text")]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [Column("job_status")]
    public JobExecutionStatus Status { get; set; }

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("started_at")]
    public DateTime? StartedAt { get; set; }

    [Column("completed_at")]
    public DateTime? CompletedAt { get; set; }

    [Column("error_message", TypeName = "text")]
    public string? ErrorMessage { get; set; }

    [Column("result", TypeName = "text")]
    public string? Result { get; set; }

    [ForeignKey(nameof(ScheduledJobId))]
    public ScheduledJob? ScheduledJob { get; set; }
}