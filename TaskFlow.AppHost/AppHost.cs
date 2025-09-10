var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sqlserver")
    /*.WithImage("mcr.microsoft.com/mssql/server") // imagem oficial do SQL Server
    .WithEnvironment("ACCEPT_EULA", "Y")
    .WithEnvironment("SA_PASSWORD", "YourStrong!Passw0rd")    */
    .WithLifetime(ContainerLifetime.Persistent); // evita reinicializações desnecessárias

var db = sql.AddDatabase("TaskFlowDb-v3");
    

var apiService = builder.AddProject<Projects.TaskFlow_ApiService>("apiservice")
    .WithReference(db)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.TaskFlow_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
