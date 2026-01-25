using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    ["AppHost:BrowserToken"] = "",
});

string currentDirectory = Directory.GetCurrentDirectory();
string dataFolderPath = Path.Combine(currentDirectory, "data");

var mongoDB = builder.AddMongoDB("mongoDB")
   .WithInitFiles(dataFolderPath)
   .WithLifetime(ContainerLifetime.Persistent);
   ;

builder.AddProject<Projects.BulkUpdate>("BulkUpdate")
    .WithReference(mongoDB)
    .WaitFor(mongoDB)
    ;

builder.Build().Run();
