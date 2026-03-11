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