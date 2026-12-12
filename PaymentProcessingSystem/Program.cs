using System;

abstract class PaymentProcessor
{
    protected decimal Amount;

    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine("Payment Amount: ₹" + Amount);
    }
}
class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Processing Credit Card Payment...");
        Console.WriteLine("Credit Card Authorized Successfully!");
    }
}
class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Checking PayPal Login...");
        Console.WriteLine("PayPal Payment Successful!");
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>
        {
            new CreditCardProcessor(5000),
            new PayPalProcessor(3000)
        };

        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();

            Console.WriteLine("----------------------");
        }
    }
}