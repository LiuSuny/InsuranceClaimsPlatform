using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance.Domain.Enums
{
    public enum ClaimStatus
    {
        Draft = 1,
        Submitted = 2,
        Processing = 3,
        UnderReview = 4,
        AdditionalInformationRequired = 5,
        Approved = 6,
        Rejected = 7
    }
}
