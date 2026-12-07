using BSLComplianceAPI.DAL;
using BSLComplianceAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace BSLComplianceAPI.Controllers
{
    public class EmployeeController : ApiController
    {
        // GET: Employee
        DALEmployee _DALEmployee = new DALEmployee();

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Employee/Fn_LogIn_Employee")]
        public clsEmployee Fn_LogIn_Employee(clsEmployee objReq)
        {
            var objResp = new clsEmployee();
            objResp = _DALEmployee.Fn_LogIn_Employee(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Employee/Fn_Fill_DropdownList")]
        public List<clsResponseDropdown> Fn_Fill_DropdownList(clsRequestDropdown objReq)
        {
            var objResp = new List<clsResponseDropdown>();
            objResp = _DALEmployee.Fn_Fill_DropdownList(objReq);
            return objResp;
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Employee/Fn_Fetch_EmployeeDetailsByID")]
        public clsEmployee Fn_Fetch_EmployeeDetailsByID(clsEmployee objReq)
        {
            var objResp = new clsEmployee();
            objResp = _DALEmployee.Fn_Fetch_EmployeeDetailsByID(objReq);
            return objResp;
        }

        
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Employee/Fn_Forgot_Password")]
        public clsEmployee Fn_Forgot_Password(clsEmployee objReq)
        {
            var objResp = new clsEmployee();
            objResp = _DALEmployee.Fn_Forgot_Password(objReq);
            return objResp;
        }


    }
}