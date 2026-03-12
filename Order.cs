class Order
{
    public int ordernumber;
    public int totalamount;
    public bool ispaid;
    private Customer customer;
    private List<Product> products;
    private int id{get;}
    private static int nextId = 1;
    // definie les valeur de literation de la classe order
    public Order(int ordernumber, int totalamount, bool ispaid, Customer customer)
    {
        this.ordernumber = ordernumber;
        this.totalamount = totalamount;
        this.ispaid = ispaid;
        this.customer = customer;
        this.products = new List<Product>();
        this.id = nextId++;
        nextId++;
    }
    // lit les valeur de la classe order et les affiche dans la console
    public void Getinfo()
    {
        Console.WriteLine($"ordernumber: {this.ordernumber} \ntotalamount: {this.totalamount} \nispaid: {this.ispaid} ");
    }
    public void AddProduct(Product product)
    {
        this.products.Add(product);
    }
    public void displayProducts()
    {
        Console.WriteLine("Products in the order:");
        foreach (var product in products)
        {
            product.Getinfo();
            Console.WriteLine();
        }
    }
    public void calculateTotal()
    {
        this.totalamount = 0;
        foreach (var product in products)
        {
            this.totalamount += product.Price;
        }
    }
}