namespace DesignPatterns.Builder;

public class Warehouse(Warehouse.WarehouseBuilder warehouseBuilder)
{
    public int Capacity { get; } = warehouseBuilder.Capacity;
    public List<string> Stock { get; } = warehouseBuilder.Stock ?? [];
    
    public override string ToString() {
        return $"Capacity: {Capacity},  Stock: {string.Join(",", Stock)}";
    }
    public class WarehouseBuilder(int capacity)
    {
        public int Capacity { get; } = capacity;
        public List<string>? Stock { get; private set; }
        public WarehouseBuilder SetStock(List<string> stock)
        {
            Stock = stock;
            return this;
        }
        public Warehouse Build()
        {
            var warehouse = new Warehouse(this);
            return warehouse;
        }
    }

}
