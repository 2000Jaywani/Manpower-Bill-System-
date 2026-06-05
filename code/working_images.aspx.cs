using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Drawing;
using System.Web;
using CrystalDecisions.Shared;
using System.Linq;
using System.Net.Mail;
using CrystalDecisions.CrystalReports.Engine;

public partial class working_images : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {

            ddl_client.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select client_name, client_code from pay_report_gst where comp_code='" + Session["comp_code"] + "' GROUP BY client_code ORDER BY client_code", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_client.DataSource = dt_item;
                    ddl_client.DataTextField = dt_item.Columns[0].ToString();
                    ddl_client.DataValueField = dt_item.Columns[1].ToString();
                    ddl_client.DataBind();

                }
                dt_item.Dispose();
                d.con.Close();

                ddl_client.Items.Insert(0, "Select");
                ddl_state.Items.Insert(0, "Select");
                ddl_unitcode.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
    }
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_client.SelectedValue != "Select")
        {

            d1.con1.Open();
            ddl_state.Items.Clear();
            try
            {
                MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter("SELECT distinct state FROM pay_designation_count where CLIENT_CODE = '" + ddl_client.SelectedValue + "' and state in (select state_name from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "')  ORDER BY STATE", d1.con1);
                DataSet DS = new DataSet();
                MySqlDataAdapter.Fill(DS);
                ddl_state.DataSource = DS;
                ddl_state.DataBind();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                ddl_state.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con1.Close();
            }


            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' AND state_name ='" + ddl_state.SelectedValue + "' and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_state.SelectedValue + "') ORDER BY UNIT_CODE", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_unitcode.DataSource = dt_item;
                    ddl_unitcode.DataTextField = dt_item.Columns[0].ToString();
                    ddl_unitcode.DataValueField = dt_item.Columns[1].ToString();
                    ddl_unitcode.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_unitcode.Items.Insert(0, "Select");
                ddl_unitcode.SelectedIndex = 0;
                ddl_state_SelectedIndexChanged(null, null);

            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }

            gv_wrk_details();
            // ddl_billtype_financecopy_Bind(ddl_client.SelectedValue);
        }
    }


    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddl_client.SelectedValue != "ALL")
        {
            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and pay_unit_master.state_name = '" + ddl_state.SelectedValue + "' and  pay_unit_master.UNIT_CODE  in ( select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE in(" + Session["REPORTING_EMP_SERIES"].ToString() + ") AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_state.SelectedValue + "')   ORDER BY pay_unit_master.state_name", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_unitcode.DataSource = dt_item;
                    ddl_unitcode.DataTextField = dt_item.Columns[0].ToString();
                    ddl_unitcode.DataValueField = dt_item.Columns[1].ToString();
                    ddl_unitcode.DataBind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_unitcode.Items.Insert(0, "Select");
                ddl_unitcode.SelectedIndex = 0;

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
    }


    protected void btn_Save_Click(object sender, EventArgs e)
    {
        string ID = "";

        ID = d.getsinglestring("select max(Id)+1 as 'ID' from pay_android_working_image;");

        string fileExt = System.IO.Path.GetExtension(wrk_img.FileName);
        string fname = null;
        //string working_img = wrk_img.ToString();
        //string abc = txt_wrk_date.Text.Replace("/", "_");

        if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".ZIP")
        {

            string fileName = Path.GetFileName(wrk_img.PostedFile.FileName);
            wrk_img.PostedFile.SaveAs(Server.MapPath("~/working_images/") + fileName);
            fname = ID+fileExt;
            File.Copy(Server.MapPath("~/working_images/") + fileName, Server.MapPath("~/working_images/") + fname, true);
            File.Delete(Server.MapPath("~/working_images/") + fileName);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Please Upload file... !!!');", true);
            return;
        }
        d.con1.Open();
        int work_img = d.operation("insert into pay_android_working_image (comp_code,unit_code,image_type,image_name,datecurrent)values('" + Session["comp_code"].ToString() + "','" + ddl_unitcode.SelectedValue + "','"+ ddl_phototype.SelectedItem.Text +"', '" + fname + "',str_to_date('" + txt_wrk_date.Text + "','%d/%m/%Y') )");

        if (work_img > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Added Successfully... !!!');", true);
        }
        gv_wrk_details();

        txt_clear();

    }
    public void gv_wrk_details()
    {

        try
        {
            gv_wrk_img.DataSource = null;
            gv_wrk_img.DataBind();
            d.con.Open();
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select pay_android_working_image.id,pay_client_master.client_name,pay_unit_master.state_name,pay_unit_master.unit_name,pay_android_working_image.image_type,pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner join pay_client_master on pay_android_working_image.comp_code= pay_client_master.comp_code  inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code  where pay_android_working_image.comp_code= '" + Session["comp_code"].ToString() + "' and pay_unit_master.unit_code='" + ddl_unitcode.SelectedValue + "' and pay_client_master.client_code='"+ddl_client.SelectedValue+"'", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_wrk_img.DataSource = ds;
            gv_wrk_img.DataBind();
            d.con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con.Close();


        }
    }
    protected void wrk_file1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select image_name from pay_android_working_image where Id = '" + id + "'  ");
        downloadfile(original_photo);
    }

    protected void downloadfile(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\working_images\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\working_images\\" + filename);
                Response.WriteFile(path2);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.End();
                Response.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Can not Found!!.');", true);
            }

        }
        catch (Exception ex) { throw ex; }


    }
    protected void gv_wrk_img_RowDataBound(object sender, GridViewRowEventArgs e)
    {
           for (int i = 0; i < e.Row.Cells.Count; i++)
         {
             if (e.Row.Cells[i].Text == "&nbsp;")
             {
                 e.Row.Cells[i].Text = "";
             }
          e.Row.Cells[1].Visible = false;

         }
         string imageUrl;

         if (e.Row.RowType == DataControlRowType.DataRow)
         {
             DataRowView dr = (DataRowView)e.Row.DataItem;

             if (dr["image_name"].ToString() != "")
             {
                 imageUrl = "~/working_images/" + dr["image_name"];
                 (e.Row.FindControl("image_name") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                 if (dr["image_name"].ToString().ToUpper().Contains(".PDF"))
                 {
                     imageUrl = "~/Images/pdf_format.jpg";
                     (e.Row.FindControl("image_name") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                 }
                 if (dr["image_name"].ToString().ToUpper().Contains(".ZIP"))
                 {
                     imageUrl = "~/Images/winzip.png";
                     (e.Row.FindControl("image_name") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                 }
             }
         }
         
        }
    protected void gv_wrk_img_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_wrk_img.UseAccessibleHeader = false;
            gv_wrk_img.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }


    protected void txt_clear()
    {
        ddl_client.SelectedValue = "Select";
        ddl_state.SelectedValue = "Select";
        ddl_unitcode.SelectedValue = "Select";
        ddl_phototype.SelectedValue = "Select";
        txt_wrk_date.Text = "";
    
    }
}
