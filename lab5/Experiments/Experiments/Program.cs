using Experiments;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/api/experiment/run", (int repetitions, ExperimentType type) =>
{
    return type switch
    {
        ExperimentType.ArrayCreation => Results.Ok(ChartDataGenerator.GenerateArrayCreationChartData(repetitions)),
        ExperimentType.MethodCall => Results.Ok(ChartDataGenerator.GenerateMethodCallChartData(repetitions)),
        _ => Results.Ok(ChartDataGenerator.GenerateRandomChartData(repetitions))
    };
});

app.MapFallbackToFile("index.html");

app.Run();