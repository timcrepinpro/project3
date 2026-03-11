class Item
{
    public string name;
    public int price;
    public int quantity;

    public Item(string name, int price, int quantity)
    {
        this.name = name;
        this.price = price;
        this.quantity = quantity;
    }
    public void Getinfo()
    {
        Console.WriteLine($"name: {this.name} \nprice: {this.price} \nquantity: {this.quantity}");
    }

}