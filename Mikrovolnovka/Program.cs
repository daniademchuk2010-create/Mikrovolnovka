
using System;

class Refrigerator
{
    private string product1;
    private string product2;
    private string product3;

    public string Product1
    {
        get { return product1; }
        set { product1 = value; }
    }

    public string Product2
    {
        get { return product2; }
        set { product2 = value; }
    }

    public string Product3
    {
        get { return product3; }
        set { product3 = value; }
    }

    public Refrigerator()
    {
        product1 = "Empty";
        product2 = "Empty";
        product3 = "Empty";
    }

    public void ShowProducts()
    {
        Console.WriteLine("\n--- Refrigerator ---");
        Console.WriteLine("1. " + Product1);
        Console.WriteLine("2. " + Product2);
        Console.WriteLine("3. " + Product3);
    }

    public void AddProduct(string product)
    {
        if (Product1 == "Empty")
        {
            Product1 = product;
        }
        else if (Product2 == "Empty")
        {
            Product2 = product;
        }
        else if (Product3 == "Empty")
        {
            Product3 = product;
        }
        else
        {
            Console.WriteLine("Refrigerator is full!");
            return;
        }

        Console.WriteLine("Product added!");
    }

    public void RemoveProduct(int number)
    {
        if (number == 1)
            Product1 = "Empty";
        else if (number == 2)
            Product2 = "Empty";
        else if (number == 3)
            Product3 = "Empty";
        else
            Console.WriteLine("Wrong number!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Refrigerator fridge = new Refrigerator();

        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Show products");
            Console.WriteLine("2. Add product");
            Console.WriteLine("3. Remove product");
            Console.WriteLine("4. Exit");

            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                fridge.ShowProducts();
            }
            else if (choice == "2")
            {
                Console.Write("Enter product name: ");
                string product = Console.ReadLine();

                fridge.AddProduct(product);
            }
            else if (choice == "3")
            {
                Console.Write("Enter product number: ");
                int number = int.Parse(Console.ReadLine());

                fridge.RemoveProduct(number);
            }
            else if (choice == "4")
            {
                break;
            }
            else
            {
                Console.WriteLine("Wrong choice!");
            }
        }
    }
}

