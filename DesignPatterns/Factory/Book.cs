namespace DesignPatterns.Factory;

sealed class Book : Product
{
    internal Book()
    {
        
    }
    public new double Price { get; set; } = 20;
    public override string ToString() => "Book";
}
