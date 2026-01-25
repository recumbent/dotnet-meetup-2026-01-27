var builder = DistributedApplication.CreateBuilder(args);

string currentDirectory = Directory.GetCurrentDirectory();
string dataFolderPath = Path.Combine(currentDirectory, "data");

Console.WriteLine($"Data folder path: {dataFolderPath}");

var mongoDB = builder.AddMongoDB("mongoDB")
   .WithInitFiles(dataFolderPath)
   ;

builder.AddProject<Projects.BulkUpdate>("BulkUpdate")
    .WithReference(mongoDB)
    .WaitFor(mongoDB)
    ;

builder.Build().Run();
