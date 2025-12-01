namespace Store.Domain.Exceptions.BadRequest
{
    public abstract class BadRequestException (string message) : Exception(message)
    {
    }
}
