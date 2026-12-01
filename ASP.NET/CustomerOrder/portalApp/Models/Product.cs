namespace CustomerOrder.Models;

public class Product
{
    public int Id { get; set; }
    private string _title;
    public string Title
    {
        get{
            return this._title;
        }
        set
        {
            this._title = value;
        }
    }
    public decimal Price { get; set; }
    public int stock { get; set; }

}