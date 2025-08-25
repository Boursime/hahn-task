using Hahn.CleanArch.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hahn.CleanArch.Domain.Customers
{
    internal class Customer : Entity
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }

        private Customer() { } // EF
        public Customer(string first, string last, string email)
        {
            if (string.IsNullOrWhiteSpace(first)) throw new ArgumentException("FirstName required");
            if (string.IsNullOrWhiteSpace(last)) throw new ArgumentException("LastName required");
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email required");

            FirstName = first.Trim();
            LastName = last.Trim();
            Email = email.Trim().ToLowerInvariant();
        }
}
}
