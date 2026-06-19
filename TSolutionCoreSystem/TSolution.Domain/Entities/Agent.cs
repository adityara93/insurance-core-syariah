using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSolution.Domain.Common;

namespace TSolution.Domain.Entities;

public class Agent : BaseEntity
{
    public string AgentCode { get; set; } = string.Empty;

    public string AgentName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public long BranchId { get; set; }

    public DateTime JoinDate { get; set; }
}
