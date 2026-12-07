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
    public class DALEmployee
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["BSL"].ConnectionString);

        public clsEmployee Fn_LogIn_Employee(clsEmployee objReq)
        {
            var objResp = new clsEmployee();
            try
            {
                if (objReq.nEmpId == null || objReq.nEmpId == 0 && objReq.vEmpMobile == null || objReq.vEmpMobile == "0")
                {
                    objResp.vErrorMsg = "Please Enter Employee Id";
                }
                else if (String.IsNullOrWhiteSpace(objReq.vEmpPassword))
                {
                    objResp.vErrorMsg = "Please Enter Password";
                }
                else
                {
                    if (Con.State == ConnectionState.Broken)
                    { Con.Close(); }
                    if (Con.State == ConnectionState.Closed)
                    { Con.Open(); }

                    string encriptPassword = Generic.EncryptText(objReq.vEmpPassword);

                    SqlCommand cmd = new SqlCommand("USP_Employee", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpId", objReq.nEmpId);
                    cmd.Parameters.AddWithValue("@EmpMobile", objReq.vEmpMobile);
                    cmd.Parameters.AddWithValue("@EmpPassword", encriptPassword);
                    cmd.Parameters.AddWithValue("@QueryType", "LogIn");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    int i = 0;

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string decryptTextPassword = Generic.DecryptText(Convert.ToString(ds.Tables[0].Rows[i]["EmpPassword"]));
                        objResp.nEmpId = Convert.ToInt32(ds.Tables[0].Rows[i]["EmpId"]);
                        objResp.vEmpName = Convert.ToString(ds.Tables[0].Rows[i]["EmpName"]);
                        objResp.vEmpEmailId = Convert.ToString(ds.Tables[0].Rows[i]["EmpEmailId"]);
                        objResp.vEmpMobile = Convert.ToString(ds.Tables[0].Rows[i]["EmpMobile"]);
                        objResp.vEmpPassword = decryptTextPassword;
                        objResp.EmpDept = Convert.ToString(ds.Tables[0].Rows[i]["EmpDept"]);
                        
                        objResp.vErrorMsg = "Success";

                        //objResp.bEmpActiveStatus = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsActive"]);
                        //if (objResp.bEmpActiveStatus == true)
                        //{
                        //    objResp.vErrorMsg = "Success";
                        //}
                        //else
                        //{
                        //    objResp.vErrorMsg = "Employee Status is Inactive";
                        //}

                    }
                    else
                    {
                        objResp.vErrorMsg = "Entered Credentials has been invalid.";
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_LogIn_Employee", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            return objResp;
        }


        public List<clsResponseDropdown> Fn_Fill_DropdownList(clsRequestDropdown objReq)
        {
            var objResp = new List<clsResponseDropdown>();
            try
            {
                string strSql = "";
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                if (String.IsNullOrWhiteSpace(objReq.vValueField))
                {
                    strSql = "SELECT DISTINCT " + objReq.vFieldName + " FROM " + objReq.vTBLName + " WHERE 1=1";
                    if (!String.IsNullOrWhiteSpace(objReq.vCriteria))
                    {
                        strSql = strSql + objReq.vCriteria;
                    }
                    strSql = strSql + " ORDER BY " + objReq.vFieldName + "";
                }
                else
                {
                    strSql = "SELECT DISTINCT " + objReq.vValueField + ", " + objReq.vFieldName + " FROM " + objReq.vTBLName + " WHERE 1=1";
                    if (!String.IsNullOrWhiteSpace(objReq.vCriteria))
                    {
                        strSql = strSql + objReq.vCriteria;
                    }
                    strSql = strSql + " ORDER BY " + objReq.vValueField + "";
                }

                SqlDataAdapter da = new SqlDataAdapter(strSql, Con);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    while (ds.Tables[0].Rows.Count > i)
                    {
                        var obj = new clsResponseDropdown();

                        if (String.IsNullOrWhiteSpace(objReq.vValueField))
                        {
                            obj.vFieldName = Convert.ToString(ds.Tables[0].Rows[i][0]);
                        }
                        else
                        {
                            obj.vValueField = Convert.ToString(ds.Tables[0].Rows[i][0]);
                            obj.vFieldName = Convert.ToString(ds.Tables[0].Rows[i][1]);
                        }

                        obj.vErrorMsg = "Success";
                        objResp.Add(obj);
                        i++;
                    }
                }
                else
                {

                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Fill_DropdownList", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                var obj = new clsResponseDropdown();
                obj.vErrorMsg = exp.Message.ToString();
                objResp.Add(obj);
            }
            finally
            {
                Con.Close();
            }
            return objResp;
        }


        public clsEmployee Fn_Fetch_EmployeeDetailsByID(clsEmployee objReq)
        {
            var objResp = new clsEmployee();
            try
            {
                if (Con.State == ConnectionState.Broken)
                { Con.Close(); }
                if (Con.State == ConnectionState.Closed)
                { Con.Open(); }

                SqlCommand cmd = new SqlCommand("USP_Employee", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", objReq.nEmpId);
                cmd.Parameters.AddWithValue("@QueryType", "FetchDetailsByID");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int i = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                   while (ds.Tables[0].Rows.Count > i)
                   {
                        objResp.nEmpId = Convert.ToInt32(ds.Tables[0].Rows[i]["EmpId"]);
                        objResp.vEmpName = Convert.ToString(ds.Tables[0].Rows[i]["EmpName"]);
                        objResp.vEmpEmailId = Convert.ToString(ds.Tables[0].Rows[i]["EmpEmailId"]);
                        objResp.vEmpMobile = Convert.ToString(ds.Tables[0].Rows[i]["EmpMobile"]);
                        objResp.vEmpLocation = Convert.ToString(ds.Tables[0].Rows[i]["EmpLocation"]);
                        objResp.EmpDept = Convert.ToString(ds.Tables[0].Rows[i]["EmpDept"]);

                        objResp.vErrorMsg = "Success";
                   }
                }
                else
                {
                    objResp.vErrorMsg = "No Record found.";
                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Fetch_EmployeeDetailsByID", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            return objResp;
        }


        public clsEmployee Fn_Forgot_Password(clsEmployee objReq)
        {
            var objResp = new clsEmployee();
            var chkEmp = Fn_Fetch_EmployeeDetailsByID(objReq);
            try
            {
                if (objReq.nEmpId == null || objReq.nEmpId == 0)
                {
                    objResp.vErrorMsg = "Please Enter Employee ID";
                }
                else if (chkEmp.nEmpId != objReq.nEmpId || chkEmp.nEmpId == 0)
                {
                    objResp.vErrorMsg = "Please Enter Valid Employee ID";
                }
                else if (chkEmp.vEmpEmailId == "" || chkEmp.vEmpEmailId == null)
                {
                    objResp.vErrorMsg = "Your Email ID does not Exists";
                }
                else
                {
                    if (Con.State == ConnectionState.Broken)
                    { Con.Close(); }
                    if (Con.State == ConnectionState.Closed)
                    { Con.Open(); }

                    Generic _gn = new Generic();

                    string strRandomNumber = _gn.GenerateRandomNo();

                    string encryptPassword = Generic.EncryptText(strRandomNumber);
                    SqlCommand cmd = new SqlCommand("USP_Employee", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpId", objReq.nEmpId);
                    cmd.Parameters.AddWithValue("@EmpPassword", encryptPassword);
                    cmd.Parameters.AddWithValue("@QueryType", "ForgotPassword");

                    int i = 0;
                    i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        string Subject = "Forgot Password";
                        string filename = System.Web.Hosting.HostingEnvironment.MapPath("~/Email/ForgetMPIN.html");
                        string mailbody = System.IO.File.ReadAllText(filename);
                        mailbody = mailbody.Replace("##USERNAME##", chkEmp.vEmpName);
                        mailbody = mailbody.Replace("##PASSWORD##", Convert.ToString(strRandomNumber));

                        bool IsSendMail = _gn.TriggerEmailNoAttachment(mailbody, Subject, chkEmp.vEmpEmailId, "");

                        objResp = chkEmp;
                        objResp.vErrorMsg = "Success";
                    }
                    else
                    {
                        objResp.vErrorMsg = "Forget Password Failed";
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.WriteLog("Function Name : Fn_Forgot_Password", " " + "Error Msg : " + exp.Message.ToString(), new StackTrace(exp, true));
                objResp.vErrorMsg = exp.Message.ToString();
            }
            finally
            {
                Con.Close();
            }
            return objResp;                   
        }



    }
}