﻿using WebGoatCore.Models;
using System;
using System.Linq;
using WebGoatCore.Models.Domain_Primitive;
namespace WebGoatCore.Data
{
    public class CustomerRepository
    {
        private readonly NorthwindContext _context;

        public CustomerRepository(NorthwindContext context)
        {
            _context = context;
        }

        public Customer? GetCustomerByUsername(string username)
        {
            return _context.Customers.FirstOrDefault(c => c.ContactName == username);
        }

        public Customer GetCustomerByCustomerId(string customerId)
        {
            return _context.Customers.Single(c => c.CustomerId == customerId);
        }

        public void SaveCustomer(Customer customer)
        {
            _context.Update(customer);
            _context.SaveChanges();
        }

        //TODO: Add try/catch logic
        public string CreateCustomer(CompanyName companyName, string contactName, string? address, string? city, string? region, string? postalCode, string? country)
        {
            // Create a Customer entity using its explicit constructor.
            // The constructor enforces the domain invariant that
            // a Customer must have a valid CompanyName object.
            var customer = new Customer(companyName)
            
            {

                ContactName = contactName,
                Address = address,
                City = city,
                Region = region,
                PostalCode = postalCode,
                Country = country
            };
            // Generate the customer ID using the validated company name.
            var customerId = GenerateCustomerId(customer.CompanyName.ToString());

            // Assign the generated customer ID to the Customer entity.
            customer.CustomerId = customerId;

            // Add the Customer entity to the database context.
            _context.Customers.Add(customer);

            // Persist the Customer entity in the database.
            _context.SaveChanges();
            return customerId;
        }

        public bool CustomerIdExists(string customerId)
        {
            return _context.Customers.Any(c => c.CustomerId == customerId);
        }

        /// <summary>Returns an unused CustomerId based on the company name</summary>
        /// <param name="companyName">What we want to base the CompanyId on.</param>
        /// <returns>An unused CustomerId.</returns>
        private string GenerateCustomerId(string companyName)
        {
            var random = new Random();
            var customerId = companyName.Replace(" ", "");
            customerId = (customerId.Length >= 5) ? customerId.Substring(0, 5) : customerId;
            while (CustomerIdExists(customerId))
            {
                customerId = customerId.Substring(0, 4) + "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"[random.Next(35)];
            }
            return customerId;
        }
    }
}