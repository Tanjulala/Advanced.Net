using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BloodBankMng.EF.Tables;

public partial class Donor
{
    public int DonorId { get; set; }

    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(50)]
    public string? FullName { get; set; }

    [Required(ErrorMessage = "Blood Group is required")]
    [StringLength(3)]
    public string? BloodGroup { get; set; }

    [Required(ErrorMessage = "Contact Number is required")]
    [StringLength(11)]
    public string? ContactNo { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(50)]
    public string? City { get; set; }

    [Required(ErrorMessage = "Last Donation Date is required")]
    public DateTime? LastDonationDate { get; set; }

    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
