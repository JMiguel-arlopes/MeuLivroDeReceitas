namespace MyRecipeBook.Communication.Responses;

public class ResponseExceptionJson
{
    public IList<string> ErrorMessages { get; set; }

    public ResponseExceptionJson(IList<string> errorMessages)
    {
        ErrorMessages = errorMessages;
    }

    public ResponseExceptionJson(string message)
    {
        ErrorMessages = [message];
    }
}
