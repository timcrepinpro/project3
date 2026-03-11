namespace project_shop;

class Product
{
    private string name;
    private int price;



    public Product( string name, int price)
    {
        this.name = name;
        this.price = price;

        
    }

    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \nprice: {this.price}");
    }   


}
class Customer
{
    private string firstname;
    private string lastname;
    private string email;

    public Customer(string firstname, string lastname, string email)
    {
        this.firstname = firstname;
        this.lastname = lastname;
        this.email = email;
    }

    public void Getinfo()
    {
        Console.WriteLine($"name: {this.firstname} {this.lastname} \nemail: {this.email}");
    }
}
class Order
{
    public int ordernumber;
    public int totalamount;
    public bool ispaid;
    // definie les valeur de literation de la classe order
    public Order(int ordernumber, int totalamount, bool ispaid)
    {
        this.ordernumber = ordernumber;
        this.totalamount = totalamount;
        this.ispaid = ispaid;
    }
    // lit les valeur de la classe order et les affiche dans la console
    public void Getinfo()
    {
        Console.WriteLine($"ordernumber: {this.ordernumber} \ntotalamount: {this.totalamount} \nispaid: {this.ispaid}");
    }

}

class Item
{
    public string name;
    public int price;
    public int quantity;

    public Item(string name, int price, int quantity)
    {
        this.name = name;
        this.price = price;
        this.quantity = quantity;
    }
    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \nprice: {this.price} \nquantity: {this.quantity}");
    }

}

class Supplier
{
    private string name;
    private string city;
    private string phone;

    public Supplier(string name, string city, string phone)
    {
        this.name = name;
        this.city = city;
        this.phone = phone;
    }
    

    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \nemail: {this.phone}");
    }
}

class Category
{
    private string name;
    private string description;

    public Category(string name, string description)
    {
        this.name = name;
        this.description = description;
    }

    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \ndescription: {this.description}");
    }
} 
class ProductId
{
    public int id {get;}
    public string name {get;}
    public int price {get;}


    public ProductId(int id , string name, int price)
    {
        this.id = id;
        this.name = name;
        this.price = price;

    }

}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Product product1 = new Product("Laptop", 1200);
        product1.Getinfo();
        Customer customer1 = new Customer("alice", "Martin", "alice@email.com");
        customer1.Getinfo();
        Order order1 = new Order(1001, 350, true);
        order1.Getinfo();
        Item item1 = new Item("smartphone", 800, 25);
        item1.Getinfo();
        Supplier supplier1 = new Supplier("TechSupplies", "paris", "0102030405");
        supplier1.Getinfo();
        Category category1 = new Category("electronics", "devices devices");
        category1.Getinfo();
        Category category2 = new Category("books", "books and literature");
        category2.Getinfo();
        Category category3 = new Category("clothing", "clothes and accessories");
        category3.Getinfo();
        ProductId productId1 = new ProductId(1, "tablet", 600);
        Console.WriteLine($"productId: {productId1.id} \nname: {productId1.name} \nprice: {productId1.price}");



    }
}
        

