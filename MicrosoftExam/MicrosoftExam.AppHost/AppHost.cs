var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.MicrosoftExam_ApiService>("apiservice");

builder.Build().Run();
