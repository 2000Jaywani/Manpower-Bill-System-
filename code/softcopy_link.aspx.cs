using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class softcopy_link : System.Web.UI.Page
{
    string zip_file_name = "";
    string client_name = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Action = Request.QueryString["A"];
            string Action1 = Request.QueryString["B"];

            if (Action == "" || Action == null || Action1 == "" || Action1 == null)
            {
                Leave.Visible = true;
                div_leave.Visible = true;
                Leave.Text = "Oops !!! Something Went Wrong. Please close the page.";
                return;
            }
            else
            {
                zip_file_name = Action;
                client_name = Action1;
                ViewState["zip_file_name"] = zip_file_name;
                ViewState["client_name"] = client_name;
                //Response.Clear();
                //Response.ContentType = "Application/pdf";
                //Response.AppendHeader("Content-Disposition", "attachment; filename=" + client_name.ToString().Replace(" ", "_") + "_ATTENDANCE.zip");
                //Response.TransmitFile(zip_file_name);
                //Response.End();
            }
        }
    }

    protected void btn_download_link_Click(object sender, EventArgs e)
    {
        try
        {
            string zip_file_name1 = ViewState["zip_file_name"].ToString();
            string client_name1 = ViewState["client_name"].ToString();
            Response.Clear();
            Response.ContentType = "Application/pdf";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + client_name1.ToString().Replace(" ", "_") + "_Supporting_Doc.zip");
            Response.TransmitFile(zip_file_name1);
            Response.End();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        
      
    }
}