namespace TechBridgeConsulting.Helpers;

/* Gør fejlbeskeder fra Domain og UseCases klar til at blive vist for brugeren */
public static class ExceptionExtensions
{
    public static string UserMessage(this Exception ex)
    {
        string message = ex.Message;

        if (ex is ArgumentException argumentException && argumentException.ParamName is not null)
        {
            string suffix = $" (Parameter '{argumentException.ParamName}')";
            int index = message.IndexOf(suffix, StringComparison.Ordinal);

            if (index >= 0)
            {
                message = message.Substring(0, index);
            }
        }

        return message.Trim();
    }
}
