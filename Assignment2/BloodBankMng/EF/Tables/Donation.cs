using System;
using System.Collections.Generic;

namespace BloodBankMng.EF.Tables;

public partial class Donation
{
    public int DonationId { get; set; }

    public int? DonorId { get; set; }

    public DateTime? DonationDate { get; set; }

    public int? VolumeMi { get; set; }

    public string? CampName { get; set; }

    public virtual Donor? Donor { get; set; }
}
