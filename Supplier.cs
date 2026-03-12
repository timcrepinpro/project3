class Supplier
{
    private string name;
    private string city;
    private string phone;
    private int id{get;}
    private static int nextId = 1;

    public Supplier(string name, string city, string phone)
    {
        this.name = name;
        this.city = city;
        this.phone = phone;
        this.id = nextId++;
        nextId++;
    }
    

    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \nemail: {this.phone}");
    }
}