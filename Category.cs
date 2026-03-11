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