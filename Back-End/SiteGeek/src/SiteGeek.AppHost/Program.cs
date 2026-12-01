var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Presentation>(name: "Web").WithExternalHttpEndpoints();

builder.AddProject<Projects.API>(name: "API");

//AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
//AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2Support", false);

builder.Build().Run();
