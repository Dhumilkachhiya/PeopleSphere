using System.Linq.Expressions;
using HRManagementSystem.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace HRManagementSystem.Infrastructure.Services;

/// <summary>
/// Local no-op implementation of IBackgroundJobService when Hangfire is disabled.
/// </summary>
public class BackgroundJobService(ILogger<BackgroundJobService> logger) : IBackgroundJobService
{
    public string Enqueue(Expression<Action> methodCall)
    {
        logger.LogDebug("Background job skipped (local stub mode): {Method}", methodCall);
        return Guid.NewGuid().ToString("N");
    }

    public string Enqueue<T>(Expression<Action<T>> methodCall)
    {
        logger.LogDebug("Background job skipped (local stub mode): {Service} -> {Method}", typeof(T).Name, methodCall);
        return Guid.NewGuid().ToString("N");
    }

    public string Enqueue<T>(Expression<Func<T, Task>> methodCall)
    {
        logger.LogDebug("Background job skipped (local stub mode): {Service} -> {Method}", typeof(T).Name, methodCall);
        return Guid.NewGuid().ToString("N");
    }

    public string Schedule(Expression<Action> methodCall, TimeSpan delay) => Enqueue(methodCall);

    public string Schedule<T>(Expression<Action<T>> methodCall, TimeSpan delay) => Enqueue(methodCall);

    public string Schedule<T>(Expression<Func<T, Task>> methodCall, TimeSpan delay) => Enqueue(methodCall);

    public string Schedule<T>(Expression<Func<T, Task>> methodCall, DateTimeOffset enqueueAt) => Enqueue(methodCall);

    public void AddOrUpdateRecurringJob(string recurringJobId, Expression<Action> methodCall, string cronExpression)
    {
        logger.LogDebug("Recurring job skipped (local stub mode): {JobId}", recurringJobId);
    }

    public void AddOrUpdateRecurringJob<T>(string recurringJobId, Expression<Action<T>> methodCall, string cronExpression)
    {
        logger.LogDebug("Recurring job skipped (local stub mode): {JobId}", recurringJobId);
    }

    public void AddOrUpdateRecurringJob<T>(string recurringJobId, Expression<Func<T, Task>> methodCall, string cronExpression)
    {
        logger.LogDebug("Recurring job skipped (local stub mode): {JobId}", recurringJobId);
    }

    public void RemoveRecurringJob(string recurringJobId) { }

    public void TriggerRecurringJob(string recurringJobId) { }

    public bool Delete(string jobId) => true;

    public string ContinueWith<T>(string parentJobId, Expression<Func<T, Task>> methodCall) => Enqueue(methodCall);
}
