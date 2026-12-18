using BSLComplianceAPI.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace BSLComplianceAPI.DAL
{
    public class DALMaster
    {

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["BSL"].ConnectionString);

        
        public List<clsDocumentListMaster> Fn_Fetch_DocumentMasterList(clsDocumentListMaster objReq)
        {
            var objResp = new List<clsDocumentListMaster>();
            var obj = new clsDocumentListMaster();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_DocumentMasterList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Master", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@QueryType", "FetchDocumentsList");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsDocumentListMaster();

                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.CreatedBy = Convert.ToInt32(ds.Tables[0].Rows[i]["CreatedBy"]);
                        obj.CreatedOn = Convert.ToString(ds.Tables[0].Rows[i]["CreatedOn"]);
                        obj.ActiveStatus = Convert.ToBoolean(ds.Tables[0].Rows[i]["Active"]);
                        obj.Location = Convert.ToString(ds.Tables[0].Rows[i]["Location"]);
                        
                        if (ds.Tables[0].Rows[i]["UDId"] == DBNull.Value)
                        {
                            obj.UnitDepartmentId = 0;
                        }
                        else
                        {
                            obj.UnitDepartmentId = Convert.ToInt32(ds.Tables[0].Rows[i]["UDId"]);
                        }

                        if (ds.Tables[0].Rows[i]["UnitName"] == null)
                        {
                            obj.UnitName = string.Empty;
                        }
                        else
                        {
                            obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        }

                        if (ds.Tables[0].Rows[i]["DepartmentName"] == null)
                        {
                            obj.DepartmentName = string.Empty;
                        }
                        else
                        {
                            obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        }

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "No Document List Master records found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_DocumentMasterList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_DocumentMasterList");
            return objResp;
        }



        public List<clsDocumentListMaster> Fn_Search_DocumentList(clsDocumentListMaster objReq)
        {
            var objResp = new List<clsDocumentListMaster>();
            var obj = new clsDocumentListMaster();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Search_DocumentList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Open(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Master", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchKeyword", objReq.SearchKeyword);
                cmd.Parameters.AddWithValue("@QueryType", "SearchDocDescription");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsDocumentListMaster();

                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "No Document Lists records are found.";
                    objResp.Add(obj);
                }                
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Search_DocumentList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Search_DocumentList");
            return objResp;
        }


        public clsDocumentListMaster Fn_Insert_NewDocument(clsDocumentListMaster objReq)
        {
            var objResp = new clsDocumentListMaster();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Insert_NewDocument");
            try
            {
                if (String.IsNullOrWhiteSpace(objReq.DocDescription))
                {
                    objResp.vErrorCode = 300;
                    objResp.vErrorMsg = "Please Enter the Document Description";
                }
                else if (objReq.UnitDepartmentId == null || objReq.UnitDepartmentId == 0)
                {
                    objResp.vErrorCode = 300;
                    objResp.vErrorMsg = "Select the Unit Department ID";
                }
                else if (String.IsNullOrWhiteSpace(objReq.UnitName))
                {
                    objResp.vErrorCode = 300;
                    objResp.vErrorMsg = "Select the Unit Name";
                }
                else if (String.IsNullOrWhiteSpace(objReq.DepartmentName))
                {
                    objResp.vErrorCode = 300;
                    objResp.vErrorMsg = "Select the Department Name";
                }
                else
                {
                    if (Con.State == ConnectionState.Broken)
                    { Con.Close(); }
                    if (Con.State == ConnectionState.Closed)
                    { Con.Open(); }

                    SqlCommand cmd = new SqlCommand("USP_Master", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocDescription", objReq.DocDescription);
                    cmd.Parameters.AddWithValue("@UDId", objReq.UnitDepartmentId);
                    cmd.Parameters.AddWithValue("@UnitName", objReq.UnitName);
                    cmd.Parameters.AddWithValue("@DepartmentName", objReq.DepartmentName);
                    cmd.Parameters.AddWithValue("@CreatedBy", objReq.CreatedBy);
                    cmd.Parameters.AddWithValue("@QueryType", "InsertNewDoc");

                    int i = 0;
                    i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        objResp.vErrorCode = 200;
                        objResp.vErrorMsg = "Success";
                    }
                    else
                    {
                        objResp.vErrorCode = 400;
                        objResp.vErrorMsg = "Failed";
                    }
                }
            }
            catch (Exception exp)
            {
                objResp.vErrorMsg = exp.Message.ToString();
                Logger.WriteLog("Function Name : Fn_Insert_NewDocument", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorCode = 500;
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Insert_NewDocument");
            return objResp;
        }


    }
}