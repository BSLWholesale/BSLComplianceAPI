using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BSLComplianceAPI.Models
{
    public class clsMaster
    {

    }


    public class clsDocumentListMaster
    {
        public Int64 DocId { get; set; }
        public string DocDescription { get; set; }
        public Int32 CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public Int32 ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public bool ActiveStatus { get; set; }
        public string Location { get; set; }
        public string SearchKeyword { get; set; }
        public Int32 UnitDepartmentId { get; set; }
        public string UnitName { get; set; }
        public string DepartmentName { get; set; }
        public Int32 EmpId { get; set; }
        public int vErrorCode { get; set; }
        public string vErrorMsg { get; set; }
    }


}