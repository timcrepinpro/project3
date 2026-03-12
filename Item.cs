class Item
{
    public string name;
    public int price;
    public int quantity;
    public Supplier supplier;

    public Item(string name, int price, int quantity, Supplier supplier)
    {
        this.name = name;
        this.price = price;
        this.quantity = quantity;
        this.supplier = supplier;
    }
    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \nprice: {this.price} \nquantity: {this.quantity}");
    }

}