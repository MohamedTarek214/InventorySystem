namespace ProductInventory.DAL.Exceptions;

/// <summary>Thrown when a row was changed by someone else between loading it and saving it.</summary>
public class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(Exception innerException)
        : base("The record was changed by another user. Please reload and try again.", innerException)
    {
    }
}
