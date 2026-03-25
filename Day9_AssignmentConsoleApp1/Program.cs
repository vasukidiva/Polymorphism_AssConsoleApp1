using System;

class Payment
{
    public virtual void MakePayment()
    {
        Console.WriteLine("Payment processing...");
    }
}

class CreditCard : Payment
{
    public override void MakePayment()
    {
        Console.WriteLine("Payment made using Credit Card.");
    }
}

class PayPal : Payment
{
    public override void MakePayment()
    {
        Console.WriteLine("Payment made using PayPal.");
    }
}

class UPI : Payment
{
    public override void MakePayment()
    {
        Console.WriteLine("Payment made using UPI.");
    }
}

class Program
{
    static void Main()
    {
        Payment p;

        p = new CreditCard();
        p.MakePayment();

        p = new PayPal();
        p.MakePayment();

        p = new UPI();
        p.MakePayment();
    }
}
