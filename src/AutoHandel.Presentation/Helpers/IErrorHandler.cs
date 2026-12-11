namespace AutoHandel.Presentation.Helpers;

/// <summary>One place that turns an unexpected exception into a log entry and a Polish message.</summary>
public interface IErrorHandler
{
    Task HandleAsync(Exception exception);
}
