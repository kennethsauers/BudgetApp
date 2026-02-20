var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("budgetdb");

var api = builder.AddProject<Projects.BudgetApp_Api>("api")
    .WithReference(postgres)
    .WaitFor(postgres);

var web = builder.AddProject<Projects.BudgetApp_Web>("web")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WaitFor(api);

var whatsapp = builder.AddProject<Projects.BudgetApp_WhatsApp>("whatsapp")
    .WithReference(postgres)
    .WaitFor(postgres);

var mcp = builder.AddProject<Projects.BudgetApp_Mcp>("mcp")
    .WithReference(postgres)
    .WaitFor(postgres);

var worker = builder.AddProject<Projects.BudgetApp_Worker>("worker")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();
