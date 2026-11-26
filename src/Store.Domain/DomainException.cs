namespace Store.Domain;

// Thrown when a business rule is broken. The API turns it into a 400.
public sealed class DomainException(string message) : Exception(message);
