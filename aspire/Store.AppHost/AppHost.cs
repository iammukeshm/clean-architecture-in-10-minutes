var builder = DistributedApplication.CreateBuilder(args);

// Run PostgreSQL in a container with a persistent data volume.
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var storedb = postgres.AddDatabase("storedb");

// Start the API, hand it the database connection, and wait for the
// database to be ready before the API boots.
builder.AddProject<Projects.Store_Api>("api")
    .WithReference(storedb)
    .WaitFor(storedb);

builder.Build().Run();
