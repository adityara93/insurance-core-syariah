using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSolution.Domain.Common;

namespace TSolution.Domain.Entities;

public class Product : BaseEntity
{
    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public decimal ContributionAmount { get; set; }

    public decimal CoverageAmount { get; set; }

    public bool IsActive { get; set; } = true;
}
