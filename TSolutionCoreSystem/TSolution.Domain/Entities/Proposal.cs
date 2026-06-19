using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSolution.Domain.Common;

namespace TSolution.Domain.Entities;

public class Proposal : BaseEntity
{
    public string ProposalNo { get; set; } = string.Empty;

    public DateTime ProposalDate { get; set; }

    public long CustomerId { get; set; }

    public long ProductId { get; set; }

    public long AgentId { get; set; }

    public string Status { get; set; } = "DRAFT";
}
