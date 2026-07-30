dotnet run --project Store.App/

dotnet ef database drop --force
dotnet ef database update

   # Remove the existing migrations
   dotnet ef migrations remove

   # Add a new migration for PostgreSQL
   dotnet ef migrations add InitialPostgreSQLMigration

   # Update the database to the new PostgreSQL schema
   dotnet ef database update

   https://www.ebenmonney.com/migrating-an-asp-net-core-web-app-web-api-from-sql-server-to-postgresql/
