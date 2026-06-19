using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TSolution.Domain.Common;
using TSolution.Domain.Enums;

namespace TSolution.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string CustomerNo { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public Gender Gender { get; set; }

        public DateTime BirthDate { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        // BUSINESS RULE
        public int GetAge()
        {
            return DateTime.Today.Year - BirthDate.Year;
        }
    }
}
