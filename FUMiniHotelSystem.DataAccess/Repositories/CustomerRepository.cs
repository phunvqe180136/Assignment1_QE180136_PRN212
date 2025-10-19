using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Services;
using System.Linq.Expressions;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private static CustomerRepository? _instance;
        private static readonly object _lock = new object();
        private List<Customer> _customers;
        private readonly JsonDataService _jsonDataService;

        private CustomerRepository()
        {
            _jsonDataService = new JsonDataService();
            _customers = _jsonDataService.LoadCustomers();
        }

        public static CustomerRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new CustomerRepository();
                        }
                    }
                }
                return _instance;
            }
        }


        public List<Customer> GetAll()
        {
            return _customers.Where(c => c.CustomerStatus == 1).ToList();
        }

        public Customer? GetById(int id)
        {
            return _customers.FirstOrDefault(c => c.CustomerID == id && c.CustomerStatus == 1);
        }

        public Customer? GetByEmail(string email)
        {
            return _customers.FirstOrDefault(c => c.EmailAddress == email && c.CustomerStatus == 1);
        }

        public List<Customer> Search(Expression<Func<Customer, bool>> predicate)
        {
            return _customers.Where(c => c.CustomerStatus == 1).AsQueryable().Where(predicate).ToList();
        }

        public void Add(Customer customer)
        {
            customer.CustomerID = _customers.Count > 0 ? _customers.Max(c => c.CustomerID) + 1 : 1;
            _customers.Add(customer);
            _jsonDataService.SaveCustomers(_customers);
        }

        public void Update(Customer customer)
        {
            var existingCustomer = _customers.FirstOrDefault(c => c.CustomerID == customer.CustomerID);
            if (existingCustomer != null)
            {
                var index = _customers.IndexOf(existingCustomer);
                _customers[index] = customer;
                _jsonDataService.SaveCustomers(_customers);
            }
        }

        public void Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerID == id);
            if (customer != null)
            {
                customer.CustomerStatus = 2; // Soft delete
                _jsonDataService.SaveCustomers(_customers);
            }
        }

        public bool Exists(int id)
        {
            return _customers.Any(c => c.CustomerID == id && c.CustomerStatus == 1);
        }
    }
}