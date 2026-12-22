using System.Text;

namespace Experiments;

public class StringBuilderTask : ITask
{
    private const int Length = 10000;
    private string? result;

    public void Run()
    {
        var builder = new StringBuilder();
        for (var i = 0; i < Length; i++)
        {
            builder.Append('a');
        }

        result = builder.ToString();
    }
}