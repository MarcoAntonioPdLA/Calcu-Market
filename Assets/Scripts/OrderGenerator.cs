using System;
using System.Globalization;
using UnityEngine;

public readonly struct GeneratedOrder
{
    public readonly string prompt;
    public readonly string hint;
    public readonly decimal answer;

    public GeneratedOrder(string prompt, string hint, decimal answer)
    {
        this.prompt = prompt;
        this.hint = hint;
        this.answer = answer;
    }
}

public sealed class OrderGenerator
{
    private readonly System.Random random = new System.Random();

    public GeneratedOrder Generate(int level)
    {
        switch (level)
        {
            case 1: return GenerateLevel1();
            case 2: return GenerateLevel2();
            case 3: return GenerateLevel3();
            case 4: return GenerateLevel4();
            default: return GenerateLevel5();
        }
    }

    private GeneratedOrder GenerateLevel1()
    {
        string[] products = { "manzanas", "panes", "huevos", "arroz", "leche" };
        string product = products[random.Next(products.Length)];
        int price = random.Next(2, 31);
        int quantity = random.Next(1, 12);
        bool addition = random.Next(2) == 0;

        if (addition)
        {
            string[] extras = { "jabón", "galletas", "gaseosa", "duraznos", "papas" };
            string extraProduct = extras[random.Next(extras.Length)];
            int extra = random.Next(1, 31);
            decimal additionAnswer = price * quantity + extra;
            return new GeneratedOrder(
                $"El cliente compra {quantity} {product} a S/{price} cada uno. Luego añade {extraProduct} por S/{extra}. ¿Cuánto paga en total?",
                "Primero multiplica precio por cantidad y luego suma.", additionAnswer);
        }

        int subtotal = price * quantity;
        int paid = subtotal + random.Next(5, 100);
        decimal answer = paid - subtotal;
        return new GeneratedOrder(
            $"Pagas S/{paid} por {quantity} {product} a S/{price} cada uno. ¿Cuánto vuelto recibes?",
            "Resta el costo total de la cantidad pagada.", answer);
    }

    private GeneratedOrder GenerateLevel2()
    {
        string[] products = { "cajas", "botellas", "galletas", "fresas", "tazas" };
        string product = products[random.Next(products.Length)];
        if (random.Next(2) == 0)
        {
            int a = random.Next(3, 20);
            int b = random.Next(3, 15);
            decimal answer = a * b;
            return new GeneratedOrder($"Una caja del puesto contiene {b} {product}. Si cada una cuesta S/{a}, ¿cuánto debe pagar el cliente por toda la caja?", "Multiplica el precio por la cantidad.", answer);
        }
        int b2 = random.Next(2, 12);
        int answerInt = random.Next(3, 25);
        int total = b2 * answerInt;
        return new GeneratedOrder($"Reparte S/{total} entre {b2} {product}. ¿Costo por unidad?", "Divide el total entre la cantidad.", answerInt);
    }

    private GeneratedOrder GenerateLevel3()
    {
        string[] products = { "queso", "café", "miel", "galletas", "yogur" };
        string product = products[random.Next(products.Length)];
        decimal price = RandomPrice(2.5m, 18.5m);
        int quantity = random.Next(2, 8);
        decimal total = Math.Round(price * quantity, 2);
        if (random.Next(2) == 0)
        {
            decimal paid = Math.Round(total + RandomPrice(1m, 15m), 2);
            decimal answer = Math.Round(paid - total, 2);
            return new GeneratedOrder(
                $"Compras {quantity} kg de {product} a S/{FormatDecimal(price)} por kg y pagas S/{FormatDecimal(paid)}. ¿Vuelto?",
                "Calcula el subtotal y después resta lo pagado.", answer);
        }
        decimal discount = random.Next(1, 6);
        decimal answer2 = Math.Round(total - discount, 2);
        return new GeneratedOrder(
            $"{quantity} unidades de {product} cuestan S/{FormatDecimal(price)} cada una. Hay un descuento de S/{FormatDecimal(discount)}. ¿Total a pagar?",
            "Primero multiplica cantidad por precio y luego resta el descuento.", answer2);
    }

    private GeneratedOrder GenerateLevel4()
    {
        string[] products = { "camisa", "zapatos", "mochila", "cuaderno", "juguete" };
        string product = products[random.Next(products.Length)];
        decimal price = RandomPrice(20m, 200m);
        int percent = random.Next(0, 3) == 0 ? 10 : (random.Next(0, 2) == 0 ? 25 : 50);
        decimal answer = Math.Round(price * (100m - percent) / 100m, 2);
        return new GeneratedOrder(
            $"Un/a {product} cuesta S/{FormatDecimal(price)}. Tiene {percent}% de descuento. ¿Precio final?",
            $"Calcula {percent}% del precio y réstalo del precio original.", answer);
    }

    private GeneratedOrder GenerateLevel5()
    {
        string[] products = { "pan", "queso", "galletas", "fruta", "bebida" };
        string productA = products[random.Next(products.Length)];
        string productB = products[random.Next(products.Length)];
        while (productB == productA) productB = products[random.Next(products.Length)];

        decimal priceA = RandomPrice(3m, 12m);
        decimal priceB = RandomPrice(2m, 10m);
        int qtyA = random.Next(2, 6);
        int qtyB = random.Next(1, 5);
        decimal subtotal = Math.Round(priceA * qtyA + priceB * qtyB, 2);
        int percent = random.Next(0, 2) == 0 ? 10 : 25;
        decimal discounted = Math.Round(subtotal * (100m - percent) / 100m, 2);
        decimal paid = Math.Round(discounted + RandomPrice(5m, 20m), 2);
        decimal answer = Math.Round(paid - discounted, 2);

        return new GeneratedOrder(
            $"Compra: {qtyA} {productA} a S/{FormatDecimal(priceA)}, y {qtyB} {productB} a S/{FormatDecimal(priceB)}. Se aplica {percent}% de descuento. Pagas S/{FormatDecimal(paid)}. ¿Vuelto?",
            "1) Multiplica cantidades; 2) suma; 3) aplica el descuento; 4) resta lo pagado.", answer);
    }

    private decimal RandomPrice(decimal min, decimal max)
    {
        int cents = random.Next((int)(min * 100m), (int)(max * 100m) + 1);
        return cents / 100m;
    }

    private static string FormatDecimal(decimal value)
    {
        return value.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
