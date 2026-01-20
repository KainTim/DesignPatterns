using DecoratorLib;

namespace DesignPatterns.Decorator;

public class FailableComponentComponentDecorator(IComponent comp) : ComponentDecorator(comp)
{
    private readonly IComponent _comp = comp;
    public bool ShouldFail { get; set; }

    public override void Log()
    {
        if (ShouldFail)
        {
            throw new Exception("FailableComponentComponentDecorator should fail");
        }
        _comp.Log();
    }
    public string GetLogString()
    {
        return "Component Log";
    }
}
