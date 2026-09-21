using HRManagementSystem.Application.DTOs.Report;

namespace HRManagementSystem.Infrastructure.Repositories;

public class ReportingRepository(ApplicationDbContext _context) : IReportingRepository
{

    // EMPLOYEE METRICS


    public async Task<int> GetTotalEmployeesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Employees.CountAsync(cancellationToken);
    }

    public async Task<IDictionary<string, int>> GetEmployeesByDepartmentAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .Select(d => new
            {
                d.Name,
                Count = d.Employees.Count()
            })
            .ToDictionaryAsync(x => x.Name, x => x.Count, cancellationToken);
    }

    public async Task<IDictionary<string, int>> GetEmployeesByDesignationAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Designations
            .Select(des => new
            {
                des.Title,
                Count = des.Employees.Count()
            })
            .ToDictionaryAsync(x => x.Title, x => x.Count, cancellationToken);
    }



    // PAYROLL METRICS


    public async Task<decimal> GetTotalPayrollThisMonthAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var payslips = await _context.Payslips
            .Where(p => p.GeneratedAt.Year == year && p.GeneratedAt.Month == month)
            .Select(p => new { p.NetSalary, p.TotalAllowances, p.TotalDeductions })
            .ToListAsync(cancellationToken);

        return payslips.Sum(p => p.NetSalary + p.TotalAllowances - p.TotalDeductions);
    }

    public async Task<IEnumerable<MonthlyPayrollSummaryDto>> GetPayrollTrendAsync(int year, CancellationToken cancellationToken = default)
    {
        var payslips = await _context.Payslips
            .Where(p => p.GeneratedAt.Year == year)
            .Select(p => new { p.GeneratedAt.Month, p.NetSalary, p.TotalAllowances, p.TotalDeductions })
            .ToListAsync(cancellationToken);

        return payslips
            .GroupBy(p => p.Month)
            .Select(g => new MonthlyPayrollSummaryDto
            {
                Month = g.Key,
                TotalPayroll = g.Sum(p => p.NetSalary + p.TotalAllowances - p.TotalDeductions)
            })
            .OrderBy(x => x.Month)
            .ToList();
    }

    public async Task<IDictionary<string, decimal>> GetAllowanceCostBreakdownAsync(
        int month, int year, CancellationToken cancellationToken = default)
    {
        var items = await _context.Allowances
            .Select(a => new
            {
                a.Name,
                Amounts = a.EmployeeAllowances
                    .Where(ea => ea.Employee.Payslips.Any(p => p.Month == month && p.Year == year))
                    .Select(ea => ea.Amount ?? 0m)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return items.ToDictionary(x => x.Name, x => x.Amounts.Sum());
    }

    public async Task<IDictionary<string, decimal>> GetDeductionCostBreakdownAsync(
        int month, int year, CancellationToken cancellationToken = default)
    {
        var items = await _context.Deductions
            .Select(d => new
            {
                d.Name,
                Amounts = d.EmployeeDeductions
                    .Where(ed => ed.Employee.Payslips.Any(p => p.Month == month && p.Year == year))
                    .Select(ed => ed.Amount ?? 0m)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return items.ToDictionary(x => x.Name, x => x.Amounts.Sum());
    }





    // RECRUITMENT METRICS


    public async Task<int> GetTotalJobPostingsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.JobPostings.CountAsync(cancellationToken);
    }

    public async Task<int> GetActiveJobPostingsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.JobPostings
            .CountAsync(j => (bool)j.IsActive, cancellationToken);
    }

    public async Task<IDictionary<string, int>> GetApplicationsPerJobPostingAsync(CancellationToken cancellationToken = default)
    {
        return await _context.JobPostings
            .Select(j => new
            {
                j.Title,
                Count = j.JobApplications.Count()
            })
            .ToDictionaryAsync(x => x.Title, x => x.Count, cancellationToken);
    }

    public async Task<IDictionary<string, int>> GetRecruitmentPipelineAsync(CancellationToken cancellationToken = default)
    {
        return (IDictionary<string, int>)await _context.JobApplications
            .GroupBy(a => a.CurrentStage)
            .Select(g => new
            {
                Stage = g.Key.ToString(),
                Count = g.Count()
            })
            .ToDictionaryAsync(x => x.Stage, x => x.Count, cancellationToken);
    }

    public async Task<double> GetAverageApplicationReviewTimeAsync(CancellationToken cancellationToken = default)
    {
        var dates = await _context.JobApplications
            .Where(a => a.ReviewedDate != null)
            .Select(a => new { a.ApplicationDate, ReviewedDate = a.ReviewedDate!.Value })
            .ToListAsync(cancellationToken);

        return dates.Count == 0
            ? 0
            : dates.Average(a => (a.ReviewedDate - a.ApplicationDate).TotalDays);
    }


    public async Task<SalaryComparisonResultDto> GetSalaryComparisonAsync(CancellationToken cancellationToken = default)
    {
        var salaries = await _context.JobApplications
            .Where(a => a.OfferedSalary != null)
            .Select(a => new { a.ExpectedSalary, OfferedSalary = a.OfferedSalary ?? 0m })
            .ToListAsync(cancellationToken);

        if (salaries.Count == 0)
        {
            return new SalaryComparisonResultDto();
        }

        return new SalaryComparisonResultDto
        {
            AverageExpectedSalary = (decimal)salaries.Average(a => a.ExpectedSalary),
            AverageOfferedSalary = salaries.Average(a => a.OfferedSalary)
        };
    }


    // LEAVE MANAGEMENT METRICS


    public async Task<int> GetTotalLeaveRequestsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.LeaveRequests.CountAsync(cancellationToken);
    }

    public async Task<IDictionary<string, int>> GetLeaveRequestsByStatusAsync(CancellationToken cancellationToken = default)
    {
        return (IDictionary<string, int>)await _context.LeaveRequests
            .GroupBy(l => l.Status)
            .Select(g => new
            {
                Status = g.Key.ToString(),
                Count = g.Count()
            })
            .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);
    }

    public async Task<IDictionary<string, int>> GetLeaveUsageByTypeAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.LeaveRequests
            .GroupBy(l => l.LeaveType.Name)
            .Select(g => new
            {
                Type = g.Key,
                Count = g.Count()
            })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);
    }


    public async Task<IEnumerable<MonthlyLeaveSummaryDto>> GetMonthlyLeaveTrendAsync(int year, CancellationToken cancellationToken = default)
    {
        return await _context.LeaveRequests
            .Where(l => l.StartDate.Year == year)
            .GroupBy(l => l.StartDate.Month)
            .Select(g => new MonthlyLeaveSummaryDto
            {
                Month = g.Key,
                TotalLeaves = g.Count()
            })
            .OrderBy(x => x.Month)
            .ToListAsync(cancellationToken);
    }

    public async Task<double> GetAverageLeaveApprovalTimeAsync(CancellationToken cancellationToken = default)
    {
        var dates = await _context.LeaveRequests
            .Where(l => l.ReviewedAt != null)
            .Select(l => new { l.CreatedAt, ReviewedAt = l.ReviewedAt!.Value })
            .ToListAsync(cancellationToken);

        return dates.Count == 0
            ? 0
            : dates.Average(l => (l.ReviewedAt - l.CreatedAt).TotalDays);
    }





    // DASHBOARD KPIs


    public async Task<DashboardKpiResultDto> GetDashboardKpisAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var kpi = new DashboardKpiResultDto();

        // Employee metrics
        kpi.TotalEmployees = await _context.Employees.CountAsync(cancellationToken);

        // Payroll metrics
        kpi.TotalPayroll = await GetTotalPayrollThisMonthAsync(year, month, cancellationToken);
        var payslipAmounts = await _context.Payslips
            .Where(p => p.Year == year && p.Month == month)
            .Select(p => new { p.TotalAllowances, p.TotalDeductions })
            .ToListAsync(cancellationToken);
        kpi.TotalAllowances = payslipAmounts.Sum(p => p.TotalAllowances);
        kpi.TotalDeductions = payslipAmounts.Sum(p => p.TotalDeductions);

        // Job postings
        kpi.ActiveJobPostings = await GetActiveJobPostingsAsync(cancellationToken);

        // Leave requests: status = Pending
        kpi.PendingLeaveRequests = await _context.LeaveRequests
            .CountAsync(l => l.Status == LeaveStatus.Pending, cancellationToken);
        return kpi;
    }

}
