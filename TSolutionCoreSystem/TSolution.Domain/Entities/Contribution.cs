using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSolution.Domain.Common;

namespace TSolution.Domain.Entities;

public class Contribution : BaseEntity
{
    public long PolicyId { get; set; }

    public DateTime PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public bool IsPaid { get; set; }
}
