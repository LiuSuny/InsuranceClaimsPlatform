using Insurance.Domain.Enums;
using Insurance.Domain.Entities;

namespace Insurance.UnitTests.Domain
{
    public class ClaimTests
    {

        private static Claim CreateClaim()
        {
            return new Claim(
                Guid.NewGuid(),
                DateTime.UtcNow,
                "Vehicle accident",
                3500m);
        }

        [Fact]
        public void NewClaim_ShouldHaveDraftStatus()
        {
            // Arrange
            var claim = CreateClaim();

            // Assert
            Assert.Equal(ClaimStatus.Draft, claim.Status);
        }

        [Fact]
        public void DraftClaim_CanBeSubmitted()
        {
            // Arrange
            var claim = CreateClaim();

            // Act
            claim.ChangeStatus(ClaimStatus.Submitted);

            // Assert
            Assert.Equal(ClaimStatus.Submitted, claim.Status);
        }

        [Fact]
        public void SubmittedClaim_CanBeProcessed()
        {
            var claim = CreateClaim();

            claim.ChangeStatus(ClaimStatus.Submitted);
            claim.ChangeStatus(ClaimStatus.Processing);

            Assert.Equal(ClaimStatus.Processing, claim.Status);
        }

        [Fact]
        public void ProcessingClaim_CanBeReviewed()
        {
            var claim = CreateClaim();

            claim.ChangeStatus(ClaimStatus.Submitted);
            claim.ChangeStatus(ClaimStatus.Processing);
            claim.ChangeStatus(ClaimStatus.UnderReview);

            Assert.Equal(ClaimStatus.UnderReview, claim.Status);
        }

        [Fact]
        public void ClaimUnderReview_CanBeApproved()
        {
            var claim = CreateClaim();

            claim.ChangeStatus(ClaimStatus.Submitted);
            claim.ChangeStatus(ClaimStatus.Processing);
            claim.ChangeStatus(ClaimStatus.UnderReview);
            claim.ChangeStatus(ClaimStatus.Approved);

            Assert.Equal(ClaimStatus.Approved, claim.Status);
        }

        [Fact]
        public void DraftClaim_CannotBeApprovedDirectly()
        {
            var claim = CreateClaim();

            Assert.Throws<InvalidOperationException>(
                () => claim.ChangeStatus(ClaimStatus.Approved));
        }

        [Fact]
        public void ApprovedClaim_CannotBeRejected()
        {
            var claim = CreateClaim();

            claim.ChangeStatus(ClaimStatus.Submitted);
            claim.ChangeStatus(ClaimStatus.Processing);
            claim.ChangeStatus(ClaimStatus.UnderReview);
            claim.ChangeStatus(ClaimStatus.Approved);

            Assert.Throws<InvalidOperationException>(
                () => claim.ChangeStatus(ClaimStatus.Rejected));
        }

        [Fact]
        public void RejectedClaim_CannotBeResubmitted()
        {
            var claim = CreateClaim();

            claim.ChangeStatus(ClaimStatus.Submitted);
            claim.ChangeStatus(ClaimStatus.Processing);
            claim.ChangeStatus(ClaimStatus.UnderReview);
            claim.ChangeStatus(ClaimStatus.Rejected);

            Assert.Throws<InvalidOperationException>(
                () => claim.ChangeStatus(ClaimStatus.Submitted));
        }
    }
}
