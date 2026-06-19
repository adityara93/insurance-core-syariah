using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSolution.Domain.Common;
using TSolution.Domain.Enums;

namespace TSolution.Domain.Entities;

public class Claim : BaseEntity
{
    public string ClaimNo { get; set; } = string.Empty;

    public long PolicyId { get; set; }

    public DateTime ClaimDate { get; set; }

    public decimal ClaimAmount { get; set; }

    public ClaimStatus Status { get; set; }

    public string Description { get; set; } = string.Empty;

    // BUSINESS RULE
    public bool IsValid(decimal coverageAmount)
    {
        return ClaimAmount <= coverageAmount;
    }
}