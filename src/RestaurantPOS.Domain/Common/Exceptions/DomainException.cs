namespace RestaurantPOS.Domain.Common.Exceptions;

public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string code, string message) : base(message)
    {
        Code = code;
    }
}

public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, Guid id)
        : base("ENTITY_NOT_FOUND", $"{entityName} with ID '{id}' was not found.") { }
}

public class InsufficientStockException : DomainException
{
    public InsufficientStockException(string itemName, decimal available, decimal requested)
        : base("INSUFFICIENT_STOCK", $"Insufficient stock for '{itemName}'. Available: {available}, Requested: {requested}") { }
}

public class InvalidOrderStateException : DomainException
{
    public InvalidOrderStateException(string currentState, string attemptedAction)
        : base("INVALID_ORDER_STATE", $"Cannot '{attemptedAction}' when order is in '{currentState}' state.") { }
}

public class InsufficientLoyaltyPointsException : DomainException
{
    public InsufficientLoyaltyPointsException(int available, int requested)
        : base("INSUFFICIENT_POINTS", $"Insufficient loyalty points. Available: {available}, Requested: {requested}") { }
}
