using ConsoleApp4;


    Admin admin = new Admin("Tural", "turalhm-bpa101@code.edu.az", "Tural");
    Customer customer = new Customer("Elvin", "elvin43@gmail>com", 1000);
    Phone phone = new Phone("iPhone 15 ", 2500, 50, "Apple", "128GB");
    int say = 1;
    if (phone.Stock >= say)
    {
        Order order = new Order(customer, phone, say);
        Console.WriteLine($"Musteri: {order.Customer.Name}, Mehsul: {order.Product.Name}, Miqdar: {order.Quantity}, Umumi Qiymet: {order.TotalPrice}");
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine("Kifayet qeder stok yoxdur.");
        Console.ReadLine();
    }

