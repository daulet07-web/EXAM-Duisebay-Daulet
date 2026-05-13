public interface INewPaymentSystem
{
    string CreatePayment(decimal amount, string currency, string description);
    string GetPaymentStatus(string transactionId);
    bool CancelPayment(string transactionId);
}

public class LegacyPaymentModule
{
    public string ExecuteCommand(string legacyCommand)
    {
        if (legacyCommand.StartsWith("CREATE"))
            return "SUCCESS|TXN" + DateTime.Now.Ticks;
        if (legacyCommand.StartsWith("STATUS"))
            return "SUCCESS|PAID";
        if (legacyCommand.StartsWith("CANCEL"))
            return "SUCCESS|CANCELLED";

        return "ERROR|Unknown command";
    }
}

public class PaymentAdapter : INewPaymentSystem
{
    private LegacyPaymentModule _legacyModule;

    public PaymentAdapter(LegacyPaymentModule legacyModule)
    {
        _legacyModule = legacyModule;
    }

    public string CreatePayment(decimal amount, string currency, string description)
    {
        string legacyCommand = $"CREATE|{amount}|{currency}";
        string legacyResponse = _legacyModule.ExecuteCommand(legacyCommand);
        return ParseResponse(legacyResponse);
    }

    public string GetPaymentStatus(string transactionId)
    {
        string legacyCommand = $"STATUS|{transactionId}";
        string legacyResponse = _legacyModule.ExecuteCommand(legacyCommand);
        return ParseResponse(legacyResponse);
    }

    public bool CancelPayment(string transactionId)
    {
        string legacyCommand = $"CANCEL|{transactionId}";
        string legacyResponse = _legacyModule.ExecuteCommand(legacyCommand);
        return legacyResponse.StartsWith("SUCCESS");
    }

    private string ParseResponse(string legacyResponse)
    {
        if (legacyResponse.StartsWith("SUCCESS|"))
            return legacyResponse.Substring(8);
        return legacyResponse;
    }
}

public class NewOrderSystem
{
    private INewPaymentSystem _paymentSystem;

    public NewOrderSystem(INewPaymentSystem paymentSystem)
    {
        _paymentSystem = paymentSystem;
    }

    public void ProcessOrder(decimal amount, string currency)
    {
        string transactionId = _paymentSystem.CreatePayment(amount, currency, "Order #123");
        string status = _paymentSystem.GetPaymentStatus(transactionId);
        Console.WriteLine($"Payment status: {status}");

        if (status == "PAID" || status == "SUCCESS")
            Console.WriteLine("Order confirmed!");
    }
}

class Program
{
    static void Main()
    {
        LegacyPaymentModule legacyModule = new LegacyPaymentModule();
        INewPaymentSystem adapter = new PaymentAdapter(legacyModule);
        NewOrderSystem orderSystem = new NewOrderSystem(adapter);

        orderSystem.ProcessOrder(150.00m, "USD");
    }
}