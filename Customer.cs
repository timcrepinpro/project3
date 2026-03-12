class Customer
{
    private string firstname;
    private string lastname;
    private string email;
    private int id;
    private static int nextId = 1;

    public Customer(string firstname, string lastname, string email)
    {
        this.firstname = firstname;
        this.lastname = lastname;
        this.email = email;
        this.id = nextId++;
        nextId++;
    }

    public void Getinfo()
    {
        Console.WriteLine($"name: {this.firstname} {this.lastname} \nemail: {this.email}");
    }
}