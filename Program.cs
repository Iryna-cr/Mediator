using System;

class Delivery
{
    public void Notify(string msg) => Console.WriteLine("Доставка: " + msg);
}

class Payment
{
    public void Notify(string msg) => Console.WriteLine("Оплата: " + msg);
}

class ShopMediator
{
    private Delivery d = new Delivery();
    private Payment p = new Payment();

    public void MakeOrder()
    {
        p.Notify("Оплата прийнята");
        d.Notify("Посилка відправлена");
    }
}

class Program
{
    static void Main()
    {
        new ShopMediator().MakeOrder();
    }
}











