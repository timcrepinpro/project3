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