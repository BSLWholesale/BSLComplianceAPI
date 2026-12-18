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
    public class ComplianceController : ApiController
    {

        DALCompliance _DALCompliance = new DALCompliance();

        // GET: Compliance


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Get_Max_ComplianceID")]
        public clsCompliance Fn_Get_Max_ComplianceID(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            objResp = _DALCompliance.Fn_Get_Max_ComplianceID(objReq);
            return objResp;

        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Insert_Compliance")]
        public clsCompliance Fn_Insert_Compliance(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            objResp = _DALCompliance.Fn_Insert_Compliance(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fetch_ComplianceList")]
        public List<clsCompliance> Fn_Fetch_ComplianceList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Fetch_ComplianceList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fetch_EmpUnitNameList")]
        public List<clsCompliance> Fn_Fetch_EmpUnitNameList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Fetch_EmpUnitNameList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fetch_DeparmentNameList")]
        public List<clsCompliance> Fn_Fetch_DeparmentNameList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Fetch_DeparmentNameList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Search_ComplianceList")]
        public List<clsCompliance> Fn_Search_ComplianceList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Search_ComplianceList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Update_ComplianceDetailsByID")]
        public clsCompliance Fn_Update_ComplianceDetailsByID(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            objResp = _DALCompliance.Fn_Update_ComplianceDetailsByID(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fetch_ComplianceDetailsById")]
        public clsCompliance Fn_Fetch_ComplianceDetailsById(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            objResp = _DALCompliance.Fn_Fetch_ComplianceDetailsById(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Get_DashboardComplianceDaysRemainCount")]
        public List<clsDashboardComplianceCount> Fn_Get_DashboardComplianceDaysRemainCount(clsDashboardComplianceCount objReq)
        {
            var objResp = new List<clsDashboardComplianceCount>();
            objResp = _DALCompliance.Fn_Get_DashboardComplianceDaysRemainCount(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fetch_HandleByResponsibleByComplianceList")]
        public List<clsCompliance> Fn_Fetch_HandleByResponsibleByComplianceList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Fetch_HandleByResponsibleByComplianceList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fill_UnitIDWiseDocumentList")]
        public List<clsCompliance> Fn_Fill_UnitIDWiseDocumentList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Fill_UnitIDWiseDocumentList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fetch_NonCompliedDocList")]
        public List<clsCompliance> Fn_Fetch_NonCompliedDocList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Fetch_NonCompliedDocList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Search_NonCompliedList")]
        public List<clsCompliance> Fn_Search_NonCompliedList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            objResp = _DALCompliance.Fn_Search_NonCompliedList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Compliance/Fn_Fetch_UnitDepartmentWiseL1L2")]
        public clsCompliance Fn_Fetch_UnitDepartmentWiseL1L2(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            objResp = _DALCompliance.Fn_Fetch_UnitDepartmentWiseL1L2(objReq);
            return objResp;
        }



    }
}