using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BSLComplianceAPI.Models
{
    public class clsCompliance
    {
        public Int64 DocValId { get; set; }
        public Int64 DocId { get; set; }
        public Int32 UnitDepartmentId { get; set; }
        public string UnitName { get; set; }
        public string DepartmentName { get; set; }
        public Int32 EmpId { get; set; }
        public string DocDescription { get; set; }
        public string DocNo { get; set; }
        public string IssueDate { get; set; }
        public string ValidityDate { get; set; }
        public string ValidityFreq { get; set; }
        //public bool ComplianceApplicable { get; set; }
        public string ComplianceApplicable { get; set; }
        public bool ApplyReminder { get; set; }
        public Int32 ResponsibleEmpld { get; set; }
        public string ResponsibleEmpName { get; set; }
        public Int32 HandleBy { get; set; }
        public string HandleByEmpName { get; set; }
        public bool Active { get; set; }
        public string DocRemarks { get; set; }
        public string LastAlertCreated { get; set; }
        public Int32 CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedByName { get; set; }
        public Int32 ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string SearchKeyword { get; set; }
        public Int32 L1EmpID { get; set; }
        public Int32 L2EmpID { get; set; }
        public string CompUploadFile { get; set; }
        public Int32 NoofDaysRemain { get; set; }
        public string L1EmpName { get; set; }
        public string L2EmpName { get; set; }
        public int vErrorCode { get; set; }
        public string vErrorMsg { get; set; }
    }



    public class clsDashboardComplianceCount
    {
        public Int32 EmpId { get; set; }
        public string Description { get; set; }
        public Int32 DaysRemain { get; set; }
        public string UnitName { get; set; }
        public string DepartmentName { get; set; }
        public Int32 SevenDaysRemainCount { get; set; }
        public Int32 ThirtyDaysRemainCount { get; set; }
        public Int32 TillValidCount { get; set; }
        public int vErrorCode { get; set; }
        public string vErrorMsg { get; set; }
    }



}