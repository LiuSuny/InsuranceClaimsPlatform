using Insurance.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance.Domain.Entities
{
    public class Claim
    {
        public Guid ClaimId { get; private set; }

        public Guid PolicyId { get; private set; }

        public DateTime IncidentDate { get; private set; }

        public string Description { get; private set; } = string.Empty;

        public decimal EstimatedAmount { get; private set; }

        public ClaimStatus Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        // Required by EF Core
        private Claim()
        {
        }

        public Claim(Guid policyId, DateTime incidentDate, string description,decimal estimatedAmount)
        {
            if (policyId == Guid.Empty)
                throw new ArgumentException("Policy ID is required.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Claim description is required.");

            if (estimatedAmount < 0)
                throw new ArgumentException("Estimated amount cannot be negative.");

            ClaimId = Guid.NewGuid();
            PolicyId = policyId;
            IncidentDate = incidentDate;
            Description = description;
            EstimatedAmount = estimatedAmount;
            Status = ClaimStatus.Draft;
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Our domain logic prevents invalid status transitions regardless of whether the request comes from Angular, 
        /// an API endpoint or another application service.
        /// </summary>
        /// <param name="newStatus"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void ChangeStatus(ClaimStatus newStatus)
        {
            bool isValidTransition = (Status, newStatus)
             
                switch
            {
                (ClaimStatus.Draft, ClaimStatus.Submitted) => true,

                (ClaimStatus.Submitted, ClaimStatus.Processing) => true,

                (ClaimStatus.Processing, ClaimStatus.UnderReview) => true,

                (ClaimStatus.UnderReview,
                    ClaimStatus.AdditionalInformationRequired) => true,

                (ClaimStatus.UnderReview, ClaimStatus.Approved) => true,

                (ClaimStatus.UnderReview, ClaimStatus.Rejected) => true,

                (ClaimStatus.AdditionalInformationRequired,
                    ClaimStatus.Submitted) => true,

                _ => false
            };

            if (!isValidTransition)
            {
                throw new InvalidOperationException(
                    $"Cannot change claim status from {Status} to {newStatus}.");
            }

            Status = newStatus;
        }
    }
}
