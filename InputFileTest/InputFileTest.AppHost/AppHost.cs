var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.InputFileTest>("inputfiletest");

builder.Build().Run();
