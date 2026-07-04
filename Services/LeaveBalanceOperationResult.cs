using IK.Web.Models;

namespace IK.Web.Services;

public sealed record LeaveBalanceOperationResult(
    bool Succeeded,
    bool RequiresConfirmation,
    decimal ProjectedTotalDays,
    decimal WarningLimitDays,
    string Message,
    LeaveBalance? Balance)
{
    public static LeaveBalanceOperationResult ConfirmationRequired(decimal projectedTotalDays, decimal warningLimitDays)
    {
        return new LeaveBalanceOperationResult(
            false,
            true,
            projectedTotalDays,
            warningLimitDays,
            $"Projected leave balance is {projectedTotalDays:0.##} days and exceeds the {warningLimitDays:0.##}-day warning limit. Confirmation is required.",
            null);
    }

    public static LeaveBalanceOperationResult Completed(decimal projectedTotalDays, decimal warningLimitDays, LeaveBalance balance)
    {
        return new LeaveBalanceOperationResult(
            true,
            false,
            projectedTotalDays,
            warningLimitDays,
            "Leave balance updated.",
            balance);
    }
}
