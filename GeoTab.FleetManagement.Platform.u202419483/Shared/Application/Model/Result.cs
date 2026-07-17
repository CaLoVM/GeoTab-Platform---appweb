// Added for Enum

namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Application.Model;

/// <summary>
///     Generic Result class for Command Handlers in the Application Layer.
/// </summary>
/// <typeparam name="T">The type of the result value.</typeparam>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class Result<T>
{
    // Modified constructor to include message and Enum? error
    /// <summary>Creates a new result.</summary>
    /// <param name="isSuccess">Whether the operation succeeded.</param>
    /// <param name="value">The result value, present only on success.</param>
    /// <param name="message">A human-readable message describing the outcome.</param>
    /// <param name="error">The error identifying the failure reason, or <c>null</c> on success.</param>
    protected Result(bool isSuccess, T? value, string message, Enum? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Message = message;
        Error = error;
    }

    /// <summary>Whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Whether the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>The result value. Only meaningful when <see cref="IsSuccess" /> is <c>true</c>.</summary>
    public T? Value { get; } // Made nullable for failure cases

    /// <summary>A human-readable message describing the outcome.</summary>
    public string Message { get; } // New property

    /// <summary>The error identifying the failure reason, or <c>null</c> on success.</summary>
    public Enum? Error { get; } // Changed type to Enum?

    // Modified Success method to match new constructor
    /// <summary>Creates a successful result carrying the given value.</summary>
    /// <param name="value">The result value.</param>
    /// <returns>A successful <see cref="Result{T}" />.</returns>
    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, string.Empty, null);
    }

    // New Failure method using Enum? and string message
    /// <summary>Creates a failed result carrying the given error and message.</summary>
    /// <param name="error">The error identifying the failure reason.</param>
    /// <param name="message">A human-readable message describing the failure.</param>
    /// <returns>A failed <see cref="Result{T}" />.</returns>
    public static Result<T> Failure(Enum error, string message)
    {
        return new Result<T>(false, default, message, error);
    }

    // Removed old Failure(Error error) and Failure(string code, string message) methods.
    // The previous implementation used a custom Error class.
    // The new strategy replaces that with an Enum and a separate message string.
}

/// <summary>
///     Non-generic Result class for Command Handlers.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class Result : Result<object>
{
    // Modified constructor to match the base Result<object> constructor
    private Result(bool isSuccess, string message, Enum? error) : base(isSuccess, null, message, error)
    {
    }

    // Modified Success method to match new constructor
    /// <summary>Creates a successful result.</summary>
    /// <returns>A successful <see cref="Result" />.</returns>
    public static Result Success()
    {
        return new Result(true, string.Empty, null);
    }

    // New Failure method using Enum? and string message
    /// <summary>Creates a failed result carrying the given error and message.</summary>
    /// <param name="error">The error identifying the failure reason.</param>
    /// <param name="message">A human-readable message describing the failure.</param>
    /// <returns>A failed <see cref="Result" />.</returns>
    public new static Result Failure(Enum error, string message)
    {
        return new Result(false, message, error);
    }

    // Removed old Failure(Error error) and Failure(string code, string message) methods.
}