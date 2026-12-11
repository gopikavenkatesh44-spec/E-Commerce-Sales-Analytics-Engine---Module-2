
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Sample Order Data

        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },

            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },

            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },

            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },

            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },

            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        // 1. Display all orders

        Console.WriteLine("ALL ORDERS");

        orders.ToList().ForEach(o =>
            Console.WriteLine($"{o.OrderId} - {o.CustomerName} - {o.Category} - Rs.{o.TotalAmount}")
        );


        // 2. Get delivered orders

        Console.WriteLine("\nDELIVERED ORDERS");

        var deliveredOrders = orders.Where(o => o.IsDelivered);

        deliveredOrders.ToList().ForEach(o =>
            Console.WriteLine(o.CustomerName)
        );


        // 3. Get undelivered orders

        Console.WriteLine("\nUNDELIVERED ORDERS");

        var pendingOrders = orders.Where(o => !o.IsDelivered);

        pendingOrders.ToList().ForEach(o =>
            Console.WriteLine(o.CustomerName)
        );


        // 4. Calculate total sales

        decimal totalSales = orders.Sum(o => o.TotalAmount);

        Console.WriteLine("\nTOTAL SALES: Rs." + totalSales);


        // 5. Count total orders

        int totalOrders = orders.Count();

        Console.WriteLine("TOTAL ORDERS: " + totalOrders);


        // 6. Find highest order

        var highestOrder = orders.OrderByDescending(o => o.TotalAmount).First();

        Console.WriteLine("\nHIGHEST ORDER");

        Console.WriteLine(highestOrder.CustomerName + " - Rs." + highestOrder.TotalAmount);


        // 7. Calculate average order amount

        decimal averageAmount = orders.Average(o => o.TotalAmount);

        Console.WriteLine("\nAVERAGE ORDER AMOUNT: Rs." + averageAmount);


        // 8. Group orders by category

        Console.WriteLine("\nCATEGORY WISE SALES");

        var categorySales = orders
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                Total = g.Sum(o => o.TotalAmount),
                Count = g.Count()
            });

        categorySales.ToList().ForEach(c =>
            Console.WriteLine($"{c.Category} - Orders: {c.Count}, Sales: Rs.{c.Total}")
        );


        // 9. Find orders above Rs.500

        Console.WriteLine("\nORDERS ABOVE Rs.500");

        var highValueOrders = orders.Where(o => o.TotalAmount > 500);

        highValueOrders.ToList().ForEach(o =>
            Console.WriteLine(o.CustomerName + " - Rs." + o.TotalAmount)
        );


        // 10. Find total delivered orders

        int deliveredCount = orders.Count(o => o.IsDelivered);

        Console.WriteLine("\nDELIVERED ORDER COUNT: " + deliveredCount);

    }
}
