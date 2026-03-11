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