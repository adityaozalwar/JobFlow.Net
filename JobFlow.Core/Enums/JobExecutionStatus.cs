namespace JobFlow.Core.Enums;

public enum JobExecutionStatus
{
    Draft = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    Cancelled = 4
}