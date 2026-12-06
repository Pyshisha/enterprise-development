var builder = DistributedApplication.CreateBuilder(args);

const string databasename = "auto-service-lab";

var password = builder.AddParameter("PostgressPassword", true);

var autoserviceDb = builder.AddPostgres("postgres", password: password)
    .AddDatabase(databasename);

var nats = builder.AddNats("nats");

builder.AddProject<Projects.AutoServiceLab_Api>("auto-service-lab-api")
    .WithReference(autoserviceDb, "Postgres")
    .WithReference(nats)
    .WaitFor(autoserviceDb)
    .WaitFor(nats);

builder.AddProject<Projects.AutoServiceLab_Generator_Nats_Host>(
    "autoservicelab-generator-nats-host")
    .WithReference(nats)
    .WaitFor(nats);

builder.Build().Run();
