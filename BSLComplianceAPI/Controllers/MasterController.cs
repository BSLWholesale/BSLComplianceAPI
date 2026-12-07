using BSLComplianceAPI.DAL;
using BSLComplianceAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;

namespace BSLComplianceAPI.Controllers
{
    public class MasterController : ApiController
    {
        // GET: Master

        DALMaster _DALMaster = new DALMaster();

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Master/Fn_Fetch_DocumentMasterList")]
        public List<clsDocumentListMaster> Fn_Fetch_DocumentMasterList(clsDocumentListMaster objReq)
        {
            var objResp = new List<clsDocumentListMaster>();
            objResp = _DALMaster.Fn_Fetch_DocumentMasterList(objReq);
            return objResp;
        }


        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Master/Fn_Search_DocumentList")]
        public List<clsDocumentListMaster> Fn_Search_DocumentList(clsDocumentListMaster objReq)
        {
            var objResp = new List<clsDocumentListMaster>();
            objResp = _DALMaster.Fn_Search_DocumentList(objReq);
            return objResp;
        }



        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/Master/Fn_Insert_NewDocument")]
        public clsDocumentListMaster Fn_Insert_NewDocument(clsDocumentListMaster objReq)
        {
            var objResp = new clsDocumentListMaster();
            objResp = _DALMaster.Fn_Insert_NewDocument(objReq);
            return objResp;
        }



    }
}