using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

// MODEL
public class Item
{
    public int Id { get; set; }
    public string ItemNum { get; set; }
    public string Description { get; set; }
    public int OnHand { get; set; }
    public string Category { get; set; }
    public int Storehouse { get; set; }
    public double Price { get; set; }
}

// DATABASE
class ProductDbContext : DbContext
{
    public DbSet<Item> Items { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ItemDB;");
}

class Program
{
    static void Main(string[] args)
    {
        using (ProductDbContext context = new ProductDbContext())
        {
            AddItems(context);

            while (true)
            {
                Console.WriteLine("\nMain Menu");
                Console.WriteLine("S Show Records");
                Console.WriteLine("A Add New Record");
                Console.WriteLine("U Update Record");
                Console.WriteLine("D Delete Record");
                Console.WriteLine("R Remove All Records");
                Console.WriteLine("Q Quit");

                string choice = Console.ReadLine().ToUpper();

                if (choice == "S") Show(context);
                else if (choice == "A") Add(context);
                else if (choice == "U") Update(context);
                else if (choice == "D") Delete(context);
                else if (choice == "R") RemoveAll(context);
                else if (choice == "Q") break;
            }
        }
    }

    // LOAD ALL DATA
    static void AddItems(ProductDbContext context)
    {
        if (!context.Items.Any())
        {
            context.Items.AddRange(
                new Item { ItemNum = "AH74", Description = "Patience", OnHand = 9, Category = "GME", Storehouse = 3, Price = 22.99 },
                new Item { ItemNum = "BR23", Description = "Skittles", OnHand = 21, Category = "GME", Storehouse = 2, Price = 29.99 },
                new Item { ItemNum = "CD33", Description = "Wood Block Set (48 piece)", OnHand = 36, Category = "TOY", Storehouse = 1, Price = 89.49 },
                new Item { ItemNum = "DL51", Description = "Classic Railway Set", OnHand = 12, Category = "TOY", Storehouse = 3, Price = 107.95 },
                new Item { ItemNum = "DR67", Description = "Giant Star Brain Teaser", OnHand = 24, Category = "PZL", Storehouse = 2, Price = 31.95 }
            );
            context.SaveChanges();
        }
    }

    // SHOW
    static void Show(ProductDbContext context)
    {
        foreach (var i in context.Items)
        {
            Console.WriteLine($"{i.ItemNum} | {i.Description} | {i.OnHand} | {i.Category} | {i.Storehouse} | ${i.Price}");
        }
    }

    // ADD
    static void Add(ProductDbContext context)
    {
        Console.Write("ItemNum: ");
        string num = Console.ReadLine();

        if (context.Items.Any(x => x.ItemNum == num))
        {
            Console.WriteLine("Item already exists");
            return;
        }

        Console.Write("Description: ");
        string desc = Console.ReadLine();

        Console.Write("OnHand: ");
        int onHand = int.Parse(Console.ReadLine());

        Console.Write("Category: ");
        string cat = Console.ReadLine();

        Console.Write("Storehouse: ");
        int store = int.Parse(Console.ReadLine());

        Console.Write("Price: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Confirm add? (Y/N): ");
        if (Console.ReadLine().ToUpper() == "Y")
        {
            context.Items.Add(new Item
            {
                ItemNum = num,
                Description = desc,
                OnHand = onHand,
                Category = cat,
                Storehouse = store,
                Price = price
            });

            context.SaveChanges();
            Console.WriteLine("Added!");
        }
    }

    // UPDATE
    static void Update(ProductDbContext context)
    {
        Console.Write("Enter ItemNum to update: ");
        string num = Console.ReadLine();

        var item = context.Items.FirstOrDefault(x => x.ItemNum == num);

        if (item == null)
        {
            Console.WriteLine("Not found");
            return;
        }

        Console.WriteLine("D Description");
        Console.WriteLine("O OnHand");
        Console.WriteLine("C Category");
        Console.WriteLine("S Storehouse");
        Console.WriteLine("P Price");
        Console.WriteLine("E Exit");

        string choice = Console.ReadLine().ToUpper();

        switch (choice)
        {
            case "D":
                Console.Write("New Description: ");
                item.Description = Console.ReadLine();
                break;
            case "O":
                Console.Write("New OnHand: ");
                item.OnHand = int.Parse(Console.ReadLine());
                break;
            case "C":
                Console.Write("New Category: ");
                item.Category = Console.ReadLine();
                break;
            case "S":
                Console.Write("New Storehouse: ");
                item.Storehouse = int.Parse(Console.ReadLine());
                break;
            case "P":
                Console.Write("New Price: ");
                item.Price = double.Parse(Console.ReadLine());
                break;
            case "E":
                return;
        }

        context.SaveChanges();
        Console.WriteLine("Updated!");
    }

    // DELETE
    static void Delete(ProductDbContext context)
    {
        Console.Write("Enter ItemNum: ");
        string num = Console.ReadLine();

        var item = context.Items.FirstOrDefault(x => x.ItemNum == num);

        if (item == null)
        {
            Console.WriteLine("Not found");
            return;
        }

        Console.WriteLine($"{item.ItemNum} {item.Description}");

        Console.Write("Confirm delete? (Y/N): ");
        if (Console.ReadLine().ToUpper() == "Y")
        {
            context.Items.Remove(item);
            context.SaveChanges();
            Console.WriteLine("Deleted!");
        }
    }

    // REMOVE ALL
    static void RemoveAll(ProductDbContext context)
    {
        foreach (var i in context.Items)
        {
            Console.WriteLine($"{i.ItemNum} {i.Description}");
        }

        Console.Write("Confirm remove ALL? (Y/N): ");
        if (Console.ReadLine().ToUpper() == "Y")
        {
            context.Items.RemoveRange(context.Items);
            context.SaveChanges();
            Console.WriteLine("All removed!");
        }
    }
}