# Mediator
Ідея посередника: 

Посередник координує взаємодію між об’єктами, щоб вони не зверталися напряму один до одного.

Як працює код: 

замість того щоб елементи спілкувались напряму, усе йде через “менеджера”.
Наприклад, оплата повідомляє посередника, який уже передає сигнал службі доставки.

Навіщо: 

зменшує зв’язки між класами.

## Код
```csharp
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
```
## Результат
![Результат виконання](sc16.png)
