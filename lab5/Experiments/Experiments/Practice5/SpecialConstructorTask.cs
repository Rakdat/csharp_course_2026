namespace Experiments;

public class SpecialConstructorTask : ITask
{
    private const int Length = 10000;
    private string? result;

    public void Run()
    {
        result = new string('a', Length);
    }
}