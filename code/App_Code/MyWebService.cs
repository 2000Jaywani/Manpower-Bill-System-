
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for MyWebService
/// </summary>
[WebService(Namespace = "")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class MyWebService : System.Web.Services.WebService {

    DAL d = new DAL();
    public MyWebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld() {
        return "Hello World";
    }

    [WebMethod]
    public string abc() { 
    
        List<string> ss=new List<string>();
        ss.Add("AHS");
        ss.Add("FDR");
        ss.Add("PQR");
       string sd = JsonConvert.SerializeObject(ss) ;
        return sd;
    
    }

    [WebMethod]
    public string stateList()
    {

        DataTable userDetailsTable = new DataTable();

        userDetailsTable.Columns.Add(new DataColumn("STATE_NAME", typeof(String)));
        userDetailsTable.Columns.Add(new DataColumn("STATE_CODE", typeof(String)));

        try
        {

            //log.Info("Android - Inside GetStateList..");
            string query = "SELECT distinct STATE_NAME,STATE_CODE FROM pay_state_master ORDER BY STATE_NAME";
            MySqlCommand command = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    userDetailsTable.Rows.Add(reader["STATE_NAME"].ToString(), reader["STATE_CODE"].ToString());
                }
            }

            reader.Close();
            d.con.Close();
        }
        catch (Exception error_leave_details)
        {
            //log.Error(error_leave_details.Message);
            //log.Error("Line Number : " + new System.Diagnostics.StackTrace(error_leave_details, true).GetFrame(0).GetFileLineNumber());
        }
        finally
        {
            d.con.Close();
           // log.Error("Android - Finally GetStateList....");
        }
        string ss = JsonConvert.SerializeObject(userDetailsTable);
        return ss;
    
    
    
    
    }

    [WebMethod]
    public string HelloWorld1()
    {
        return "Rahul Kulkarni";
    }
    
}
