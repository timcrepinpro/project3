

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        
        
        Customer customer1 = new Customer("alice", "Martin", "alice@email.com");
        customer1.Getinfo();
        Order order1 = new Order(1001, 350, true, customer1);
        order1.Getinfo();
        
        
        Supplier supplier1 = new Supplier("TechSupplies", "paris", "0102030405");
        supplier1.Getinfo();
        Category category1 = new Category("electronics", "devices devices");
        category1.Getinfo();
        Category category2 = new Category("books", "books and literature");
        category2.Getinfo();
        Category category3 = new Category("clothing", "clothes and accessories");
        category3.Getinfo();
        Product product1 = new Product("Laptop", 1200, supplier1);
        product1.Getinfo();
        Item item1 = new Item("smartphone", 800, 25, supplier1);
        item1.Getinfo();
        Customer customer2 = new Customer("bob", "Durant", "bob@email.com");
        customer2.Getinfo();
        Item item2 = new Item("keyboard", 80, 50, supplier1);
        item2.Getinfo();
        Order order2 = new Order(1002, 80, false, customer2);
        order2.Getinfo();
       


    }
}






