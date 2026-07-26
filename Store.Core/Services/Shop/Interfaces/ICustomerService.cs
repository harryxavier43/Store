using Store.Core.Models.Shop;

namespace Store.Core.Services.Shop
{
    public interface ICustomerService
    {
        IEnumerable<Customer> GetTopActiveCustomers(int count);
        IEnumerable<Customer> GetAllCustomersData();

        Customer? GetCustomerById(int id);
    }
}
