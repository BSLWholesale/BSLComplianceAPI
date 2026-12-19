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
    public class DALCompliance
    {

        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["BSL"].ConnectionString);


        public clsCompliance Fn_Get_Max_ComplianceID(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                string strSql = "SELECT MAX(DValId) AS DValId FROM DocValidity";
                SqlCommand cmd = new SqlCommand(strSql, Con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    string strDValID = dr["DValId"].ToString();
                    if (strDValID == null || strDValID == "")
                    {
                        objResp.DocValId = 100001;
                    }
                    else
                    {
                        objResp.DocValId = Convert.ToInt64(dr[0].ToString()) + 1;
                    }
                    objResp.vErrorMsg = "Success";
                }
                else
                {
                    objResp.DocValId = 100001;
                    objResp.vErrorMsg = "Success";
                }
                dr.Close();
                cmd.Dispose();
                Con.Close();
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Get_Max_ComplianceID", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            return objResp;
        }



        public clsCompliance Fn_Insert_Compliance(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Insert_Compliance");
            try
            {
                if (objReq.DocValId == 0 || objReq.DocValId == null)
                {
                    objResp.vErrorMsg = "Please Try again. Document ID is not valid";
                }
                else if (objReq.DocId == null || objReq.DocId == 0)
                {
                    objResp.vErrorMsg = "Please Pass the Document ID";
                }
                else if (String.IsNullOrWhiteSpace(objReq.DocNo))
                {
                    objResp.vErrorMsg = "Enter the Document Number";
                }
                else if (String.IsNullOrWhiteSpace(objReq.IssueDate))
                {
                    objResp.vErrorMsg = "Select the Issue Date";
                }
                else if (String.IsNullOrWhiteSpace(objReq.ValidityDate))
                {
                    objResp.vErrorMsg = "Select the Validity Date";
                }
                else
                {
                    if (Con.State == ConnectionState.Broken)
                    { Con.Close(); }
                    if (Con.State == ConnectionState.Closed)
                    { Con.Open(); }

                    SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocValId", objReq.DocValId);
                    cmd.Parameters.AddWithValue("@DocId", objReq.DocId);
                    cmd.Parameters.AddWithValue("@DocNo", objReq.DocNo);
                    cmd.Parameters.AddWithValue("@UDId", objReq.UnitDepartmentId);
                    cmd.Parameters.AddWithValue("@UnitName", objReq.UnitName);
                    cmd.Parameters.AddWithValue("@DepartmentName", objReq.DepartmentName);
                    cmd.Parameters.AddWithValue("@IssueDate", objReq.IssueDate);
                    cmd.Parameters.AddWithValue("@ValidityDate", objReq.ValidityDate);
                    cmd.Parameters.AddWithValue("@ValidityFreq", objReq.ValidityFreq);
                    cmd.Parameters.AddWithValue("@Applicable", objReq.ComplianceApplicable);
                    cmd.Parameters.AddWithValue("@ApplyReminder", objReq.ApplyReminder);
                    //cmd.Parameters.AddWithValue("@ResponsibleEmpld", objReq.ResponsibleEmpld);
                    cmd.Parameters.AddWithValue("@HandleBy", objReq.HandleBy);
                    cmd.Parameters.AddWithValue("@L1EmpID", objReq.L1EmpID);
                    cmd.Parameters.AddWithValue("@L2EmpID", objReq.L2EmpID);
                    cmd.Parameters.AddWithValue("@DocRemarks", objReq.DocRemarks);
                    cmd.Parameters.AddWithValue("@CompUploadFile", objReq.CompUploadFile);
                    cmd.Parameters.AddWithValue("@CreatedBy", objReq.CreatedBy);
                    cmd.Parameters.AddWithValue("@QueryType", "InsertCompliance");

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
                Logger.WriteLog("Function Name : Fn_Insert_Compliance", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorCode = 500;
            }
            finally
            {
                Con.Close();
            }
            return objResp;
        }


        public List<clsCompliance> Fn_Fetch_ComplianceList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_ComplianceList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@UDId", objReq.UnitDepartmentId);
                cmd.Parameters.AddWithValue("@QueryType", "FetchComplianceDocList");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.DocValId = Convert.ToInt64(ds.Tables[0].Rows[i]["DValId"]);
                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.DocNo = Convert.ToString(ds.Tables[0].Rows[i]["DocNo"]);
                        obj.IssueDate = Convert.ToString(ds.Tables[0].Rows[i]["IssueDate"]);
                        obj.ValidityDate = Convert.ToString(ds.Tables[0].Rows[i]["ValidityDate"]);
                        obj.ValidityFreq = Convert.ToString(ds.Tables[0].Rows[i]["ValidityFreq"]);
                        obj.ComplianceApplicable = Convert.ToString(ds.Tables[0].Rows[i]["Applicable"]);
                        obj.ApplyReminder = Convert.ToBoolean(ds.Tables[0].Rows[i]["ApplyReminder"]);
                        //obj.ResponsibleEmpld = Convert.ToInt32(ds.Tables[0].Rows[i]["ResponsibleEmpld"]);
                        //obj.ResponsibleEmpName = Convert.ToString(ds.Tables[0].Rows[i]["ResponsibleEmpName"]);
                        obj.HandleBy = Convert.ToInt32(ds.Tables[0].Rows[i]["HandleBy"]);
                        obj.HandleByEmpName = Convert.ToString(ds.Tables[0].Rows[i]["HandleByEmpName"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        obj.NoofDaysRemain = Convert.ToInt32(ds.Tables[0].Rows[i]["NoOfDaysRemain"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "No Compliance Record found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_ComplianceList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_ComplianceList");
            return objResp;
        }


        public List<clsCompliance> Fn_Fetch_EmpUnitNameList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_EmpUnitNameList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@QueryType", "FetchEmpUnitName");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.EmpId = Convert.ToInt32(ds.Tables[0].Rows[i]["EmpId"]);
                        obj.UnitDepartmentId = Convert.ToInt32(ds.Tables[0].Rows[i]["UDId"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DeptName"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "No Employee wise Unit Department found";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_EmpUnitNameList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_EmpUnitNameList");
            return objResp;
        }


        public List<clsCompliance> Fn_Fetch_DeparmentNameList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_DeparmentNameList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@UDId", objReq.UnitDepartmentId);
                if (objReq.UnitDepartmentId != 0)
                {
                    cmd.Parameters.AddWithValue("@QueryType", "FetchDeptName");
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryType", "GetDeptNameList");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.EmpId = Convert.ToInt32(ds.Tables[0].Rows[i]["EmpId"]);
                        obj.UnitDepartmentId = Convert.ToInt32(ds.Tables[0].Rows[i]["UDId"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DeptName"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "No Employee Wise Department record found";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_DeparmentNameList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_DeparmentNameList");
            return objResp;
        }


        public List<clsCompliance> Fn_Search_ComplianceList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Search_ComplianceList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@SearchKeyword", objReq.SearchKeyword);
                if (!String.IsNullOrWhiteSpace(objReq.SearchKeyword))
                {
                    cmd.Parameters.AddWithValue("@QueryType", "SearchDocNoDesc");
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryType", "FetchComplianceDocList");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.DocValId = Convert.ToInt64(ds.Tables[0].Rows[i]["DValId"]);
                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.DocNo = Convert.ToString(ds.Tables[0].Rows[i]["DocNo"]);
                        obj.IssueDate = Convert.ToString(ds.Tables[0].Rows[i]["IssueDate"]);
                        obj.ValidityDate = Convert.ToString(ds.Tables[0].Rows[i]["ValidityDate"]);
                        obj.ValidityFreq = Convert.ToString(ds.Tables[0].Rows[i]["ValidityFreq"]);
                        obj.ComplianceApplicable = Convert.ToString(ds.Tables[0].Rows[i]["Applicable"]);
                        obj.ApplyReminder = Convert.ToBoolean(ds.Tables[0].Rows[i]["ApplyReminder"]);
                        //obj.ResponsibleEmpld = Convert.ToInt32(ds.Tables[0].Rows[i]["ResponsibleEmpld"]);
                        //obj.ResponsibleEmpName = Convert.ToString(ds.Tables[0].Rows[i]["ResponsibleEmpName"]);
                        obj.HandleBy = Convert.ToInt32(ds.Tables[0].Rows[i]["HandleBy"]);
                        obj.HandleByEmpName = Convert.ToString(ds.Tables[0].Rows[i]["HandleByEmpName"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        obj.NoofDaysRemain = Convert.ToInt32(ds.Tables[0].Rows[i]["NoOfDaysRemain"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "Compliance Records are not found";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Search_ComplianceList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Search_ComplianceList");
            return objResp;
        }



        public clsCompliance Fn_Update_ComplianceDetailsByID(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Update_ComplianceDetailsByID");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DocValId", objReq.DocValId);
                cmd.Parameters.AddWithValue("@DocNo", objReq.DocNo);
                cmd.Parameters.AddWithValue("@IssueDate", objReq.IssueDate);
                cmd.Parameters.AddWithValue("@ValidityDate", objReq.ValidityDate);
                cmd.Parameters.AddWithValue("@ValidityFreq", objReq.ValidityFreq);
                cmd.Parameters.AddWithValue("@Applicable", objReq.ComplianceApplicable);
                cmd.Parameters.AddWithValue("@ApplyReminder", objReq.ApplyReminder);
                //cmd.Parameters.AddWithValue("@ResponsibleEmpld", objReq.ResponsibleEmpld);
                cmd.Parameters.AddWithValue("@HandleBy", objReq.HandleBy);
                //cmd.Parameters.AddWithValue("@L1EmpID", objReq.L1EmpID);
                //cmd.Parameters.AddWithValue("@L2EmpID", objReq.L2EmpID);
                cmd.Parameters.AddWithValue("@DocRemarks", objReq.DocRemarks);
                cmd.Parameters.AddWithValue("@ModifiedBy", objReq.ModifiedBy);
                cmd.Parameters.AddWithValue("@QueryType", "UpdateComplianceDetails");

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
                    objResp.vErrorMsg = "Updation of Compliance details failed.";
                }
            }
            catch (Exception exp)
            {
                objResp.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Update_ComplianceDetailsByID", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Response", "Fn_Update_ComplianceDetailsByID");
            return objResp;
        }


        public clsCompliance Fn_Fetch_ComplianceDetailsById(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_ComplianceDetailsById");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@DocValId", objReq.DocValId);
                cmd.Parameters.AddWithValue("@QueryType", "FetchComplianceDetailsById");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    objResp.DocValId = Convert.ToInt64(ds.Tables[0].Rows[0]["DValId"]);
                    objResp.UnitDepartmentId = Convert.ToInt32(ds.Tables[0].Rows[0]["UDId"]);
                    objResp.UnitName = Convert.ToString(ds.Tables[0].Rows[0]["UnitName"]);
                    objResp.DepartmentName = Convert.ToString(ds.Tables[0].Rows[0]["DepartmentName"]);
                    objResp.DocId = Convert.ToInt64(ds.Tables[0].Rows[0]["DocId"]);
                    objResp.DocDescription = Convert.ToString(ds.Tables[0].Rows[0]["DocDescription"]);
                    objResp.DocNo = Convert.ToString(ds.Tables[0].Rows[0]["DocNo"]);
                    objResp.IssueDate = Convert.ToString(ds.Tables[0].Rows[0]["IssueDate"]);
                    objResp.ValidityDate = Convert.ToString(ds.Tables[0].Rows[0]["ValidityDate"]);
                    objResp.ValidityFreq = Convert.ToString(ds.Tables[0].Rows[0]["ValidityFreq"]);
                    objResp.ComplianceApplicable = Convert.ToString(ds.Tables[0].Rows[0]["Applicable"]);
                    objResp.ApplyReminder = Convert.ToBoolean(ds.Tables[0].Rows[0]["ApplyReminder"]);
                    //objResp.ResponsibleEmpld = Convert.ToInt32(ds.Tables[0].Rows[0]["ResponsibleEmpld"]);
                    //objResp.ResponsibleEmpName = Convert.ToString(ds.Tables[0].Rows[0]["ResponsibleEmpName"]);
                    objResp.HandleBy = Convert.ToInt32(ds.Tables[0].Rows[0]["HandleBy"]);
                    //objResp.HandleByEmpName = Convert.ToString(ds.Tables[0].Rows[0]["HandleByEmpName"]);
                    objResp.L1EmpID = Convert.ToInt32(ds.Tables[0].Rows[0]["L1EmpID"]);
                    objResp.L2EmpID = Convert.ToInt32(ds.Tables[0].Rows[0]["L2EmpID"]);
                    objResp.DocRemarks = Convert.ToString(ds.Tables[0].Rows[0]["DocRemarks"]);
                    objResp.LastAlertCreated = Convert.ToString(ds.Tables[0].Rows[0]["LastAlertCreated"]);
                    objResp.CreatedByName = Convert.ToString(ds.Tables[0].Rows[0]["CreatedByName"]);
                    objResp.L1EmpName = Convert.ToString(ds.Tables[0].Rows[0]["L1EmpName"]);
                    objResp.L2EmpName = Convert.ToString(ds.Tables[0].Rows[0]["L2EmpName"]);

                    objResp.vErrorCode = 200;
                    objResp.vErrorMsg = "Success";
                }
                else
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "Consultancy details fetch failed";
                }
            }
            catch (Exception exp)
            {
                objResp.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_ComplianceDetailsById", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_ComplianceDetailsById");
            return objResp;
        }



        public List<clsDashboardComplianceCount> Fn_Get_DashboardComplianceDaysRemainCount(clsDashboardComplianceCount objReq)
        {
            var objResp = new List<clsDashboardComplianceCount>();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Get_DashboardComplianceDaysRemainCount");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_GetDashboardCompDaysRemainCount", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        var obj = new clsDashboardComplianceCount();

                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        obj.SevenDaysRemainCount = Convert.ToInt32(ds.Tables[0].Rows[i]["7DaysRemain"]);
                        obj.ThirtyDaysRemainCount = Convert.ToInt32(ds.Tables[0].Rows[i]["30DaysRemain"]);
                        obj.TillValidCount = Convert.ToInt32(ds.Tables[0].Rows[i]["ValidTill"]);
                        //obj.Description = Convert.ToString(ds.Tables[0].Rows[i]["Description"]);
                        //obj.DaysRemain = Convert.ToInt32(ds.Tables[0].Rows[i]["DaysRemain"]);
                        
                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    var obj = new clsDashboardComplianceCount();
                    obj.vErrorMsg = "No Count Found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Get_DashboardComplianceDaysRemainCount", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                var obj = new clsDashboardComplianceCount();
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Get_DashboardComplianceDaysRemainCount");
            return objResp;
        }


        public List<clsCompliance> Fn_Fetch_HandleByResponsibleByComplianceList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_HandleByResponsibleByComplianceList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@QueryType", "FetchHandleByRespByComplianceList");

                //if (objReq.HandleBy != null || objReq.HandleBy != 0)
                //{
                //    cmd.Parameters.AddWithValue("@HandleBy", objReq.HandleBy);
                //    cmd.Parameters.AddWithValue("@QueryType", "FetchHandleByComplianceList");
                //}
                //else if (objReq.ResponsibleEmpld != null || objReq.ResponsibleEmpld != 0)
                //{
                //    cmd.Parameters.AddWithValue("@ResponsibleEmpld", objReq.ResponsibleEmpld);
                //    cmd.Parameters.AddWithValue("@QueryType", "FetchRespByComplianceList");
                //}
                //else
                //{

                //}

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.DocValId = Convert.ToInt64(ds.Tables[0].Rows[i]["DValId"]);
                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.DocNo = Convert.ToString(ds.Tables[0].Rows[i]["DocNo"]);
                        obj.IssueDate = Convert.ToString(ds.Tables[0].Rows[i]["IssueDate"]);
                        obj.ValidityDate = Convert.ToString(ds.Tables[0].Rows[i]["ValidityDate"]);
                        obj.ValidityFreq = Convert.ToString(ds.Tables[0].Rows[i]["ValidityFreq"]);
                        obj.ComplianceApplicable = Convert.ToString(ds.Tables[0].Rows[i]["Applicable"]);
                        obj.ApplyReminder = Convert.ToBoolean(ds.Tables[0].Rows[i]["ApplyReminder"]);
                        //obj.ResponsibleEmpld = Convert.ToInt32(ds.Tables[0].Rows[i]["ResponsibleEmpld"]);
                        //obj.ResponsibleEmpName = Convert.ToString(ds.Tables[0].Rows[i]["ResponsibleEmpName"]);
                        obj.HandleBy = Convert.ToInt32(ds.Tables[0].Rows[i]["HandleBy"]);
                        obj.HandleByEmpName = Convert.ToString(ds.Tables[0].Rows[i]["HandleByEmpName"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        obj.NoofDaysRemain = Convert.ToInt32(ds.Tables[0].Rows[i]["NoOfDaysRemain"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 400;
                    obj.vErrorMsg = "No Compliance Record found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_HandleByResponsibleByComplianceList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_HandleByResponsibleByComplianceList");
            return objResp;
        }


        public List<clsCompliance> Fn_Fill_UnitIDWiseDocumentList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fill_UnitIDWiseDocumentList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@UDId", objReq.UnitDepartmentId);
                cmd.Parameters.AddWithValue("@DepartmentName", objReq.DepartmentName);
                cmd.Parameters.AddWithValue("@QueryType", "FillUnitIDWiseDocList");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.UnitDepartmentId = Convert.ToInt32(ds.Tables[0].Rows[i]["UDId"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        obj.Active = Convert.ToBoolean(ds.Tables[0].Rows[i]["Active"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj = new clsCompliance();
                    obj.vErrorMsg = "Document List are not found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Fill_UnitIDWiseDocumentList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj = new clsCompliance();
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fill_UnitIDWiseDocumentList");
            return objResp;
        }



        public List<clsCompliance> Fn_Fetch_NonCompliedDocList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_NonCompliedDocList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@QueryType", "FetchNonCompliedDocList");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.DocValId = Convert.ToInt64(ds.Tables[0].Rows[i]["DValId"]);
                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.DocNo = Convert.ToString(ds.Tables[0].Rows[i]["DocNo"]);
                        obj.IssueDate = Convert.ToString(ds.Tables[0].Rows[i]["IssueDate"]);
                        obj.ValidityDate = Convert.ToString(ds.Tables[0].Rows[i]["ValidityDate"]);
                        obj.ValidityFreq = Convert.ToString(ds.Tables[0].Rows[i]["ValidityFreq"]);
                        obj.ComplianceApplicable = Convert.ToString(ds.Tables[0].Rows[i]["Applicable"]);
                        obj.ApplyReminder = Convert.ToBoolean(ds.Tables[0].Rows[i]["ApplyReminder"]);
                        //obj.ResponsibleEmpld = Convert.ToInt32(ds.Tables[0].Rows[i]["ResponsibleEmpld"]);
                        //obj.ResponsibleEmpName = Convert.ToString(ds.Tables[0].Rows[i]["ResponsibleEmpName"]);
                        obj.HandleBy = Convert.ToInt32(ds.Tables[0].Rows[i]["HandleBy"]);
                        obj.HandleByEmpName = Convert.ToString(ds.Tables[0].Rows[i]["HandleByEmpName"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        obj.NoofDaysRemain = Convert.ToInt32(ds.Tables[0].Rows[i]["NoOfDaysRemain"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "No Complied List Record found.";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_NonCompliedDocList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_NonCompliedDocList");
            return objResp;
        }


        public List<clsCompliance> Fn_Search_NonCompliedList(clsCompliance objReq)
        {
            var objResp = new List<clsCompliance>();
            var obj = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Search_NonCompliedList");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.EmpId);
                cmd.Parameters.AddWithValue("@SearchKeyword", objReq.SearchKeyword);
                if (!String.IsNullOrWhiteSpace(objReq.SearchKeyword))
                {
                    cmd.Parameters.AddWithValue("@QueryType", "SearchNonCompliedDocNoDesc");
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryType", "FetchNonCompliedDocList");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        obj = new clsCompliance();
                        obj.DocValId = Convert.ToInt64(ds.Tables[0].Rows[i]["DValId"]);
                        obj.DocId = Convert.ToInt64(ds.Tables[0].Rows[i]["DocId"]);
                        obj.DocDescription = Convert.ToString(ds.Tables[0].Rows[i]["DocDescription"]);
                        obj.DocNo = Convert.ToString(ds.Tables[0].Rows[i]["DocNo"]);
                        obj.IssueDate = Convert.ToString(ds.Tables[0].Rows[i]["IssueDate"]);
                        obj.ValidityDate = Convert.ToString(ds.Tables[0].Rows[i]["ValidityDate"]);
                        obj.ValidityFreq = Convert.ToString(ds.Tables[0].Rows[i]["ValidityFreq"]);
                        obj.ComplianceApplicable = Convert.ToString(ds.Tables[0].Rows[i]["Applicable"]);
                        obj.ApplyReminder = Convert.ToBoolean(ds.Tables[0].Rows[i]["ApplyReminder"]);
                        obj.ResponsibleEmpld = Convert.ToInt32(ds.Tables[0].Rows[i]["ResponsibleEmpld"]);
                        obj.ResponsibleEmpName = Convert.ToString(ds.Tables[0].Rows[i]["ResponsibleEmpName"]);
                        obj.HandleBy = Convert.ToInt32(ds.Tables[0].Rows[i]["HandleBy"]);
                        obj.HandleByEmpName = Convert.ToString(ds.Tables[0].Rows[i]["HandleByEmpName"]);
                        obj.UnitName = Convert.ToString(ds.Tables[0].Rows[i]["UnitName"]);
                        obj.DepartmentName = Convert.ToString(ds.Tables[0].Rows[i]["DepartmentName"]);
                        obj.NoofDaysRemain = Convert.ToInt32(ds.Tables[0].Rows[i]["NoOfDaysRemain"]);

                        obj.vErrorCode = 200;
                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {
                    obj.vErrorCode = 404;
                    obj.vErrorMsg = "Non Complied Records are not found";
                    objResp.Add(obj);
                }
            }
            catch (Exception exp)
            {
                obj.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Search_NonCompliedList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Search_NonCompliedList");
            return objResp;
        }



        public clsCompliance Fn_Fetch_UnitDepartmentWiseL1L2(clsCompliance objReq)
        {
            var objResp = new clsCompliance();
            Logger.ErrorLog(JsonConvert.SerializeObject(objReq), "Request", "Fn_Fetch_UnitDepartmentWiseL1L2");
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Compliance", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UDId", objReq.UnitDepartmentId);
                cmd.Parameters.AddWithValue("@DepartmentName", objReq.DepartmentName);
                cmd.Parameters.AddWithValue("@QueryType", "FetchUnitDeptWiseL1L2EmpID");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    objResp.L1EmpID = Convert.ToInt32(ds.Tables[0].Rows[0]["L1EmpId"]);
                    objResp.L1EmpName = Convert.ToString(ds.Tables[0].Rows[0]["L1EmpName"]);
                    objResp.L2EmpID = Convert.ToInt32(ds.Tables[0].Rows[0]["L2EmpId"]);
                    objResp.L2EmpName = Convert.ToString(ds.Tables[0].Rows[0]["L2EmpName"]);

                    objResp.vErrorCode = 200;
                    objResp.vErrorMsg = "Success";
                }
                else
                {
                    objResp.vErrorCode = 400;
                    objResp.vErrorMsg = "L1 and L2 Employee ID are not mapped";
                }
            }
            catch (Exception exp)
            {
                objResp.vErrorCode = 500;
                Logger.WriteLog("Function Name : Fn_Fetch_UnitDepartmentWiseL1L2", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            Logger.ErrorLog(JsonConvert.SerializeObject(objResp), "Response", "Fn_Fetch_UnitDepartmentWiseL1L2");
            return objResp;
        }




    }
}