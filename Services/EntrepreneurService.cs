using EquityYouthApp.Models;

namespace EquityYouthApp.Services
{
    public class EntrepreneurService
    {
        // =========================
        // ACTIONS GUIDS
        // =========================
        public static readonly Guid Approve = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111");
        public static readonly Guid Certify = Guid.Parse("2b3c4d5e-0002-4f5e-8b2c-222222222222");
        public static readonly Guid OpenBankAccount = Guid.Parse("2b3c4d5e-0003-4f5e-8b2c-333333333333");
        public static readonly Guid CompleteTraining = Guid.Parse("2b3c4d5e-0005-4f5e-8b2c-555555555555");

        // =========================
        // STATUS GUIDS
        // =========================
        public static readonly Guid Enrolled = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777");
        public static readonly Guid Approved = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111");
        public static readonly Guid CompletedTraining = Guid.Parse("2b3c4d5e-0005-4f5e-8b2c-555555555555");
        public static readonly Guid Certified = Guid.Parse("2b3c4d5e-0002-4f5e-8b2c-222222222222");
        public static readonly Guid BankOpened = Guid.Parse("2b3c4d5e-0003-4f5e-8b2c-333333333333");

        // =========================
        // BUSINESS LOGIC
        // =========================    
        public void ActivateStatus(Entrepreneur entrepreneur, Guid statusId)
        {
            var existing = entrepreneur.EntrepreneurEntrepreneurStatuses
                .FirstOrDefault(s => s.EntrepreneurStatusId == statusId);

            if (existing != null)
            {
                if (existing.IsActive)
                    return;

                existing.IsActive = true;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                entrepreneur.EntrepreneurEntrepreneurStatuses.Add(new EntrepreneurEntrepreneurStatus
                {
                    EntrepreneurId = entrepreneur.EntrepreneurId,
                    EntrepreneurStatusId = statusId,
                    IsActive = true,
                    AssignedAt = DateTime.UtcNow
                });
            }
        }
        public bool IsEnrolled(Entrepreneur e) => e.EntrepreneurEntrepreneurStatuses.Any(s => s.EntrepreneurStatusId == Enrolled && s.IsActive);
        public bool IsApproved(Entrepreneur e) => e.EntrepreneurEntrepreneurStatuses.Any(s => s.EntrepreneurStatusId == Approved && s.IsActive);
        public bool IsTrainingCompleted(Entrepreneur e) => e.EntrepreneurEntrepreneurStatuses.Any(s => s.EntrepreneurStatusId == CompletedTraining && s.IsActive);
    }
}