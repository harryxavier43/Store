namespace Store.Core.Infrastructure
{
    public interface IDatabaseSeeder
    {
        Task SeedAsync();
    }
}
