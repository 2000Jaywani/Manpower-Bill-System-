using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Drawing;

public partial class rm_cm_assign : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }


        if (!IsPostBack)
        {
            ddl_rm_client.Items.Clear();
            ddl_cm_client.Items.Clear();
            ddl_so_jso_client.Items.Clear();
            ddl_ha_client.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("Select CASE WHEN  pay_client_master.client_code  = 'BALIK HK' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BALIC SG' THEN CONCAT( client_name , ' SG') WHEN  pay_client_master.client_code  = 'BAG' THEN CONCAT( client_name , ' HK') WHEN  pay_client_master.client_code  = 'BG' THEN CONCAT( client_name , ' SG') ELSE  client_name  END AS 'client_name', pay_client_master.client_code from pay_client_master INNER JOIN pay_client_state_role_grade ON pay_client_master.COMP_CODE = pay_client_state_role_grade.COMP_CODE and pay_client_master.client_code = pay_client_state_role_grade.client_code WHERE pay_client_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_master.client_code = 'BJH' AND pay_client_state_role_grade.emp_code IN ('" + Session["LOGIN_ID"] + "') and client_active_close='0' group by pay_client_master.client_code ORDER BY client_code", d.con);
            d.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_rm_client.DataSource = dt_item;
                    ddl_rm_client.DataTextField = dt_item.Columns[0].ToString();
                    ddl_rm_client.DataValueField = dt_item.Columns[1].ToString();
                    ddl_rm_client.DataBind();
                    ddl_cm_client.DataSource = dt_item;
                    ddl_cm_client.DataTextField = dt_item.Columns[0].ToString();
                    ddl_cm_client.DataValueField = dt_item.Columns[1].ToString();
                    ddl_cm_client.DataBind();
                    ddl_so_jso_client.DataSource = dt_item;
                    ddl_so_jso_client.DataTextField = dt_item.Columns[0].ToString();
                    ddl_so_jso_client.DataValueField = dt_item.Columns[1].ToString();
                    ddl_so_jso_client.DataBind();
                    ddl_ha_client.DataSource = dt_item;
                    ddl_ha_client.DataTextField = dt_item.Columns[0].ToString();
                    ddl_ha_client.DataValueField = dt_item.Columns[1].ToString();
                    ddl_ha_client.DataBind();
                }
                dt_item.Dispose();

                d.con.Close();
                ddl_rm_client.Items.Insert(0, "Select");
                ddl_cm_client.Items.Insert(0, "Select");
                ddl_so_jso_client.Items.Insert(0, "Select");
                ddl_ha_client.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d.con.Close();
            }

            //System.Data.DataTable dt_item1 = new System.Data.DataTable();
            //MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct state_name from pay_unit_master where comp_code='" + Session["comp_code"] + "'   and client_code='" + Session["client_code"].ToString() + "' ORDER BY client_code", d1.con);
            //d1.con.Open();
            //try
            //{
            //    cmd_item1.Fill(dt_item1);
            //    if (dt_item1.Rows.Count > 0)
            //    {
            //        ddl_rm_state.DataSource = dt_item1;
            //        ddl_rm_state.DataTextField = dt_item1.Columns[0].ToString();
            //        ddl_rm_state.DataBind();
            //        ddl_cm_state.DataSource = dt_item1;
            //        ddl_cm_state.DataTextField = dt_item1.Columns[0].ToString();
            //        ddl_cm_state.DataBind();
            //    }
            //    dt_item1.Dispose();
            //    d1.con.Close();
            //    ddl_rm_state.Items.Insert(0, "Select");
            //}
            //catch (Exception ex) { throw ex; }
            //finally
            //{
            //    d1.con.Close();
            //}

        }

    }

    protected void ddl_rm_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        HiddenField1.Value = "0";
        //rm_text_clear();
        ddl_rm_zone.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct txt_zone from pay_unit_master where comp_code='" + Session["comp_code"] + "'   and client_code='" + ddl_rm_client.SelectedValue + "' AND txt_zone != '' ORDER BY client_code", d1.con);
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_rm_zone.DataSource = dt_item1;
                ddl_rm_zone.DataTextField = dt_item1.Columns[0].ToString();
                ddl_rm_zone.DataBind();
            }
            dt_item1.Dispose();
            d1.con.Close();
            ddl_rm_zone.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }

    }

    protected void ddl_so_jso_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        so_text_clear();
        jso_text_clear();
        ddl_so_jso_zone.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct txt_zone from pay_unit_master where comp_code='" + Session["comp_code"] + "'   and client_code='" + ddl_so_jso_client.SelectedValue + "' AND txt_zone != '' ORDER BY client_code", d1.con);
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_so_jso_zone.DataSource = dt_item1;
                ddl_so_jso_zone.DataTextField = dt_item1.Columns[0].ToString();
                ddl_so_jso_zone.DataBind();
            }
            dt_item1.Dispose();
            d1.con.Close();
            ddl_so_jso_zone.Items.Insert(0, "Select");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }

    }

    protected void ddl_ha_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "3";
        ha_text_clear();
        ddl_ha_zone.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct txt_zone from pay_unit_master where comp_code='" + Session["comp_code"] + "'   and client_code='" + ddl_ha_client.SelectedValue + "' AND txt_zone != '' ORDER BY client_code", d1.con);
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_ha_zone.DataSource = dt_item1;
                ddl_ha_zone.DataTextField = dt_item1.Columns[0].ToString();
                ddl_ha_zone.DataBind();
            }
            dt_item1.Dispose();
            d1.con.Close();
            ddl_ha_zone.Items.Insert(0, "Select");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }

    }



    protected void ddl_so_jso_zone_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_so_jso_zone.SelectedValue != "Select")
        {
            txt_so_left_date.Text = "";
            ddl_so_exit.Items.Clear();
            ddl_employee_new1.Items.Clear();
            txt_jso_left_date.Text = "";
            ddl_jso_exit.Items.Clear();
            ddl_employee_new2.Items.Clear();

            System.Data.DataTable dt_item_so = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_so = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_so_jso_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'JSO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item_so.Fill(dt_item_so);
                if (dt_item_so.Rows.Count > 0)
                {
                    ddl_so_exit.DataSource = dt_item_so;
                    ddl_so_exit.DataTextField = dt_item_so.Columns[0].ToString();
                    ddl_so_exit.DataValueField = dt_item_so.Columns[1].ToString();
                    ddl_so_exit.DataBind();
                }
                dt_item_so.Dispose();
                d1.con.Close();
                ddl_so_exit.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
            System.Data.DataTable dt_item_jso = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_jso = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_so_jso_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'JSO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item_jso.Fill(dt_item_jso);
                if (dt_item_jso.Rows.Count > 0)
                {
                    ddl_jso_exit.DataSource = dt_item_jso;
                    ddl_jso_exit.DataTextField = dt_item_jso.Columns[0].ToString();
                    ddl_jso_exit.DataValueField = dt_item_jso.Columns[1].ToString();
                    ddl_jso_exit.DataBind();
                }
                dt_item_jso.Dispose();
                d1.con.Close();
                ddl_jso_exit.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }

    protected void ddl_employee_type1_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "2";
        HiddenField2.Value = "0";
        if (ddl_employee_type1.SelectedValue != "Select")
        {
            txt_so_left_date.Text = "";
            ddl_employee_new1.Items.Clear();
            d1.con.Open();
            System.Data.DataTable dt_item_type = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_so = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_so_jso_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'SO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            MySqlDataAdapter cmd_item_jso = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_so_jso_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'JSO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            if (ddl_employee_type1.SelectedValue == "SO")
            {

                try
                {
                    cmd_item_so.Fill(dt_item_type);
                    if (dt_item_type.Rows.Count > 0)
                    {
                        ddl_employee_new1.DataSource = dt_item_type;
                        ddl_employee_new1.DataTextField = dt_item_type.Columns[0].ToString();
                        ddl_employee_new1.DataValueField = dt_item_type.Columns[1].ToString();
                        ddl_employee_new1.DataBind();
                    }
                    dt_item_type.Dispose();
                    d1.con.Close();
                    ddl_employee_new1.Items.Insert(0, "Select");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                }
            }
            if (ddl_employee_type1.SelectedValue == "JSO")
            {

                try
                {
                    cmd_item_jso.Fill(dt_item_type);
                    if (dt_item_type.Rows.Count > 0)
                    {
                        ddl_employee_new1.DataSource = dt_item_type;
                        ddl_employee_new1.DataTextField = dt_item_type.Columns[0].ToString();
                        ddl_employee_new1.DataValueField = dt_item_type.Columns[1].ToString();
                        ddl_employee_new1.DataBind();
                    }
                    dt_item_type.Dispose();
                    d1.con.Close();
                    ddl_employee_new1.Items.Insert(0, "Select");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                }
            }
        }
    }

    protected void ddl_employee_type2_SelectedIndexChanged(object sender, EventArgs e)
    {

        HiddenField2.Value = "1";
        hidtab.Value = "2";
        if (ddl_employee_type2.SelectedValue != "Select")
        {

            txt_jso_left_date.Text = "";
            ddl_employee_new2.Items.Clear();
            d1.con.Open();
            System.Data.DataTable dt_item_type = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_so = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_so_jso_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'SO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            MySqlDataAdapter cmd_item_jso = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_so_jso_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'JSO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            if (ddl_employee_type2.SelectedValue == "SO")
            {

                try
                {
                    cmd_item_so.Fill(dt_item_type);
                    if (dt_item_type.Rows.Count > 0)
                    {
                        ddl_employee_new2.DataSource = dt_item_type;
                        ddl_employee_new2.DataTextField = dt_item_type.Columns[0].ToString();
                        ddl_employee_new2.DataValueField = dt_item_type.Columns[1].ToString();
                        ddl_employee_new2.DataBind();
                    }
                    dt_item_type.Dispose();
                    d1.con.Close();
                    ddl_employee_new2.Items.Insert(0, "Select");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                }
            }
            if (ddl_employee_type2.SelectedValue == "JSO")
            {

                try
                {
                    cmd_item_jso.Fill(dt_item_type);
                    if (dt_item_type.Rows.Count > 0)
                    {
                        ddl_employee_new2.DataSource = dt_item_type;
                        ddl_employee_new2.DataTextField = dt_item_type.Columns[0].ToString();
                        ddl_employee_new2.DataValueField = dt_item_type.Columns[1].ToString();
                        ddl_employee_new2.DataBind();
                    }
                    dt_item_type.Dispose();
                    d1.con.Close();
                    ddl_employee_new2.Items.Insert(0, "Select");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                }
            }
        }
    }

    protected void ddl_employee_type3_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_employee_type3.SelectedValue != "Select")
        {

            //txt_ha_left_date.Text = "";
            ddl_employee_new3.Items.Clear();
            d1.con.Open();
            System.Data.DataTable dt_item_type = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_so = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_ha_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_ha_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'SO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            MySqlDataAdapter cmd_item_jso = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name, ' - ', pay_unit_master.unit_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_ha_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_ha_zone.SelectedValue + "' and pay_rm_emp_details.designation = 'JSO' AND pay_rm_emp_details.emp_code is not null ORDER BY pay_rm_emp_details.client_code", d1.con);
            if (ddl_employee_type3.SelectedValue == "SO")
            {

                try
                {
                    cmd_item_so.Fill(dt_item_type);
                    if (dt_item_type.Rows.Count > 0)
                    {
                        ddl_employee_new3.DataSource = dt_item_type;
                        ddl_employee_new3.DataTextField = dt_item_type.Columns[0].ToString();
                        ddl_employee_new3.DataValueField = dt_item_type.Columns[1].ToString();
                        ddl_employee_new3.DataBind();
                    }
                    dt_item_type.Dispose();
                    d1.con.Close();
                    ddl_employee_new3.Items.Insert(0, "Select");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                }
            }
            if (ddl_employee_type3.SelectedValue == "JSO")
            {

                try
                {
                    cmd_item_jso.Fill(dt_item_type);
                    if (dt_item_type.Rows.Count > 0)
                    {
                        ddl_employee_new3.DataSource = dt_item_type;
                        ddl_employee_new3.DataTextField = dt_item_type.Columns[0].ToString();
                        ddl_employee_new3.DataValueField = dt_item_type.Columns[1].ToString();
                        ddl_employee_new3.DataBind();
                    }
                    dt_item_type.Dispose();
                    d1.con.Close();
                    ddl_employee_new3.Items.Insert(0, "Select");
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                }
            }
        }
    }

    protected void ddl_ha_zone_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_ha_zone.SelectedValue != "Select")
        {
            ddl_ha_unit.Items.Clear();
            ddl_ha_exit.Items.Clear();
            ddl_employee_new3.Items.Clear();
            //txt_ha_left_date.Text = "";
            ddl_ha_unit.DataSource = null;
            ddl_ha_unit.DataBind();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct pay_unit_master.UNIT_NAME,pay_unit_master.unit_code from pay_unit_master INNER JOIN pay_rm_emp_details ON pay_unit_master.comp_code = pay_rm_emp_details.comp_code AND pay_unit_master.unit_code = pay_rm_emp_details.unit_code AND pay_unit_master.client_code = pay_rm_emp_details.client_code where pay_unit_master.comp_code='" + Session["comp_code"] + "'  and pay_unit_master.client_code='" + ddl_ha_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_ha_zone.SelectedValue + "' ORDER BY pay_unit_master.client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_ha_unit.DataSource = dt_item;
                    ddl_ha_unit.DataTextField = dt_item.Columns[0].ToString();
                    ddl_ha_unit.DataValueField = dt_item.Columns[1].ToString();
                    ddl_ha_unit.DataBind();
                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_ha_unit.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }

    protected void ddl_ha_unit_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_ha_zone.SelectedValue != "Select")
        {
            //txt_ha_left_date.Text = "";
            ddl_ha_exit.Items.Clear();
            ddl_employee_new3.Items.Clear();
            System.Data.DataTable dt_item_ha = new System.Data.DataTable();
            MySqlDataAdapter cmd_item_ha = new MySqlDataAdapter("select concat (pay_rm_emp_details.emp_name, ' - ', pay_rm_emp_details.state_name) as Employee_Name,emp_code from pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_emp_details.client_code='" + ddl_ha_client.SelectedValue + "' and pay_rm_emp_details.zonal_code = '" + ddl_ha_zone.SelectedValue + "' and pay_rm_emp_details.unit_code = '" + ddl_ha_unit.SelectedValue + "' and pay_rm_emp_details.designation = 'HA' AND pay_rm_emp_details.emp_code != '' AND pay_rm_emp_details.emp_name != '' AND pay_rm_emp_details.state_name != '' AND pay_unit_master.unit_name != '' ORDER BY pay_rm_emp_details.client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item_ha.Fill(dt_item_ha);
                if (dt_item_ha.Rows.Count > 0)
                {
                    ddl_ha_exit.DataSource = dt_item_ha;
                    ddl_ha_exit.DataTextField = dt_item_ha.Columns[0].ToString();
                    ddl_ha_exit.DataValueField = dt_item_ha.Columns[1].ToString();
                    ddl_ha_exit.DataBind();
                }
                dt_item_ha.Dispose();
                d1.con.Close();
                ddl_ha_exit.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }

    //protected void ddl_rm_state_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddl_rm_client.SelectedValue != "Select")
    //    {
    //        ddl_rm_unit.Items.Clear();
    //        ddl_rm_exit.Items.Clear();
    //        ddl_rm_new.Items.Clear();
    //        txt_rm_left_date.Text = "";
    //        ddl_rm_unit.DataSource = null;
    //        ddl_rm_unit.DataBind();
    //        System.Data.DataTable dt_item = new System.Data.DataTable();
    //        MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct UNIT_NAME,unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and client_code='" + ddl_rm_client.SelectedValue + "' and state_name = '" + ddl_rm_state.SelectedValue + "' ORDER BY client_code", d1.con);
    //        d1.con.Open();
    //        try
    //        {
    //            cmd_item.Fill(dt_item);
    //            if (dt_item.Rows.Count > 0)
    //            {
    //                ddl_rm_unit.DataSource = dt_item;
    //                ddl_rm_unit.DataTextField = dt_item.Columns[0].ToString();
    //                ddl_rm_unit.DataValueField = dt_item.Columns[1].ToString();
    //                ddl_rm_unit.DataBind();
    //            }
    //            dt_item.Dispose();

    //            d1.con.Close();
    //            ddl_rm_unit.Items.Insert(0, "Select");
    //        }
    //        catch (Exception ex) { throw ex; }
    //        finally
    //        {
    //            d1.con.Close();
    //        }
    //    }
    //}
    protected void ddl_rm_zone_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_rm_zone.SelectedValue != "Select")
        {
            txt_rm_left_date.Text = "";
            ddl_rm_exit.Items.Clear();
            ddl_rm_new.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select  concat (pay_rm_details.rm_name, ' - ', pay_rm_details.state, ' - ', pay_rm_details.unit_name) as Employee_Name,emp_code from pay_rm_details INNER JOIN pay_cluster_details ON pay_rm_details.cluster_code = pay_cluster_details.cluster_code AND pay_rm_details.comp_code = pay_cluster_details.comp_code AND pay_rm_details.client_code = pay_cluster_details.client_code where pay_rm_details.comp_code='" + Session["comp_code"] + "'  and pay_rm_details.client_code='" + ddl_rm_client.SelectedValue + "' and pay_cluster_details.zone_name = '" + ddl_rm_zone.SelectedValue + "' AND pay_rm_details.rm_name != '' AND pay_rm_details.state != '' AND pay_rm_details.unit_name != '' ORDER BY pay_rm_details.client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_rm_exit.DataSource = dt_item;
                    ddl_rm_exit.DataTextField = dt_item.Columns[0].ToString();
                    ddl_rm_exit.DataValueField = dt_item.Columns[1].ToString();
                    ddl_rm_exit.DataBind();
                    ddl_rm_new.DataSource = dt_item;
                    ddl_rm_new.DataTextField = dt_item.Columns[0].ToString();
                    ddl_rm_new.DataValueField = dt_item.Columns[1].ToString();
                    ddl_rm_new.DataBind();
                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_rm_exit.Items.Insert(0, "Select");
                ddl_rm_new.Items.Insert(0, "Select");

            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }

            System.Data.DataTable dt_item1 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("SELECT  cluster_name, pay_cluster_details.cluster_code FROM pay_cluster_details INNER JOIN pay_rm_details ON pay_rm_details.comp_code = pay_cluster_details.comp_code AND pay_rm_details.client_code = pay_cluster_details.client_code AND pay_rm_details.cluster_code = pay_cluster_details.cluster_code WHERE pay_cluster_details.comp_code = '" + Session["comp_code"] + "' AND pay_cluster_details.client_code = '" + ddl_rm_client.SelectedValue + "' AND zone_name = '" + ddl_rm_zone.SelectedValue + "' GROUP BY pay_cluster_details.cluster_code ", d1.con);
            d1.con.Open();
            try
            {
                cmd_item1.Fill(dt_item1);
                if (dt_item1.Rows.Count > 0)
                {
                    ddl_rm_cluster_for_change.DataSource = dt_item1;
                    ddl_rm_cluster_for_change.DataTextField = dt_item1.Columns[0].ToString();
                    ddl_rm_cluster_for_change.DataValueField = dt_item1.Columns[1].ToString();
                    ddl_rm_cluster_for_change.DataBind();
                    ddl_rm_cluster_for_assign.DataSource = dt_item1;
                    ddl_rm_cluster_for_assign.DataTextField = dt_item1.Columns[0].ToString();
                    ddl_rm_cluster_for_assign.DataValueField = dt_item1.Columns[1].ToString();
                    ddl_rm_cluster_for_assign.DataBind();
                }
                dt_item1.Dispose();

                d1.con.Close();
                ddl_rm_cluster_for_change.Items.Insert(0, "Select");
                ddl_rm_cluster_for_assign.Items.Insert(0, "Select");

            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }

    }

    protected void btn_so_assign_Click(object sender, EventArgs e)
    {
        try
        {

            string sql = "SELECT comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth, gender, working_hrs, email_id, alternate_email_id, present_address, city, pin_code, mob_no1, mob_no2, joining_date, adhar_no, pan_number, nationality, bank_holder_name, bank_name, bank_ac_no, IFSC_code, NFD_IFD, nominee_name, nominee_relation, nominee_birth_date, nominee_address, qualification1, year_of_passing1, qualification2, year_of_passing2, qualification3, year_of_passing3, original_photo, original_adhar_card, EMP_ADHAR_PAN, bank_passbook, offer_letter, salary_amount, link_end_date, send_email_flag, rejected_reason, rejected_by, zonal_code, so_jso_code, so_jso_name, rm_emp_code, rm_emp_name, rm_unit_code, rm_unit_name, send_link_by, last_updated, cluster_code, other1, other2, other3, other4, document_file_1, document_file_2, document_file_3, admin_upload, license_reject_reason, licensing_approve_date, link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime, integration_report_flag, title, Middle_name, Last_name FROM pay_rm_emp_details WHERE client_code='" + ddl_so_jso_client.SelectedValue + "' and zonal_code ='" + ddl_so_jso_zone.SelectedValue + "' and so_jso_code='" + ddl_so_exit.SelectedValue + "'";
            d.operation("insert into pay_rm_emp_details_history (comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth,gender,working_hrs,email_id,alternate_email_id,present_address,city,pin_code,mob_no1,mob_no2,joining_date,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,NFD_IFD,nominee_name,nominee_relation,nominee_birth_date,nominee_address,qualification1,year_of_passing1,qualification2,year_of_passing2,qualification3,year_of_passing3,original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,offer_letter,salary_amount,link_end_date,send_email_flag,rejected_reason,rejected_by,zonal_code,so_jso_code,so_jso_name,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,send_link_by,last_updated,cluster_code,other1,other2,other3,other4,document_file_1,document_file_2,document_file_3,admin_upload,license_reject_reason,licensing_approve_date,link_send_datetime,emp_data_datetime,appo_letter_sent_datetime,IHMS_Approved_datetime,Offer_Letter_Sent_datetime,Offer_Letter_Accepted_datetime,Offer_Letter_Rejected_datetime,BM_Approved_datetime,ZM_Rejected_datetime,IHMS_Rejected_datetime,Joining_Letter_Sent_datetime,Employee_Joined_datetime,appo_letter_accepted_datetime,appo_letter_rejected_datetime,Approved_by_Licensing_Team_datetime,Rejected_by_Licensing_Team_datetime,integration_report_flag,title,Middle_name,Last_name) " + sql);
            
            string state_name = "", unit_code = "", branch_manager = "", rm_code = "", rm_name = "", cluster_code = "";
            d1.con.Open();
            MySqlCommand cmd1 = new MySqlCommand("SELECT state_name, unit_code,branch_manager, rm_code, rm_name, cluster_code from pay_rm_emp_details WHERE client_code='" + ddl_so_jso_client.SelectedValue + "' and zonal_code ='" + ddl_so_jso_zone.SelectedValue + "' and emp_code='" + ddl_employee_new1.SelectedValue + "'", d1.con);

            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.Read())
            {
                state_name = dr1.GetValue(0).ToString();
                unit_code = dr1.GetValue(1).ToString();
                branch_manager = dr1.GetValue(2).ToString();
                rm_code = dr1.GetValue(3).ToString();
                rm_name = dr1.GetValue(4).ToString();
                cluster_code = dr1.GetValue(5).ToString();
            }
            d1.con.Close();
            int result = 0;
            result = d.operation("update pay_user_master INNER JOIN pay_rm_emp_details ON pay_user_master.LOGIN_ID = pay_rm_emp_details.emp_code AND pay_user_master.COMP_CODE = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code set pay_user_master.UNIT_CODE = '" + unit_code + "' where pay_user_master.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_user_master.LOGIN_ID IN (select pay_rm_emp_details.emp_code from pay_rm_emp_details where pay_rm_emp_details.so_jso_code = '" + ddl_so_exit.SelectedValue + "')");

            result = d.operation("update pay_rm_emp_details set state_name = '" + state_name + "', unit_code = '" + unit_code + "', branch_manager = '" + branch_manager + "', rm_code = '" + rm_code + "', rm_name = '" + rm_name + "', so_jso_code = '" + ddl_employee_new1.SelectedValue + "', so_jso_name = '" + ddl_employee_new1.SelectedItem + "', cluster_code = '" + cluster_code + "'  where client_code='" + ddl_so_jso_client.SelectedValue + "' and zonal_code ='" + ddl_so_jso_zone.SelectedValue + "' and so_jso_code='" + ddl_so_exit.SelectedValue + "'");

            result = d.operation("update pay_employee_master set UNIT_CODE = '" + unit_code + "', client_wise_state = '" + state_name + "', rm_code = '" + rm_code + "', so_code ='" + ddl_employee_new1.SelectedValue + "', cluster_code =  '" + cluster_code + "' where client_code='" + ddl_so_jso_client.SelectedValue + "' and so_code='" + ddl_so_exit.SelectedValue + "'");

            result = d.operation("update pay_rm_emp_details set left_date = str_to_date('" + txt_so_left_date.Text + "','%d/%m/%Y'),replace_so_jso='" + ddl_employee_new1.SelectedValue + "' where client_code='" + ddl_so_jso_client.SelectedValue + "' and emp_code='" + ddl_so_exit.SelectedValue + "'");

            

            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('SO Assign Successfully !!');", true);
                txt_so_left_date.Text = "";
                so_text_clear();
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally { d1.con.Close(); }
    }

    protected void btn_jso_assign_Click(object sender, EventArgs e)
    {
        try
        {
            string sql = "SELECT comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth, gender, working_hrs, email_id, alternate_email_id, present_address, city, pin_code, mob_no1, mob_no2, joining_date, adhar_no, pan_number, nationality, bank_holder_name, bank_name, bank_ac_no, IFSC_code, NFD_IFD, nominee_name, nominee_relation, nominee_birth_date, nominee_address, qualification1, year_of_passing1, qualification2, year_of_passing2, qualification3, year_of_passing3, original_photo, original_adhar_card, EMP_ADHAR_PAN, bank_passbook, offer_letter, salary_amount, link_end_date, send_email_flag, rejected_reason, rejected_by, zonal_code, so_jso_code, so_jso_name, rm_emp_code, rm_emp_name, rm_unit_code, rm_unit_name, send_link_by, last_updated, cluster_code, other1, other2, other3, other4, document_file_1, document_file_2, document_file_3, admin_upload, license_reject_reason, licensing_approve_date, link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime, integration_report_flag, title, Middle_name, Last_name FROM pay_rm_emp_details WHERE client_code='" + ddl_so_jso_client.SelectedValue + "' and zonal_code ='" + ddl_so_jso_zone.SelectedValue + "' and so_jso_code='" + ddl_jso_exit.SelectedValue + "'";
            d.operation("insert into pay_rm_emp_details_history (comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth,gender,working_hrs,email_id,alternate_email_id,present_address,city,pin_code,mob_no1,mob_no2,joining_date,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,NFD_IFD,nominee_name,nominee_relation,nominee_birth_date,nominee_address,qualification1,year_of_passing1,qualification2,year_of_passing2,qualification3,year_of_passing3,original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,offer_letter,salary_amount,link_end_date,send_email_flag,rejected_reason,rejected_by,zonal_code,so_jso_code,so_jso_name,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,send_link_by,last_updated,cluster_code,other1,other2,other3,other4,document_file_1,document_file_2,document_file_3,admin_upload,license_reject_reason,licensing_approve_date,link_send_datetime,emp_data_datetime,appo_letter_sent_datetime,IHMS_Approved_datetime,Offer_Letter_Sent_datetime,Offer_Letter_Accepted_datetime,Offer_Letter_Rejected_datetime,BM_Approved_datetime,ZM_Rejected_datetime,IHMS_Rejected_datetime,Joining_Letter_Sent_datetime,Employee_Joined_datetime,appo_letter_accepted_datetime,appo_letter_rejected_datetime,Approved_by_Licensing_Team_datetime,Rejected_by_Licensing_Team_datetime,integration_report_flag,title,Middle_name,Last_name) " + sql);
            string state_name = "", unit_code = "", branch_manager = "", rm_code = "", rm_name = "", cluster_code = "";
            d1.con.Open();
            MySqlCommand cmd1 = new MySqlCommand("SELECT state_name, unit_code,branch_manager, rm_code, rm_name, cluster_code from pay_rm_emp_details WHERE client_code='" + ddl_so_jso_client.SelectedValue + "' and zonal_code ='" + ddl_so_jso_zone.SelectedValue + "' and emp_code='" + ddl_employee_new2.SelectedValue + "'", d1.con);

            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.Read())
            {
                state_name = dr1.GetValue(0).ToString();
                unit_code = dr1.GetValue(1).ToString();
                branch_manager = dr1.GetValue(2).ToString();
                rm_code = dr1.GetValue(3).ToString();
                rm_name = dr1.GetValue(4).ToString();
                cluster_code = dr1.GetValue(5).ToString();
            }
            d1.con.Close();
            int result = 0;
            result = d.operation("update pay_user_master INNER JOIN pay_rm_emp_details ON pay_user_master.LOGIN_ID = pay_rm_emp_details.emp_code AND pay_user_master.COMP_CODE = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code set pay_user_master.UNIT_CODE = '" + unit_code + "' where pay_user_master.client_code='" + ddl_so_jso_client.SelectedValue + "' and pay_user_master.LOGIN_ID IN (select pay_rm_emp_details.emp_code from pay_rm_emp_details where pay_rm_emp_details.so_jso_code = '" + ddl_jso_exit.SelectedValue + "')");

            result = d.operation("update pay_rm_emp_details set state_name = '" + state_name + "', unit_code = '" + unit_code + "', branch_manager = '" + branch_manager + "', rm_code = '" + rm_code + "', rm_name = '" + rm_name + "', so_jso_code = '" + ddl_employee_new2.SelectedValue + "', so_jso_name = '" + ddl_employee_new2.SelectedItem + "', cluster_code = '" + cluster_code + "' where client_code='" + ddl_so_jso_client.SelectedValue + "' and zonal_code ='" + ddl_so_jso_zone.SelectedValue + "' and so_jso_code='" + ddl_jso_exit.SelectedValue + "'");

            result = d.operation("update pay_employee_master set UNIT_CODE = '" + unit_code + "', client_wise_state = '" + state_name + "', rm_code = '" + rm_code + "', so_code ='" + ddl_employee_new2.SelectedValue + "', cluster_code =  '" + cluster_code + "' where client_code='" + ddl_so_jso_client.SelectedValue + "' and so_code='" + ddl_jso_exit.SelectedValue + "'");

            result = d.operation("update pay_rm_emp_details set left_date = str_to_date('" + txt_jso_left_date.Text + "','%d/%m/%Y'), replace_so_jso='" + ddl_employee_new2.SelectedValue + "'  where client_code='" + ddl_so_jso_client.SelectedValue + "' and emp_code='" + ddl_jso_exit.SelectedValue + "'");

            

            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('JSO Assign Successfully !!');", true);
                txt_jso_left_date.Text = "";
                jso_text_clear();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void btn_ha_assign_Click(object sender, EventArgs e)
    {
        try
        {
            string sql = "SELECT comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth, gender, working_hrs, email_id, alternate_email_id, present_address, city, pin_code, mob_no1, mob_no2, joining_date, adhar_no, pan_number, nationality, bank_holder_name, bank_name, bank_ac_no, IFSC_code, NFD_IFD, nominee_name, nominee_relation, nominee_birth_date, nominee_address, qualification1, year_of_passing1, qualification2, year_of_passing2, qualification3, year_of_passing3, original_photo, original_adhar_card, EMP_ADHAR_PAN, bank_passbook, offer_letter, salary_amount, link_end_date, send_email_flag, rejected_reason, rejected_by, zonal_code, so_jso_code, so_jso_name, rm_emp_code, rm_emp_name, rm_unit_code, rm_unit_name, send_link_by, last_updated, cluster_code, other1, other2, other3, other4, document_file_1, document_file_2, document_file_3, admin_upload, license_reject_reason, licensing_approve_date, link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime, integration_report_flag, title, Middle_name, Last_name FROM pay_rm_emp_details WHERE client_code='" + ddl_ha_client.SelectedValue + "' and zonal_code ='" + ddl_ha_zone.SelectedValue + "' and unit_code ='" + ddl_ha_unit.SelectedValue + "' and emp_code='" + ddl_ha_exit.SelectedValue + "'";
            d.operation("insert into pay_rm_emp_details_history (comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth,gender,working_hrs,email_id,alternate_email_id,present_address,city,pin_code,mob_no1,mob_no2,joining_date,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,NFD_IFD,nominee_name,nominee_relation,nominee_birth_date,nominee_address,qualification1,year_of_passing1,qualification2,year_of_passing2,qualification3,year_of_passing3,original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,offer_letter,salary_amount,link_end_date,send_email_flag,rejected_reason,rejected_by,zonal_code,so_jso_code,so_jso_name,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,send_link_by,last_updated,cluster_code,other1,other2,other3,other4,document_file_1,document_file_2,document_file_3,admin_upload,license_reject_reason,licensing_approve_date,link_send_datetime,emp_data_datetime,appo_letter_sent_datetime,IHMS_Approved_datetime,Offer_Letter_Sent_datetime,Offer_Letter_Accepted_datetime,Offer_Letter_Rejected_datetime,BM_Approved_datetime,ZM_Rejected_datetime,IHMS_Rejected_datetime,Joining_Letter_Sent_datetime,Employee_Joined_datetime,appo_letter_accepted_datetime,appo_letter_rejected_datetime,Approved_by_Licensing_Team_datetime,Rejected_by_Licensing_Team_datetime,integration_report_flag,title,Middle_name,Last_name) " + sql);
            string state_name = "", unit_code = "", branch_manager = "", rm_code = "", rm_name = "", cluster_code = "";
            d1.con.Open();
            MySqlCommand cmd1 = new MySqlCommand("SELECT state_name, unit_code,branch_manager, rm_code, rm_name, cluster_code from pay_rm_emp_details WHERE client_code='" + ddl_ha_client.SelectedValue + "' and zonal_code ='" + ddl_ha_zone.SelectedValue + "' and emp_code='" + ddl_employee_new3.SelectedValue + "'", d1.con);

            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.Read())
            {
                state_name = dr1.GetValue(0).ToString();
                unit_code = dr1.GetValue(1).ToString();
                branch_manager = dr1.GetValue(2).ToString();
                rm_code = dr1.GetValue(3).ToString();
                rm_name = dr1.GetValue(4).ToString();
                cluster_code = dr1.GetValue(5).ToString();
            }
            d1.con.Close();
            int result = 0;
            result = d.operation("update pay_user_master set UNIT_CODE = '" + unit_code + "' where client_code='" + ddl_ha_client.SelectedValue + "' and LOGIN_ID='" + ddl_ha_exit.SelectedValue + "'");

            result = d.operation("update pay_rm_emp_details set state_name = '" + state_name + "', unit_code = '" + unit_code + "', branch_manager = '" + branch_manager + "', rm_code = '" + rm_code + "', rm_name = '" + rm_name + "', so_jso_code = '" + ddl_employee_new3.SelectedValue + "', so_jso_name = '" + ddl_employee_new3.SelectedItem + "', cluster_code = '" + cluster_code + "'  where client_code='" + ddl_ha_client.SelectedValue + "' and zonal_code ='" + ddl_ha_zone.SelectedValue + "' and emp_code='" + ddl_ha_exit.SelectedValue + "'");

            result = d.operation("update pay_employee_master set UNIT_CODE = '" + unit_code + "', client_wise_state = '" + state_name + "', rm_code = '" + rm_code + "', so_code ='" + ddl_employee_new3.SelectedValue + "', cluster_code =  '" + cluster_code + "' where client_code='" + ddl_ha_client.SelectedValue + "' and emp_code='" + ddl_ha_exit.SelectedValue + "'");

            
            
            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('HA Assign Successfully !!');", true);
                
                ha_text_clear();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void btn_rm_assign_Click(object sender, EventArgs e)
    {
        try
        {
            string sql = "SELECT comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth, gender, working_hrs, email_id, alternate_email_id, present_address, city, pin_code, mob_no1, mob_no2, joining_date, adhar_no, pan_number, nationality, bank_holder_name, bank_name, bank_ac_no, IFSC_code, NFD_IFD, nominee_name, nominee_relation, nominee_birth_date, nominee_address, qualification1, year_of_passing1, qualification2, year_of_passing2, qualification3, year_of_passing3, original_photo, original_adhar_card, EMP_ADHAR_PAN, bank_passbook, offer_letter, salary_amount, link_end_date, send_email_flag, rejected_reason, rejected_by, zonal_code, so_jso_code, so_jso_name, rm_emp_code, rm_emp_name, rm_unit_code, rm_unit_name, send_link_by, last_updated, cluster_code, other1, other2, other3, other4, document_file_1, document_file_2, document_file_3, admin_upload, license_reject_reason, licensing_approve_date, link_send_datetime, emp_data_datetime, appo_letter_sent_datetime, IHMS_Approved_datetime, Offer_Letter_Sent_datetime, Offer_Letter_Accepted_datetime, Offer_Letter_Rejected_datetime, BM_Approved_datetime, ZM_Rejected_datetime, IHMS_Rejected_datetime, Joining_Letter_Sent_datetime, Employee_Joined_datetime, appo_letter_accepted_datetime, appo_letter_rejected_datetime, Approved_by_Licensing_Team_datetime, Rejected_by_Licensing_Team_datetime, integration_report_flag, title, Middle_name, Last_name FROM pay_rm_emp_details WHERE client_code='" + ddl_rm_client.SelectedValue + "' and zonal_code ='" + ddl_rm_zone.SelectedValue + "' and rm_code='" + ddl_rm_exit.SelectedValue + "'";
            d.operation("insert into pay_rm_emp_details_history (comp_code, emp_code, client_code, client_name, state_name, unit_code, branch_manager, rm_code, rm_name, designation, level, emp_name, father_name, relation, date_of_birth,gender,working_hrs,email_id,alternate_email_id,present_address,city,pin_code,mob_no1,mob_no2,joining_date,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,IFSC_code,NFD_IFD,nominee_name,nominee_relation,nominee_birth_date,nominee_address,qualification1,year_of_passing1,qualification2,year_of_passing2,qualification3,year_of_passing3,original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,offer_letter,salary_amount,link_end_date,send_email_flag,rejected_reason,rejected_by,zonal_code,so_jso_code,so_jso_name,rm_emp_code,rm_emp_name,rm_unit_code,rm_unit_name,send_link_by,last_updated,cluster_code,other1,other2,other3,other4,document_file_1,document_file_2,document_file_3,admin_upload,license_reject_reason,licensing_approve_date,link_send_datetime,emp_data_datetime,appo_letter_sent_datetime,IHMS_Approved_datetime,Offer_Letter_Sent_datetime,Offer_Letter_Accepted_datetime,Offer_Letter_Rejected_datetime,BM_Approved_datetime,ZM_Rejected_datetime,IHMS_Rejected_datetime,Joining_Letter_Sent_datetime,Employee_Joined_datetime,appo_letter_accepted_datetime,appo_letter_rejected_datetime,Approved_by_Licensing_Team_datetime,Rejected_by_Licensing_Team_datetime,integration_report_flag,title,Middle_name,Last_name) " + sql);
            string state_name = "", unit_code = "", branch_manager = "", rm_name = "", cluster_code = "";
            d1.con.Open();
            MySqlCommand cmd1 = new MySqlCommand("SELECT pay_rm_details.state, pay_rm_details.unit_code,pay_cluster_details.cluster_name, pay_rm_details.rm_name, pay_cluster_details.cluster_code from pay_rm_details INNER JOIN pay_cluster_details ON pay_rm_details.cluster_code = pay_cluster_details.cluster_code AND pay_rm_details.comp_code = pay_cluster_details.comp_code AND pay_rm_details.client_code = pay_cluster_details.client_code WHERE pay_rm_details.client_code='" + ddl_rm_client.SelectedValue + "' and pay_cluster_details.zone_name ='" + ddl_rm_zone.SelectedValue + "' and pay_rm_details.emp_code='" + ddl_rm_new.SelectedValue + "'", d1.con);
            
            MySqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.Read())
            {
                state_name = dr1.GetValue(0).ToString();
                unit_code = dr1.GetValue(1).ToString();
                branch_manager = dr1.GetValue(2).ToString();
                rm_name = dr1.GetValue(3).ToString();
                cluster_code = dr1.GetValue(4).ToString();
            }
            d1.con.Close();
            int result = 0;
            result = d.operation("update pay_user_master INNER JOIN pay_rm_emp_details ON pay_user_master.LOGIN_ID = pay_rm_emp_details.emp_code AND pay_user_master.COMP_CODE = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code set pay_user_master.UNIT_CODE = '" + unit_code + "' where pay_user_master.client_code='" + ddl_rm_client.SelectedValue + "' and pay_user_master.LOGIN_ID IN (select pay_rm_emp_details.emp_code from pay_rm_emp_details where pay_rm_emp_details.rm_code = '" + ddl_rm_exit.SelectedValue + "')");
            result = d.operation("update pay_rm_emp_details set state_name = '" + state_name + "', unit_code = '" + unit_code + "', branch_manager = '" + branch_manager + "', rm_code ='" + ddl_rm_new.SelectedValue + "',rm_name='" + rm_name + "', cluster_code =  '" + cluster_code + "' where client_code='" + ddl_rm_client.SelectedValue + "'  and zonal_code ='" + ddl_rm_zone.SelectedValue + "' and rm_code='" + ddl_rm_exit.SelectedValue + "'");
            result = d.operation("update pay_employee_master set UNIT_CODE = '" + unit_code + "', client_wise_state = '" + state_name + "', rm_code ='" + ddl_rm_new.SelectedValue + "', cluster_code =  '" + cluster_code + "' where client_code='" + ddl_rm_client.SelectedValue + "' and rm_code='" + ddl_rm_exit.SelectedValue + "'");
            result = d.operation("update pay_rm_details set left_date = str_to_date('" + txt_rm_left_date.Text + "','%d/%m/%Y'),replace_rm='" + ddl_rm_new.SelectedValue + "' where client_code='" + ddl_rm_client.SelectedValue + "' and emp_code='" + ddl_rm_exit.SelectedValue + "'");
            
            

            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('RM Assign Successfully !!');", true);
                txt_rm_left_date.Text = "";
                rm_text_clear();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void rm_text_clear()
    {
        ddl_rm_client.Items.Clear();
        ddl_rm_zone.Items.Clear();
        ddl_rm_exit.Items.Clear();
        ddl_rm_new.Items.Clear();
        txt_rm_left_date.Text = "";
    }

    protected void so_text_clear()
    {
        ddl_so_jso_zone.Items.Clear();
        ddl_employee_new1.Items.Clear();
        txt_so_left_date.Text = "";
    }

    protected void jso_text_clear()
    {
        ddl_so_jso_zone.Items.Clear();
        ddl_employee_new2.Items.Clear();
        txt_jso_left_date.Text = "";
    }

    protected void ha_text_clear()
    {
        ddl_ha_zone.Items.Clear();
        ddl_ha_exit.Items.Clear();
        ddl_employee_new3.Items.Clear();
        //txt_ha_left_date.Text = "";
    }

    protected void btn_rm_cluster_change_Click(object sender, EventArgs e)
    {
        try
        {
            int result = 0;
            result = d.operation("update pay_rm_details set cluster_code ='" + ddl_rm_cluster_for_assign.SelectedValue + "' where client_code='" + ddl_rm_client.SelectedValue + "'  and zonal_code ='" + ddl_rm_zone.SelectedValue + "' and cluster_code='" + ddl_rm_cluster_for_change.SelectedValue + "' and emp_code='" + ddl_rm_cluster.SelectedValue + "'");
            result = d.operation("update pay_rm_emp_details set cluster_code ='" + ddl_rm_cluster_for_assign.SelectedValue + "' where client_code='" + ddl_rm_client.SelectedValue + "'  and zonal_code ='" + ddl_rm_zone.SelectedValue + "' and cluster_code='" + ddl_rm_cluster_for_change.SelectedValue + "' and rm_code='" + ddl_rm_cluster.SelectedValue + "'");
            result = d.operation("update pay_employee_master set cluster_code ='" + ddl_rm_cluster_for_assign.SelectedValue + "' where client_code='" + ddl_rm_client.SelectedValue + "'  and zonal_code ='" + ddl_rm_zone.SelectedValue + "' and cluster_code='" + ddl_rm_cluster_for_change.SelectedValue + "' and rm_code='" + ddl_rm_cluster.SelectedValue + "'");

            if (result > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('RM Cluster Change Successfully !!');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void ddl_rm_cluster_for_change_SelectedIndexChanged(object sender, EventArgs e)
    {
        HiddenField1.Value = "1";
        if (ddl_rm_cluster_for_change.SelectedValue != "Select")
        {

            ddl_rm_cluster.Items.Clear();
            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select  rm_name,emp_code from pay_rm_details where comp_code='" + Session["comp_code"] + "'  and client_code='" + ddl_rm_client.SelectedValue + "' and zonal_code = '" + ddl_rm_zone.SelectedValue + "' and cluster_code = '" + ddl_rm_cluster_for_change.SelectedValue + "' ORDER BY client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_rm_cluster.DataSource = dt_item;
                    ddl_rm_cluster.DataTextField = dt_item.Columns[0].ToString();
                    ddl_rm_cluster.DataValueField = dt_item.Columns[1].ToString();
                    ddl_rm_cluster.DataBind();

                }
                dt_item.Dispose();
                ddl_rm_cluster.Items.Insert(0, "Select");

            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }

    protected void ddl_cm_client_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        ddl_cm_state.Items.Clear();
        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select distinct state_name from pay_unit_master where comp_code='" + Session["comp_code"] + "'   and client_code='" + ddl_cm_client.SelectedValue + "' ORDER BY client_code", d1.con);
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_cm_state.DataSource = dt_item1;
                ddl_cm_state.DataTextField = dt_item1.Columns[0].ToString();
                ddl_cm_state.DataBind();

            }
            dt_item1.Dispose();
            d1.con.Close();
            ddl_cm_state.Items.Insert(0, "Select");

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }
    }

    protected void ddl_cm_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidtab.Value = "1";
        if (ddl_cm_client.SelectedValue != "Select")
        {
            ddl_cm_unit_code.DataSource = null;
            ddl_cm_unit_code.DataBind();

            System.Data.DataTable dt_item = new System.Data.DataTable();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select distinct UNIT_NAME,unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "'  and client_code='" + ddl_cm_client.SelectedValue + "' and state_name = '" + ddl_cm_state.SelectedValue + "' ORDER BY client_code", d1.con);
            d1.con.Open();
            try
            {
                cmd_item.Fill(dt_item);
                if (dt_item.Rows.Count > 0)
                {
                    ddl_cm_unit_code.DataSource = dt_item;
                    ddl_cm_unit_code.DataTextField = dt_item.Columns[0].ToString();
                    ddl_cm_unit_code.DataValueField = dt_item.Columns[1].ToString();
                    ddl_cm_unit_code.DataBind();

                }
                dt_item.Dispose();

                d1.con.Close();
                ddl_cm_unit_code.Items.Insert(0, "Select");
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                d1.con.Close();
            }
        }
    }
    protected void ddl_cm_unit_code_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btn_cm_assign_Click(object sender, EventArgs e)
    {

    }


}