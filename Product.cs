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