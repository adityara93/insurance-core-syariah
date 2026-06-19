using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSolution.Domain.Common;
using TSolution.Domain.Enums;

namespace TSolution.Domain.Entities;

public class Policy : BaseEntity
{
    public string PolicyNo { get; set; } = string.Empty;

    public long ProposalId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public PolicyStatus Status { get; set; }

    public decimal ContributionAmount { get; set; }

    // BUSINESS RULE
    public bool IsActive()
    {
        return Status == PolicyStatus.Active &&
               DateTime.Today <= EndDate;
    }
}
