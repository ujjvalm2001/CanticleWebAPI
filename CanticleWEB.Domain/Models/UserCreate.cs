

namespace CanticleWEB.Domain.Models
{
    internal class UserCreate
    {
        public int CompGroupID { get; set; }

        public int RoleID { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string UserID { get; set; } = string.Empty;

        public string UserPassword { get; set; } = string.Empty;

        public int CreatedByUserID { get; set; }

        public int? ModifiedByUserID { get; set; }

        public bool IsActive { get; set; }

        public string EmpCode { get; set; } = string.Empty;

        public int CompID { get; set; }

        public string FaceRecognitionId { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
