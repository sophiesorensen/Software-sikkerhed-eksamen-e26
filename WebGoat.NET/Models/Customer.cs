﻿#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
using System;
using WebGoatCore.Models.Domain_Primitive;

namespace WebGoatCore.Models
{
    public class Customer
    {
        public string CustomerId { get; set; }

        // Encapsulation: Prevents direct modification of CompanyName
        // from outside the Customer entity.
        public CompanyName CompanyName { get; private set; }
        public string ContactName { get; set; }
        public string? ContactTitle { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }

        // Explicit Construction: Requires a validated CompanyName
        // Domain Primitive when creating a Customer entity.
        public Customer(CompanyName companyName)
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
            CompanyName = companyName;
        }

        // Controlled State Change: Provides a controlled way
        // to modify the company name after the entity has been created.
        public void ChangeCompanyName(CompanyName companyName)
        {
            // Null validation: Ensures that the new Domain Primitive
            // object is not null.

            // Fail Fast: Rejects the invalid argument before
            // modifying the current state of the entity.

            // Domain Invariant: Ensures that the Customer continues
            // to have a valid company name after the modification.
            if (companyName == null)
            {
                throw new ArgumentNullException(nameof(companyName));
            }

            // Update the company name only after successful validation.
            // This preserves the Always-valid state of CompanyName.
            CompanyName = companyName;
        }
    }
}