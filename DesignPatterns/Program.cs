using DecoratorLib;
using DesignPatterns;
using DesignPatterns.Builder;
using DesignPatterns.Decorator;
using DesignPatterns.Factory;
using DesignPatterns.Singleton;
using DesignPatterns.Visitor;
using ProxyLib;
using VisitorLib;

LoggerSingleton.Instance.Logger.WriteLine("Hello World!");
var product = Product.FactoryMethod("Smartphone");
Console.WriteLine(product);
product = Product.FactoryMethod("Book");
Console.WriteLine(product);
var warehouseBuilder = new Warehouse.WarehouseBuilder(12);
warehouseBuilder.SetStock(["abc", "def"]);
var warehouse = warehouseBuilder.Build();
Console.WriteLine($"{warehouse.Capacity}, {warehouse.Stock}");
var visitor = new LoggingVisitor();
List<Shape> shapes =
[
    new Rectangle
    {
        Area = 12,
    },
    new Circle()
    {
        Radius = 5,
    }
];
shapes.ForEach(shape => shape.Accept(visitor));
var decorator = new FailableComponentComponentDecorator(new Component())
{
    ShouldFail = false,
};
Console.WriteLine(decorator.GetLogString());
decorator.Log();
ISubject subject = new SubjectProxy
{
    CanLog = true,
};
subject.Log();