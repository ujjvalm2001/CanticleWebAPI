using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CanticleWEB.Application.DTOs;

public class LoginResponseDto
{
    public int ID { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string EmpCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CompName { get; set; } = string.Empty;
    public int CompID { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class loginRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

}

public class UserCreateDto
{

    public int CompGroupID { get; set; }

    public string RoleName { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string UserID { get; set; } = string.Empty;

    public string UserPassword { get; set; } = string.Empty;

    public int CreatedByUserID { get; set; }

    public DateTime CreatedDate { get; set; }

    public int ModifiedByUserID { get; set; }

    public DateTime ModifiedDate { get; set; }

    public bool IsActive { get; set; }
        
    public string EmpCode { get; set; } = string.Empty;

    public int CompID { get; set; }

    public string FaceRecognitionId { get; set; }

    public string Token { get; set; } = string.Empty;

    //public DateTime ExpiresAt { get; set; }

}


public class UserUpdateDto
{
    public int UserAccountsID { get; set; }
    public int CompGroupID { get; set; }

    public string RoleName { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string UserID { get; set; } = string.Empty;

    public string UserPassword { get; set; } = string.Empty;

    public int CreatedByUserID { get; set; }

    public DateTime CreatedDate { get; set; }

    public int ModifiedByUserID { get; set; }

    public DateTime ModifiedDate { get; set; }

    public bool IsActive { get; set; }

    public string EmpCode { get; set; } = string.Empty;

    public int CompID { get; set; }

    public string FaceRecognitionId { get; set; }

    public string Token { get; set; } = string.Empty;

    //public DateTime ExpiresAt { get; set; }

}


    public class UnitMaster
    {
        public string Action { get; set; }
        public int Unitcode { get; set; }
        public string UnitName { get; set; }
        public int? BranchCode { get; set; }
        public string UnitAddress { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int? CompId { get; set; }
        public string ShiftDetails { get; set; }
        public int? CreatedByUserID { get; set; }
        //public DateTime? CreatedDate { get; set; }
        //public int? ModifiedByUserID { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        public bool? Status { get; set; }
    }

//public class UnitUpdateDto
//{
//    public string Action { get; set; }
//    public int Unitcode { get; set; }
//    public string UnitName { get; set; }
//    public int? BranchCode { get; set; }
//    public string UnitAddress { get; set; }
//    public double? Latitude { get; set; }
//    public double? Longitude { get; set; }
//    public int? CompId { get; set; }
//    public string ShiftDetails { get; set; }
//    public int? CreatedByUserID { get; set; }
//    //public DateTime? CreatedDate { get; set; }
//    // public int? ModifiedByUserID { get; set; }
//    // public DateTime? ModifiedDate { get; set; }
//    public bool? Status { get; set; }
//}



public class EMPMasterDto
{
    public int EmpCode { get; set; }
    public string EmpName { get; set; }
    public string FatherName { get; set; }
    public string MotherName { get; set; }
    public DateTime? Dob { get; set; }
    public string Gender { get; set; }
    public string MaritalStatus { get; set; }
    public DateTime? Doj { get; set; }
    public string AadharNo { get; set; }
    public string EmpCategory { get; set; }
    public string Designation { get; set; }
    public int? UnitCode { get; set; }
    public int? CompId { get; set; }
    public int? CreatedByUserID { get; set; }
    public DateTime? CreatedDate { get; set; }
    public int? ModifiedByUserID { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool? IsActive { get; set; }
}


public class EmpUpdateDto
{
    public int EmpCode { get; set; }
    public string EmpName { get; set; }
    public string FatherName { get; set; }
    public string MotherName { get; set; }
    public DateTime? Dob { get; set; }
    public string Gender { get; set; }
    public string MaritalStatus { get; set; }
    public DateTime? Doj { get; set; }
    public string AadharNo { get; set; }
    public string EmpCategory { get; set; }
    public string Designation { get; set; }
    public int? UnitCode { get; set; }
    public int? CompId { get; set; }
    public int? CreatedByUserID { get; set; }
    public DateTime? CreatedDate { get; set; }
    public int? ModifiedByUserID { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool? IsActive { get; set; }
}

public class ForgotPasswordRequestDto
{
    [Required(ErrorMessage = "EmailID is required.")]
    public string Email { get; set; } = string.Empty;
    public string  UserId { get; set; }
    [Required(ErrorMessage = "CompanyId is required.")]
    public int CompanyId { get; set; }
}

public class ResetPasswordRequestDto
{
    public string  UserID { get; set; }
    [Required(ErrorMessage = "EmailID is required.")]
    public string Email { get; set; } = string.Empty;
    public string Otp { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    [Required(ErrorMessage = "CompanyId is required.")]
    public int CompanyId { get; set; }
}

