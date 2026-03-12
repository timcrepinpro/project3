class Product
{
    private string name;
    public int Price{get;}
    private Supplier supplier;
    private int id{get;}
    private static int nextId = 1;



    public Product( string name, int price ,Supplier supplier)
    {
        this.name = name;
        this.Price = price;
        this.supplier = supplier;
        this.id = nextId++;
        nextId++; 
    }

    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \nprice: {this.Price}");
    }   


}