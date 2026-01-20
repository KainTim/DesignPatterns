namespace DesignPatterns.Factory;

sealed class Smartphone : Product
{
    internal Smartphone()
    {
        
    }
    public new double Price { get; set; } = 300;
    public override string ToString() => "Smartphone";
}
