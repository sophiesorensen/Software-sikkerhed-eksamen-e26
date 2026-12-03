﻿#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
using System;
using WebGoatCore.Models.Domain_Primitive;

namespace WebGoatCore.Models
{
    public class Customer
    {
        public string CustomerId { get; private set; }

        // The private setters prevent controllers and other application classes
        // from changing the Customer after it has been constructed. This gives
        // the Customer immutable behavior from the application's perspective.
        public CompanyName CompanyName { get; private set; }
        public string ContactName { get; private set; }
        public string? ContactTitle { get; private set; }
        public string? Address { get; private set; }
        public string? City { get; private set; }
        public string? Region { get; private set; }
        public string? PostalCode { get; private set; }
        public string? Country { get; private set; }
        public string? Phone { get; private set; }
        public string? Fax { get; private set; }

        // EF Core uses this constructor when loading a Customer from the database.
        // It is protected so EF Core's generated proxy can access it, but normal
        // application code cannot create an empty Customer.
        //
        // Because the setters are private, EF Core can populate the object
        // internally, while controllers and other application classes cannot
        // change its values. Therefore, the class is immutable to application
        // code, although EF Core can still set values during database loading.
        protected Customer()
        {
        }

        // Explicit Construction: Requires a validated CompanyName
        // Domain Primitive when creating a Customer entity.
        public Customer(
            string customerId,
            CompanyName companyName,
            string contactName,
            string? contactTitle,
            string? address,
            string? city,
            string? region,
            string? postalCode,
            string? country,
            string? phone = null,
            string? fax = null)
        {
            // Null validation: Checks whether the Domain Primitive
            // object itself is null, rather than its underlying string.
            // The underlying string is already validated by the
            // CompanyName Domain Primitive.

            // Fail Fast: Immediately rejects a null reference.

            // Domain Invariant: A Customer must have a company name.
            if (companyName == null)
            {
                throw new ArgumentNullException(nameof(companyName));
            }

            // Assign the validated Domain Primitive to the entity.
            CustomerId = customerId ?? throw new ArgumentNullException(nameof(customerId));
            CompanyName = companyName;
            ContactName = contactName;
            ContactTitle = contactTitle;
            Address = address;
            City = city;
            Region = region;
            PostalCode = postalCode;
            Country = country;
            Phone = phone;
            Fax = fax;
        }
    }
}
