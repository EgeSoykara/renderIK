using IK.Web.Database;
using IK.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace IK.Web.Services;

public sealed class LeaveRequestService(
    HumanResourcesDbContext dbContext,
    LeaveDayCalculator dayCalculator,
    ManagementAuthorizationService managementAuthorizationService,
    AuditLogService auditLogService)
{
    private static readonly LeaveRequestStatus[] BalanceBlockingStatuses =
    [
        LeaveRequestStatus.ManagerReview,
        LeaveRequestStatus.HumanResourcesReview,
        LeaveRequestStatus.Approved
    ];

    public async Task<LeaveRequest> CreateRequestAsync(
        int employeeId,
        int leaveTypeId,
        DateTime? startDate,
        DateTime? endDate,
        string reason,
        string actorUserId,
        CancellationToken cancellationToken = default)
    {
        if (startDate is null || endDate is null)
        {
            throw new InvalidOperationException("Leave request start and end dates are required.");
        }

        var requestStartDate = startDate.Value.Date;
        var requestEndDate = endDate.Value.Date;
        var requestedDays = dayCalculator.CalculateRequestedDays(
            DateOnly.FromDateTime(requestStartDate),
            DateOnly.FromDateTime(requestEndDate)
        );
        var trimmedReason = RequireText(reason, "Leave request reason is required.");

        if (requestStartDate.Year != requestEndDate.Year)
        {
            throw new InvalidOperationException("Leave requests cannot cross year boundaries in Phase 1.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable,
            cancellationToken);

        var employee = await dbContext.Employees
            .SingleOrDefaultAsync(item => item.EmployeeId == employeeId, cancellationToken);

        if (employee is null)
        {
            throw new InvalidOperationException("Employee was not found.");
        }

        if (employee.Status != EmploymentStatus.Active)
        {
            throw new InvalidOperationException("Passive employees cannot create leave requests.");
        }

        if (employee.ManagerId is null)
        {
            throw new InvalidOperationException("Employee must have a manager before a leave request can start.");
        }

        var balance = await dbContext.LeaveBalances
            .SingleOrDefaultAsync(
                item => item.EmployeeId == employeeId &&
                        item.LeaveTypeId == leaveTypeId &&
                        item.Year == requestStartDate.Year,
                cancellationToken);

        if (balance is null)
        {
            throw new InvalidOperationException("Leave balance was not found for the request year.");
        }

        if (balance.RemainingDays < requestedDays)
        {
            throw new InvalidOperationException("Leave balance is not enough for the requested period.");
        }

        var overlapsExistingRequest = await dbContext.LeaveRequests.AnyAsync(
            request => request.EmployeeId == employeeId &&
                       BalanceBlockingStatuses.Contains(request.CurrentStatus) &&
                       request.StartDate <= requestEndDate &&
                       requestStartDate <= request.EndDate,
            cancellationToken);

        if (overlapsExistingRequest)
        {
            throw new InvalidOperationException("Employee already has an overlapping leave request.");
        }

        var now = DateTimeOffset.UtcNow;
        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employeeId,
            LeaveTypeId = leaveTypeId,
            StartDate = requestStartDate,
            EndDate = requestEndDate,
            RequestedDays = requestedDays,
            Reason = trimmedReason,
            CurrentStatus = LeaveRequestStatus.ManagerReview,
            ManagerApproverEmployeeId = employee.ManagerId,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.LeaveRequests.Add(leaveRequest);
        dbContext.LeaveApprovals.Add(new LeaveApproval
        {
            Request = leaveRequest,
            ApproverRole = LeaveApproverRole.Manager,
            ApproverEmployeeId = employee.ManagerId,
            Decision = LeaveApprovalDecision.Pending,
            CreatedAt = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        await auditLogService.AppendAsync(
            AuditActionType.LeaveRequestCreated,
            nameof(LeaveRequest),
            leaveRequest.RequestId.ToString(),
            actorUserId,
            $"EmployeeId={employeeId}; LeaveTypeId={leaveTypeId}; RequestedDays={requestedDays:0.##}",
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return leaveRequest;
    }

    public async Task ManagerDecisionAsync(
        int requestId,
        int managerEmployeeId,
        bool approve,
        string? comment,
        string actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var leaveRequest = await dbContext.LeaveRequests
            .SingleOrDefaultAsync(request => request.RequestId == requestId, cancellationToken);

        if (leaveRequest is null)
        {
            throw new InvalidOperationException("Leave request was not found.");
        }

        if (leaveRequest.CurrentStatus != LeaveRequestStatus.ManagerReview)
        {
            throw new InvalidOperationException("Leave request is not waiting for manager review.");
        }

        var isAssignedManager = leaveRequest.ManagerApproverEmployeeId == managerEmployeeId;
        var isManagerOrAbove = await managementAuthorizationService.IsManagerOrAboveAsync(
            leaveRequest.EmployeeId,
            managerEmployeeId,
            cancellationToken);

        if (!isAssignedManager && !isManagerOrAbove)
        {
            throw new InvalidOperationException("Only the assigned manager or a higher manager can decide this approval step.");
        }

        var approval = await dbContext.LeaveApprovals.SingleOrDefaultAsync(
            item => item.RequestId == requestId && item.ApproverRole == LeaveApproverRole.Manager,
            cancellationToken);

        if (approval is null)
        {
            approval = new LeaveApproval
            {
                RequestId = requestId,
                ApproverRole = LeaveApproverRole.Manager,
                Decision = LeaveApprovalDecision.Pending,
                CreatedAt = DateTimeOffset.UtcNow
            };
            dbContext.LeaveApprovals.Add(approval);
        }

        ApplyDecision(approval, managerEmployeeId, approve, comment);

        var now = DateTimeOffset.UtcNow;
        leaveRequest.CurrentStatus = approve ? LeaveRequestStatus.HumanResourcesReview : LeaveRequestStatus.Rejected;
        leaveRequest.UpdatedAt = now;

        if (approve)
        {
            dbContext.LeaveApprovals.Add(new LeaveApproval
            {
                RequestId = requestId,
                ApproverRole = LeaveApproverRole.HumanResources,
                Decision = LeaveApprovalDecision.Pending,
                CreatedAt = now
            });
        }

        await auditLogService.AppendAsync(
            approve ? AuditActionType.LeaveRequestManagerApproved : AuditActionType.LeaveRequestManagerRejected,
            nameof(LeaveRequest),
            requestId.ToString(),
            actorUserId,
            comment,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task HumanResourcesDecisionAsync(
        int requestId,
        int humanResourcesEmployeeId,
        bool approve,
        string? comment,
        string actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var leaveRequest = await dbContext.LeaveRequests
            .SingleOrDefaultAsync(request => request.RequestId == requestId, cancellationToken);

        if (leaveRequest is null)
        {
            throw new InvalidOperationException("Leave request was not found.");
        }

        if (leaveRequest.CurrentStatus != LeaveRequestStatus.HumanResourcesReview)
        {
            throw new InvalidOperationException("Leave request is not waiting for Human Resources review.");
        }

        var approval = await dbContext.LeaveApprovals.SingleOrDefaultAsync(
            item => item.RequestId == requestId && item.ApproverRole == LeaveApproverRole.HumanResources,
            cancellationToken);

        if (approval is null)
        {
            approval = new LeaveApproval
            {
                RequestId = requestId,
                ApproverRole = LeaveApproverRole.HumanResources,
                Decision = LeaveApprovalDecision.Pending,
                CreatedAt = DateTimeOffset.UtcNow
            };
            dbContext.LeaveApprovals.Add(approval);
        }


        ApplyDecision(approval, humanResourcesEmployeeId, approve, comment);

        if (approve)
        {
            if (leaveRequest.StartDate is null)
            {
                throw new InvalidOperationException("Leave request start date is required for final approval.");
            }

            var requestYear = leaveRequest.StartDate.Value.Year;
            var balance = await dbContext.LeaveBalances.SingleOrDefaultAsync(
                item => item.EmployeeId == leaveRequest.EmployeeId &&
                        item.LeaveTypeId == leaveRequest.LeaveTypeId &&
                        item.Year == requestYear,
                cancellationToken);

            if (balance is null)
            {
                throw new InvalidOperationException("Leave balance was not found for the request year.");
            }

            if (balance.RemainingDays < leaveRequest.RequestedDays)
            {
                throw new InvalidOperationException("Leave balance is not enough for final approval.");
            }

            balance.UsedDays += leaveRequest.RequestedDays;
            balance.RecalculateRemainingDays();
            balance.UpdatedAt = DateTimeOffset.UtcNow;
            leaveRequest.CurrentStatus = LeaveRequestStatus.Approved;
        }
        else
        {
            leaveRequest.CurrentStatus = LeaveRequestStatus.Rejected;
        }

        leaveRequest.UpdatedAt = DateTimeOffset.UtcNow;

        await auditLogService.AppendAsync(
            approve ? AuditActionType.LeaveRequestHumanResourcesApproved : AuditActionType.LeaveRequestHumanResourcesRejected,
            nameof(LeaveRequest),
            requestId.ToString(),
            actorUserId,
            comment,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static void ApplyDecision(LeaveApproval approval, int approverEmployeeId, bool approve, string? comment)
    {
        if (!approve && string.IsNullOrWhiteSpace(comment))
        {
            throw new InvalidOperationException("Rejected leave requests must include a reason.");
        }

        approval.ApproverEmployeeId = approverEmployeeId;
        approval.Decision = approve ? LeaveApprovalDecision.Approved : LeaveApprovalDecision.Rejected;
        approval.DecisionDate = DateTimeOffset.UtcNow;
        approval.Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
    }

    private static string RequireText(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(message);
        }

        return value.Trim();
    }
}
