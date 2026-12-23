using System.Collections;

internal class Program
{
    private static void Main(string[] args)
    {
        // ---------- Program 1: ArrayList ----------
        // ArrayList grows automatically and keeps items in insertion order.
        Console.WriteLine("Program 1: ArrayList");
        ArrayList products = new ArrayList();
        products.Add("Ceramic Vase");
        products.Add("Wall Clock");
        products.Add("Table Lamp");
        foreach (string product in products)
        {
            Console.WriteLine(product);
        }

        // ---------- Program 2: Hashtable ----------
        // Hashtable stores key-value pairs. A value is read by its key.
        Console.WriteLine();
        Console.WriteLine("Program 2: Hashtable");
        Hashtable student = new Hashtable();
        student.Add("Roll No", "25-ST-072");
        student.Add("Name", "Zahid Bin Naseer");
        student.Add("Semester", 3);
        Console.WriteLine("Roll No: " + student["Roll No"]);
        Console.WriteLine("Name: " + student["Name"]);
        Console.WriteLine("Semester: " + student["Semester"]);

        // ---------- Program 3: SortedList ----------
        // SortedList keeps key-value pairs sorted by key automatically.
        Console.WriteLine();
        Console.WriteLine("Program 3: SortedList");
        SortedList catalogue = new SortedList();
        catalogue.Add(103, "Table Lamp");
        catalogue.Add(101, "Ceramic Vase");
        catalogue.Add(102, "Wall Clock");
        foreach (DictionaryEntry item in catalogue)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }

        // ---------- Program 4: Stack ----------
        // Stack follows LIFO: Last In, First Out.
        Console.WriteLine();
        Console.WriteLine("Program 4: Stack");
        Stack steps = new Stack();
        steps.Push("Add to Cart");
        steps.Push("Checkout");
        steps.Push("Payment");
        while (steps.Count > 0)
        {
            Console.WriteLine("Removed: " + steps.Pop());
        }

        // ---------- Program 5: Queue ----------
        // Queue follows FIFO: First In, First Out.
        Console.WriteLine();
        Console.WriteLine("Program 5: Queue");
        Queue orders = new Queue();
        orders.Enqueue("Order #501");
        orders.Enqueue("Order #502");
        orders.Enqueue("Order #503");
        while (orders.Count > 0)
        {
            Console.WriteLine("Processing: " + orders.Dequeue());
        }
    }
}
