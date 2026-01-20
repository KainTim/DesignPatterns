using DecoratorLib;

namespace DesignPatterns.Decorator;

public abstract class ComponentDecorator(IComponent component) : IComponent
{
    private readonly IComponent _component = component;
    public abstract void Log();
}
