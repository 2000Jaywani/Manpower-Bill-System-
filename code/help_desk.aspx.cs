using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using MySql.Data.MySqlClient;
using System.IO;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;

using System.Collections.Generic;
using System.Net.Mail;


public partial class help_desk : System.Web.UI.Page
{
    DAL d = new DAL();

    public string Pending_Employee = "0", Inprocess_Employee = "0", Pending_Employee_1 = "0", Inprocess_Employee_1 = "0" ;


    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Home.aspx");
        }
        if (!IsPostBack)
        {
            client_code();
            client_code2();
            client_code3();

            //menu1 
            Chk_Pending_Query();
            Chk_Inprocess_Employee();


            //menu2
            Chk_Pending_actn_query();
            Chk_Inprocess_actn_query();


            panel_link_help_desk1.Visible = true;
            panel_link_hdesk_actn2.Visible = true;


            //gridview data bing dropdownlist

            //gvd_hdesk_actn2.DataSource = GetData("select status from pay_help_desk");
            
            
            //gvd_hdesk_actn2.DataBind();

        }

    }

    protected void client_code()
    {
        ddl_client_name_hdesk.Items.Clear();
        ddl_billing_state.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);//AND client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "')


        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client_name_hdesk.DataSource = dt_item;
                ddl_client_name_hdesk.DataTextField = dt_item.Columns[0].ToString();
                ddl_client_name_hdesk.DataValueField = dt_item.Columns[1].ToString();
                ddl_client_name_hdesk.DataBind();


            }
            dt_item.Dispose();
            d.con.Close();
            ddl_client_name_hdesk.Items.Insert(0, "Select");
            ddl_client_name_hdesk.Items.Insert(1, "ALL");


        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

    //Menu1 module
    public void Chk_Pending_Query()
    {
        ViewState["Pending_Employee"] = 0;
       
        panel_link_help_desk1.Visible = true;

        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;

        if ( ddl_client_name_hdesk.SelectedValue != "Select" && ddl_client_name_hdesk.SelectedValue != "ALL"  && ddl_client_name_hdesk.SelectedValue != "")
        {
                                                   // DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date'
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='pending' and client_code='" + ddl_client_name_hdesk.SelectedValue + "'", d.con);
        }
        else 
        {
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='pending' ", d.con);
        }

        cmd_item.Fill(dt_item);

       
        gv_pending_employ_hdesk.DataSource = null;
        gv_pending_employ_hdesk.DataBind();
       

        Pending_Employee = "0";
        if (dt_item.Rows.Count > 0)
        {
            //ViewState["Pending_Employee"] = dt_item.Rows.Count.ToString();
            //Pending_Employee = ViewState["Pending_Employee"].ToString();

           lit_pendng_men1.Text = dt_item.Rows.Count.ToString();
            //lit_pendng_men1.Text = Pending_Employee;
            
            gv_pending_employ_hdesk.DataSource = dt_item;
            gv_pending_employ_hdesk.DataBind();
        }
        dt_item.Dispose();

    }
    
    public void Chk_Inprocess_Employee()
    {
        ViewState["Inprocess_Employee"] = 0;
       
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;
        panel_link_help_desk1.Visible = true;

        if (ddl_client_name_hdesk.SelectedValue != "ALL" && ddl_client_name_hdesk.SelectedValue != "Select")
        {
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='Inprocess' and client_code='" + ddl_client_name_hdesk.SelectedValue + "'", d.con);
        }
        else
        {
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='Inprocess' ", d.con);
        }
        cmd_item.Fill(dt_item);

        //Employee Inprocess
        gv_inprocess_employ_hdesk.DataSource = null;
        gv_inprocess_employ_hdesk.DataBind();
       
        Inprocess_Employee = "0";
        if (dt_item.Rows.Count > 0)
        {
           // ViewState["Inprocess_Employee"] = dt_item.Rows.Count.ToString();
           // Inprocess_Employee = ViewState["Inprocess_Employee"].ToString();

            lit_inpros_men2.Text = dt_item.Rows.Count.ToString();
           // lit_inpros_men2.Text = Inprocess_Employee;
           
            gv_inprocess_employ_hdesk.DataSource = dt_item;
            gv_inprocess_employ_hdesk.DataBind();

        }
        dt_item.Dispose();
      //  Literal2.Text = Inprocess_Employee;
      // Inprocess_Employee = ViewState["Inprocess_Employee"].ToString();
       
    }

    // Menu2 module 
    public void Chk_Pending_actn_query()
    {
        ViewState["Pending_Employee_1"] = 0;
        panel_link_hdesk_actn2.Visible = true;

        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;

        if (ddl_hdesk_actn.SelectedValue != "Select" && ddl_hdesk_actn.SelectedValue != "")
        {
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='pending' and client_code='" + ddl_hdesk_actn.SelectedValue + "'", d.con);
        }
        else
        {
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='pending' ", d.con);
        }
        cmd_item.Fill(dt_item);


        gv_pending_hdesk_actn.DataSource = null;
        gv_pending_hdesk_actn.DataBind();


        Pending_Employee_1 = "0";
        if (dt_item.Rows.Count > 0)
        {
            //ViewState["Pending_Employee_1"] = dt_item.Rows.Count.ToString();
            //Pending_Employee_1 = ViewState["Pending_Employee_1"].ToString();
       
           lit_pendng_quer1.Text = dt_item.Rows.Count.ToString();
            
            gv_pending_hdesk_actn.DataSource = dt_item;
            gv_pending_hdesk_actn.DataBind();
        }
        dt_item.Dispose();

       

    }

    public void Chk_Inprocess_actn_query()
    {
        ViewState["Inprocess_Employee_1"] = 0;

        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;
       
        panel_link_hdesk_actn2.Visible = true;

        if (ddl_hdesk_actn.SelectedValue != "Select" && ddl_hdesk_actn.SelectedValue != "") 
        {
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='Inprocess' and client_code='" + ddl_hdesk_actn.SelectedValue + "'", d.con);
        }
        else 
        {
            cmd_item = new MySqlDataAdapter("select id,client_name,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',query_head,remark,status,description from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='Inprocess' ", d.con);
        }
        cmd_item.Fill(dt_item);

        gv_inprocess_hdesk_actn.DataSource = null;
        gv_inprocess_hdesk_actn.DataBind();

        Inprocess_Employee_1 = "0";
        if (dt_item.Rows.Count > 0)
        {
            //ViewState["Inprocess_Employee_1"] = dt_item.Rows.Count.ToString();
            //Inprocess_Employee_1 = ViewState["Inprocess_Employee_1"].ToString();
           
            lit_inpros_query2.Text = dt_item.Rows.Count.ToString();

            gv_inprocess_hdesk_actn.DataSource = dt_item;
            gv_inprocess_hdesk_actn.DataBind();

        }
       dt_item.Dispose();
        //Inprocess_Employee_1 = ViewState["Inprocess_Employee_1"].ToString();


    }

   
    protected void client_code2()
    {
        ddl_hdesk_actn.Items.Clear();
        ddl_state_hdesk_actn1.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select client_name, client_code from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='Pending' group by client_code order by client_code ", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_hdesk_actn.DataSource = dt_item;
                ddl_hdesk_actn.DataTextField = dt_item.Columns[0].ToString();
                ddl_hdesk_actn.DataValueField = dt_item.Columns[1].ToString();
                ddl_hdesk_actn.DataBind();

            }
            dt_item.Dispose();
            d.con.Close();
            ddl_hdesk_actn.Items.Insert(0, "Select");
            //ddl_hdesk_actn.Items.Insert(1, "ALL");


        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

        text_clear_actn2();
    }

    protected void text_clear_actn2()
    {
        ddl_hdesk_actn.SelectedValue = "Select";

    }

    protected void state_name2()
    {
        hidtab.Value = "1";
        //ddl_hdesk_actn.Items.Clear();
        //ddl_state_hdesk_actn1.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        // MySqlDataAdapter cmd_item = new MySqlDataAdapter("select  distinct(state) from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_name='" + ddl_hdesk_actn.SelectedValue + "' and status='pending' order by state", d.con);

        // MySqlDataAdapter cmd_item = new MySqlDataAdapter("select state from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_hdesk_actn.SelectedValue + "' and status='pending' group by client_code,state order by state", d.con);

        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select  distinct(state) from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_hdesk_actn.SelectedValue + "' and status='Pending' group by client_code,state order by state", d.con);


        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_state_hdesk_actn1.DataSource = dt_item;
                ddl_state_hdesk_actn1.DataTextField = dt_item.Columns[0].ToString();
                ddl_state_hdesk_actn1.DataValueField = dt_item.Columns[0].ToString();
                ddl_state_hdesk_actn1.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_state_hdesk_actn1.Items.Insert(0, "Select");
            //ddl_state_hdesk_actn1.Items.Insert(1, "ALL");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }


    }

    protected void branch_name2()
    {
        hidtab.Value = "1";

        //ddl_hdesk_unitname_actn1.Items.Clear();
        //ddl_state_hdesk_actn1.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();

        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(unit_name), unit_code  from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_hdesk_actn.SelectedValue + " '    and state='" + ddl_state_hdesk_actn1.Text + "' and status='Pending'  group by  client_code, state,unit_code order by unit_name", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_hdesk_unitname_actn1.DataSource = dt_item;
                ddl_hdesk_unitname_actn1.DataTextField = dt_item.Columns[0].ToString();
                ddl_hdesk_unitname_actn1.DataValueField = dt_item.Columns[0].ToString();
                ddl_hdesk_unitname_actn1.DataBind();

            }
            dt_item.Dispose();
            d.con.Close();
            ddl_hdesk_unitname_actn1.Items.Insert(0, "Select");
            // ddl_hdesk_unitname_actn1.Items.Insert(1, "ALL");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }

    protected void query_head2()
    {

        hidtab.Value = "1";
        //ddl_hdesk_unitname_actn1.Items.Clear();
        //ddl_state_hdesk_actn1.Items.Clear();
        string where_Login1 = "";

        if (ddl_hdesk_actn.SelectedValue != "Select" )
        {
            where_Login1 = "and client_code='" + ddl_hdesk_actn.SelectedValue + "'";

            if (ddl_state_hdesk_actn1.SelectedValue != "Select" && ddl_state_hdesk_actn1.SelectedValue != "ALL")
            {
                where_Login1 = "and client_code='" + ddl_hdesk_actn.SelectedValue + "' and state='" + ddl_state_hdesk_actn1.SelectedValue + "'";

                if (ddl_hdesk_unitname_actn1.SelectedValue != "Select" && ddl_hdesk_unitname_actn1.SelectedValue != "ALL" && ddl_hdesk_unitname_actn1.SelectedValue != "")
                {
                    where_Login1 = "and client_code='" + ddl_hdesk_actn.SelectedValue + "' and state='" + ddl_state_hdesk_actn1.SelectedValue + "' and unit_name='" + ddl_hdesk_unitname_actn1.SelectedValue + "'";
                }
            }
        }


        System.Data.DataTable dt_item = new System.Data.DataTable();

        //MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(unit_name), unit_code  from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_hdesk_actn.SelectedValue + " '    and state='" + ddl_state_hdesk_actn1.Text + "' and status='pending'  group by  client_code, state,unit_code order by unit_name", d.con);

        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select query_head from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' " + where_Login1 + " and status='Pending'  group by  client_code,state, unit_code order by query_head", d.con);
        d.con.Open();
        try
        {

            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_qhead_actn.DataSource = dt_item;
                ddl_qhead_actn.DataTextField = dt_item.Columns[0].ToString();
                ddl_qhead_actn.DataValueField = dt_item.Columns[0].ToString();
                ddl_qhead_actn.DataBind();

            }
            dt_item.Dispose();
            d.con.Close();
            ddl_qhead_actn.Items.Insert(0, "Select");

        }

        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }


    }

    protected void query_date2()
    {
        //hidtab.Value = "1";

        ////ddl_hdesk_unitname_actn1.Items.Clear();
        ////ddl_state_hdesk_actn1.Items.Clear();
        //System.Data.DataTable dt_item = new System.Data.DataTable();

        //MySqlDataAdapter cmd_item = new MySqlDataAdapter("select query_head from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and query_head='" + ddl_qhead_actn.SelectedValue + " ' and status='pending' order by query_head", d.con);

        //d.con.Open();
        //try
        //{
        //    cmd_item.Fill(dt_item);
        //    if (dt_item.Rows.Count > 0)
        //    {
        //        ddl_hdesk_unitname_actn1.DataSource = dt_item;
        //        ddl_hdesk_unitname_actn1.DataTextField = dt_item.Columns[0].ToString();
        //        ddl_hdesk_unitname_actn1.DataValueField = dt_item.Columns[0].ToString();
        //        ddl_hdesk_unitname_actn1.DataBind();

        //    }
        //    dt_item.Dispose();
        //    d.con.Close();
        //    ddl_hdesk_unitname_actn1.Items.Insert(0, "Select");
        //    // ddl_hdesk_unitname_actn1.Items.Insert(1, "ALL");

        //}
        //catch (Exception ex) { throw ex; }
        //finally
        //{
        //    d.con.Close();
        //}




    }

    protected void btn_save_hdesk_Click(object sender, EventArgs e)
    {

        //string file_name = FileUpload.FileName.ToString();
        hidtab.Value = "0";
        upload_attachment();
        int result = 0;
        try
        {
            //result = d.operation("insert into pay_help_desk(comp_code,client_code,client_name,state,unit_name,query_heard,query_date,description,query_attachment) values('" + Session["comp_code"].ToString() + "','" + ddl_client_name_hdesk.SelectedValue + "','" + ddl_client_name_hdesk.SelectedItem.Text + "','" + ddl_billing_state.SelectedValue + "','" + ddl_unitcode.SelectedValue +  "','"  + ddl_query_heard.SelectedValue.Trim() + "','" + txt_hdesk_date.Text.Trim() + "','" + txt_description_hdesk.Text + "','" + fname + "')");
            //result = d.operation("insert into pay_help_desk(comp_code,client_code,client_name,state,unit_code,unit_name,query_head,query_date ,description,query_attachment,upload_by,upload_date) values('" + Session["comp_code"].ToString() + "','" + ddl_client_name_hdesk.SelectedValue + "','" + ddl_client_name_hdesk.SelectedItem.Text + "','" + ddl_billing_state.SelectedValue + "','" + ddl_unitcode.SelectedValue + "','" + ddl_unitcode.SelectedItem.Text + "','" + ddl_query_head.SelectedValue + "',str_to_date('" + txt_hdesk_date.Text + "','%d/%m/%Y'),'" + txt_description_hdesk.Text + "','" + fname + "','" + Session["login_id"].ToString() + "', now())");
            result = d.operation("insert into pay_help_desk(comp_code,client_code,client_name,state,unit_code,unit_name,query_head,query_date,description,query_attachment,upload_by,upload_date) values('" + Session["comp_code"].ToString() + "','" + ddl_client_name_hdesk.SelectedValue + "','" + ddl_client_name_hdesk.SelectedItem.Text + "','" + ddl_billing_state.SelectedValue + "','" + ddl_unitcode.SelectedValue + "','" + ddl_unitcode.SelectedItem.Text + "','" + ddl_query_head.SelectedValue + "',str_to_date('" + txt_hdesk_date.Text + "','%d/%m/%Y'),'" + txt_description_hdesk.Text + "','" + fname + "','" + Session["login_id"].ToString() + "', now())");
            
            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Record Inserted Succsefully !!!!!')", true);
                gv_help_bind();
                text_clear();
                return;


               
            }
            //gv_help_bind();


            else if (ddl_client_name_hdesk.SelectedValue != "")
            {
                MySqlCommand cmd_1 = new MySqlCommand("select * from  pay_help_desk where comp_code = '" + Session["comp_code"] + "' AND client_name = '" + ddl_client_name_hdesk.SelectedValue + "' AND unit_name = '" + ddl_unitcode.SelectedValue + "' AND query_head = '" + ddl_query_head.SelectedValue + "'", d.con);

                MySqlDataAdapter cmd_item = new MySqlDataAdapter(cmd_1);
                DataSet ds1 = new DataSet();
                cmd_item.Fill(ds1);
                int i = ds1.Tables[0].Rows.Count;
                if (i > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Same Query is Open and branch... !!!');", true);
                    return;
                }
            }



        }
        catch (Exception)
        { throw; }

    }
    public string fname = "";
    protected void upload_attachment()
    {
        string fileExt = System.IO.Path.GetExtension(fileupload_hdesk.PostedFile.FileName);
        // String savePath = @"E:\$JAY_CODERS$\live_code_11_07_2022\code\manual_invoicefile";
        //string abc = txt_manual_date_other.Text.Replace("/", "_");

        Random r = new Random();
        int num = r.Next();
     
        DateTime now = DateTime.Now;
        string date = now.GetDateTimeFormats('d')[0].Replace("/", "_");
        string time = now.GetDateTimeFormats('t')[0].Replace(":", "_");

        string id = d.getsinglestring("select MAX(id)+1 from pay_help_desk");

        //if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".ZIP")
       
        if(fileExt.ToUpper() == ".XLS" || fileExt.ToUpper() == ".XLSX" || fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt.ToUpper() == ".PDF" || fileExt.ToUpper() == ".JPEG" || fileExt.ToUpper() == ".ZIP" || fileExt.ToUpper() == ".jpg" || fileExt.ToUpper() == ".png" || fileExt.ToUpper() == ".pdf" || fileExt.ToUpper() == ".jpeg" || fileExt.ToUpper() == ".zip" || fileExt.ToUpper() == ".xls" || fileExt.ToUpper() == ".xlsx")
          
        {
            string fileName = Path.GetFileName(fileupload_hdesk.PostedFile.FileName).ToString();
            int fileSize = fileupload_hdesk.PostedFile.ContentLength;
            //manual_invoice_copy_file.PostedFile.SaveAs(Server.MapPath("~/help_desk_file/") + fileName);
            //fname = num + fileExt;
            fname = ddl_client_name_hdesk.SelectedValue + "_file_" + id + "_" + fileExt;
            fileupload_hdesk.PostedFile.SaveAs(Server.MapPath("~/help_desk_file/" + fileName));
            File.Copy(Server.MapPath("~/help_desk_file/") + fileName, Server.MapPath("~/help_desk_file/") + fname, true);
            File.Delete(Server.MapPath("~/help_desk_file/") + fileName);

        }

    }
    protected void ddl_client_name_hdesk_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "0";


        Chk_Pending_Query();
        Chk_Inprocess_Employee();


        if (ddl_client_name_hdesk.SelectedValue != "Select")
        {
            //State
            ddl_billing_state.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddl_client_name_hdesk.SelectedValue == "DHFL" || ddl_client_name_hdesk.SelectedValue == "BAGIC")
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT( STATE_NAME ) FROM  pay_unit_master  INNER JOIN  pay_zone_master  ON  pay_unit_master . comp_code  =  pay_zone_master . comp_code  AND  pay_unit_master . client_code  =  pay_zone_master . client_code  WHERE pay_zone_master. comp_code  = '" + Session["comp_code"].ToString() + "' AND pay_zone_master. client_code  = '" + ddl_client_name_hdesk.SelectedValue + "' AND pay_zone_master. type  = 'region' ORDER BY 1", d.con);
            }
            else
            {
                cmd_item = new MySqlDataAdapter("SELECT DISTINCT ( STATE_NAME ) FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"].ToString() + "' AND  client_code  = '" + ddl_client_name_hdesk.SelectedValue + "' ORDER BY 1", d.con);
            }
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_billing_state.DataSource = dt_item;
                    ddl_billing_state.DataTextField = dt_item.Columns[0].ToString();
                    ddl_billing_state.DataValueField = dt_item.Columns[0].ToString();
                    ddl_billing_state.DataBind();
                    gv_help_bind();
                }
                dt_item.Dispose();
                d.con.Close();
                ddl_billing_state.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
    }
    protected void ddl_billing_state_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddl_billing_state.SelectedValue != "Select")
        {
            ddl_unitcode.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;
            if (ddl_client_name_hdesk.SelectedValue == "DHFL" || (ddl_client_name_hdesk.SelectedValue == "BAGIC" && ddl_billing_state.SelectedValue == "Maharashtra"))
            {
                if (ddl_billing_state.SelectedValue != "ALL")
                {
                    cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name_hdesk.SelectedValue + "' and state_name='" + ddl_billing_state.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);
                }
                else
                {
                    //cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' ORDER BY 1", d.con);//and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_billing_state.SelectedValue + "')
                    cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name_hdesk.SelectedValue + "' AND branch_status = 0  ORDER BY 1", d.con);
                }
            }
            else
            {
                if (ddl_billing_state.SelectedValue != "ALL")
                {
                    cmd_item = new MySqlDataAdapter("Select UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_name_hdesk.SelectedValue + "' and state_name='" + ddl_billing_state.SelectedValue + "' AND pay_unit_master.branch_status = 0  ORDER BY 1", d.con);
                }
                else
                {
                    //cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' ORDER BY 1", d.con);//and UNIT_CODE in(select UNIT_CODE from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "' AND client_code='" + ddl_client.SelectedValue + "' AND state_name='" + ddl_billing_state.SelectedValue + "')
                    cmd_item = new MySqlDataAdapter("SELECT UNIT_NAME,  unit_code  FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"] + "' AND  client_code  = '" + ddl_client_name_hdesk.SelectedValue + "' ORDER BY 1", d.con);
                }
            }
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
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
                ddl_unitcode.Items.Insert(0, "ALL");



            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }
        }
    }

    protected void text_clear()
    {
        ddl_client_name_hdesk.SelectedValue = "Select";
        ddl_billing_state.SelectedValue = "Select";
        ddl_unitcode.SelectedValue = "ALL";
        ddl_query_head.SelectedValue = "";
        txt_hdesk_date.Text = "";
        txt_description_hdesk.Text = "";

    }

    protected void gv_help_bind()
    {
        hidtab.Value = "0";

        try
        {

            d.con1.Close();
            d.con1.Open();

            DataSet ds1 = new DataSet();
            MySqlDataAdapter adp2 = null;
            adp2 = new MySqlDataAdapter("select id,comp_code,client_code,client_name,state,unit_code ,unit_name,query_head,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',description,query_attachment, status,remark from pay_help_desk where  comp_code='" + Session["comp_code"].ToString() + "' and  client_code = '" + ddl_client_name_hdesk.SelectedValue + "' ", d.con1);

            adp2.SelectCommand.CommandTimeout = 200;
            adp2.Fill(ds1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                grid_help_desk.DataSource = ds1.Tables[0];
                grid_help_desk.DataBind();
                div_gdv_desk_1.Visible = true;
            }
            else
            {
                grid_help_desk.DataSource = null;
                grid_help_desk.DataBind();
                div_gdv_desk_1.Visible = false;
            }

        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void grid_help_desk_PreRender(object sender, EventArgs e)
    {
        try
        {
            grid_help_desk.UseAccessibleHeader = false;
            grid_help_desk.HeaderRow.TableSection = TableRowSection.TableHeader;
            panel_hdesk.Visible = grid_help_desk.Rows.Count > 0;
        }
          // e.grid_help_desk.Cells[1].Visible = false;
       

        catch { }

    }

    protected void btn_fname_Click(object sender, EventArgs e)
    {
        try
        {
            string path_view1 = (sender as LinkButton).CommandArgument;

            Response.ContentType = "Application/pdf/jpg/jpeg/png/zip";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path_view1));
            Response.Redirect(path_view1);
            Response.End();

        }

        catch { }
    }


    protected void ddl_hdesk_actn_SelectedIndexChanged(object sender, EventArgs e)
    {
        state_name2();
        gvd_help_actn_bind();

        Chk_Pending_actn_query();
        Chk_Inprocess_actn_query();

      //ddl_hdesk_actn.Items.Add(new ListItem("Select", "0", true));




    }

    protected void btn_update_antn_Click(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        try
        {
            
            foreach (GridViewRow row in gvd_hdesk_actn2.Rows)
            {
                string close_filename = "";
                string id = "";
                var checkbox = row.FindControl("chk_hdesk_actn_1") as System.Web.UI.WebControls.CheckBox;
                id = row.Cells[2].Text;
                DropDownList status = row.Cells[10].FindControl("ddl_hdesk_actn_status1") as DropDownList;
                TextBox action_remark_txt = row.Cells[11].FindControl("txt_remark_hdesk_actn1") as TextBox;
                FileUpload file_close_upload = row.Cells[12].FindControl("close_by_file1") as FileUpload;
               // close_upload_file(file_close_upload,id);
                if (checkbox.Checked == true)
                {
                    try
                    {
                        //  string new_file_name = "";

                        if (file_close_upload.HasFile)
                        {
                            string fileExt = System.IO.Path.GetExtension(file_close_upload.FileName);
                            if (fileExt.ToUpper() == ".JPG" || fileExt.ToUpper() == ".PNG" || fileExt == ".PDF" || fileExt.ToUpper() == ".JPEG")
                            {
                                string fileName = Path.GetFileName(file_close_upload.PostedFile.FileName);
                                file_close_upload.PostedFile.SaveAs(Server.MapPath("~/help_desk_file/") + fileName);
                                close_filename = ddl_hdesk_actn.SelectedValue + "_Closeby_" + id + "_" + fileExt;
                                File.Copy(Server.MapPath("~/help_desk_file/") + fileName, Server.MapPath("~/help_desk_file/") + close_filename, true);
                                File.Delete(Server.MapPath("~/help_desk_file/") + fileName);
                            }
                        }
                    }
                    catch  { }
                    try
                    {
                        if (status.SelectedValue != "Select" && action_remark_txt.Text != "" )
                        {
                            int i = 0;
                            //i = d.operation("update pay_help_desk SET status ='" + status.SelectedValue + "' , remark='" + action_remark_txt.Text + "', close_attachment='" + close_filename + "'    where id='" + id + "'");
                           // i = d.operation("update pay_help_desk SET status ='" + status.SelectedValue + "' , remark='" + action_remark_txt.Text + "', close_attachment='" + close_filename + "'    where id='" + id + "'");


                            //i = d.operation("update pay_help_desk SET status ='" + status.SelectedValue + "' ,remark=IF(remark='','" + action_remark_txt + "',CONCAT(remark,', ''" + action_remark_txt + "')),  close_attachment='" + close_filename + "'    where id='" + id + "'");

                            //i = d.operation("update pay_help_desk SET status ='" + status.SelectedValue + "' ,  remark=IF(remark='','" + action_remark_txt + "',CONCAT(remark,', ''" + action_remark_txt + "')), close_attachment='" + close_filename + "'    where id='" + id + "'");
       
                            i = d.operation("update pay_help_desk SET status ='" + status.SelectedValue + "' ,  remark=CONCAT(IFNULL(remark, '' ), '" + action_remark_txt.Text + "'  ), close_attachment='" + close_filename + "'    where id='" + id + "'");

                            //i = d.operation("update pay_help_desk SET status ='" + status.SelectedValue + "' ,  remark=CONCAT(remark, ',' , 'remark' ), '" + action_remark_txt.Text + "'  , close_attachment='" + close_filename + "'    where id='" + id + "'");
                                                                                                             // CONCAT(pay_pro_master.emp_name, '-', 'Reliever')
                            
                            
                            if (i > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Updated Data successfully!!');", true);
                                  return;
                            }
                        
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }

                }

            }


        }
        catch (Exception)
        {

            throw;
        }

    }
    protected void ddl_state_hdesk_actn1_SelectedIndexChanged(object sender, EventArgs e)
    {
        branch_name2();
    }
    protected void ddl_hdesk_unitname_actn1_SelectedIndexChanged(object sender, EventArgs e)
    {
        query_head2();
    }
    protected void ddl_qhead_actn_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    protected void gvd_hdesk_actn2_PreRender(object sender, EventArgs e)
    {
        query_date2();

        try
        {
            gvd_hdesk_actn2.UseAccessibleHeader = false;
            gvd_hdesk_actn2.HeaderRow.TableSection = TableRowSection.TableHeader;
            pnl_gvd_actn2.Visible = gvd_hdesk_actn2.Rows.Count > 0;
        }
        catch { }


    }

    protected void gvd_help_actn_bind()
    {

        hidtab.Value = "1";

        try
        {

            d.con1.Close();
            d.con1.Open();

            DataSet ds1 = new DataSet();
            MySqlDataAdapter adp2 = null;
            //adp2 = new MySqlDataAdapter("select id,comp_code,client_code,client_name,state,unit_code ,unit_name,query_head,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',description,query_attachment, remark,status from pay_help_desk where  comp_code='" + Session["comp_code"].ToString() + "' and  client_code = '" + ddl_hdesk_actn.SelectedValue + "' ", d.con1);

            adp2 = new MySqlDataAdapter("select id,comp_code,client_code,client_name,state,unit_code ,unit_name,query_head,DATE_FORMAT(query_date, '%d/%m/%Y') AS 'query_date',description,query_attachment,remark,status,close_attachment from pay_help_desk where  comp_code='" + Session["comp_code"].ToString() + "' and  client_code = '" + ddl_hdesk_actn.SelectedValue + "' ", d.con1);

            adp2.SelectCommand.CommandTimeout = 200;
            adp2.Fill(ds1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                gvd_hdesk_actn2.DataSource = ds1.Tables[0];
                gvd_hdesk_actn2.DataBind();

                div_gdv_hdesk_Actn_2.Visible = true;
            }
            else
            {
                gvd_hdesk_actn2.DataSource = null;
                gvd_hdesk_actn2.DataBind();
                div_gdv_hdesk_Actn_2.Visible = false;
            }

        }
        catch (Exception)
        {
            throw;
        }
    }

    protected void gvd_hdesk_actn2_SelectedIndexChanged(object sender, EventArgs e)
    {
        //query_date2();
        hidtab.Value = "1";
        try
        {
            btn_update_antn.Text = "UPDATE";
            d.con.Open();


            string id = gvd_hdesk_actn2.SelectedRow.Cells[1].Text;
            MySqlCommand cimd = new MySqlCommand("select client_name,state,unit_name,query_head,query_date,description,remark,upload_date,status,close_attachment from pay_help_desk where client_code='" + id + "'", d.con);

            MySqlDataReader btn_up_1 = cimd.ExecuteReader();
            if (btn_up_1.Read())
            {
                //txt_remark_actn.Text = btn_up_1.GetValue(0).ToString();
                // txt_date_actn1.Text = btn_up_1.GetValue(1).ToString();
                //ddl_status_actn.SelectedValue = btn_up_1.GetValue(2).ToString();
            }
            btn_up_1.Dispose();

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
    protected void gvd_hdesk_actn2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.textDecoration='underline';";
        //    e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
        //    e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvd_hdesk_actn2, "Select$" + e.Row.RowIndex);

        //}

        e.Row.Cells[2].Visible = false;

    }
    protected void ddl_hdesk_actn_status1_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        foreach (GridViewRow row in gvd_hdesk_actn2.Rows)
        {

            string id = row.Cells[2].Text;

            DropDownList ddl_status = row.FindControl("ddl_hdesk_actn_status1") as DropDownList;
            FileUpload fileUpload = (FileUpload)gvd_hdesk_actn2.Rows[row.RowIndex].FindControl("close_by_file1");
            if (ddl_status.SelectedValue == "Close")
            {
                fileUpload.Visible = true;
            }
            else
            {
                fileUpload.Visible = false;
            }

        }
    }
    protected void lnk_hdesk_download_Command(object sender, CommandEventArgs e)
    {
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        GridViewRow grd_report_2 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grd_report_2.Cells[1].Text;

        string original_photo = d.getsinglestring("select query_attachment from pay_help_desk where id='" + id + "'");

        if (original_photo != "")
        {
            downloadfile2(original_photo);
        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File not found !!!')", true);
        }


    }


    protected void btn_download_Click(object sender, EventArgs e)
    {
        try
        {
            string path_view1 = (sender as LinkButton).CommandArgument;
            downloadfile2(path_view1);
        }

        catch { }
    }

    protected void downloadfile2(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\help_desk_file\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\help_desk_file\\" + filename);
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


    protected void close_upload_file(FileUpload file_upload_close, string id)
    {
    }

    protected void btn_report_help_desk_Click(object sender, EventArgs e)
    {

        try
        {
      
            string query_where = "";

            if (ddl_querytype_report.SelectedValue == "pending")
            {
                query_where = " and status='pending'";
            }
            else if (ddl_querytype_report.SelectedValue == "Inprocess")
            {
                query_where = " and status='Inprocess'";
            }
            else if (ddl_querytype_report.SelectedValue == "Close")
            {
                query_where = " and status='Close'";
            }
            
            
            string query_status = "";
            if (ddl_clinetname_report.SelectedValue != "Select" && ddl_clinetname_report.SelectedValue != "ALL" && ddl_clinetname_report.SelectedValue != "Inprocess" && ddl_clinetname_report.SelectedValue != "Close" && ddl_clinetname_report.SelectedValue != "pending")
          
            {
                query_status = "and client_code='" + ddl_clinetname_report.SelectedValue + "'";

                if (ddl_state_report.SelectedValue != "Select" && ddl_state_report.SelectedValue != "ALL")
                {
                    query_status = "and client_code='" + ddl_clinetname_report.SelectedValue + "' and state='" + ddl_state_report.SelectedValue + "'";

                    if (ddl_branchname_report.SelectedValue != "Select" && ddl_branchname_report.SelectedValue != "ALL")
                    {
                        query_status = "and client_code='" + ddl_clinetname_report.SelectedValue + "' and state='" + ddl_state_report.SelectedValue + "' and unit_name='" + ddl_branchname_report.SelectedValue + "'";

                        if (ddl_querytype_report.SelectedValue != "Select" && ddl_querytype_report.SelectedValue != "ALL")
                        {
                            query_status = "and client_code='" + ddl_clinetname_report.SelectedValue + "' and state='" + ddl_state_report.SelectedValue + "' and unit_name='" + ddl_branchname_report.SelectedValue + "' and  status='" + ddl_querytype_report.SelectedValue + "'    ";
                        }

                    }
                }
            }
            
                                                                                                 //DATE_FORMAT(NOW(), '%d-%m-%Y') AS 'DATE'         
            MySqlCommand cmd = new MySqlCommand("select id,client_name,state,unit_name,query_head, DATE_FORMAT(NOW(), '%d-%m-%Y') AS 'query_date' ,description,   DATE_FORMAT(NOW(), '%d-%m-%Y') AS 'upload_date',query_attachment,status,remark,close_attachment from pay_help_desk where  comp_code='" + Session["comp_code"].ToString() + "'  " + query_status + "" + query_where + "", d.con);

          //MySqlCommand cmd = new MySqlCommand("select id,client_name,state,unit_name,query_head, DATE_FORMAT(NOW(), '%d-%m-%Y') AS 'query_date' ,description,   DATE_FORMAT(NOW(), '%d-%m-%Y') AS 'upload_date',query_attachment,status,remark,close_attachment from pay_help_desk where  comp_code='" + Session["comp_code"].ToString() + "'  " + query_status + " and status='Close' OR status ='Inprocess' ", d.con);


         // MySqlCommand cmd = new MySqlCommand("select id,client_name,state,unit_name,query_head,query_date,description,upload_date,query_attachment,status,remark,close_attachment from pay_help_desk where  comp_code='" + Session["comp_code"].ToString() + "'  AND client_code='" + ddl_clinetname_report.SelectedValue + "' and state='" + ddl_state_report.SelectedValue + "' and unit_name='" + ddl_branchname_report.SelectedValue + "'  " + query_status + "", d.con);
            cmd.CommandTimeout = 200;
            MySqlDataAdapter dscmd = new MySqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            dscmd.Fill(ds);
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=REPORT_HELP_DESKs.xls");
            Response.Charset = "";
            //Response.ContentType = "application/vnd.ms-excel";
            Response.ContentType = "application/excel";
            Repeater Repeater1 = new Repeater();
            Repeater1.DataSource = ds;
            Repeater1.HeaderTemplate = new MyTemplate_report(ListItemType.Header, ds);
            Repeater1.ItemTemplate = new MyTemplate_report(ListItemType.Item, ds);
            Repeater1.FooterTemplate = new MyTemplate_report(ListItemType.Footer, ds);
            Repeater1.DataBind();
            System.IO.StringWriter stringWrite = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
            Repeater1.RenderControl(htmlWrite);
            string style = @"<style> .textmode { } </style>";
            Response.Write(style);
            Response.Output.Write(stringWrite.ToString());
            Response.Flush();
            Response.End();
        }
        catch { }

    }

    // Manual Payment Format Excle
    public class MyTemplate_report : ITemplate
    {
        ListItemType type;
        LiteralControl lc;
        DataSet ds1;
        static int counter;

        public MyTemplate_report(ListItemType type, DataSet ds1)
        {
            this.type = type;
            this.ds1 = ds1;
            counter = 0;
        }

        public void InstantiateIn(Control container)
        {

            switch (type)
            {


                case ListItemType.Header:
               
                    lc = new LiteralControl("<table border=2><tr><th bgcolor=yellow colspan=10 align=center> REPORT HELP DESK EXCEL-SHEET </th></tr><table border=1><tr><th>SR. NO.</th><th>CLIENT NAME</th><th>STATE</th><th>BRANCH NAME</th><th>QUERY HEAD</th><th>QUERY DATE</th><th>DESCRIPTION </th><th>UPLOAD DATE</th> <th>STATUS</th>  <th>REMARK</th> </tr>");

                    break;
                case ListItemType.Item:

                    lc = new LiteralControl("<tr><td>" + (counter + 1) + "</td> <td>" + ds1.Tables[0].Rows[counter]["client_name"] + " </td> <td>" + ds1.Tables[0].Rows[counter]["state"] + " </td><td>" + ds1.Tables[0].Rows[counter]["unit_name"] + " </td> <td>" + ds1.Tables[0].Rows[counter]["query_head"] + " </td>    <td>" + ds1.Tables[0].Rows[counter]["query_date"] + " </td>   <td>" + ds1.Tables[0].Rows[counter]["description"] + " </td><td>" + ds1.Tables[0].Rows[counter]["upload_date"] + " </td>    <td>" + ds1.Tables[0].Rows[counter]["status"] + " </td>  <td>" + ds1.Tables[0].Rows[counter]["remark"] + " </td></tr>");

                    counter++;
                    break;
                case ListItemType.Footer:
                    lc = new LiteralControl("</table>");
                    counter = 0;
                    break;
            }
            container.Controls.Add(lc);
        }


    }

    //bind clientname,state,branch REPORT MENU-3

    protected void client_code3()
    {

       // hidtab.Value = "2";
        ddl_clinetname_report.Items.Clear();
        ddl_state_report.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select client_name, client_code from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "' and status='Pending' group by client_code order by client_code ", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_clinetname_report.DataSource = dt_item;
                ddl_clinetname_report.DataTextField = dt_item.Columns[0].ToString();
                ddl_clinetname_report.DataValueField = dt_item.Columns[1].ToString();
                ddl_clinetname_report.DataBind();


            }
            dt_item.Dispose();
            d.con.Close();
            ddl_clinetname_report.Items.Insert(0, "Select");
            ddl_clinetname_report.Items.Insert(1, "ALL"); 

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

        text_clear_actn2();
    }

    protected void state_name3()
    {
       hidtab.Value = "2";
      
        System.Data.DataTable dt_item = new System.Data.DataTable();
        // MySqlDataAdapter cmd_item = new MySqlDataAdapter("select  distinct(state) from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_name='" + ddl_hdesk_actn.SelectedValue + "' and status='pending' order by state", d.con);

        // MySqlDataAdapter cmd_item = new MySqlDataAdapter("select state from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_hdesk_actn.SelectedValue + "' and status='pending' group by client_code,state order by state", d.con);

        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select  distinct(state) from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_clinetname_report.SelectedValue + "' and status='Pending' group by client_code,state order by state", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_state_report.DataSource = dt_item;
                ddl_state_report.DataTextField = dt_item.Columns[0].ToString();
                ddl_state_report.DataValueField = dt_item.Columns[0].ToString();
                ddl_state_report.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_state_report.Items.Insert(0, "Select");
            ddl_state_report.Items.Insert(1, "ALL");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }


    }

    protected void branch_name3()
    {
        //hidtab.Value = "2";

        System.Data.DataTable dt_item = new System.Data.DataTable();

        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct(unit_name), unit_code  from pay_help_desk where comp_code='" + Session["comp_code"].ToString() + "'and client_code='" + ddl_clinetname_report.SelectedValue + " '    and state='" + ddl_state_report.Text + "' and status='Pending'  group by  client_code, state,unit_code order by unit_name", d.con);

        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_branchname_report.DataSource = dt_item;
                ddl_branchname_report.DataTextField = dt_item.Columns[0].ToString();
                ddl_branchname_report.DataValueField = dt_item.Columns[0].ToString();
                ddl_branchname_report.DataBind();

            }
            dt_item.Dispose();
            d.con.Close();
            ddl_branchname_report.Items.Insert(0, "Select");
            ddl_branchname_report.Items.Insert(1, "ALL");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }

    protected void query_type3()

    {
        //string where_con = "";
        //if (ddl_clinetname_report.SelectedValue != "Select")
        //{
        //    where_con = "and client_code='" + ddl_clinetname_report.SelectedValue + "'";

        //    if (ddl_state_report.SelectedValue != "Select" && ddl_state_report.SelectedValue != "ALL")
        //    {
        //        where_con = "and client_code='" + ddl_clinetname_report.SelectedValue + "' and state='" + ddl_state_report.SelectedValue + "'";

        //        if (ddl_branchname_report.SelectedValue != "Select" && ddl_branchname_report.SelectedValue != "ALL" && ddl_branchname_report.SelectedValue != "")
        //        {
        //            where_con = "and client_code='" + ddl_clinetname_report.SelectedValue + "' and state='" + ddl_state_report.SelectedValue + "' and unit_name='" + ddl_branchname_report.SelectedValue + "'";
        //        }
        //    }
        //}



        System.Data.DataTable dt_item = new System.Data.DataTable();


        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct status from pay_help_desk ", d.con);
        d.con.Open();
        try
        {

            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_querytype_report.DataSource = dt_item;
                ddl_querytype_report.DataTextField = dt_item.Columns[0].ToString();
                ddl_querytype_report.DataValueField = dt_item.Columns[0].ToString();
                ddl_querytype_report.DataBind();
                
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_querytype_report.Items.Insert(0, "Select");
            ddl_querytype_report.Items.Insert(1, "ALL"); 
            //ddl_querytype_report.Items.Insert(2, "Pending"); 
            //ddl_querytype_report.Items.Insert(3, "Inprocess");
            //ddl_querytype_report.Items.Insert(4, "Close");

        }

        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    
    }

    protected void ddl_clinetname_report_SelectedIndexChanged(object sender, EventArgs e)
    {
        state_name3();
    }
    protected void ddl_state_report_SelectedIndexChanged(object sender, EventArgs e)
    {
        branch_name3();
    }
    protected void ddl_branchname_report_SelectedIndexChanged(object sender, EventArgs e)
    {
        query_type3();
    }
    protected void lnk_hdesk_actn_Command(object sender, CommandEventArgs e)
    {
        string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        GridViewRow grd_report2 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grd_report2.Cells[2].Text;

        string original_photo = d.getsinglestring("select query_attachment from pay_help_desk where id='" + id + "'");

        if (original_photo != "")
        {
            download_report2(original_photo);
        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File not found !!!')", true);
        }

    }

    protected void download_report2(string filename1)
    {
        try
        {
            var path = Server.MapPath("~\\help_desk_file\\" + filename1);
            bool code = File.Exists(path);
            if (code == true)
            {

                Response.Clear();
                Response.ContentType = "Application/pdf/jpg/jpeg/png/zip";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename1);

                Response.TransmitFile("~\\help_desk_file\\" + filename1);
                Response.WriteFile(path);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.End();
                Response.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Can Not Found!!!!.');", true);
            }


        }
        catch (Exception)
        {

            throw;
        }


    }

    protected void grid_help_desk_DataBound(object sender, EventArgs e)
    {
        grid_help_desk.Columns[1].Visible = false;
    }
    protected void gv_pending_employ_hdesk_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            
        }
    }

    protected void gv_inprocess_employ_hdesk_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }

    }
    protected void gv_pending_hdesk_actn_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }
    }
    protected void gv_inprocess_hdesk_actn_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

        }
    }
}