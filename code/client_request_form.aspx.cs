using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class client_request_form : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        Panel_attendance.Visible = false;
        Panel_leave.Visible = false;

        btn_update.Visible = false;

        
        if (!IsPostBack)
        {
            select_client();

            // client_dispatch code 04-02-2021 komal

            btn_update_material.Visible = false;  // update btn for material
            btn_update_invoice.Visible = false;  // update btn for invoice

            for_material_gv_search.Visible = false; // gv search visible true
            for_invoice_gv_search.Visible = false;  // search gv for invoice
            for_dublicate_gv_search.Visible = false; // search for dublicate id
            // end client_dispatch code 04-02-2021 komal

        }
        if (ddl_client_request.SelectedValue == "Select")
        {

        client_attendance_leave();
        }
        btn_visibility.Visible = false;
        btn_invoice_visibility.Visible = false;
        For_material_type.Visible = false;
        For_invoice.Visible = false;
    }
    protected void btn_add_request_Click(object sender, EventArgs e)
    {

            int attendance_request = 0;

        string same_date_txt ="";

           // `emp_code` = '" + Session["LOGIN_ID"].ToString() + "'

            if (ddl_client_request.SelectedValue=="1") // for attendance 
            {

                same_date_txt = d.getsinglestring("select attendance_date from pay_client_request_form where comp_code = '" + Session["comp_code"].ToString() + "' and client_request_for = '" + ddl_client_request.SelectedValue + "' and attendance_date = str_to_date('" + txt_date_request.Text + "','%d/%m/%Y') ");

                if (same_date_txt!="") 
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Same Attendance Date All Ready Added Please Select Other date!!');", true);
                }

            }
            else
                if (ddl_client_request.SelectedValue=="2") // for  leave
                {

                    same_date_txt = d.getsinglestring("select leave_from_date from pay_client_request_form where comp_code = '" + Session["comp_code"].ToString() + "' and client_request_for = '" + ddl_client_request.SelectedValue + "' and leave_from_date = str_to_date('" + txt_from_leave.Text + "','%d/%m/%Y')  and leave_to_date= str_to_date('" + txt_to_leave.Text + "','%d/%m/%Y') ");

                    if (same_date_txt != "")
                    {

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Same Leave Date All Ready Added Please Select Other date!!');", true);
                    }

                
                }

            if (same_date_txt=="")
            {

            string emp_name = d.getsinglestring("select emp_name from pay_employee_master where comp_code = '" + Session["comp_code"].ToString() + "' and `emp_code` = '" + Session["LOGIN_ID"].ToString() + "' ");

            attendance_request = d.operation("insert into pay_client_request_form (comp_code,client_request_for,attendance_date,comment_box,emp_code,emp_name,leave_from_date,leave_to_date,request_date_on) values('" + Session["comp_code"].ToString() + "','" + ddl_client_request.SelectedValue + "',str_to_date('" + txt_date_request.Text + "','%d/%m/%Y') ,'" + txt_comment.Text + "','" + Session["LOGIN_ID"].ToString() + "','" + emp_name + "',str_to_date('" + txt_from_leave.Text + "','%d/%m/%Y'),str_to_date('" + txt_to_leave.Text + "','%d/%m/%Y'),now() )");


            mail_send();
        }

            if (attendance_request > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Client Attendance Request Inserted successfully!!');", true);

            }
            else

            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Recored Not Added successfully!!');", true);
            }

            client_attendance_leave();

            ddl_client_request.SelectedValue = "Select";
            txt_comment.Text = "";
        
        
    }


    protected void client_attendance_leave()
    {
        string where = null;
        if (ddl_client_request.SelectedValue!="Select") 
        {
            where = "and  client_request_for= " + ddl_client_request.SelectedValue + "";
        
        }


        System.Data.DataTable dt_id_gv = new System.Data.DataTable();
        MySqlDataAdapter cmd_id_gv = new MySqlDataAdapter("select id,status as 'status1',date_format(attendance_date,'%d/%m/%Y') as 'attendance_date',comment_box,emp_code,emp_name ,case when client_request_for = '1' then 'Attendance' when client_request_for= '2' then 'Leave' end as 'client_request_for', case when status = '0' then 'Pending' when status = '1' then 'Approve' when status = '3' then 'Rejected' end as 'status',date_format(leave_from_date,'%d/%m/%Y') as 'leave_from_date',date_format(leave_to_date,'%d/%m/%Y') as 'leave_to_date',emp_code, emp_name,DATE_FORMAT(request_date_on, '%d/%m/%Y') as 'request_date_on' from pay_client_request_form where comp_code = '" + Session["comp_code"].ToString() + "' " + where + "  ", d.con);


        cmd_id_gv.Fill(dt_id_gv);
        //appro_emp_legal = "0";
        if (dt_id_gv.Rows.Count > 0)
        {
            //ViewState["appro_emp_legal"] = dt_id_gv.Rows.Count.ToString();
            //appro_emp_legal = ViewState["appro_emp_legal"].ToString();

            gv_attendance.DataSource = dt_id_gv;
            gv_attendance.DataBind();


        }
        dt_id_gv.Dispose();


    }

    
    protected void ddl_client_request_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_client_request.SelectedValue == "1") // for client attendance
        {
            Panel_attendance.Visible = true;

        }
        else if (ddl_client_request.SelectedValue == "2") // for client leave
       
        { Panel_leave.Visible = true; }

        client_attendance_leave();
        //else
        //    if (ddl_client_request.SelectedValue == "2") // for client leave
        //    {

        //        gv_attendance.DataSource = null;
        //        gv_attendance.DataBind();


        //        Panel_leave.Visible = true;
        //        client_leave();
        //    }


    }
    protected void btncloseloewe_Click(object sender, EventArgs e)
    {

    }
    protected void gv_attendance_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "&nbsp;")
                {
                    e.Row.Cells[i].Text = "";
                }
            }
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["status1"].ToString() != "0" && dr["status1"].ToString() != "3")
            {
                //LinkButton lb1 = e.Row.FindControl("unit_name") as LinkButton;
                //lb1.Visible = false;


                //  e.Row.Cells[14].Visible = false;
                // e.Row.Cells[15].Visible = false;

                LinkButton lb1 = e.Row.FindControl("link_edit") as LinkButton;
                lb1.Visible = false;

               


            }
        }

        e.Row.Cells[1].Visible = false;
        e.Row.Cells[2].Visible = false;
        e.Row.Cells[10].Visible = false;
    }
    protected void gv_attendance_PreRender(object sender, EventArgs e)
    {
        try
        {
            // UnitGridView.UseAccessibleHeader = false;
            gv_attendance.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    protected void gv_Leave_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "&nbsp;")
                {
                    e.Row.Cells[i].Text = "";
                }
            }
        }

        e.Row.Cells[1].Visible = false;
    }
    protected void gv_Leave_PreRender(object sender, EventArgs e)
    {
        try
        {
            // UnitGridView.UseAccessibleHeader = false;
            gv_Leave.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
    //protected void gv_attendance_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        d.con.Open();
    //        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
    //        string id = grdrow.Cells[1].Text;
    //      //  MySqlCommand cmd = new MySqlCommand("select invoice_number,date_format(dispatch_date,'%d/%m/%Y') as dispatch_date,date_format(receiving_date,'%d/%m/%Y') as receiving_date,pod_number,shipping_address from pay_bill_invoices where Id='" + id + "' ", d.con);

    //        MySqlCommand cmd = new MySqlCommand("select client_request_for,`attendance_date`,comment_box where Id='" + id + "' ", d.con);
    //        MySqlDataReader dr = cmd.ExecuteReader();
    //        if (dr.Read())
    //        {
    //              ddl_client_request.SelectedValue = dr.GetValue(0).ToString();
    //              txt_date_request.Text = dr.GetValue(1).ToString();
    //              txt_comment.Text = dr.GetValue(2).ToString();
    //        //    txt_bill_rtn_date.Text = dr.GetValue(1).ToString();
    //        //    txt_receiv_date.Text = dr.GetValue(2).ToString();
    //        //    txt_pod_number.Text = dr.GetValue(3).ToString();
    //        //    txt_bill_reason.Text = dr.GetValue(4).ToString();
    //        }
    //      //  btn_bill_save.Visible = true;
    //        dr.Close();
    //        d.con.Close();
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        d.con.Close();
    //    }
    //}
    protected void btn_update_Click(object sender, EventArgs e)
    {

        int res = 0;

        if (ddl_client_request.SelectedValue=="1") 
        {
         res=   d.operation("update pay_client_request_form set `attendance_date` = '" + txt_date_request.Text + "',`comment_box` ='" + txt_comment.Text + "' where  id = '"+txt_id.Text+"'");
        
        
        }
        if (ddl_client_request.SelectedValue == "2")
        {

      res=   d.operation("update pay_client_request_form set `leave_from_date` = '" + txt_from_leave.Text + "',leave_to_date= '"+txt_to_leave.Text+"',`comment_box` ='" + txt_comment.Text + "' where  id = '" + txt_id.Text + "'");
        }

        if (res > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Updated Successfully... !!!');", true);

            client_attendance_leave();

        }
        else
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Not Updated Successfully... !!!');", true);
        }

        ddl_client_request.SelectedValue = "Select";
        txt_comment.Text = "";
        txt_date_request.Text = "";

        txt_from_leave.Text = "";
        txt_to_leave.Text = "";

        btn_add_request.Visible=true;

    }
    protected void link_edit_Click(object sender, EventArgs e)
    {
        try
        {
            btn_update.Visible = true;
            btn_add_request.Visible = false;

            Panel_attendance.Visible = true;
            Panel_leave.Visible = false;

            d.con.Open();
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            string id = grdrow.Cells[1].Text;
            string request_for= grdrow.Cells[4].Text;

            if (request_for == "Attendance")
            {
            //  MySqlCommand cmd = new MySqlCommand("select invoice_number,date_format(dispatch_date,'%d/%m/%Y') as dispatch_date,date_format(receiving_date,'%d/%m/%Y') as receiving_date,pod_number,shipping_address from pay_bill_invoices where Id='" + id + "' ", d.con);

                MySqlCommand cmd = new MySqlCommand("select  client_request_for,`attendance_date`,comment_box,id from pay_client_request_form where Id='" + id + "' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                ddl_client_request.SelectedValue = dr.GetValue(0).ToString();
                txt_date_request.Text = dr.GetValue(1).ToString();
                txt_comment.Text = dr.GetValue(2).ToString();
                txt_id.Text = dr.GetValue(3).ToString();
              
            }
            //  btn_bill_save.Visible = true;
            dr.Close();
            d.con.Close();

            }
            else
                if (request_for == "Leave")
                {
                    Panel_leave.Visible = true;
                    Panel_attendance.Visible = false;

                MySqlCommand cmd = new MySqlCommand("select client_request_for,leave_from_date,leave_to_date,comment_box,id from pay_client_request_form where Id='" + id + "' ", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                ddl_client_request.SelectedValue = dr.GetValue(0).ToString();
                txt_from_leave.Text = dr.GetValue(1).ToString();
                txt_to_leave.Text = dr.GetValue(2).ToString();
                txt_comment.Text = dr.GetValue(3).ToString();
                txt_id.Text = dr.GetValue(4).ToString();
             
            }
                
                }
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

    protected void mail_send()
    {

        string att_date = null;
        string leave_from_date = null;

        string leave_to_date = null;

     //   string emp_name = d.getsinglestring("select emp_name from pay_employee_master where comp_code = '" + Session["comp_code"].ToString() + "' and `emp_code` = '" + Session["LOGIN_ID"].ToString() + "' ");

        string emp_name = d.getsinglestring("select emp_name from pay_employee_master where comp_code = '" + Session["comp_code"].ToString() + "' and `emp_code` = '" + Session["LOGIN_ID"].ToString() + "' ");

        string approval_for = "" + ddl_client_request.SelectedValue + "";

        if(ddl_client_request.SelectedValue=="1"){ // for attendance

            att_date = d.getsinglestring("select  DATE_FORMAT(attendance_date, '%d/%m/%Y')   from pay_client_request_form where comp_code = '" + Session["comp_code"].ToString() + "' and `emp_code` = '" + Session["LOGIN_ID"].ToString() + "' and client_request_for = '" + ddl_client_request.SelectedValue + "' and mail_status = '0' ");
           
        }
        else

        if (ddl_client_request.SelectedValue == "2") // for leave
        {

            leave_from_date = d.getsinglestring("select DATE_FORMAT(leave_from_date, '%d/%m/%Y')  from pay_client_request_form where comp_code = '" + Session["comp_code"].ToString() + "' and `emp_code` = '" + Session["LOGIN_ID"].ToString() + "' and client_request_for = '" + ddl_client_request.SelectedValue + "' and mail_status = '0' ");

            leave_to_date = d.getsinglestring("select DATE_FORMAT(leave_to_date, '%d/%m/%Y')  from pay_client_request_form where comp_code = '" + Session["comp_code"].ToString() + "' and `emp_code` = '" + Session["LOGIN_ID"].ToString() + "' and client_request_for = '" + ddl_client_request.SelectedValue + "' and mail_status = '0' ");
        }


      //  d.sendhtml_client_request_mail(Server.MapPath("~/client_request_form_mail.htm"), Session["LOGIN_ID"].ToString(), emp_name, Session["comp_code"].ToString(), approval_for);

        d.sendhtml_client_request_mail(Server.MapPath("~/client_request_form_mail.htm"), Session["LOGIN_ID"].ToString(), emp_name, Session["comp_code"].ToString(), approval_for, att_date, leave_from_date, leave_to_date);


        d.operation("update pay_client_request_form set mail_status = '1' where comp_code = '" + Session["comp_code"].ToString() + "' and `emp_code` = '" + Session["LOGIN_ID"].ToString() + "' and client_request_for = '" + ddl_client_request.SelectedValue + "' ");
       
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Mail Send successfully');", true);
    
    }
    protected void ddl_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";

        gv_material_dispatch.DataSource = null;
        gv_material_dispatch.DataBind();

        gv_invoice_dispatch.DataSource = null;
        gv_invoice_dispatch.DataBind();

        gv_dublicate_id_card.DataSource = null;
        gv_dublicate_id_card.DataBind();
        
        if (ddl_type.SelectedValue == "1")
        {
            btn_visibility.Visible = true;

            For_material_type.Visible = true;
            duplicate_id_card.Visible = false;
            uni_set.Visible = true;
            uni_size.Visible = true;
            shoe_set.Visible = true;
            shoe_size.Visible = true;
        }
        else if (ddl_type.SelectedValue == "2")
        {
            btn_invoice_visibility.Visible = true;
            For_invoice.Visible = true;
        }
        else if (ddl_type.SelectedValue == "3")
        {
            btn_visibility.Visible = true;
            For_material_type.Visible = true;
            new_id_card.Visible = false;
            uni_set.Visible = false;
            uni_size.Visible = false;
            shoe_set.Visible = false;
            shoe_size.Visible = false;
        }
    }
    protected void ddl_dispatch_through_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
     

        if (ddl_type.SelectedValue == "1")
        {
            btn_visibility.Visible = true;

            For_material_type.Visible = true;
            duplicate_id_card.Visible = false;
            uni_set.Visible = true;
            uni_size.Visible = true;
            shoe_set.Visible = true;
            shoe_size.Visible = true;

            if (ddl_dispatch_through.SelectedValue == "1")
            {
               
                person_name.Visible = false;
            }
            else if (ddl_dispatch_through.SelectedValue == "2")
            {
               
                person_name.Visible = true;
            }
            else if (ddl_dispatch_through.SelectedValue == "3")
            {
                
                person_name.Visible = false;
            }

        }
        else
        if (ddl_type.SelectedValue == "2")
        {
            For_invoice.Visible = true;
            for_invoice_shipping_add.Visible = false;
            person_name_invoice.Visible = false;
            btn_invoice_visibility.Visible = true;

            if (ddl_dispatch_through.SelectedValue == "1")
            {
                For_invoice.Visible = true;
                for_invoice_shipping_add.Visible = true;
                person_name_invoice.Visible = false;
            }
            else if (ddl_dispatch_through.SelectedValue == "2")
            {
                For_invoice.Visible = true;
                for_invoice_shipping_add.Visible = true;
                person_name_invoice.Visible = true;
            }
            else if (ddl_dispatch_through.SelectedValue == "3")
            {
                For_invoice.Visible = true;
                for_invoice_shipping_add.Visible = true;
                person_name_invoice.Visible = false;
            }
        }
        else
        if (ddl_type.SelectedValue == "3")
        {

            btn_visibility.Visible = true;
            For_material_type.Visible = true;
            new_id_card.Visible = false;
            uni_set.Visible = false;
            uni_size.Visible = false;
            shoe_set.Visible = false;
            shoe_size.Visible = false;

            if (ddl_dispatch_through.SelectedValue == "1")
            {

                person_name.Visible = false;
            }
            else if (ddl_dispatch_through.SelectedValue == "2")
            {

                person_name.Visible = true;
            }
            else if (ddl_dispatch_through.SelectedValue == "3")
            {

                person_name.Visible = false;
            }

        }
    }

    //02-02-2021 komal code

    protected void select_client() 
    {
        ddl_client.Items.Clear();

        //For_material_type.Visible = true;

        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', client_code from pay_client_master where comp_code='" + Session["comp_code"].ToString() + "' and client_active_close='0' ORDER BY client_code", d.con);//AND client_code in(select distinct(client_code) from pay_client_state_role_grade where  COMP_CODE='" + Session["COMP_CODE"].ToString() + "' AND  EMP_CODE='" + Session["LOGIN_ID"].ToString() + "')
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client.DataSource = dt_item;
                ddl_client.DataTextField = dt_item.Columns[0].ToString();  // for material client
                ddl_client.DataValueField = dt_item.Columns[1].ToString();
                ddl_client.DataBind();

                ddl_client_invoice.DataSource = dt_item;
                ddl_client_invoice.DataTextField = dt_item.Columns[0].ToString();   //for invoice client
                ddl_client_invoice.DataValueField = dt_item.Columns[1].ToString();
                ddl_client_invoice.DataBind();

            }
            dt_item.Dispose();
          
            d.con.Close();
            ddl_client.Items.Insert(0, "Select");  // for material client
            ddl_state.Items.Insert(0, "Select");
            ddl_branch.Items.Insert(0, "Select");
            ddl_employee.Items.Insert(0, "Select");


            ddl_client_invoice.Items.Insert(0, "Select");     //for invoice client
            ddl_state_invoice.Items.Insert(0, "Select");
            ddl_branch_invoice.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    
    }
    protected void ddl_client_SelectedIndexChanged(object sender, EventArgs e)  // client for material
    {


       

        if (ddl_client.SelectedValue != "Select")
        {
            ddl_state.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = null;


            cmd_item = new MySqlDataAdapter("SELECT DISTINCT ( STATE_NAME ) FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"].ToString() + "' AND  client_code  = '" + ddl_client.SelectedValue + "' ORDER BY 1", d.con);
         d.con.Open();
         try
         {
             ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
             cmd_item.Fill(dt_item);
             if (dt_item.Rows.Count > 0)
             {
                 ddl_state.DataSource = dt_item;
                 ddl_state.DataTextField = dt_item.Columns[0].ToString();
                 ddl_state.DataValueField = dt_item.Columns[0].ToString();
                 ddl_state.DataBind();
             }
             dt_item.Dispose();
             d.con.Close();
             ddl_state.Items.Insert(0, "Select");
             ddl_state.Items.Insert(1, "ALL");


             btn_visibility.Visible = true; // btn visible for material
             For_material_type.Visible = true;  // material panel

             if(ddl_type.SelectedValue=="1")
             {
                 for_material_gv_search.Visible = true;
                 material_data_select(); 
             }
             else
                 if (ddl_type.SelectedValue == "3")
                 {
                     for_dublicate_gv_search.Visible = true;
                     dublicate_id_data_select();
                 
                 }

             
         }
         catch (Exception ex) { throw ex; }
         finally
         {
             d.con.Close();
         }
        
        }
    }
    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_visibility.Visible = true; // btn visible for material
        For_material_type.Visible = true;  // material panel

        ddl_branch.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;


        if (ddl_state.SelectedValue != "ALL")
        {
            cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name='" + ddl_state.SelectedValue + "' AND pay_unit_master.branch_status = 0   ORDER BY 1", d.con);
        }
        else if (ddl_state.SelectedValue == "ALL")
        {
            
            cmd_item = new MySqlDataAdapter("SELECT CONCAT((SELECT DISTINCT ( STATE_CODE ) FROM  pay_state_master  WHERE  STATE_NAME  =  pay_unit_master . STATE_NAME ), '_',  UNIT_CITY , '_',  UNIT_ADD1 , '_',  UNIT_NAME ) AS 'UNIT_NAME',  unit_code  FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"] + "' AND  client_code  = '" + ddl_client.SelectedValue + "' ORDER BY 1", d.con);
        }

        d.con.Open();
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_branch.DataSource = dt_item;
                ddl_branch.DataTextField = dt_item.Columns[0].ToString();
                ddl_branch.DataValueField = dt_item.Columns[1].ToString();
                ddl_branch.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_branch.Items.Insert(0, "Select");
            ddl_branch.Items.Insert(1, "ALL");
           
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }
    protected void ddl_branch_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_visibility.Visible = true; // btn visible for material
        For_material_type.Visible = true;  // material panel

        ddl_employee.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;

        string where = "";

        if (ddl_state.SelectedValue != "ALL")
        {
            where = "and client_wise_state = '" + ddl_state.SelectedValue + "'";
        }

        if (ddl_branch.SelectedValue != "ALL")
        {
            cmd_item = new MySqlDataAdapter("select emp_name,emp_code from pay_employee_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code ='" + ddl_client.SelectedValue + "' " + where + " and unit_code = '" + ddl_branch.SelectedValue + "'   ", d.con);
        }
        else if (ddl_branch.SelectedValue == "ALL")
        {

            cmd_item = new MySqlDataAdapter("select emp_name,emp_code from pay_employee_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code ='" + ddl_client.SelectedValue + "' " + where + "    ", d.con);
        }

        d.con.Open();
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_employee.DataSource = dt_item;
                ddl_employee.DataTextField = dt_item.Columns[0].ToString();
                ddl_employee.DataValueField = dt_item.Columns[1].ToString();
                ddl_employee.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_employee.Items.Insert(0, "Select");
           // ddl_employee.Items.Insert(1, "ALL");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }


        if(ddl_branch.SelectedValue!="Select" )
        {
            string shipping_add = "";
            if(ddl_state.SelectedValue!="ALL")
            {
             shipping_add = d.getsinglestring("select `UNIT_ADD2` from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and `STATE_NAME`= '" + ddl_state.SelectedValue + "' and `UNIT_CODE` = '"+ddl_branch.SelectedValue+"'");
            }
            else if (ddl_state.SelectedValue == "ALL")
            {
                shipping_add = d.getsinglestring("select `UNIT_ADD2` from pay_unit_master where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and `UNIT_CODE` = '" + ddl_branch.SelectedValue + "'");
            }
            txt_shipping_address.Text = "" + shipping_add + "";
        }

        //string unit_code = d.getsinglestring("select unit_code from pay_client_request_dispatch where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and unit_code = '" + ddl_branch.SelectedValue + "' and state_name = '" + ddl_state.SelectedValue + "' and material_type = '" + ddl_type.SelectedValue + "' and dispatch_through = '" + ddl_dispatch_through.SelectedValue + "'");

        //if (unit_code != "")
        //{
        //    btn_update_material.Visible = true;

        //}
    }
    protected void ddl_client_invoice_SelectedIndexChanged(object sender, EventArgs e)   // invoice client click
    {
        gv_invoice_dispatch.DataSource = null;
        gv_invoice_dispatch.DataBind();

        if (ddl_client_invoice.SelectedValue != "Select")
        {
          
            ddl_state_invoice.Items.Clear();
            System.Data.DataTable dt_item1 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item1 = null;


            cmd_item1 = new MySqlDataAdapter("SELECT DISTINCT ( STATE_NAME ) FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"].ToString() + "' AND  client_code  = '" + ddl_client_invoice.SelectedValue + "' ORDER BY 1", d.con);
            d.con.Open();
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
                cmd_item1.Fill(dt_item1);
                if (dt_item1.Rows.Count > 0)
                {
                    ddl_state_invoice.DataSource = dt_item1;
                    ddl_state_invoice.DataTextField = dt_item1.Columns[0].ToString();
                    ddl_state_invoice.DataValueField = dt_item1.Columns[0].ToString();
                    ddl_state_invoice.DataBind();
                }
                dt_item1.Dispose();
                d.con.Close();
                ddl_state_invoice.Items.Insert(0, "Select");
                ddl_state_invoice.Items.Insert(1, "ALL");
                For_invoice.Visible = true;
                btn_invoice_visibility.Visible = true;

                for_invoice_gv_search.Visible = true;
                invoice_data_select();  // invoice type data select function


            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }

        }
    }
    protected void ddl_state_invoice_SelectedIndexChanged(object sender, EventArgs e)
    {
        For_invoice.Visible = true;
        btn_invoice_visibility.Visible = true; 

        ddl_branch_invoice.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;


        if (ddl_state_invoice.SelectedValue != "ALL")
        {
            cmd_item = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code = '" + ddl_client_invoice.SelectedValue + "' and state_name='" + ddl_state_invoice.SelectedValue + "' AND pay_unit_master.branch_status = 0   ORDER BY 1", d.con);
        }
        else if (ddl_state_invoice.SelectedValue == "ALL")
        {

            cmd_item = new MySqlDataAdapter("SELECT CONCAT((SELECT DISTINCT ( STATE_CODE ) FROM  pay_state_master  WHERE  STATE_NAME  =  pay_unit_master . STATE_NAME ), '_',  UNIT_CITY , '_',  UNIT_ADD1 , '_',  UNIT_NAME ) AS 'UNIT_NAME',  unit_code  FROM  pay_unit_master  WHERE  comp_code  = '" + Session["comp_code"] + "' AND  client_code  = '" + ddl_client_invoice.SelectedValue + "' ORDER BY 1", d.con);
        }

        d.con.Open();
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_branch_invoice.DataSource = dt_item;
                ddl_branch_invoice.DataTextField = dt_item.Columns[0].ToString();
                ddl_branch_invoice.DataValueField = dt_item.Columns[1].ToString();
                ddl_branch_invoice.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_branch_invoice.Items.Insert(0, "Select");
            ddl_branch_invoice.Items.Insert(1, "ALL");



            shipping_add_invoice();  // fun invoice shipping add

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }

    }
    
    protected void btn_submit_material_Click(object sender, EventArgs e)
    {
        int res = 0;

        if (ddl_type.SelectedValue == "1")
        {

            string same_record = d.getsinglestring("select `material_type`,`dispatch_through`,client_code, state_name,unit_code, emp_code from pay_client_request_dispatch where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name = '" + ddl_state.SelectedValue + "' and unit_code= '" + ddl_branch.SelectedValue + "' and emp_code = '" + ddl_employee.SelectedValue + "' ");

            if (same_record != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Added !!');", true);
               

                For_material_type.Visible = true;
                btn_visibility.Visible = true;

                return;
            }


            gv_dublicate_id_card.DataSource = null;
            gv_dublicate_id_card.DataBind();

            if (ddl_dispatch_through.SelectedValue == "1")
            {
                res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,emp_code,emp_name,material_dispatch_date,material_uniform_size,material_uniform_set,material_shoes_size,material_shoes_set,material_Receiver_name,material_shipping_address,material_id_card,requested_by)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client.SelectedValue + "','" + ddl_state.SelectedValue + "','" + ddl_branch.SelectedValue + "','" + ddl_employee.SelectedValue + "','" + ddl_employee.SelectedItem + "','" + txt_material_dispatch_date.Text + "','" + txt_uanno.Text + "','" + ddl_unitform_set.SelectedValue + "','" + ddl_shoes_size.SelectedValue + "','" + ddl_shoes_set.SelectedValue + "','" + txt_receiver_name.Text + "','" + txt_shipping_address.Text + "','" + ddl_new_id_card.SelectedValue + "','" + Session["USERNAME"].ToString() + "')");

            }
            else if (ddl_dispatch_through.SelectedValue == "2")
            {
                res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,emp_code,emp_name,material_dispatch_date,material_uniform_size,material_uniform_set,material_shoes_size,material_shoes_set,material_Receiver_name,material_shipping_address,material_person_name,material_id_card,requested_by)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client.SelectedValue + "','" + ddl_state.SelectedValue + "','" + ddl_branch.SelectedValue + "','" + ddl_employee.SelectedValue + "','" + ddl_employee.SelectedItem + "','" + txt_material_dispatch_date.Text + "','" + txt_uanno.Text + "','" + ddl_unitform_set.SelectedValue + "','" + ddl_shoes_size.SelectedValue + "','" + ddl_shoes_set.SelectedValue + "','" + txt_receiver_name.Text + "','" + txt_shipping_address.Text + "','" + txt_person_name_material.Text + "','" + ddl_new_id_card.SelectedValue + "','" + Session["USERNAME"].ToString() + "')");

            }
            else if (ddl_dispatch_through.SelectedValue == "3")
            {
                res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,emp_code,emp_name,material_dispatch_date,material_uniform_size,material_uniform_set,material_shoes_size,material_shoes_set,material_Receiver_name,material_shipping_address,material_id_card,requested_by)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client.SelectedValue + "','" + ddl_state.SelectedValue + "','" + ddl_branch.SelectedValue + "','" + ddl_employee.SelectedValue + "','" + ddl_employee.SelectedItem + "','" + txt_material_dispatch_date.Text + "','" + txt_uanno.Text + "','" + ddl_unitform_set.SelectedValue + "','" + ddl_shoes_size.SelectedValue + "','" + ddl_shoes_set.SelectedValue + "','" + txt_receiver_name.Text + "','" + txt_shipping_address.Text + "','" + ddl_new_id_card.SelectedValue + "','" + Session["USERNAME"].ToString() + "')");

            }


             if (res > 0)
             {
                 ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Save successfully !!');", true);

             }
             else
             {
                 ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Save failed!!');", true);
             }

             For_material_type.Visible = true;
             btn_visibility.Visible = true;

             for_material_gv_search.Visible = true;
             material_data_select();

        }
        if(ddl_type.SelectedValue=="3")   // for dublicate id card 
        {

            string same_record = d.getsinglestring("select `material_type`,`dispatch_through`,client_code, state_name,unit_code, emp_code from pay_client_request_dispatch where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and state_name = '" + ddl_state.SelectedValue + "' and unit_code= '" + ddl_branch.SelectedValue + "' and emp_code = '" + ddl_employee.SelectedValue + "'");

            if (same_record != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Added !!');", true);
                For_material_type.Visible = true;
                btn_visibility.Visible = true;
                
                
                return;

            }


            for_dublicate_gv_search.Visible = true; // search for dublicate id

            gv_material_dispatch.DataSource = null;
            gv_material_dispatch.DataBind();


            if (ddl_dispatch_through.SelectedValue == "1")
            {
                res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,emp_code,emp_name,material_dispatch_date,material_Receiver_name,material_shipping_address,material_person_name,dublicate_id_card,requested_by)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client.SelectedValue + "','" + ddl_state.SelectedValue + "','" + ddl_branch.SelectedValue + "','" + ddl_employee.SelectedValue + "','" + ddl_employee.SelectedItem + "','" + txt_material_dispatch_date.Text + "','" + txt_receiver_name.Text + "','" + txt_shipping_address.Text + "','" + txt_person_name_material.Text + "','" + ddl_duplicate_id_card.SelectedValue + "','" + Session["USERNAME"] + "')");

            }
            else if (ddl_dispatch_through.SelectedValue == "2")
            {
                res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,emp_code,emp_name,material_dispatch_date,material_Receiver_name,material_shipping_address,material_person_name,dublicate_id_card,requested_by)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client.SelectedValue + "','" + ddl_state.SelectedValue + "','" + ddl_branch.SelectedValue + "','" + ddl_employee.SelectedValue + "','" + ddl_employee.SelectedItem + "','" + txt_material_dispatch_date.Text + "','" + txt_receiver_name.Text + "','" + txt_shipping_address.Text + "','" + txt_person_name_material.Text + "','" + ddl_duplicate_id_card.SelectedValue + "','" + Session["USERNAME"] + "')");

            }
            else if (ddl_dispatch_through.SelectedValue == "3")
            {
                res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,emp_code,emp_name,material_dispatch_date,material_Receiver_name,material_shipping_address,material_person_name,dublicate_id_card,requested_by)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client.SelectedValue + "','" + ddl_state.SelectedValue + "','" + ddl_branch.SelectedValue + "','" + ddl_employee.SelectedValue + "','" + ddl_employee.SelectedItem + "','" + txt_material_dispatch_date.Text + "','" + txt_receiver_name.Text + "','" + txt_shipping_address.Text + "','" + txt_person_name_material.Text + "','" + ddl_duplicate_id_card.SelectedValue + "','" + Session["USERNAME"] + "')");

            }


            if (res > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Save successfully !!');", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Save failed!!');", true);
            }

            For_material_type.Visible = true;
            btn_visibility.Visible = true;


            for_dublicate_gv_search.Visible = true;
            dublicate_id_data_select();
        }
    }


    protected void material_data_select() 
    {
        for_material_gv_search.Visible = true; // gv search visible true

        System.Data.DataTable dt_id_gv = new System.Data.DataTable();
        MySqlDataAdapter cmd_id_gv = new MySqlDataAdapter("SELECT `pay_client_request_dispatch`.`id`,case when approve_record = '0' then 'Not Approve'  when approve_record = '1' then 'Approve' when approve_record = '2' then 'Dispatch' when approve_record = '3' then 'Hold' when approve_record = '4' then 'Rejected'  end as 'approve_record', case when `material_type` = '1' then 'Material' when material_type = '2' then 'Invoice' when material_type = '3' then 'Duplicate ID-Card' end as 'material_type' ,case when  `dispatch_through` = '1'then 'By Courier' when dispatch_through = '2' then 'By Hand' when dispatch_through = '3' then 'By Postal' end as 'dispatch_through' , `pay_client_request_dispatch`.`client_code`, `client_name`, pay_client_request_dispatch.`state_name`,pay_client_request_dispatch.`unit_code`, `unit_name`,  pay_client_request_dispatch.`emp_code`, `emp_name`, `material_dispatch_date`, `material_uniform_size`, `material_uniform_set`, `material_shoes_size`, `material_shoes_set`, `material_Receiver_name`, `material_shipping_address`,approve_record,material_hold_reason FROM `pay_client_request_dispatch` INNER JOIN `pay_client_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_client_request_dispatch`.`client_code` = `pay_client_master`.`client_code`  INNER JOIN `pay_unit_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_client_request_dispatch`.`unit_code` = `pay_unit_master`.`unit_code` WHERE `pay_client_request_dispatch`.`comp_code` = '" + Session["comp_code"].ToString() + "' and `material_type`= '" + ddl_type.SelectedValue + "'and `dispatch_through` = '" + ddl_dispatch_through.SelectedValue + "' and pay_client_request_dispatch.client_code = '" + ddl_client.SelectedValue + "' ", d.con);


        cmd_id_gv.Fill(dt_id_gv);
       
        if (dt_id_gv.Rows.Count > 0)
        {
            
            gv_material_dispatch.DataSource = dt_id_gv;
            gv_material_dispatch.DataBind();


        }
        dt_id_gv.Dispose();

    
    
    }

    protected void link_edit_material_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow.Cells[1].Text;
        //MySqlCommand cmd2 = new MySqlCommand("SELECT client_code,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',state_name, amount,cgst,sgst,igst,sac_code,id,gst_to_be,manual_grand_total from pay_report_gst WHERE  ID='" + id + "'", d3.con);
        MySqlCommand cmd2 = new MySqlCommand("SELECT material_type ,dispatch_through ,`pay_client_request_dispatch`.`client_code`, pay_client_request_dispatch.`state_name`,pay_client_request_dispatch.`unit_code`,  pay_client_request_dispatch.`emp_code`,  `material_dispatch_date`, `material_uniform_size`, `material_uniform_set`, `material_shoes_size`, `material_shoes_set`, `material_Receiver_name`, `material_shipping_address`,`material_id_card`,pay_client_request_dispatch.id,`material_person_name` FROM `pay_client_request_dispatch` INNER JOIN `pay_client_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_client_request_dispatch`.`client_code` = `pay_client_master`.`client_code`  INNER JOIN `pay_unit_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_client_request_dispatch`.`unit_code` = `pay_unit_master`.`unit_code` WHERE  pay_client_request_dispatch.ID='" + id + "'", d1.con);

        d1.con.Open();
        try
        {
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {
                //  id = dr2.GetValue(0).ToString();

                ddl_type.SelectedValue = dr2.GetValue(0).ToString();
                ddl_dispatch_through.SelectedValue = dr2.GetValue(1).ToString();

                ddl_client.SelectedValue = dr2.GetValue(2).ToString();
                ddl_client_SelectedIndexChanged(null, null);

                

                ddl_state.SelectedValue = dr2.GetValue(3).ToString();
                ddl_state_SelectedIndexChanged(null, null);

                ddl_branch.SelectedValue = dr2.GetValue(4).ToString();
                ddl_branch_SelectedIndexChanged(null, null);

                ddl_employee.Text = dr2.GetValue(5).ToString();
                // txt_invoice_date.Text = dr2.GetValue(2).ToString();


                txt_material_dispatch_date.Text = dr2.GetValue(6).ToString();
                txt_uanno.Text = dr2.GetValue(7).ToString();
                ddl_unitform_set.Text = dr2.GetValue(8).ToString();
                ddl_shoes_size.Text = dr2.GetValue(9).ToString();
                ddl_shoes_set.Text = dr2.GetValue(10).ToString();
                txt_receiver_name.Text = dr2.GetValue(11).ToString();
                txt_shipping_address.Text = dr2.GetValue(12).ToString();
                ddl_new_id_card.Text = dr2.GetValue(13).ToString();
                txt_id_material.Text = dr2.GetValue(14).ToString();
                txt_person_name_material.Text = dr2.GetValue(15).ToString();


             

            }
            dr2.Close();

            btn_submit_material.Visible = false;
            btn_update_material.Visible = true;
            For_material_type.Visible = true;

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
           

        }
    }

    protected void btn_update_material_Click(object sender, EventArgs e)
    {

        gv_material_dispatch.DataSource = null;
        gv_material_dispatch.DataBind();

        gv_invoice_dispatch.DataSource = null;
        gv_invoice_dispatch.DataBind();

        gv_dublicate_id_card.DataSource = null;
        gv_dublicate_id_card.DataBind();


        if(ddl_type.SelectedValue=="1"){



        int result = 0;
        result = d.operation("update pay_client_request_dispatch set material_type= '" + ddl_type.SelectedValue + "',dispatch_through = '" + ddl_dispatch_through.SelectedValue + "',client_code = '" + ddl_client.SelectedValue + "',state_name = '" + ddl_state.SelectedValue + "',unit_code = '" + ddl_branch.SelectedValue + "',emp_code = '" + ddl_employee.SelectedValue + "',emp_name = '" + ddl_employee.SelectedItem + "',material_dispatch_date = '" + txt_material_dispatch_date.Text + "',material_uniform_size = '" + txt_uanno.Text + "',material_uniform_set = '" + ddl_unitform_set.SelectedValue + "',material_shoes_size = '" + ddl_shoes_size.SelectedValue + "',material_shoes_set = '" + ddl_shoes_set.SelectedValue + "',material_id_card = '" + ddl_new_id_card.SelectedValue + "', material_Receiver_name = '" + txt_receiver_name.Text + "',material_shipping_address= '" + txt_shipping_address.Text + "',`material_person_name`= '" + txt_person_name_material.Text + "'  where comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_request_dispatch.id = '" + txt_id_material.Text + "' ");


       if (result > 0)
       {
           ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Updated successfully!!');", true);
       }
       else 
       {
           ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Updated!!');", true);
       }

       for_material_gv_search.Visible = true;
       material_data_select(); 
        }
        else
            if(ddl_type.SelectedValue=="3")
            {

                update_dublicate_id_data();
            
            }

        For_material_type.Visible = true;
        
        btn_visibility.Visible = true; // btn visible for material

    }


    protected void btn_submit_invoice_Click(object sender, EventArgs e)   // insert record for invoice type
    {

        


         int res = 0;

         if (ddl_type.SelectedValue == "2")
         {

             string same_record = d.getsinglestring("select `material_type`,`dispatch_through`,client_code, state_name,unit_code from pay_client_request_dispatch where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_invoice.SelectedValue + "' and state_name = '" + ddl_state_invoice.SelectedValue + "' and unit_code= '" + ddl_branch_invoice.SelectedValue + "' and month_year = '" + txt_invoice_month_year.Text + "' and material_dispatch_date = '" + txt_dispatch_date_invoice.Text + "' and billing_type = '" + ddl_billing_type.SelectedValue + "' and `month_year` = '" + txt_invoice_month_year.Text + "'");

             if (same_record != "")
             {
                 ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Added !!');", true);

                 For_invoice.Visible = true;  //  panal for invoice visible
                 btn_invoice_visibility.Visible = true; //  for invoice btns visible
                 
                 return;

             }


             if (ddl_dispatch_through.SelectedValue == "1")
             {
                 res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,material_dispatch_date,material_shipping_address,month_year,requested_by,billing_type,invoice_branch_name)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client_invoice.SelectedValue + "','" + ddl_state_invoice.SelectedValue + "','" + ddl_branch_invoice.SelectedValue + "','" + txt_dispatch_date_invoice.Text + "','" + txt_shipping_add_invoice.Text + "','" + txt_invoice_month_year.Text + "','" + Session["USERNAME"] + "','" + ddl_billing_type.SelectedValue + "','"+ddl_branch_invoice.SelectedItem+"')");

             }
             else if (ddl_dispatch_through.SelectedValue == "2")
             {
                 res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,material_dispatch_date,material_shipping_address,month_year,material_person_name,requested_by,billing_type,invoice_branch_name)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client_invoice.SelectedValue + "','" + ddl_state_invoice.SelectedValue + "','" + ddl_branch_invoice.SelectedValue + "','" + txt_dispatch_date_invoice.Text + "','" + txt_shipping_add_invoice.Text + "','" + txt_invoice_month_year.Text + "','" + txt_person_name.Text + "','" + Session["USERNAME"] + "','" + ddl_billing_type.SelectedValue + "','" + ddl_branch_invoice.SelectedItem + "')");

             }
             else if (ddl_dispatch_through.SelectedValue == "3")
             {
                 res = d.operation("insert into pay_client_request_dispatch (comp_code,material_type,dispatch_through,client_code,state_name,unit_code,material_dispatch_date,material_shipping_address,month_year,requested_by,billing_type,invoice_branch_name)values('" + Session["comp_code"].ToString() + "','" + ddl_type.SelectedValue + "','" + ddl_dispatch_through.SelectedValue + "','" + ddl_client_invoice.SelectedValue + "','" + ddl_state_invoice.SelectedValue + "','" + ddl_branch_invoice.SelectedValue + "','" + txt_dispatch_date_invoice.Text + "','" + txt_shipping_add_invoice.Text + "','" + txt_invoice_month_year.Text + "','" + Session["USERNAME"] + "','" + ddl_billing_type.SelectedValue + "','" + ddl_branch_invoice.SelectedItem + "')");

             }


             if (res > 0)
             {
                 ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Save successfully !!');", true);

             }
             else
             {
                 ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Save failed!!');", true);
             }


             For_invoice.Visible = true;  //  panal for invoice visible
             btn_invoice_visibility.Visible = true; //  for invoice btns visible

             for_invoice_gv_search.Visible = true;
             invoice_data_select();  // invoice type data select function


         }

    }



    protected void invoice_data_select()
    {

        for_invoice_gv_search.Visible = true;  // search gv for invoice

        System.Data.DataTable dt_id_gv = new System.Data.DataTable();

        string where = ""; MySqlDataAdapter cmd_id_gv = null;
        if (ddl_billing_type.SelectedValue!="ALL") 
        {

            where = "and pay_client_request_dispatch.billing_type = '" + ddl_billing_type.SelectedValue + "' ";
        
        }

         cmd_id_gv = new MySqlDataAdapter("SELECT material_hold_reason, invoice_branch_name,`pay_client_request_dispatch`.`id`,case when approve_record = '0' then 'Not Approve'  when approve_record = '1' then 'Approve' when approve_record = '2' then 'Dispatch' when approve_record = '3' then 'Hold' when approve_record = '4' then 'Rejected'  end as 'approve_record', case when `material_type` = '1' then 'Material' when material_type = '2' then 'Invoice' when material_type = '3' then 'Duplicate ID-Card' end as 'material_type' ,case when  `dispatch_through` = '1'then 'By Courier' when dispatch_through = '2' then 'By Hand' when dispatch_through = '3' then 'By Postal' end as 'dispatch_through' ,case when pay_client_request_dispatch.billing_type = '1' then 'Manpower' when pay_client_request_dispatch.billing_type = '2' then 'Material' when pay_client_request_dispatch.billing_type = '3' then 'Conveyance' when pay_client_request_dispatch.billing_type = '4' then 'DeepClean' when pay_client_request_dispatch.billing_type = '5' then 'Pest Control Bill' when pay_client_request_dispatch.billing_type = '6' then 'Machine Rent Bill' when pay_client_request_dispatch.billing_type = '7' then 'Arrears Billing' end as 'billing_type', `pay_client_request_dispatch`.`client_code`, `client_name`, pay_client_request_dispatch.`state_name`,pay_client_request_dispatch.`unit_code`,material_dispatch_date, `material_shipping_address`,pay_client_request_dispatch.month_year,material_person_name,`approve_record` FROM `pay_client_request_dispatch` INNER JOIN `pay_client_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_client_request_dispatch`.`client_code` = `pay_client_master`.`client_code`  WHERE `pay_client_request_dispatch`.`comp_code` = '" + Session["comp_code"].ToString() + "' and `material_type`= '" + ddl_type.SelectedValue + "' and `dispatch_through` = '" + ddl_dispatch_through.SelectedValue + "' and pay_client_request_dispatch.client_code = '" + ddl_client_invoice.SelectedValue + "' " + where + " ", d.con);





        cmd_id_gv.Fill(dt_id_gv);
        //appro_emp_legal = "0";
        if (dt_id_gv.Rows.Count > 0)
        {
            gv_invoice_dispatch.DataSource = dt_id_gv;
            gv_invoice_dispatch.DataBind();


        }
        dt_id_gv.Dispose();



    }
    protected void link_edit_invoice_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow.Cells[1].Text;
        //MySqlCommand cmd2 = new MySqlCommand("SELECT client_code,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',state_name, amount,cgst,sgst,igst,sac_code,id,gst_to_be,manual_grand_total from pay_report_gst WHERE  ID='" + id + "'", d3.con);
        MySqlCommand cmd2 = new MySqlCommand("SELECT material_type ,dispatch_through, pay_client_request_dispatch.client_code, pay_client_request_dispatch.state_name,pay_client_request_dispatch.unit_code,material_dispatch_date,material_shipping_address,pay_client_request_dispatch.month_year,material_person_name,pay_client_request_dispatch.id,pay_client_request_dispatch.`material_shipping_address`,pay_client_request_dispatch.billing_type FROM `pay_client_request_dispatch` INNER JOIN `pay_client_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_client_request_dispatch`.`client_code` = `pay_client_master`.`client_code`   WHERE `pay_client_request_dispatch`.`comp_code` = '" + Session["comp_code"].ToString() + "' and `material_type`= '" + ddl_type.SelectedValue + "' and `dispatch_through` = '" + ddl_dispatch_through.SelectedValue + "' and pay_client_request_dispatch.client_code = '" + ddl_client_invoice.SelectedValue + "'and pay_client_request_dispatch.ID='" + id + "'", d1.con);

        d1.con.Open();
        try
        {
            MySqlDataReader dr3 = cmd2.ExecuteReader();
            if (dr3.Read())
            {
                ddl_type.SelectedValue = dr3.GetValue(0).ToString();
                ddl_dispatch_through.SelectedValue = dr3.GetValue(1).ToString();

                ddl_client_invoice.SelectedValue = dr3.GetValue(2).ToString();
                ddl_client_invoice_SelectedIndexChanged(null, null);

                ddl_state_invoice.SelectedValue = dr3.GetValue(3).ToString();
                ddl_state_invoice_SelectedIndexChanged(null,null);

                ddl_branch_invoice.SelectedValue = dr3.GetValue(4).ToString();
                txt_dispatch_date_invoice.Text = dr3.GetValue(5).ToString();
                txt_shipping_address.Text = dr3.GetValue(6).ToString();
                txt_invoice_month_year.Text = dr3.GetValue(7).ToString();
                txt_person_name.Text = dr3.GetValue(8).ToString();
                txt_invoice_id.Text = dr3.GetValue(9).ToString();
                txt_shipping_add_invoice.Text = dr3.GetValue(10).ToString();
                ddl_billing_type.SelectedValue = dr3.GetValue(11).ToString();
            }
            dr3.Close();

            btn_submit_invoice.Visible = false;
            btn_update_invoice.Visible = true;

            For_invoice.Visible = true;  //  panal for invoice visible
            btn_invoice_visibility.Visible = true; //  for invoice btns visible


            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();


        }
    }
    protected void btn_update_invoice_Click(object sender, EventArgs e)
    {
        gv_material_dispatch.DataSource = null;
        gv_material_dispatch.DataBind();

        gv_invoice_dispatch.DataSource = null;
        gv_invoice_dispatch.DataBind();

        gv_dublicate_id_card.DataSource = null;
        gv_dublicate_id_card.DataBind();

        int result = 0;
        result = d.operation("update pay_client_request_dispatch set material_type= '" + ddl_type.SelectedValue + "',dispatch_through = '" + ddl_dispatch_through.SelectedValue + "',client_code = '" + ddl_client_invoice.SelectedValue + "',state_name = '" + ddl_state_invoice.SelectedValue + "',unit_code = '" + ddl_branch_invoice.SelectedValue + "',material_dispatch_date = '" + txt_dispatch_date_invoice.Text + "',material_shipping_address= '" + txt_shipping_add_invoice.Text + "',material_person_name = '" + txt_person_name.Text + "'  where comp_code = '" + Session["comp_code"].ToString() + "' and id = '" + txt_invoice_id.Text + "'");


        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Updated successfully!!');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Updated!!');", true);
        }

        For_invoice.Visible = true;  //  panal for invoice visible
        btn_invoice_visibility.Visible = true; //  for invoice btns visible

        for_invoice_gv_search.Visible = true; // for search box visible
        invoice_data_select();  // invoice type data select function
    }

    protected void dublicate_id_data_select() 
    {
        gv_material_dispatch.DataSource = null;
        gv_material_dispatch.DataBind();

      

        gv_dublicate_id_card.DataSource = null;
        gv_dublicate_id_card.DataBind();



        System.Data.DataTable dt_id_gv = new System.Data.DataTable();
        MySqlDataAdapter cmd_id_gv = new MySqlDataAdapter("SELECT  material_hold_reason,`pay_client_request_dispatch`.`id`, case when approve_record = '0' then 'Not Approve'  when approve_record = '1' then 'Approve' when approve_record = '2' then 'Dispatch' when approve_record = '3' then 'Hold' when approve_record = '4' then 'Rejected'  end as 'approve_record', approve_record, case when `material_type` = '1' then 'Material' when material_type = '2' then 'Invoice' when material_type = '3' then 'Duplicate ID-Card' end as 'material_type' ,case when  `dispatch_through` = '1'then 'By Courier' when dispatch_through = '2' then 'By Hand' when dispatch_through = '3' then 'By Postal' end as 'dispatch_through' , `pay_client_request_dispatch`.`client_code`, `client_name`, pay_client_request_dispatch.`state_name`,pay_client_request_dispatch.`unit_code`, `unit_name`,  pay_client_request_dispatch.`emp_code`, `emp_name`, `material_dispatch_date`,  `material_Receiver_name`, `material_shipping_address`,dublicate_id_card,material_person_name  FROM `pay_client_request_dispatch` INNER JOIN `pay_client_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_client_request_dispatch`.`client_code` = `pay_client_master`.`client_code`  INNER JOIN `pay_unit_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_client_request_dispatch`.`unit_code` = `pay_unit_master`.`unit_code` WHERE `pay_client_request_dispatch`.`comp_code` = '" + Session["comp_code"].ToString() + "' and `material_type`= '" + ddl_type.SelectedValue + "' and `dispatch_through` = '" + ddl_dispatch_through.SelectedValue + "' and pay_client_request_dispatch.client_code = '" + ddl_client.SelectedValue + "' ", d.con);


        cmd_id_gv.Fill(dt_id_gv);

        if (dt_id_gv.Rows.Count > 0)
        {

            gv_dublicate_id_card.DataSource = dt_id_gv;
            gv_dublicate_id_card.DataBind();


        }
        dt_id_gv.Dispose();

    
    }


    protected void update_dublicate_id_data() 
    {
        gv_material_dispatch.DataSource = null;
        gv_material_dispatch.DataBind();

        gv_invoice_dispatch.DataSource = null;
        gv_invoice_dispatch.DataBind();

        gv_dublicate_id_card.DataSource = null;
        gv_dublicate_id_card.DataBind();



        int result = 0;
        result = d.operation("update pay_client_request_dispatch set material_type= '" + ddl_type.SelectedValue + "',dispatch_through = '" + ddl_dispatch_through.SelectedValue + "',client_code = '" + ddl_client.SelectedValue + "',state_name = '" + ddl_state.SelectedValue + "',unit_code = '" + ddl_branch.SelectedValue + "',emp_code = '" + ddl_employee.SelectedValue + "',emp_name = '" + ddl_employee.SelectedItem + "',material_dispatch_date = '" + txt_material_dispatch_date.Text + "',dublicate_id_card = '" + ddl_duplicate_id_card.SelectedValue + "', material_Receiver_name = '" + txt_receiver_name.Text + "',material_shipping_address= '" + txt_shipping_address.Text + "',material_person_name ='" + txt_person_name_material.Text + "' where comp_code = '" + Session["comp_code"].ToString() + "'  and pay_client_request_dispatch.id = '" + txt_id_material.Text + "' ");


        if (result > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Updated successfully!!');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Updated!!');", true);
        }
        For_material_type.Visible = true;
        for_dublicate_gv_search.Visible = true;
        dublicate_id_data_select(); 
    }
    protected void link_edit_dublicate_id_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow.Cells[1].Text;
        //MySqlCommand cmd2 = new MySqlCommand("SELECT client_code,invoice_no,date_format(invoice_date,'%d-%m-%Y') as 'invoice_date',state_name, amount,cgst,sgst,igst,sac_code,id,gst_to_be,manual_grand_total from pay_report_gst WHERE  ID='" + id + "'", d3.con);
        MySqlCommand cmd2 = new MySqlCommand("SELECT material_type ,dispatch_through ,`pay_client_request_dispatch`.`client_code`, pay_client_request_dispatch.`state_name`,pay_client_request_dispatch.`unit_code`,  pay_client_request_dispatch.`emp_code`,  `material_dispatch_date`,  `material_Receiver_name`, `material_shipping_address`,dublicate_id_card,material_person_name,pay_client_request_dispatch.id FROM `pay_client_request_dispatch` INNER JOIN `pay_client_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_client_request_dispatch`.`client_code` = `pay_client_master`.`client_code`  INNER JOIN `pay_unit_master` ON `pay_client_request_dispatch`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_client_request_dispatch`.`unit_code` = `pay_unit_master`.`unit_code` WHERE  pay_client_request_dispatch.ID='" + id + "'", d1.con);

        d1.con.Open();
        try
        {
            MySqlDataReader dr2 = cmd2.ExecuteReader();
            if (dr2.Read())
            {
                //  id = dr2.GetValue(0).ToString();

                ddl_type.SelectedValue = dr2.GetValue(0).ToString();
                ddl_dispatch_through.SelectedValue = dr2.GetValue(1).ToString();

                ddl_client.SelectedValue = dr2.GetValue(2).ToString();
                ddl_client_SelectedIndexChanged(null, null);



                ddl_state.SelectedValue = dr2.GetValue(3).ToString();
                ddl_state_SelectedIndexChanged(null, null);

                ddl_branch.SelectedValue = dr2.GetValue(4).ToString();
                ddl_branch_SelectedIndexChanged(null, null);

                ddl_employee.Text = dr2.GetValue(5).ToString();
                txt_material_dispatch_date.Text = dr2.GetValue(6).ToString();
                txt_receiver_name.Text = dr2.GetValue(7).ToString();
                txt_shipping_address.Text = dr2.GetValue(8).ToString();

                ddl_duplicate_id_card.Text = dr2.GetValue(9).ToString();
                txt_person_name.Text = dr2.GetValue(10).ToString();
                txt_id_material.Text = dr2.GetValue(11).ToString();




            }
            dr2.Close();

            btn_submit_material.Visible = false;
            btn_update_material.Visible = true;
            For_material_type.Visible = true;

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();


        }
    }
    protected void ddl_employee_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_visibility.Visible = true; // btn visible for material
        For_material_type.Visible = true;  // material panel

        if(ddl_employee.SelectedValue!="Select")
        {
       string receiver_name = "" + ddl_employee.SelectedItem+"";

       txt_receiver_name.Text = "" + receiver_name + "";
        }

        //string emp_code = d.getsinglestring("select emp_code from pay_client_request_dispatch where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client.SelectedValue + "' and unit_code = '" + ddl_branch.SelectedValue + "' and emp_code = '" + ddl_employee.SelectedValue + "' and material_type = '" + ddl_type.SelectedValue + "' and dispatch_through = '" + ddl_dispatch_through .SelectedValue+ "'");

        //if (emp_code != "")
        //{
        //    btn_update_material.Visible = true;
        
        //}
        
    }

    protected void btn_approve_material_Click(object sender, EventArgs e)
    {
        btn_visibility.Visible = true; // btn visible for material
        For_material_type.Visible = true;  // material panel

        if (ddl_type.SelectedValue == "1")
        {
            int result = 0;
            string where_state = ""; string where_branch = "";

            if (ddl_state.SelectedValue != "ALL")
            {
                where_state = "and `state_name` = '" + ddl_state.SelectedValue + "'";
            }

            if (ddl_branch.SelectedValue != "ALL")
            {
                where_branch = "and unit_code = '" + ddl_branch.SelectedValue + "'";
            }

            result = d.operation("update pay_client_request_dispatch set  approve_record= '1' where comp_code = '" + Session["comp_code"].ToString() + "' and material_type= '" + ddl_type.SelectedValue + "'and dispatch_through = '" + ddl_dispatch_through.SelectedValue + "' and client_code = '" + ddl_client.SelectedValue + "' " + where_state + " " + where_branch + " and  emp_code = '" + ddl_employee.SelectedValue + "' and  material_dispatch_date = '" + txt_material_dispatch_date.Text + "' and  material_uniform_size = '" + txt_uanno.Text + "' and material_uniform_set = '" + ddl_unitform_set.SelectedValue + "' and material_shoes_size = '" + ddl_shoes_size.SelectedValue + "' and material_shoes_set = '" + ddl_shoes_set.SelectedValue + "' and  material_id_card = '" + ddl_new_id_card.SelectedValue + "' and material_Receiver_name = '" + txt_receiver_name.Text + "' and material_shipping_address= '" + txt_shipping_address.Text + "' ");


            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Approve successfully!!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Updated!!');", true);
            }

            for_material_gv_search.Visible = true;
            material_data_select(); 
        }

        else
            if (ddl_type.SelectedValue == "3")
            {
                int result = 0;
                string where_state = ""; string where_branch = "";

                if (ddl_state.SelectedValue != "ALL")
                {
                    where_state = "and `state_name` = '" + ddl_state.SelectedValue + "'";
                }

                if (ddl_branch.SelectedValue != "ALL")
                {
                    where_branch = "and unit_code = '" + ddl_branch.SelectedValue + "'";
                }

                result = d.operation("update pay_client_request_dispatch set  approve_record= '1' where comp_code = '" + Session["comp_code"].ToString() + "' and material_type= '" + ddl_type.SelectedValue + "'and dispatch_through = '" + ddl_dispatch_through.SelectedValue + "' and client_code = '" + ddl_client.SelectedValue + "' " + where_state + " " + where_branch + "  and  material_dispatch_date = '" + txt_material_dispatch_date.Text + "'   and material_Receiver_name = '" + txt_receiver_name.Text + "' and material_shipping_address= '" + txt_shipping_address.Text + "' ");


                if (result > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Approve successfully!!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Updated!!');", true);
                }

                for_dublicate_gv_search.Visible = true;
                dublicate_id_data_select();
            }

        text_clear_material();
    }
    protected void shipping_add_invoice()
    {
        For_invoice.Visible = true;
        btn_invoice_visibility.Visible = true; 


        if (ddl_state_invoice.SelectedValue != "Select")
        {
            string shipping_add = "";
            if (ddl_state_invoice.SelectedValue != "ALL")
            {
                shipping_add = d.getsinglestring("select `invoice_shipping_address` from pay_client_billing_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_invoice.SelectedValue + "' and `state`= '" + ddl_state_invoice.SelectedValue + "' and `billing_id` = '" + ddl_billing_type.SelectedValue + "' ");
            }
            else if (ddl_state_invoice.SelectedValue == "ALL")
            {
                shipping_add = d.getsinglestring("select `invoice_shipping_address` from pay_client_billing_details where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_invoice.SelectedValue + "' ");
            }
            txt_shipping_add_invoice.Text = "" + shipping_add + "";
        }

    }
    protected void btn_approve_invoice_Click(object sender, EventArgs e)
    {
        if (ddl_type.SelectedValue == "2")
        {
            int result = 0;
            string where_state = ""; string where_branch = "";

            if (ddl_state_invoice.SelectedValue != "ALL")
            {
                where_state = "and `state_name` = '" + ddl_state_invoice.SelectedValue + "'";
            }

            if (ddl_branch_invoice.SelectedValue != "ALL")
            {
                where_branch = "and unit_code = '" + ddl_branch_invoice.SelectedValue + "'";
            }

            result = d.operation("update pay_client_request_dispatch set  approve_record= '1' where comp_code = '" + Session["comp_code"].ToString() + "' and material_type= '" + ddl_type.SelectedValue + "'and dispatch_through = '" + ddl_dispatch_through.SelectedValue + "' and client_code = '" + ddl_client_invoice.SelectedValue + "' " + where_state + " " + where_branch + " and billing_type = '" + ddl_billing_type.SelectedValue + "' ");


            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Approve successfully!!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Approve!!');", true);
            }

            For_invoice.Visible = true;  //  panal for invoice visible
            btn_invoice_visibility.Visible = true; //  for invoice btns visible

            for_invoice_gv_search.Visible = true;
            invoice_data_select();  // invoice type data select function

        }


        text_clear_invoice();
    }
    protected void gv_material_dispatch_RowDataBound(object sender, GridViewRowEventArgs e)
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
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["approve_record"].ToString() != "Not Approve" && dr["approve_record"].ToString() != "Rejected")
            {
              

                LinkButton lb1 = e.Row.FindControl("link_edit_material") as LinkButton;
                lb1.Visible = false;

            }
        }

        e.Row.Cells[1].Visible = false;
        e.Row.Cells[4].Visible = false;
        e.Row.Cells[7].Visible = false;
        e.Row.Cells[9].Visible = false;
        e.Row.Cells[18].Visible = false;
       
    }
    protected void gv_material_dispatch_PreRender(object sender, EventArgs e)
    {

    }
    protected void gv_invoice_dispatch_RowDataBound(object sender, GridViewRowEventArgs e)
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
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["approve_record"].ToString() != "Not Approve" && dr["approve_record"].ToString() != "Rejected")
            {


                LinkButton lb1 = e.Row.FindControl("link_edit_invoice") as LinkButton;
                lb1.Visible = false;

            }
        }

        e.Row.Cells[1].Visible = false;
        e.Row.Cells[4].Visible = false;
        e.Row.Cells[7].Visible = false;
       // e.Row.Cells[9].Visible = false;
        e.Row.Cells[14].Visible = false;

    }

    protected void text_clear_material() 
    {
        ddl_type.SelectedValue = "Select";
        ddl_dispatch_through.SelectedValue = "Select";
        ddl_client.SelectedValue = "Select";
        ddl_state.SelectedValue = "Select";
        ddl_branch.SelectedValue = "Select";
        ddl_employee.SelectedValue = "Select";
        txt_material_dispatch_date.Text = "";
        txt_uanno.Text = "";
        ddl_duplicate_id_card.SelectedValue = "Select";
        ddl_unitform_set.SelectedValue = "Select";
        ddl_shoes_size.SelectedValue = "Select";
        ddl_shoes_set.SelectedValue = "Select";
        ddl_new_id_card.SelectedValue = "Select";
        txt_person_name_material.Text = "";
        txt_receiver_name.Text = "";
        txt_shipping_address.Text = "";

        btn_submit_material.Visible = true;
        btn_update_material.Visible = false;
    
    }

    protected void text_clear_invoice() 
    {
        ddl_billing_type.SelectedValue = "Select";
        ddl_client_invoice.SelectedValue = "Select";
        ddl_state_invoice.SelectedValue = "Select";
        ddl_branch_invoice.SelectedValue = "Select";
        txt_invoice_month_year.Text = "";
        txt_dispatch_date_invoice.Text = "";
        txt_shipping_add_invoice.Text = "";
        txt_person_name.Text = "";

        btn_submit_invoice.Visible = true;
        btn_update_invoice.Visible = false;
    
     }
    protected void gv_dublicate_id_card_RowDataBound(object sender, GridViewRowEventArgs e)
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
            DataRowView dr = (DataRowView)e.Row.DataItem;
            if (dr["approve_record"].ToString() != "Not Approve" && dr["approve_record"].ToString() != "Rejected")
            {


                LinkButton lb1 = e.Row.FindControl("link_edit_dublicate_id") as LinkButton;
                lb1.Visible = false;

            }
        }

        e.Row.Cells[1].Visible = false;
        e.Row.Cells[4].Visible = false;
        e.Row.Cells[7].Visible = false;
        e.Row.Cells[9].Visible = false;
        e.Row.Cells[15].Visible = false;


    }
    protected void gv_dublicate_id_card_PreRender(object sender, EventArgs e)
    {
        try
        {
            // UnitGridView.UseAccessibleHeader = false;
            gv_dublicate_id_card.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }//vinod dont apply catch
    }
}