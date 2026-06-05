using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Drawing;
using System.Configuration;
using System.Web.UI.DataVisualization.Charting;
using System.Windows.Forms;
using System.Web;


public partial class client_dashboard : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();
    public string total_employee = "0", andriod_login = "0", t_emp_count = "0", cleaning_images = "0", ID_Card = "0", emp_track = "0", pend_doc_Count = "0", Tot_branch = "0", uni_count = "0", uniform_dispatch = "0", uniform_not_dispatch = "0";

    public string Id_card_dispatch = "0", Id_card_not_dispatch = "0", comsume_pend_material = "0", disp_material = "0", pend_material = "0", deep_cleanimg = "0", pest_control_img = "0", fireExtinguisher = "0";
    protected void Page_Load(object sender, EventArgs e)
    {//vinod
        //  get_roll();//vikas
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {
            //    string client_code = Session["CLIENT_CODE"].ToString();
            if (Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                client_name1();
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                client_name1();
            }

        }
    }

    protected void client_name1()
    {

        ddl_client_name.Items.Clear();
        System.Data.DataTable dt_item = new System.Data.DataTable();
        MySqlDataAdapter cmd_item = null;

        if (Session["login_type"].ToString() == "HO")
        {
            cmd_item = new MySqlDataAdapter("select distinct Client_name,pay_client_state_role_grade.client_code from pay_client_master inner join pay_client_state_role_grade on pay_client_master.client_code=pay_client_state_role_grade.client_code inner join pay_user_master on pay_client_master.client_code = pay_user_master.client_code and pay_client_master.comp_code = pay_user_master.comp_code  where pay_client_state_role_grade.comp_code='" + Session["comp_code"].ToString() + "' and client_active_close='0'   and pay_client_master.client_code='" + Session["CLIENT_CODE"].ToString() + "' ORDER BY client_code", d.con);
        }
        else if (Session["login_type"].ToString() == "Region")
        {
            cmd_item = new MySqlDataAdapter("select distinct Client_name,pay_client_state_role_grade.client_code from pay_client_master inner join pay_client_state_role_grade on pay_client_master.client_code=pay_client_state_role_grade.client_code inner join pay_user_master on pay_client_master.client_code = pay_user_master.client_code and pay_client_master.comp_code = pay_user_master.comp_code  where pay_client_state_role_grade.comp_code='" + Session["comp_code"].ToString() + "' and client_active_close='0'    AND pay_client_master.client_code = '" + Session["client_code"].ToString() + "' and client_zone='" + Session["ZONE_NAME"].ToString() + "' AND LOGIN_ID = '" + Session["LOGIN_ID"].ToString() + "' ORDER BY client_code", d.con);
        }
        else if (Session["login_type"].ToString() == "Zone")
        {
            cmd_item = new MySqlDataAdapter("select distinct Client_name,pay_client_state_role_grade.client_code from pay_client_master inner join pay_client_state_role_grade on pay_client_master.client_code=pay_client_state_role_grade.client_code inner join pay_user_master on pay_client_master.client_code = pay_user_master.client_code and pay_client_master.comp_code = pay_user_master.comp_code  where pay_client_state_role_grade.comp_code='" + Session["comp_code"].ToString() + "' and client_active_close='0'     and client_zone='" + Session["ZONE_NAME"].ToString() + "' AND LOGIN_ID = '" + Session["LOGIN_ID"].ToString() + "' ORDER BY client_code", d.con);
        }
        else if (Session["login_type"].ToString() == "Unit")
        {
            cmd_item = new MySqlDataAdapter("select distinct Client_name,pay_client_state_role_grade.client_code from pay_client_master inner join pay_client_state_role_grade on pay_client_master.client_code=pay_client_state_role_grade.client_code inner join pay_user_master on pay_client_master.client_code = pay_user_master.client_code and pay_client_master.comp_code = pay_user_master.comp_code  where pay_client_state_role_grade.comp_code='" + Session["comp_code"].ToString() + "' and client_active_close='0'     and pay_user_master.UNIT_CODE='" + Session["unit_code"].ToString() + "' ORDER BY client_code", d.con);
        }
        else
        {
            cmd_item = new MySqlDataAdapter("select distinct Client_name,pay_client_state_role_grade.client_code from pay_client_master inner join pay_client_state_role_grade on pay_client_master.client_code=pay_client_state_role_grade.client_code  where pay_client_state_role_grade.comp_code='" + Session["comp_code"].ToString() + "' and client_active_close='0' and emp_code='" + Session["LOGIN_ID"].ToString() + "' ORDER BY client_code", d.con);
        }
        d.con.Open();
        try
        {
            cmd_item.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_client_name.DataSource = dt_item;
                ddl_client_name.DataTextField = dt_item.Columns[0].ToString();
                ddl_client_name.DataValueField = dt_item.Columns[1].ToString();
                ddl_client_name.DataBind();
            }
            dt_item.Dispose();
            d.con.Close();
            ddl_client_name.Items.Insert(0, "Select");
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }

    protected void ddl_client_name_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddl_client_name.SelectedValue != "Select")
        {
            try
            {
                display_total_gv();
                IDCARD_dispatch_all_cnt();
                KYC_PENDING();
                display_total_branch();
                deep_clean_img();
                display_uniform_tracking1();
                display_work_images();
                employe_track();
                display_andriod_attendance();
                display_material();
                pestcontrl_img();
                displayfire();


                dispatch_id_card.Text = Id_card_dispatch;
                Id_card_Not_dispatch.Text = Id_card_not_dispatch;
                idcrd.Text = ID_Card;
                lit_t_emp_cnt.Text = total_employee;
                and_attend.Text = andriod_login;
                wrk_img.Text = cleaning_images;
                totl_branch.Text = Tot_branch;
                Empl_track.Text = emp_track;
                doc_cnt.Text = pend_doc_Count;
                unifm_cnt.Text = uni_count;
                un_dispatch.Text = uniform_dispatch;
                un_not_dispatch.Text = uniform_not_dispatch;
                Lit_consumable_material.Text = comsume_pend_material;
                Lit_Mdis.Text = disp_material;
                Lit_Mndis.Text = pend_material;
                lit_dimg.Text = deep_cleanimg;
                lit_pestcontrol.Text = pest_control_img;
                lit_fireex.Text = fireExtinguisher;
            }
            catch (Exception)
            {

                throw;
            }

            DataTable dt_state = new DataTable();
            MySqlDataAdapter adp_state = null;
            if (Session["login_type"].ToString() == "HO")
            {
                adp_state = new MySqlDataAdapter("SELECT DISTINCT (`STATE_NAME`) FROM `pay_client_state_role_grade` WHERE `comp_code` = '" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client_name.SelectedValue + "'  order by 1", d1.con);
                // adp_state = new MySqlDataAdapter("SELECT  distinct REGION  FROM  pay_zone_master  WHERE  region is not null and  comp_code = '" + Session["COMP_CODE"].ToString() + "' AND  client_code = '" + ddl_client_name.SelectedValue + "' AND  type  = 'region'", d1.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {
                adp_state = new MySqlDataAdapter("SELECT  distinct REGION  FROM  pay_zone_master  WHERE  region is not null and  comp_code = '" + Session["COMP_CODE"].ToString() + "' AND  client_code = '" + ddl_client_name.SelectedValue + "' AND  type  = 'region'   AND region = '" + Session["REGION_NAME"].ToString() + "'", d1.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                //adp_state = new MySqlDataAdapter("SELECT  distinct REGION  FROM  pay_zone_master  WHERE  region is not null and  comp_code = '" + Session["COMP_CODE"].ToString() + "' AND  client_code = '" + ddl_client_name.SelectedValue + "' AND  type  = 'region'   AND zone = '" + Session["ZONE_NAME"].ToString() + "'", d1.con);
                adp_state = new MySqlDataAdapter("SELECT DISTINCT (e.STATE_NAME) FROM `pay_client_state_role_grade` e LEFT JOIN pay_unit_master c ON e.UNIT_CODE = c.UNIT_CODE AND e.COMP_CODE = c.COMP_CODE AND e.client_code = c.client_code WHERE e.comp_code = '" + Session["COMP_CODE"].ToString() + "' AND e.client_code = '" + ddl_client_name.SelectedValue + "' AND c.zone='" + Session["ZONE_NAME"].ToString() + "' ORDER BY 1", d1.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                adp_state = new MySqlDataAdapter("SELECT DISTINCT (`STATE_NAME`) FROM `pay_client_state_role_grade` WHERE `comp_code` = '" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client_name.SelectedValue + "' AND unit_code='" + Session["unit_code"].ToString() + "'", d1.con);
            }
            else
            {
                adp_state = new MySqlDataAdapter("SELECT DISTINCT (`STATE_NAME`) FROM `pay_client_state_role_grade` WHERE `comp_code` = '" + Session["COMP_CODE"].ToString() + "' and client_code='" + ddl_client_name.SelectedValue + "' AND `pay_client_state_role_grade`.`emp_code` IN (" + Session["REPORTING_EMP_SERIES"].ToString() + ") order by 1", d1.con);
            }
            d1.con.Open();
            try
            {
                adp_state.Fill(dt_state);
                if (dt_state.Rows.Count > 0)
                {
                    ddl_state.DataSource = dt_state;
                    ddl_state.DataTextField = dt_state.Columns[0].ToString();

                    ddl_state.DataBind();
                }
                dt_state.Dispose();
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                //ddl_state.Items.Insert(0, new ListItem("Select"));
                ddl_state.Items.Insert(0, new ListItem("ALL", "ALL"));
                d1.con.Close();
                if (ddl_state.SelectedValue == "ALL")
                {
                    ddl_state_SelectedIndexChanged(null, null);
                }
            }
        }
        else
        {
            clear_all();
        }

    }

    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_client_name.SelectedValue != "Select")
        {
            try
            {

                display_total_gv();
                IDCARD_dispatch_all_cnt();
                KYC_PENDING();
                display_total_branch();
                deep_clean_img();
                display_uniform_tracking1();
                display_work_images();
                employe_track();
                display_andriod_attendance();
                display_material();
                pestcontrl_img();
                displayfire();

                dispatch_id_card.Text = Id_card_dispatch;
                Id_card_Not_dispatch.Text = Id_card_not_dispatch;
                idcrd.Text = ID_Card;
                lit_t_emp_cnt.Text = total_employee;
                and_attend.Text = andriod_login;
                wrk_img.Text = cleaning_images;
                totl_branch.Text = Tot_branch;
                Empl_track.Text = emp_track;
                doc_cnt.Text = pend_doc_Count;
                unifm_cnt.Text = uni_count;
                un_dispatch.Text = uniform_dispatch;
                un_not_dispatch.Text = uniform_not_dispatch;
                Lit_consumable_material.Text = comsume_pend_material;
                Lit_Mdis.Text = disp_material;
                Lit_Mndis.Text = pend_material;
                lit_dimg.Text = deep_cleanimg;
                lit_pestcontrol.Text = pest_control_img;
                lit_fireex.Text = fireExtinguisher;
            }
            catch (Exception)
            {

                throw;
            }
            DataTable dt_state = new DataTable();
            string where_state = "";
            MySqlDataAdapter adp_state = null;
            if (ddl_state.SelectedValue == "ALL")
            {
                where_state = "";
            }
            else
            {
                where_state = "and state_name='" + ddl_state.SelectedValue + "'";
            }

            if (Session["login_type"].ToString() == "HO")
            {
                adp_state = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "'  and client_code='" + ddl_client_name.SelectedValue + "'  " + where_state + " AND  branch_status  = 0 ORDER BY UNIT_CODE  ", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {
                adp_state = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_name.SelectedValue + "'   " + where_state + " AND  branch_status  = 0  AND txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "') AND zone IN ('" + Session["REGION_NAME"].ToString() + "') ORDER BY UNIT_CODE  ", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                //adp_state = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "' and client_code='" + ddl_client_name.SelectedValue + "'  " + where_state + " AND  branch_status  = 0  ORDER BY UNIT_CODE  ", d.con);
                adp_state = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "'  and client_code='" + ddl_client_name.SelectedValue + "'  " + where_state + " AND  branch_status  = 0 AND ZONE='" + Session["ZONE_NAME"].ToString() + "' ORDER BY UNIT_CODE  ", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                adp_state = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code='" + ddl_client_name.SelectedValue + "'  " + where_state + "  and branch_status = 0 and UNIT_CODE='" + Session["unit_code"].ToString() + "' ORDER BY UNIT_CODE", d1.con);
            }
            else
            {
                adp_state = new MySqlDataAdapter("Select CONCAT( (SELECT DISTINCT(STATE_CODE) FROM pay_state_master WHERE STATE_NAME = pay_unit_master.STATE_NAME),'_',UNIT_CITY,'_',UNIT_ADD1,'_',UNIT_NAME) as UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"] + "' and client_code='" + ddl_client_name.SelectedValue + "'  " + where_state + "  and branch_status = 0  ORDER BY UNIT_CODE", d1.con);
            }
            d1.con.Open();
            try
            {
                adp_state.Fill(dt_state);
                if (dt_state.Rows.Count > 0)
                {
                    ddl_unit.DataSource = dt_state;
                    ddl_unit.DataTextField = dt_state.Columns[0].ToString();
                    ddl_unit.DataValueField = dt_state.Columns[1].ToString();
                    ddl_unit.DataBind();
                }
                dt_state.Dispose();
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                //ddl_unit.Items.Insert(0, new ListItem("Select"));
                ddl_unit.Items.Insert(0, new ListItem("ALL", "ALL"));
                d1.con.Close();
            }
        }
        else
        {
            clear_all();
        }
    }

    protected void ddl_unit_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            display_total_gv();
            IDCARD_dispatch_all_cnt();
            KYC_PENDING();
            display_total_branch();
            deep_clean_img();
            display_uniform_tracking1();
            display_work_images();
            employe_track();
            display_andriod_attendance();
            display_material();
            pestcontrl_img();
            displayfire();

            dispatch_id_card.Text = Id_card_dispatch;
            Id_card_Not_dispatch.Text = Id_card_not_dispatch;
            idcrd.Text = ID_Card;
            lit_t_emp_cnt.Text = total_employee;
            and_attend.Text = andriod_login;
            wrk_img.Text = cleaning_images;
            totl_branch.Text = Tot_branch;
            Empl_track.Text = emp_track;
            doc_cnt.Text = pend_doc_Count;
            unifm_cnt.Text = uni_count;
            un_dispatch.Text = uniform_dispatch;
            un_not_dispatch.Text = uniform_not_dispatch;
            Lit_consumable_material.Text = comsume_pend_material;
            Lit_Mdis.Text = disp_material;
            Lit_Mndis.Text = pend_material;
            lit_dimg.Text = deep_cleanimg;
            lit_pestcontrol.Text = pest_control_img;
            lit_fireex.Text = fireExtinguisher;
        }
        catch (Exception)
        {

            throw;
        }
    }

    //for Total Employe_count
    protected void display_total_gv()
    {
        d.con.Open();
        try
        {
            gv_total_emp.DataSource = null;
            gv_total_emp.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            string where_Login = "", where_Login1 = "";

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login1 = "WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "'";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login1 = "WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_client_state_role_grade.state_name ='" + ddl_state.SelectedValue + "'";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login1 = "WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_client_state_role_grade.state_name ='" + ddl_state.SelectedValue + "' AND pay_client_state_role_grade.UNIT_CODE='" + ddl_unit.SelectedValue + "'";
                        }
                    }
                }
            }


            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login1 = "WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "'";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login1 = "WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_client_state_role_grade.state_name ='" + ddl_state.SelectedValue + "'";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login1 = "WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_client_state_role_grade.state_name ='" + ddl_state.SelectedValue + "' AND pay_client_state_role_grade.UNIT_CODE='" + ddl_unit.SelectedValue + "'";
                        }
                    }
                }
            }

            else
            {
                where_Login = "";
            }

            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,STATE_NAME,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code " + where_Login1 + " )  and left_date is null", d.con);
                //dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,STATE_NAME,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                //dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,STATE_NAME,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code " + where_Login1 + " AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "')  and left_date is null", d.con);
                //dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,STATE_NAME,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                //dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,STATE_NAME,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                //dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_total_emp.DataSource = ds_status;
                gv_total_emp.DataBind();
                total_employee = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_1.Text = "";
            }
            else
            {
                lit_msg_1.Text = "No Matching Record Found";
            }
            //dt_status1.Fill(ds_status1);
            //if (ds_status1.Tables[0].Rows.Count > 0)
            //{
            //    total_employee = ds_status1.Tables[0].Rows.Count.ToString();

            //}

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //for count not change
    protected void display_total_emp_cnt()
    {
        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " where pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and employee_type='Permanent' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "where pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and employee_type='Permanent' and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "where pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "' and employee_type='Permanent' and left_date is null AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " where pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and employee_type='Permanent' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "where pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and employee_type='Permanent' and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "where pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "' and employee_type='Permanent' and left_date is null AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select distinct emp_code,emp_name,EMP_MOBILE_NO,unit_name from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);
                dt_status1 = new MySqlDataAdapter("select emp_code from pay_employee_master INNER JOIN pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_employee_master.comp_code = pay_unit_master.comp_code INNER JOIN pay_client_master ON pay_employee_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_employee_master.comp_code = pay_client_master.comp_code  " + where_Login + " AND pay_employee_master.unit_code IN (SELECT DISTINCT (pay_client_state_role_grade.unit_code) FROM pay_client_state_role_grade    INNER JOIN pay_employee_master ON pay_employee_master.comp_code = pay_client_state_role_grade.comp_code AND pay_employee_master.emp_code = pay_client_state_role_grade.emp_code WHERE pay_client_state_role_grade.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_client_state_role_grade.client_code = '" + ddl_client_name.SelectedValue + "' )  and left_date is null", d.con);

            }
            dt_status.Fill(ds_status);


            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_total_emp.DataSource = ds_status;
                gv_total_emp.DataBind();
            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                total_employee = ds_status1.Tables[0].Rows.Count.ToString();

            }

            //if (ds_status1.Tables.Count > 0 && ds_status1.Tables[0].Rows.Count > 0)
            //{
            //     total_employee = ds_status1.Tables[0].Rows.Count.ToString();


            //}



            //dt_status.Fill(ds_status);
            //if (ds_status.Tables[0].Rows.Count > 0)
            //{

            //    gv_total_emp.DataSource = ds_status;
            //    gv_total_emp.DataBind();
            //}

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }


    //andriod attendance
    protected void display_andriod_attendance()
    {
        d.con.Open();
        try
        {
            gv_andriod.DataSource = null;
            gv_andriod.DataBind();

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;

            string where_Login = "";
            string for_HO = "";

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "a.COMP_CODE = '" + Session["comp_code"].ToString() + "' AND e.client_code = '" + ddl_client_name.SelectedValue + "'  AND branch_status = 0  AND date(date_time)= date(now())";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "a.COMP_CODE = '" + Session["comp_code"].ToString() + "' AND e.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME = '" + ddl_state.SelectedValue + "' AND branch_status = 0  AND date(date_time)= date(now())";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "a.COMP_CODE = '" + Session["comp_code"].ToString() + "' AND e.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME = '" + ddl_state.SelectedValue + "' AND c.UNIT_CODE = '" + ddl_unit.SelectedValue + "' AND branch_status = 0  AND date(date_time)= date(now())";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "a.COMP_CODE = '" + Session["comp_code"].ToString() + "' AND e.client_code = '" + ddl_client_name.SelectedValue + "'  AND branch_status = 0  AND date(date_time)= date(now())";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "a.COMP_CODE = '" + Session["comp_code"].ToString() + "' AND e.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME = '" + ddl_state.SelectedValue + "' AND branch_status = 0  AND date(date_time)= date(now())";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "a.COMP_CODE = '" + Session["comp_code"].ToString() + "' AND e.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME = '" + ddl_state.SelectedValue + "' AND c.UNIT_CODE = '" + ddl_unit.SelectedValue + "' AND branch_status = 0  AND date(date_time)= date(now())";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter(" SELECT STATE_NAME, unit_name, a.emp_name, e.emp_mobile_no, Camera_intime FROM pay_android_attendance_logs a LEFT JOIN pay_employee_master e ON a.COMP_CODE = e.COMP_CODE AND a.EMP_CODE = e.EMP_CODE LEFT JOIN pay_unit_master c ON c.UNIT_CODE = e.UNIT_CODE AND c.COMP_CODE = e.COMP_CODE AND c.client_code = e.client_code WHERE " + where_Login + "  group by a.EMP_CODE ORDER BY STATE_NAME , UNIT_NAME ,emp_name, Camera_intime", d.con);

                // dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`  and date(date_time)= date(now())  " + where_Login + "   group by pay_employee_master.EMP_CODE", d.con);
                // dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0  and date(date_time)= date(now()) " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter(" SELECT STATE_NAME, unit_name, a.emp_name, e.emp_mobile_no, Camera_intime FROM pay_android_attendance_logs a LEFT JOIN pay_employee_master e ON a.COMP_CODE = e.COMP_CODE AND a.EMP_CODE = e.EMP_CODE LEFT JOIN pay_unit_master c ON c.UNIT_CODE = e.UNIT_CODE AND c.COMP_CODE = e.COMP_CODE AND c.client_code = e.client_code WHERE " + where_Login + " group by a.EMP_CODE ORDER BY STATE_NAME , UNIT_NAME ,emp_name, Camera_intime", d.con);
                //    dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time` and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')and date(date_time)= date(now())  AND zone IN ('" + Session["REGION_NAME"].ToString() + "')  " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                //    dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0 and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')and date(date_time)= date(now())   AND zone IN ('" + Session["REGION_NAME"].ToString() + "')  " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter(" SELECT STATE_NAME, unit_name, a.emp_name, e.emp_mobile_no, Camera_intime FROM pay_android_attendance_logs a LEFT JOIN pay_employee_master e ON a.COMP_CODE = e.COMP_CODE AND a.EMP_CODE = e.EMP_CODE LEFT JOIN pay_unit_master c ON c.UNIT_CODE = e.UNIT_CODE AND c.COMP_CODE = e.COMP_CODE AND c.client_code = e.client_code WHERE " + where_Login + " AND txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "') group by a.EMP_CODE ORDER BY STATE_NAME , UNIT_NAME ,emp_name, Camera_intime", d.con);
                //dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time` and date(date_time)= date(now())   and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')  " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                //dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`and date(date_time)= date(now())    AND branch_status = 0 and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')   " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter(" SELECT STATE_NAME, unit_name, a.emp_name, e.emp_mobile_no, Camera_intime FROM pay_android_attendance_logs a LEFT JOIN pay_employee_master e ON a.COMP_CODE = e.COMP_CODE AND a.EMP_CODE = e.EMP_CODE LEFT JOIN pay_unit_master c ON c.UNIT_CODE = e.UNIT_CODE AND c.COMP_CODE = e.COMP_CODE AND c.client_code = e.client_code WHERE " + where_Login + " AND c.unit_code IN ('" + Session["unit_code"].ToString() + "')  group by a.EMP_CODE ORDER BY STATE_NAME , UNIT_NAME ,emp_name, Camera_intime", d.con);
                // dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time` and date(date_time)= date(now())  and pay_android_attendance_logs.Unit_code IN ('" + Session["Unit_code"].ToString() + "')  " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                //dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0 and date(date_time)= date(now())  AND pay_android_attendance_logs.unit_code IN ('" + Session["unit_code"].ToString() + "')  " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter(" SELECT STATE_NAME, unit_name, a.emp_name, e.emp_mobile_no, Camera_intime FROM pay_android_attendance_logs a LEFT JOIN pay_employee_master e ON a.COMP_CODE = e.COMP_CODE AND a.EMP_CODE = e.EMP_CODE LEFT JOIN pay_unit_master c ON c.UNIT_CODE = e.UNIT_CODE AND c.COMP_CODE = e.COMP_CODE AND c.client_code = e.client_code WHERE " + where_Login + " group by a.EMP_CODE ORDER BY STATE_NAME , UNIT_NAME ,emp_name, Camera_intime", d.con);
                //dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`  and date(date_time)= date(now())  " + for_HO + " " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                //dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0 and date(date_time)= date(now())  " + for_HO + "  " + where_Login + "", d.con);
            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_andriod.DataSource = ds_status;
                gv_andriod.DataBind();
                andriod_login = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_2.Text = "";
            }
            else
            {
                lit_msg_2.Text = "No Matching Record Found";
            }
            //dt_status1.Fill(ds_status1);
            //if (ds_status1.Tables[0].Rows.Count > 0)
            //{
            // andriod_login = ds_status1.Tables[0].Rows.Count.ToString();
            //}

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //for cnt nt change

    protected void display_andriod_attendance1()
    {
        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            string for_HO = "";

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and  pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and  pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and  pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND branch_status = 0";
                        }
                    }
                }
            }
            else { where_Login = ""; }
            if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`  and date(date_time)= date(now())  " + where_Login + "   group by pay_employee_master.EMP_CODE", d.con);
                dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0  and date(date_time)= date(now()) " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time` and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')and date(date_time)= date(now())  AND zone IN ('" + Session["REGION_NAME"].ToString() + "')  " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0 and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')and date(date_time)= date(now())   AND zone IN ('" + Session["REGION_NAME"].ToString() + "')  " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`and date(date_time)= date(now())   and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')  " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`and date(date_time)= date(now())    AND branch_status = 0 and txt_zone IN ('" + Session["ZONE_NAME"].ToString() + "')   " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time` and date(date_time)= date(now())  and pay_android_attendance_logs.Unit_code IN ('" + Session["Unit_code"].ToString() + "')  " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0 and date(date_time)= date(now())  AND pay_android_attendance_logs.unit_code IN ('" + Session["unit_code"].ToString() + "')  " + where_Login + "", d.con);
            }
            else if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select unit_name,pay_android_attendance_logs.emp_name,pay_employee_master.emp_mobile_no  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code and pay_android_attendance_logs.unit_code = pay_employee_master.unit_code INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`  and date(date_time)= date(now())  " + for_HO + " " + where_Login + "  group by pay_employee_master.EMP_CODE", d.con);
                dt_status1 = new MySqlDataAdapter("select distinct pay_android_attendance_logs.emp_code  from pay_android_attendance_logs inner join pay_employee_master on pay_android_attendance_logs.emp_code=pay_employee_master.emp_code  INNER JOIN pay_unit_master ON pay_android_attendance_logs.unit_code = pay_unit_master.unit_code  AND `pay_android_attendance_logs`.`emp_code` = `pay_employee_master`.`emp_code` where `pay_android_attendance_logs`.`date_time`   AND branch_status = 0 and date(date_time)= date(now())  " + for_HO + "  " + where_Login + "", d.con);
            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                andriod_login = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }


    //for cnt nt change

    //working Images
    protected void display_work_images()
    {

        d.con.Open();
        try
        {
            gv_clean.DataSource = null;
            gv_clean.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_clean.Visible = true;
            gv_clean.DataSource = null;

            string month_year = "";
            string currentMonth = DateTime.Now.Month.ToString();
            string currentYear = DateTime.Now.Year.ToString();

            if (Convert.ToInt32(currentMonth) <= 9)
            {
                currentMonth = "0" + currentMonth;
            }

            if (txt_cln_from_date.Text != "" && txt_cln_to_date.Text != "")
            {
                month_year = "AND datecurrent between str_to_date('" + txt_cln_from_date.Text + "','%d/%m/%Y') and str_to_date('" + txt_cln_to_date.Text + "','%d/%m/%Y')";
            }
            else
            {
                month_year = "AND  date(datecurrent) = date(now())";
            }

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";

                    if (ddl_client_name.SelectedValue != "Select" && Session["login_type"].ToString() == "Zone")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' " + month_year + "  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "'  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";
                    }

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.state_name = '" + ddl_state.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";

                        if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL" && Session["login_type"].ToString() == "Zone")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_unit_master.state_name = '" + ddl_state.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";
                        }

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'  AND pay_unit_master.UNIT_CODE='" + ddl_unit.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";

                            if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "" && Session["login_type"].ToString() == "Zone")
                            {
                                where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'  AND pay_unit_master.UNIT_CODE='" + ddl_unit.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";
                            }
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.state_name = '" + ddl_state.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.state_name = '" + ddl_state.SelectedValue + "'  AND pay_unit_master.UNIT_CODE='" + ddl_unit.SelectedValue + "' " + month_year + "  AND (pay_android_working_image.image_type = 'Cleaning Images' || pay_android_working_image.image_type is null) ORDER BY state_name,unit_name, datecurrent DESC ";
                        }
                    }
                }
            }

            else { where_Login = ""; }
            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent, '%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent, '%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE` WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);

            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent, '%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);


            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent, '%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                // dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent, '%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent, '%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);

            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_clean.DataSource = ds_status;
                gv_clean.DataBind();
                cleaning_images = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_3.Text = "";
            }
            else
            {
                lit_msg_3.Text = "No Matching Record Found";
            }
            //dt_status1.Fill(ds_status1);
            //if (ds_status1.Tables[0].Rows.Count > 0)
            //{
            //    cleaning_images = ds_status1.Tables[0].Rows.Count.ToString();

            //}

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    ///cnt
    protected void display_work_picture()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_clean.Visible = true;
            gv_clean.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }


            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_android_working_image.Id, pay_android_working_image.emp_code,pay_unit_master.state_name,pay_unit_master.unit_name, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE pay_android_working_image.image_type='Cleaning Images' and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) ", d.con);


            }

            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                cleaning_images = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }
    //download

    protected void wrk_file1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select image_name from pay_android_working_image where Id = '" + id + "' and image_type ='Cleaning Images' ");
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
                System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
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
    //
    //total branch
    protected void display_total_branch()
    {

        d.con.Open();
        try
        {
            gv_branch.DataSource = null;
            gv_branch.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_branch.Visible = true;
            gv_branch.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";

                    if (ddl_client_name.SelectedValue != "Select" && Session["login_type"].ToString() == "Zone")
                    {
                        where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";
                    }

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {

                        where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME = '" + ddl_state.SelectedValue + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";

                        if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL" && Session["login_type"].ToString() == "Zone")
                        {
                            where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME = '" + ddl_state.SelectedValue + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";
                        }

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME = '" + ddl_state.SelectedValue + "' AND  pay_unit_master.UNIT_CODE = '" + ddl_unit.SelectedValue + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";

                            if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "" && Session["login_type"].ToString() == "Zone")
                            {
                                where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME = '" + ddl_state.SelectedValue + "' AND  pay_unit_master.UNIT_CODE = '" + ddl_unit.SelectedValue + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";
                            }
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {

                        where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME = '" + ddl_state.SelectedValue + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME = '" + ddl_state.SelectedValue + "' AND  pay_unit_master.UNIT_CODE = '" + ddl_unit.SelectedValue + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {


                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);


            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);

            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);


            }
            else
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE " + where_Login + " ", d.con);

            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_branch.DataSource = ds_status;
                gv_branch.DataBind();
                Tot_branch = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_7.Text = "";
            }
            else
            {
                lit_msg_7.Text = "No Matching Record Found";
            }
        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }
    //cnt
    protected void display_total_branch1()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_branch.Visible = true;
            gv_branch.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                //dt_status = new MySqlDataAdapter("Select  UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "'  AND client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);
                //dt_status1 = new MySqlDataAdapter("Select  UNIT_NAME, unit_code from pay_unit_master where comp_code='" + Session["comp_code"].ToString() + "'  AND client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);


            }
            else if (Session["login_type"].ToString() == "Region")
            {


                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);


            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);

            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);


            }
            else
            {

                dt_status = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "'  AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT client_code as client_name,STATE_NAME,UNIT_NAME,IFNULL(Emp_count, 0) AS 'Emp_count',branch_status FROM(SELECT pay_unit_master.comp_code,pay_unit_master.UNIT_CODE,(pay_client_master.CLIENT_NAME) AS 'client_code',pay_unit_master.STATE_NAME AS 'STATE_NAME',CONCAT(pay_unit_master.STATE_NAME, '-', pay_unit_master.UNIT_NAME, '-', pay_unit_master.UNIT_ADD1) AS 'UNIT_NAME',UNIT_ADD1,UNIT_ADD2,UNIT_CITY,Emp_count,total_employee,(total_employee - SUM(emp_count)) AS 'diff',CASE WHEN `branch_status` = 0 THEN 'Active'ELSE 'Close' END AS 'branch_status',(SELECT COUNT(EMP_CODE)FROM pay_employee_master WHERE `pay_unit_master`.`branch_status` = '0'AND unit_code = pay_unit_master.unit_code AND comp_code = '" + Session["comp_code"].ToString() + "' AND LEFT_DATE IS NULL) AS 'employee_assign' FROM pay_unit_master INNER JOIN pay_client_master ON pay_unit_master.CLIENT_CODE = pay_client_master.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code INNER JOIN pay_client_state_role_grade ON pay_unit_master.CLIENT_CODE = pay_client_state_role_grade.CLIENT_CODE AND pay_unit_master.comp_code = pay_client_master.comp_code AND pay_unit_master.UNIT_CODE = pay_client_state_role_grade.UNIT_CODE WHERE pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and  pay_unit_master.comp_code = '" + Session["comp_code"].ToString() + "' AND branch_status = 0 GROUP BY pay_unit_master.unit_name) AS branch_grid ", d.con);

            }


            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                Tot_branch = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //Uniform Tracking
    //protected void display_uniform_tracking(string i)
    protected void display_uniform_tracking1()
    {

        d.con.Open();
        try
        {
            gv_uniform.DataSource = null;
            gv_uniform.DataBind();

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;

            DataSet ds_status2 = new DataSet();
            MySqlDataAdapter dt_status2 = null;

            string where_Login = "";
            string emp_code = "";

            gv_uniform.Visible = true;
            gv_uniform.DataSource = null;

            emp_code = d.getsinglestring("SELECT group_concat(pay_dispatch_billing.emp_code) FROM `pay_dispatch_billing` INNER JOIN `pay_employee_master` ON `pay_dispatch_billing`.`comp_code` = `pay_employee_master`.`comp_code` AND `pay_dispatch_billing`.`client_code` = `pay_employee_master`.`client_code` AND `pay_dispatch_billing`.`emp_code` = `pay_employee_master`.`emp_code` WHERE `pay_dispatch_billing`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND `left_date` IS NULL AND `pay_employee_master`.`client_code` = '" + ddl_client_name.SelectedValue + "'");

            emp_code = "'" + emp_code + "'";
            emp_code = emp_code.Replace(",", "','");

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND u.unit_code='" + ddl_unit.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND u.unit_code='" + ddl_unit.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " AND left_date IS NULL AND db.dispatch_Date IS NOT NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status2 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " AND e.emp_code NOT IN (" + emp_code + ")  AND db.dispatch_date IS NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " AND left_date IS NULL AND db.dispatch_Date IS NOT NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status2 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code " + where_Login + " AND e.emp_code NOT IN (" + emp_code + ")  AND db.dispatch_date IS NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + "  AND u.ZONE='" + Session["ZONE_NAME"].ToString() + "' GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + "  AND u.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND left_date IS NULL AND db.dispatch_Date IS NOT NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status2 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + "  AND u.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND e.emp_code NOT IN (" + emp_code + ")  AND db.dispatch_date IS NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " AND left_date IS NULL AND db.dispatch_Date IS NOT NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status2 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " AND e.emp_code NOT IN (" + emp_code + ")  AND db.dispatch_date IS NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " AND left_date IS NULL AND db.dispatch_Date IS NOT NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);

                dt_status2 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " AND e.emp_code NOT IN (" + emp_code + ")  AND db.dispatch_date IS NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);
            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_uniform.DataSource = ds_status;
                gv_uniform.DataBind();
                uni_count = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_8.Text = "";
            }
            else
            {
                lit_msg_8.Text = "No Matching Record Found";
            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                uniform_dispatch = ds_status1.Tables[0].Rows.Count.ToString();

            }
            dt_status2.Fill(ds_status2);
            if (ds_status2.Tables[0].Rows.Count > 0)
            {
                uniform_not_dispatch = ds_status2.Tables[0].Rows.Count.ToString();

            }
        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }
    //unicnt
    protected void display_uniform_track()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_uniform.Visible = true;
            gv_uniform.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and e.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and e.client_code='" + ddl_client_name.SelectedValue + "' and e.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and e.client_code='" + ddl_client_name.SelectedValue + "' and e.client_wise_state='" + ddl_state.SelectedValue + "' and e.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and e.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and e.client_code='" + ddl_client_name.SelectedValue + "' and e.client_wise_state='" + ddl_state.SelectedValue + "' and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and e.client_code='" + ddl_client_name.SelectedValue + "' and e.client_wise_state='" + ddl_state.SelectedValue + "' and e.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }
            else { where_Login = ""; }




            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name  " + where_Login + " ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name " + where_Login + " ", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name  " + where_Login + " ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name " + where_Login + " ", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name  " + where_Login + " ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name " + where_Login + " ", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name  " + where_Login + " ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name " + where_Login + " ", d.con);
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name  " + where_Login + " ", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,IF(db.dispatch_date is null,'Pending','Dispatched') as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name " + where_Login + " ", d.con);
            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_uniform.DataSource = ds_status;
                gv_uniform.DataBind();
            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                uni_count = ds_status1.Tables[0].Rows.Count.ToString();

            }


        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //dispatch uni
    protected void unif_dis_cnt()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }



            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null  and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null  and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null  and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null  and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null  and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);

                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND left_date IS NULL and db.dispatch_Date is not null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_uniform.DataSource = ds_status;
                gv_uniform.DataBind();
            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                uniform_dispatch = ds_status1.Tables[0].Rows.Count.ToString();

            }


        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //pend uni cnt
    protected void unif_pend_dis_cnt()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            string emp_code = "";


            emp_code = d.getsinglestring("SELECT group_concat(pay_dispatch_billing.emp_code) FROM `pay_dispatch_billing` INNER JOIN `pay_employee_master` ON `pay_dispatch_billing`.`comp_code` = `pay_employee_master`.`comp_code` AND `pay_dispatch_billing`.`client_code` = `pay_employee_master`.`client_code` AND `pay_dispatch_billing`.`emp_code` = `pay_employee_master`.`emp_code` WHERE `pay_dispatch_billing`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND `left_date` IS NULL AND `pay_employee_master`.`client_code` = '" + ddl_client_name.SelectedValue + "'");

            emp_code = "'" + emp_code + "'";
            emp_code = emp_code.Replace(",", "','");
            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }



            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where e.`left_date` IS NULL and c.client_code= '" + ddl_client_name.SelectedValue + "'  and e.`comp_code` = '" + Session["comp_code"].ToString() + "' and e.emp_code not in (" + emp_code + ") and db.dispatch_date is null and branch_status =0 and e.emp_name is not null group by e.emp_code order by e.emp_name", d.con);
            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_uniform.DataSource = ds_status;
                gv_uniform.DataBind();
            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                uniform_not_dispatch = ds_status1.Tables[0].Rows.Count.ToString();

            }


        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    // Id_Card
    protected void display_IDCARD()
    {

        d.con.Open();
        try
        {
            gv_id_card.DataSource = null;
            gv_id_card.DataBind();

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            //DataSet ds_status1 = new DataSet();
            //MySqlDataAdapter dt_status1 = null;

            string where_Login = "";
            gv_id_card.Visible = true;
            gv_id_card.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  AND branch_status = 0  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);



            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  AND branch_status = 0  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  AND branch_status = 0  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);


            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  AND branch_status = 0  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);



            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  AND branch_status = 0  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);



            }
            else
            {
                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  AND branch_status = 0  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);


            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_id_card.DataSource = ds_status;
                gv_id_card.DataBind();
                ID_Card = ds_status.Tables[0].Rows.Count.ToString();
            }
            //dt_status1.Fill(ds_status1);
            //if (ds_status1.Tables[0].Rows.Count > 0)
            //{
            //    ID_Card = ds_status1.Tables[0].Rows.Count.ToString();

            //}

        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //id all cnt 
    protected void IDCARD_dispatch_all_cnt()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;

            DataSet ds_status2 = new DataSet();
            MySqlDataAdapter dt_status2 = null;

            DataSet ds_status3 = new DataSet();
            MySqlDataAdapter dt_status3 = null;

            string where_Login = "";



            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' AND pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' AND pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' AND pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "' AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' AND pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' AND pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' AND pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1') ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);
                dt_status2 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '1' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                dt_status3 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '0' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1') ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);
                dt_status2 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '1' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                dt_status3 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '0' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1') ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);
                dt_status2 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND ID_CARD_DISPATCH = '1' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                dt_status3 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND ID_CARD_DISPATCH = '0' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1') ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);
                dt_status2 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '1' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                dt_status3 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '0' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1') ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);
                dt_status2 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '1' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                dt_status3 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '0' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1') ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,IF(ID_CARD_DISPATCH=1,'Dispatch','Pending') as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' || `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  " + where_Login + " ", d.con);
                dt_status2 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " AND ID_CARD_DISPATCH = '1' ORDER BY pay_unit_master.state_name, pay_unit_master.unit_name, id_card_dispatch_date desc", d.con);
                dt_status3 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE" + where_Login + " AND ID_CARD_DISPATCH = '0' order by LOCATION,UNIT_NAME,id_card_dispatch_date desc ", d.con);
            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_id_card.DataSource = ds_status;
                gv_id_card.DataBind();
                ID_Card = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_4.Text = "";
            }
            else
            {
                lit_msg_4.Text = "No Matching Record Found";
            }
            //dt_status1.Fill(ds_status1);
            //if (ds_status1.Tables[0].Rows.Count > 0)
            //{
            //    ID_Card = ds_status1.Tables[0].Rows.Count.ToString();
            //}

            dt_status2.Fill(ds_status2);
            if (ds_status2.Tables[0].Rows.Count > 0)
            {
                Id_card_dispatch = ds_status2.Tables[0].Rows.Count.ToString();
            }
            dt_status3.Fill(ds_status3);
            if (ds_status3.Tables[0].Rows.Count > 0)
            {
                Id_card_not_dispatch = ds_status3.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //id crd dispatch
    protected void IDCARD_dispatch_cnt()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";



            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);



            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);



            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);


            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);



            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);


            }
            else
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND ( `ID_CARD_DISPATCH` = '1')  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);


            }


            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                Id_card_dispatch = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //idcrdd pending
    protected void id_card_not_dispatch()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";



            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);



            }
            else if (Session["login_type"].ToString() == "Region")
            {


                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);



            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);


            }
            else
            {
                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0  ", d.con);

            }


            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                Id_card_not_dispatch = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //employee track

    protected void employe_track()
    {

        d.con.Open();
        try
        {
            gv_location_track.DataSource = null;
            gv_location_track.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_id_card.Visible = true;
            gv_id_card.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "WHERE g.comp_code = '" + Session["comp_code"].ToString() + "' AND g.client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "WHERE g.comp_code = '" + Session["comp_code"].ToString() + "' AND g.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' and date(cur_date)= date(now()) ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "WHERE g.comp_code = '" + Session["comp_code"].ToString() + "' AND g.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND u.unit_code = '" + ddl_unit.SelectedValue + "' and date(cur_date)= date(now()) ";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "WHERE g.comp_code = '" + Session["comp_code"].ToString() + "' AND g.client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "WHERE g.comp_code = '" + Session["comp_code"].ToString() + "' AND g.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' and date(cur_date)= date(now()) ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "WHERE g.comp_code = '" + Session["comp_code"].ToString() + "' AND g.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND u.unit_code = '" + ddl_unit.SelectedValue + "' and date(cur_date)= date(now()) ";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("SELECT STATE_NAME, UNIT_NAME, emp_code, cur_latitude, cur_longtitude, cur_address, cur_date FROM pay_geolocation_address g LEFT JOIN pay_unit_master u ON g.comp_code = u.comp_code AND g.client_code = u.client_code AND g.unit_code = u.unit_code " + where_Login + "  order by STATE_NAME,UNIT_NAME,emp_code,cur_date desc ", d.con);
                //dt_status = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ", d.con);
                // dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("SELECT STATE_NAME, UNIT_NAME, emp_code, cur_latitude, cur_longtitude, cur_address, cur_date FROM pay_geolocation_address g LEFT JOIN pay_unit_master u ON g.comp_code = u.comp_code AND g.client_code = u.client_code AND g.unit_code = u.unit_code " + where_Login + "  order by STATE_NAME,UNIT_NAME,emp_code, cur_date desc", d.con);
                // dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);

            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("SELECT STATE_NAME, UNIT_NAME, emp_code, cur_latitude, cur_longtitude, cur_address, cur_date FROM pay_geolocation_address g LEFT JOIN pay_unit_master u ON g.comp_code = u.comp_code AND g.client_code = u.client_code AND g.unit_code = u.unit_code " + where_Login + "  AND u.ZONE='" + Session["ZONE_NAME"].ToString() + "' order by STATE_NAME,UNIT_NAME,emp_code, cur_date desc", d.con);
                // dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("SELECT STATE_NAME, UNIT_NAME, emp_code, cur_latitude, cur_longtitude, cur_address, cur_date FROM pay_geolocation_address g LEFT JOIN pay_unit_master u ON g.comp_code = u.comp_code AND g.client_code = u.client_code AND g.unit_code = u.unit_code " + where_Login + "  order by STATE_NAME,UNIT_NAME,emp_code, cur_date desc", d.con);
                // dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);

            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT STATE_NAME, UNIT_NAME, emp_code, cur_latitude, cur_longtitude, cur_address, cur_date FROM pay_geolocation_address g LEFT JOIN pay_unit_master u ON g.comp_code = u.comp_code AND g.client_code = u.client_code AND g.unit_code = u.unit_code " + where_Login + "  order by STATE_NAME,UNIT_NAME,emp_code, cur_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("SELECT STATE_NAME, UNIT_NAME, emp_code, cur_latitude, cur_longtitude, cur_address, cur_date FROM pay_geolocation_address g LEFT JOIN pay_unit_master u ON g.comp_code = u.comp_code AND g.client_code = u.client_code AND g.unit_code = u.unit_code " + where_Login + "  order by STATE_NAME,UNIT_NAME,emp_code, cur_date desc", d.con);
                //dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);

            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_location_track.DataSource = ds_status;
                gv_location_track.DataBind();
                emp_track = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_5.Text = "";
            }
            else
            {
                lit_msg_5.Text = "No Matching Record Found";
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }
    //cnt
    protected void employe_track1()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_id_card.Visible = true;
            gv_id_card.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);




            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);




            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);



            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);



            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);




            }
            else
            {
                dt_status = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and date(cur_date)= date(now()) ", d.con);
                dt_status1 = new MySqlDataAdapter("select client_code,emp_code,cur_latitude,cur_longtitude,cur_address,cur_date from pay_geolocation_address where comp_code = '" + Session["comp_code"].ToString() + "' and client_code = '" + ddl_client_name.SelectedValue + "' and   date(cur_date)= date(now()) ", d.con);


            }

            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                emp_track = ds_status1.Tables[0].Rows.Count.ToString();

            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //protected void gv_id_card_RowDataBound(object sender, GridViewRowEventArgs e)
    //{

    //    for (int i = 0; i < e.Row.Cells.Count; i++)
    //    {
    //        if (e.Row.Cells[i].Text == "&nbsp;")
    //        {
    //            e.Row.Cells[i].Text = "";
    //        }

    //    }
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {

    //    }
    //    for (int i = 0; i < e.Row.Cells.Count; i++)
    //    {
    //        e.Row.Cells[i].ForeColor = Color.Black;
    //        e.Row.Cells[i].BackColor = Color.White;
    //    }
    //}
    protected void ddl_id_crd_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds_status = new DataSet();
        MySqlDataAdapter dt_status = null;
        string where_Login = "", zone = "";
        if (ddl_client_name.SelectedValue != "Select" && ddl_client_name.SelectedValue != "ALL")
        {
            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' AND pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' AND pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' AND pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "' AND `document_type` = 'Id_Card' AND left_date is null AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }
            if (Session["login_type"].ToString() == "Zone")
            {
                zone = " AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "'";
            }
            if (ddl_id_crd.SelectedValue == "1")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " " + zone + " AND ID_CARD_DISPATCH = '0'", d.con);
            }
            else
            {

                dt_status = new MySqlDataAdapter("SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,DATE_FORMAT(id_card_dispatch_date, '%d/%m/%Y') AS 'id_card_dispatch_date',case when ID_CARD_DISPATCH =1 then 'Dispatch' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code " + where_Login + " " + zone + " AND ID_CARD_DISPATCH = '1'", d.con);

            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_id_card.DataSource = ds_status;
                gv_id_card.DataBind();
                if (ddl_id_crd.SelectedValue == "1")
                {
                    Id_card_dispatch = ds_status.Tables[0].Rows.Count.ToString();
                }
                else
                {
                    Id_card_not_dispatch = ds_status.Tables[0].Rows.Count.ToString();
                }
                lit_msg_4.Text = "";
            }
            else
            {
                gv_id_card.DataSource = null;
                gv_id_card.DataBind();
                lit_msg_4.Text = "No Matching Record Found";
            }
            if (ddl_id_crd.SelectedValue == "0")
            {
                IDCARD_dispatch_all_cnt();
            }
            //dt_status.Fill(ds_status);
            //if (ds_status.Tables[0].Rows.Count > 0)
            //{
            //    ID_Card = ds_status.Tables[0].Rows.Count.ToString();

            //}
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name !!!.');", true);
        }

    }

    //KYC PENDING
    protected void KYC_PENDING()
    {

        d.con.Open();
        try
        {
            GV_KYC.DataSource = null;
            GV_KYC.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            string where_Login = "";
            GV_KYC.Visible = true;
            GV_KYC.DataSource = null;

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";

                    if (ddl_client_name.SelectedValue != "Select" && Session["login_type"].ToString() == "Zone")
                    {
                        where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "'  and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";
                    }

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";


                        if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL" && Session["login_type"].ToString() == "Zone")
                        {
                            where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";
                        }

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "' and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";

                            if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "" && Session["login_type"].ToString() == "Zone")
                            {
                                where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "' AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";
                            }
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "where pay_employee_master.COMP_CODE = '" + Session["COMP_CODE"].ToString() + "' AND pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "' and left_date is null  order by client_wise_state,UNIT_NAME,EMP_NAME ";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_employee_master.client_wise_state, UNIT_NAME, pay_images_master.EMP_CODE, pay_employee_master.EMP_NAME, EMP_ADHAR_PAN, EMP_PASSPORT, EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET, FormNo_2, FormNo_11, emp_signature, original_photo, original_adhar_card, original_policy_document, original_address_proof, bank_passbook FROM pay_images_master     INNER JOIN pay_employee_master ON pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE LEFT JOIN  pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_employee_master.client_wise_state, UNIT_NAME, pay_images_master.EMP_CODE, pay_employee_master.EMP_NAME, EMP_ADHAR_PAN, EMP_PASSPORT, EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET, FormNo_2, FormNo_11, emp_signature, original_photo, original_adhar_card, original_policy_document, original_address_proof, bank_passbook FROM pay_images_master     INNER JOIN pay_employee_master ON pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE LEFT JOIN  pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);

            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("SELECT pay_employee_master.client_wise_state, UNIT_NAME, pay_images_master.EMP_CODE, pay_employee_master.EMP_NAME, EMP_ADHAR_PAN, EMP_PASSPORT, EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET, FormNo_2, FormNo_11, emp_signature, original_photo, original_adhar_card, original_policy_document, original_address_proof, bank_passbook FROM pay_images_master     INNER JOIN pay_employee_master ON pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE LEFT JOIN  pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_employee_master.client_wise_state, UNIT_NAME, pay_images_master.EMP_CODE, pay_employee_master.EMP_NAME, EMP_ADHAR_PAN, EMP_PASSPORT, EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET, FormNo_2, FormNo_11, emp_signature, original_photo, original_adhar_card, original_policy_document, original_address_proof, bank_passbook FROM pay_images_master     INNER JOIN pay_employee_master ON pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE LEFT JOIN  pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);

            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("SELECT pay_employee_master.client_wise_state, UNIT_NAME, pay_images_master.EMP_CODE, pay_employee_master.EMP_NAME, EMP_ADHAR_PAN, EMP_PASSPORT, EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET, FormNo_2, FormNo_11, emp_signature, original_photo, original_adhar_card, original_policy_document, original_address_proof, bank_passbook FROM pay_images_master     INNER JOIN pay_employee_master ON pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE LEFT JOIN  pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE " + where_Login + " ", d.con);
                // dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);

            }
            else
            {

                dt_status = new MySqlDataAdapter("SELECT pay_employee_master.client_wise_state, UNIT_NAME, pay_images_master.EMP_CODE, pay_employee_master.EMP_NAME, EMP_ADHAR_PAN, EMP_PASSPORT, EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET, FormNo_2, FormNo_11, emp_signature, original_photo, original_adhar_card, original_policy_document, original_address_proof, bank_passbook FROM pay_images_master     INNER JOIN pay_employee_master ON pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE LEFT JOIN  pay_unit_master ON pay_employee_master.UNIT_CODE = pay_unit_master.UNIT_CODE " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);


            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                GV_KYC.DataSource = ds_status;
                GV_KYC.DataBind();
                pend_doc_Count = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_6.Text = "";
            }
            else
            {
                lit_msg_6.Text = "No Matching Record Found";
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //cnnt
    protected void KYC_PENDING_doc()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            GV_KYC.Visible = true;
            GV_KYC.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null ";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' ";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    ";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null ";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  ";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {


                dt_status = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);





            }
            else if (Session["login_type"].ToString() == "Region")
            {



                dt_status = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);




            }
            else if (Session["login_type"].ToString() == "Zone")
            {



                dt_status = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);



            }
            else if (Session["login_type"].ToString() == "Unit")
            {



                dt_status = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);




            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {




                dt_status = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);





            }
            else
            {


                dt_status = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);
                dt_status1 = new MySqlDataAdapter("SELECT pay_images_master.EMP_CODE,pay_images_master.EMP_NAME,  EMP_ADHAR_PAN, EMP_PASSPORT,EMP_10TH_MARKSHEET, EMP_12TH_MARKSHEET,FormNo_2,FormNo_11,emp_signature, original_photo,original_adhar_card, original_policy_document, original_address_proof, bank_passbook from pay_images_master inner join pay_employee_master on pay_images_master.EMP_CODE = pay_employee_master.EMP_CODE AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null  " + where_Login + " ", d.con);




            }


            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                pend_doc_Count = ds_status1.Tables[0].Rows.Count.ToString();

            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds_status = new DataSet();
        MySqlDataAdapter dt_status = null;
        string emp_code = "", where_Login = "", zone = "";
        if (ddl_client_name.SelectedValue != "Select" && ddl_client_name.SelectedValue != "ALL")
        {
            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND u.unit_code='" + ddl_unit.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " e.`comp_code` = '" + Session["comp_code"].ToString() + "' AND c.client_code = '" + ddl_client_name.SelectedValue + "' AND STATE_NAME='" + ddl_state.SelectedValue + "' AND u.unit_code='" + ddl_unit.SelectedValue + "' AND e.`left_date` IS NULL AND branch_status = 0 AND e.emp_name IS NOT NULL AND branch_status = 0 ";
                        }
                    }
                }
            }
            if (Session["login_type"].ToString() == "Zone")
            {
                zone = " AND ZONE='" + Session["ZONE_NAME"].ToString() + "'";
            }
            emp_code = d.getsinglestring("SELECT group_concat(pay_dispatch_billing.emp_code) FROM `pay_dispatch_billing` INNER JOIN `pay_employee_master` ON `pay_dispatch_billing`.`comp_code` = `pay_employee_master`.`comp_code` AND `pay_dispatch_billing`.`client_code` = `pay_employee_master`.`client_code` AND `pay_dispatch_billing`.`emp_code` = `pay_employee_master`.`emp_code` WHERE `pay_dispatch_billing`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND `left_date` IS NULL AND `pay_employee_master`.`client_code` = '" + ddl_client_name.SelectedValue + "'");
            emp_code = "'" + emp_code + "'";
            emp_code = emp_code.Replace(",", "','");
            //DataSet ds_status1 = new DataSet();
            //MySqlDataAdapter dt_status1 = null;
            if (ddl_uniform.SelectedValue == "1")
            {

                //DataSet ds_status1 = new DataSet();
                //MySqlDataAdapter dt_status1 = null;
                //SELECT pay_client_master.client_name,pay_unit_master.state_name as LOCATION, pay_unit_master.unit_name,pay_employee_master.EMP_NAME,pay_employee_master.emp_code,id_card_dispatch_date,case when ID_CARD_DISPATCH =0 then 'Pending' end as STATUS FROM pay_employee_master INNER JOIN `pay_document_details` ON `pay_employee_master`.`comp_code` = `pay_document_details`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_document_details`.`client_code` AND `pay_employee_master`.`emp_code` = `pay_document_details`.`emp_code` INNER JOIN pay_client_master ON pay_employee_master.comp_code = pay_client_master.comp_code AND pay_employee_master.client_code = pay_client_master.client_code INNER JOIN pay_unit_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_employee_master.unit_code = pay_unit_master.unit_code INNER JOIN pay_images_master ON pay_employee_master.comp_code = pay_images_master.comp_code AND pay_employee_master.emp_code = pay_images_master.emp_code WHERE pay_employee_master.comp_code = '" + Session["comp_code"].ToString() + "' AND (`ID_CARD_DISPATCH` = '0' )  AND `document_type` = 'Id_Card'  AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);
                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is not null then 'dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " " + zone + " AND left_date IS NULL AND db.dispatch_Date IS NOT NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);
                //dt_status = new MySqlDataAdapter("SELECT client_name, unit_name,`location`, `emp_name`,`dispatch_date` FROM `pay_dispatch_billing` INNER JOIN `pay_employee_master` ON `pay_dispatch_billing`.`comp_code` = `pay_employee_master`.`comp_code` AND `pay_dispatch_billing`.`client_code` = `pay_employee_master`.`client_code` AND `pay_dispatch_billing`.`emp_code` = `pay_employee_master`.`emp_code`  LEFT JOIN `pay_client_master` ON `pay_dispatch_billing`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_dispatch_billing`.`client_code` = `pay_client_master`.`client_code`LEFT join pay_unit_master on pay_dispatch_billing.comp_code = pay_unit_master.comp_code and pay_dispatch_billing.unit_code = pay_unit_master.unit_code WHERE `pay_dispatch_billing`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND left_date IS NULL   AND pay_employee_master.client_code = '" + ddl_client_name.SelectedValue + "' and left_date is null ", d.con);


            }
            else
            {

                dt_status = new MySqlDataAdapter("SELECT c.client_name, u.unit_name, e.location, e.emp_name,db.dispatch_date,case when dispatch_date is  null then 'Not Dispatch' end as status FROM  pay_employee_master e LEFT JOIN `pay_client_master` c ON e.`comp_code` = c.`comp_code` AND e.`client_code` = c.`client_code`  LEFT JOIN `pay_unit_master` u ON e.`comp_code` = u.`comp_code` AND e.`unit_code` = u.`unit_code` Left Join pay_dispatch_billing db on e.comp_code=db.comp_code and e.client_code=db.client_code and e.emp_code=db.emp_code where " + where_Login + " " + zone + " AND e.emp_code NOT IN (" + emp_code + ")  AND db.dispatch_date IS NULL GROUP BY e.emp_code ORDER BY e.client_code AND STATE_NAME AND u.UNIT_NAME AND  e.emp_name ", d.con);
                //dt_status = new MySqlDataAdapter("SELECT `client_name`, `unit_name`, `location`, `emp_name`,`dispatch_date` FROM  `pay_employee_master`  LEFT JOIN `pay_client_master` ON `pay_employee_master`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_employee_master`.`client_code` = `pay_client_master`.`client_code`  LEFT JOIN `pay_unit_master` ON `pay_employee_master`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_employee_master`.`unit_code` = `pay_unit_master`.`unit_code`  WHERE `pay_employee_master`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND `left_date` IS NULL AND `pay_employee_master`.`client_code` = '" + ddl_client_name.SelectedValue + "' and pay_employee_master.emp_code not in (" + emp_code + ") ", d.con);


            }

            if (ddl_uniform.SelectedValue != "0")
            {
                dt_status.Fill(ds_status);
                if (ds_status.Tables[0].Rows.Count > 0)
                {
                    gv_uniform.DataSource = ds_status;
                    gv_uniform.DataBind();
                    lit_msg_8.Text = "";
                }
                else
                {
                    gv_uniform.DataSource = null;
                    gv_uniform.DataBind();
                    lit_msg_8.Text = "No Matching Record Found";
                }

            }
            else
            {
                display_uniform_tracking1();

            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name !!!.');", true);
        }
    }
    //consumable material

    protected void display_Ndmaterial_cnt()
    {



        d.con.Open();
        try
        {
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            Gv_consmaterial.Visible = true;
            Gv_consmaterial.DataSource = null;
            Gv_consmaterial.DataBind();


            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);






            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);








            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                //                    dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,material_name ,if(dispatch_date is null ,'pending','dispatch')as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);







            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);





            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);




            }
            else
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is null ", d.con);





            }
            dt_status.Fill(ds_status);

            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                pend_material = ds_status1.Tables[0].Rows.Count.ToString();

            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    protected void display_Dmaterial_cnt()
    {


        d.con.Open();
        try
        {
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            Gv_consmaterial.Visible = true;
            Gv_consmaterial.DataSource = null;
            Gv_consmaterial.DataBind();


            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);






            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);










            }
            else if (Session["login_type"].ToString() == "Zone")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);






            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);








            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);






            }
            else
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "' and dispatch_date is not null", d.con);










            }
            dt_status.Fill(ds_status);

            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                disp_material = ds_status1.Tables[0].Rows.Count.ToString();

            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    protected void display_material_cnt()
    {
        d.con.Open();
        try
        {
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";



            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'  AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'   ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);



            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);




            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);




            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);




            }
            else
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where client_code = '" + ddl_client_name.SelectedValue + "'  ", d.con);




            }
            //dt_status.Fill(ds_status);
            //if (ds_status.Tables[0].Rows.Count > 0)
            //{

            //}
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                comsume_pend_material = ds_status1.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    protected void display_material()
    {


        d.con.Open();
        try
        {
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;

            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;

            DataSet ds_status2 = new DataSet();
            MySqlDataAdapter dt_status2 = null;

            string where_Login = "";
            Gv_consmaterial.Visible = true;
            Gv_consmaterial.DataSource = null;
            Gv_consmaterial.DataBind();


            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "'";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND pay_consumable_dispatch_history.state='" + ddl_state.SelectedValue + "'";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND pay_consumable_dispatch_history.state='" + ddl_state.SelectedValue + "' AND pay_consumable_dispatch_history.unit_code='" + ddl_unit.SelectedValue + "'";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "'";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND pay_consumable_dispatch_history.state='" + ddl_state.SelectedValue + "'";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND pay_consumable_dispatch_history.state='" + ddl_state.SelectedValue + "' AND pay_consumable_dispatch_history.unit_code='" + ddl_unit.SelectedValue + "'";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name,DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type, case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where " + where_Login + " order by client_name,state,unit_name,dispatch_date desc", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where  " + where_Login + " AND dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                dt_status2 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where  " + where_Login + " AND dispatch_date is null order by client_name,state,unit_name,dispatch_date", d.con);
            }
            else if (Session["login_type"].ToString() == "Region")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type, case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where  " + where_Login + " order by client_name,state,unit_name,dispatch_date desc", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where  " + where_Login + " AND dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                dt_status2 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where  " + where_Login + " AND dispatch_date is null order by client_name,state,unit_name,dispatch_date", d.con);
            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_consumable_dispatch_history.client_name, pay_consumable_dispatch_history.state,  pay_consumable_dispatch_history.unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type, case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history LEFT JOIN pay_unit_master  ON pay_consumable_dispatch_history.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_consumable_dispatch_history.COMP_CODE = pay_unit_master.COMP_CODE AND pay_consumable_dispatch_history.client_code = pay_unit_master.client_code AND pay_consumable_dispatch_history.state=pay_unit_master.STATE_NAME where  " + where_Login + "  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' order by client_name,state,unit_name,dispatch_date desc", d.con);

                dt_status1 = new MySqlDataAdapter("select pay_consumable_dispatch_history.client_name, pay_consumable_dispatch_history.state,  pay_consumable_dispatch_history.unit_name,case when status =0 then 'dispatch'  end as status  from  pay_consumable_dispatch_history LEFT JOIN pay_unit_master  ON pay_consumable_dispatch_history.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_consumable_dispatch_history.COMP_CODE = pay_unit_master.COMP_CODE AND pay_consumable_dispatch_history.client_code = pay_unit_master.client_code AND pay_consumable_dispatch_history.state=pay_unit_master.STATE_NAME where " + where_Login + "  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                dt_status2 = new MySqlDataAdapter("select pay_consumable_dispatch_history.client_name, pay_consumable_dispatch_history.state,  pay_consumable_dispatch_history.unit_name,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history LEFT JOIN pay_unit_master  ON pay_consumable_dispatch_history.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_consumable_dispatch_history.COMP_CODE = pay_unit_master.COMP_CODE AND pay_consumable_dispatch_history.client_code = pay_unit_master.client_code AND pay_consumable_dispatch_history.state=pay_unit_master.STATE_NAME where  " + where_Login + "  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND dispatch_date is null order by client_name,state,unit_name,dispatch_date", d.con);
            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type, case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where " + where_Login + " order by client_name,state,unit_name,dispatch_date desc", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where  " + where_Login + " AND dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                dt_status2 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where  " + where_Login + " AND dispatch_date is null order by client_name,state,unit_name,dispatch_date", d.con);
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {

                dt_status = new MySqlDataAdapter("select client_name,state,unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type, case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where " + where_Login + " order by client_name,state,unit_name,dispatch_date desc", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where " + where_Login + " AND dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                dt_status2 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where " + where_Login + " AND dispatch_date is null order by client_name,state,unit_name,dispatch_date", d.con);
            }
            else
            {
                dt_status = new MySqlDataAdapter("select client_name,state,unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type, case when status =0 then 'dispatch' when status =1 then 'receive' when status =2 then 'return' when dispatch_date is null then 'pending' end as status  from pay_consumable_dispatch_history where " + where_Login + " order by client_name,state,unit_name,dispatch_date desc", d.con);

                dt_status1 = new MySqlDataAdapter("select client_name,state,unit_name,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where " + where_Login + " AND dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                dt_status2 = new MySqlDataAdapter("select client_name,state,unit_name ,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where " + where_Login + " AND dispatch_date is null order by client_name,state,unit_name,dispatch_date", d.con);
            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                Gv_consmaterial.DataSource = ds_status;
                Gv_consmaterial.DataBind();
                comsume_pend_material = ds_status.Tables[0].Rows.Count.ToString();
            }
            
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                disp_material = ds_status1.Tables[0].Rows.Count.ToString();

            }
            dt_status2.Fill(ds_status2);
            if (ds_status2.Tables[0].Rows.Count > 0)
            {
                pend_material = ds_status2.Tables[0].Rows.Count.ToString();

            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    //consumable material

    protected void ddl_mateial_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds_status = new DataSet();
        MySqlDataAdapter dt_status = null;
        string where_Login = "";
        if (ddl_client_name.SelectedValue != "Select" && ddl_client_name.SelectedValue != "ALL")
        {

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "'";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND state='" + ddl_state.SelectedValue + "'";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND state='" + ddl_state.SelectedValue + "' AND pay_consumable_dispatch_history.unit_code='" + ddl_unit.SelectedValue + "'";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "'";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND state='" + ddl_state.SelectedValue + "'";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " pay_consumable_dispatch_history.comp_code='" + Session["comp_code"].ToString() + "' AND pay_consumable_dispatch_history.client_code='" + ddl_client_name.SelectedValue + "' AND state='" + ddl_state.SelectedValue + "' AND pay_consumable_dispatch_history.unit_code='" + ddl_unit.SelectedValue + "'";
                        }
                    }
                }
            }

            else { where_Login = ""; }
            if (Session["login_type"].ToString() == "Zone")
            {
                if (ddl_mateial.SelectedValue == "dispatch")
                {
                    dt_status = new MySqlDataAdapter("select pay_consumable_dispatch_history.client_name,pay_consumable_dispatch_history.state,pay_consumable_dispatch_history.unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type,case when status =0 then 'dispatch'  end as status from  pay_consumable_dispatch_history LEFT JOIN pay_unit_master  ON pay_consumable_dispatch_history.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_consumable_dispatch_history.COMP_CODE = pay_unit_master.COMP_CODE AND pay_consumable_dispatch_history.client_code = pay_unit_master.client_code AND pay_consumable_dispatch_history.state=pay_unit_master.STATE_NAME where " + where_Login + "  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                }
                else
                {
                    dt_status = new MySqlDataAdapter("select pay_consumable_dispatch_history.client_name,pay_consumable_dispatch_history.state,pay_consumable_dispatch_history.unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history LEFT JOIN pay_unit_master  ON pay_consumable_dispatch_history.UNIT_CODE = pay_unit_master.UNIT_CODE AND pay_consumable_dispatch_history.COMP_CODE = pay_unit_master.COMP_CODE AND pay_consumable_dispatch_history.client_code = pay_unit_master.client_code AND pay_consumable_dispatch_history.state=pay_unit_master.STATE_NAME where  " + where_Login + "  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND dispatch_date is null order by client_name,state,unit_name,dispatch_date", d.con);
                }
            }
            else
            {
                if (ddl_mateial.SelectedValue == "dispatch")
                {

                    dt_status = new MySqlDataAdapter("select client_name,state,unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type,case when status =0 then 'dispatch'  end as status  from pay_consumable_dispatch_history where " + where_Login + " dispatch_date is not null order by client_name,state,unit_name,dispatch_date", d.con);

                }
                else
                {

                    dt_status = new MySqlDataAdapter("select client_name,state,unit_name, DATE_FORMAT(dispatch_date, '%d/%m/%Y') AS 'dispatch_date', material_type,case when dispatch_date is null then 'Pending' End as status from pay_consumable_dispatch_history   where " + where_Login + " dispatch_date is null  order by client_name,state,unit_name,dispatch_date", d.con);

                }
            }
            if (ddl_mateial.SelectedValue != "0")
            {
                dt_status.Fill(ds_status);
                if (ds_status.Tables[0].Rows.Count > 0)
                {
                    Gv_consmaterial.DataSource = ds_status;
                    Gv_consmaterial.DataBind();
                
                }
                else
                {
                    Gv_consmaterial.DataSource = null;
                    Gv_consmaterial.DataBind();
                }

            }
            else
            {
                display_material();
            }

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name !!!.');", true);
        }
    }

    protected void gv_clean_RowDataBound(object sender, GridViewRowEventArgs e)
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

    protected void GV_KYC_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }

        }
        string imageUrl1;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;

            if (dr["EMP_ADHAR_PAN"].ToString() != "" && dr["EMP_ADHAR_PAN"].ToString() == "" && dr["EMP_10TH_MARKSHEET"].ToString() != "" && dr["EMP_10TH_MARKSHEET"].ToString() == "" && dr["EMP_12TH_MARKSHEET"].ToString() != "" && dr["EMP_12TH_MARKSHEET"].ToString() == "" && dr["FormNo_2"].ToString() != "" && dr["FormNo_11"].ToString() != "" && dr["emp_signature"].ToString() != "" && dr["original_photo"].ToString() != "" && dr["original_adhar_card"].ToString() != "" && dr["original_address_proof"].ToString() != "" && dr["bank_passbook"].ToString() != "")
            {
                imageUrl1 = "~/EMP_Images/" + dr["EMP_ADHAR_PAN"];
                imageUrl1 = "~/EMP_Images/" + dr["EMP_10TH_MARKSHEET"];
                imageUrl1 = "~/EMP_Images/" + dr["EMP_12TH_MARKSHEET"];
                imageUrl1 = "~/EMP_Images/" + dr["FormNo_2"];
                imageUrl1 = "~/EMP_Images/" + dr["FormNo_11"];
                imageUrl1 = "~/EMP_Images/" + dr["emp_signature"];
                imageUrl1 = "~/EMP_Images/" + dr["original_photo"];
                imageUrl1 = "~/EMP_Images/" + dr["original_adhar_card"];
                imageUrl1 = "~/EMP_Images/" + dr["original_address_proof"];
                imageUrl1 = "~/EMP_Images/" + dr["bank_passbook"];

                (e.Row.FindControl("EMP_ADHAR_PAN") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("EMP_10TH_MARKSHEET") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("EMP_12TH_MARKSHEET") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("FormNo_2") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("FormNo_11") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("emp_signature") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("original_photo") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("original_adhar_card") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("original_address_proof") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                (e.Row.FindControl("bank_passbook") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;

                if (dr["EMP_ADHAR_PAN"].ToString().ToUpper().Contains(".PDF") && dr["EMP_10TH_MARKSHEET"].ToString().ToUpper().Contains(".PDF") && dr["EMP_12TH_MARKSHEET"].ToString().ToUpper().Contains(".PDF") && dr["FormNo_2"].ToString().ToUpper().Contains(".PDF") && dr["FormNo_11"].ToString().ToUpper().Contains(".PDF") && dr["emp_signature"].ToString().ToUpper().Contains(".PDF") && dr["original_photo"].ToString().ToUpper().Contains(".PDF") && dr["original_adhar_card"].ToString().ToUpper().Contains(".PDF") && dr["original_address_proof"].ToString().ToUpper().Contains(".PDF") && dr["bank_passbook"].ToString().ToUpper().Contains(".PDF"))
                {
                    imageUrl1 = "~/EMP_Images/pdf_format.jpg";
                    (e.Row.FindControl("EMP_ADHAR_PAN") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("EMP_10TH_MARKSHEET") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("EMP_12TH_MARKSHEET") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("FormNo_2") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("FormNo_11") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("emp_signature") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("original_photo") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("original_adhar_card") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("original_address_proof") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("bank_passbook") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;

                }
                if (dr["EMP_ADHAR_PAN"].ToString().ToUpper().Contains(".ZIP") && dr["EMP_10TH_MARKSHEET"].ToString().ToUpper().Contains(".ZIP") && dr["EMP_12TH_MARKSHEET"].ToString().ToUpper().Contains(".ZIP") && dr["FormNo_2"].ToString().ToUpper().Contains(".ZIP") && dr["FormNo_11"].ToString().ToUpper().Contains(".ZIP") && dr["emp_signature"].ToString().ToUpper().Contains(".ZIP") && dr["original_photo"].ToString().ToUpper().Contains(".ZIP") && dr["original_adhar_card"].ToString().ToUpper().Contains(".ZIP") && dr["original_address_proof"].ToString().ToUpper().Contains(".ZIP") && dr["bank_passbook"].ToString().ToUpper().Contains(".ZIP"))
                {
                    imageUrl1 = "~/EMP_Images/winzip.png";
                    (e.Row.FindControl("EMP_ADHAR_PAN") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("EMP_10TH_MARKSHEET") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("EMP_12TH_MARKSHEET") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("FormNo_2") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("FormNo_11") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("emp_signature") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("original_photo") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("original_adhar_card") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("original_address_proof") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                    (e.Row.FindControl("bank_passbook") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl1;
                }
            }
        }

    }

    protected void downloadfile1(string filename1)
    {
        try
        {
            string path2 = Server.MapPath("~\\EMP_Images\\" + filename1);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\EMP_Images\\" + filename1);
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

    protected void btnOpen_Click(object sender, EventArgs e)
    {
        try
        {
            string path_view = (sender as LinkButton).CommandArgument;

            Response.ContentType = "Application/pdf";
            //Get the physical path to the file.
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path_view));
            // Write the file directly to the HTTP content output stream.
            Response.Redirect(path_view);
            Response.End();
        }
        catch { }
    }
    //protected void EMP_10TH_MARKSHEET1_Click(object sender, EventArgs e)
    //{
    //    GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
    //    string emp_code = grdrow1.Cells[0].Text;
    //    string original_photo = d.getsinglestring("select EMP_ADHAR_PAN,original_photo from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
    //    downloadfile(original_photo);
    //}
    protected void EMP_ADHAR_PAN1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select EMP_ADHAR_PAN from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    //protected void original_photo1_Click(object sender, EventArgs e)
    //{

    //}
    protected void EMP_10TH_MARKSHEET1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select EMP_10TH_MARKSHEET from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    protected void EMP_12TH_MARKSHEET1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select EMP_12TH_MARKSHEET from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    protected void FormNo_21_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select FormNo_2 from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    protected void FormNo_111_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select FormNo_11 from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);

    }
    protected void emp_signature1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select emp_signature from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    protected void original_photo1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select original_photo from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    protected void original_adhar_card1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select original_adhar_card from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    protected void original_address_proof1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select original_address_proof from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }
    protected void bank_passbook1_Click(object sender, EventArgs e)
    {

        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string emp_code = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select bank_passbook from pay_images_master where EMP_CODE = '" + emp_code + "'  ");
        downloadfile1(original_photo);
    }


    //deep_clean_images

    //for cnt nt change

    //deepclean Images

    protected void deep_clean_img()
    {
        d.con.Open();
        try
        {
            string month_year = "";
            string currentMonth = DateTime.Now.Month.ToString();
            string currentYear = DateTime.Now.Year.ToString();

            gv_deep_cleaning.DataSource = null;
            gv_deep_cleaning.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_deep_cleaning.Visible = true;
            gv_deep_cleaning.DataSource = null;

            if (Convert.ToInt32(currentMonth) <= 9)
            {
                currentMonth = "0" + currentMonth;
            }

            if (txt_month_year.Text != "")
            {
                month_year = "AND  datecurrent like '%" + txt_month_year.Text.Substring(3).ToString() + "-" + txt_month_year.Text.Substring(0, 2).ToString() + "%'";
            }
            else
            {
                month_year = "AND  datecurrent like '%" + currentYear + "-" + currentMonth + "%'";
            }

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";

                    if (ddl_client_name.SelectedValue != "Select" && Session["login_type"].ToString() == "Zone")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";
                    }

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.STATE_NAME ='" + ddl_state.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";

                        if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL" && Session["login_type"].ToString() == "Zone")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.STATE_NAME ='" + ddl_state.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";
                        }

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.STATE_NAME ='" + ddl_state.SelectedValue + "' AND pay_unit_master.unit_code='" + ddl_unit.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";

                            if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "" && Session["login_type"].ToString() == "Zone")
                            {
                                where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_unit_master.STATE_NAME ='" + ddl_state.SelectedValue + "' AND pay_unit_master.unit_code='" + ddl_unit.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";
                            }
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.STATE_NAME ='" + ddl_state.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_unit_master.STATE_NAME ='" + ddl_state.SelectedValue + "' AND pay_unit_master.unit_code='" + ddl_unit.SelectedValue + "' " + month_year + " AND  pay_android_working_image.image_type = 'Deep Cleaning Images' ORDER BY pay_unit_master.STATE_NAME, pay_unit_master.unit_name, datecurrent desc";
                        }
                    }
                }
            }

            else { where_Login = ""; }

            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);


            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  " + where_Login + " ", d.con);

            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_deep_cleaning.DataSource = ds_status;
                gv_deep_cleaning.DataBind();
                deep_cleanimg = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_10.Text = "";
            }
            else
            {
                lit_msg_10.Text = "No Matching Record Found";
            }
        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }

    ///cnt
    protected void display_deepcln_picturecnt()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_deep_cleaning.Visible = true;
            gv_deep_cleaning.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }


            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_client_master.CLIENT_NAME,pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Deep Cleaning Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }

            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                deep_cleanimg = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }
    //download

    protected void deepimage_name1_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select image_name from pay_android_working_image where Id = '" + id + "' and image_type='Deep Cleaning Images'  ");
        downloaddeepcfile(original_photo);
    }

    protected void downloaddeepcfile(string filename)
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
                System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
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


    protected void btnview_Click(object sender, EventArgs e)
    {
        try
        {
            string path_view1 = (sender as LinkButton).CommandArgument;

            Response.ContentType = "Application/pdf";
            //Get the physical path to the file.
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path_view1));
            // Write the file directly to the HTTP content output stream.
            Response.Redirect(path_view1);
            Response.End();
        }
        catch { }
    }

    protected void gv_deep_cleaning_RowDataBound(object sender, GridViewRowEventArgs e)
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

    //pest control img

    protected void pestcontrl_img()
    {

        d.con.Open();
        try
        {
            gv_pest_control.DataSource = null;
            gv_pest_control.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_clean.Visible = true;
            gv_clean.DataSource = null;

            string month_year = "";
            string currentMonth = DateTime.Now.Month.ToString();
            string currentYear = DateTime.Now.Year.ToString();

            if (Convert.ToInt32(currentMonth) <= 9)
            {
                currentMonth = "0" + currentMonth;
            }

            if (txt_pc_date.Text != "")
            {
                month_year = "AND  datecurrent like '%" + txt_pc_date.Text.Substring(3).ToString() + "-" + txt_pc_date.Text.Substring(0, 2).ToString() + "%'";
            }
            else
            {
                month_year = "AND  datecurrent like '%" + currentYear + "-" + currentMonth + "%'";
            }
            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";

                    if (ddl_client_name.SelectedValue != "Select" && Session["login_type"].ToString() == "Zone")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";
                    }

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME='" + ddl_state.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";

                        if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL" && Session["login_type"].ToString() == "Zone")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME='" + ddl_state.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";
                        }

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME='" + ddl_state.SelectedValue + "' AND pay_unit_master.unit_code='" + ddl_unit.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";

                            if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "" && Session["login_type"].ToString() == "Zone")
                            {
                                where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME='" + ddl_state.SelectedValue + "' AND pay_unit_master.unit_code='" + ddl_unit.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";
                            }
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME='" + ddl_state.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "`pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND  pay_unit_master.STATE_NAME='" + ddl_state.SelectedValue + "' AND pay_unit_master.unit_code='" + ddl_unit.SelectedValue + "' AND pay_android_working_image.image_type = 'Pest Control Images' " + month_year + " ORDER BY STATE_NAME,UNIT_NAME,datecurrent";
                        }
                    }
                }
            }

            else { where_Login = ""; }
            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                // dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'   order by pay_unit_master.unit_name", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                // dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%d/%m/%Y') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gv_pest_control.DataSource = ds_status;
                gv_pest_control.DataBind();
                pest_control_img = ds_status.Tables[0].Rows.Count.ToString();
                lit_msg_11.Text = "";
            }
            else
            {
                lit_msg_11.Text = "No Matching Record Found";
            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }


    }

    protected void display_pestcontrolcnt()
    {
        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gv_pest_control.Visible = true;
            gv_pest_control.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }


            if (Session["login_type"].ToString() == "HO")
            {

                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            else if (Session["login_type"].ToString() == "Unit")
            {

                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_unit_master.STATE_NAME,pay_unit_master.unit_name, pay_android_working_image.Id, pay_android_working_image.emp_code, pay_android_working_image.image_name,DATE_FORMAT(datecurrent,'%Y/%m/%d') AS 'datecurrent' from pay_android_working_image inner JOIN pay_unit_master on pay_unit_master.comp_code = pay_android_working_image.comp_code and pay_unit_master.unit_code = pay_android_working_image.unit_code INNER JOIN `pay_client_master` ON `pay_unit_master`.`client_code` = `pay_client_master`.`CLIENT_CODE`  WHERE  pay_android_working_image.image_type ='Pest Control Images'  and `pay_android_working_image`.`comp_code` = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND  date(datecurrent) = date(now()) order by pay_unit_master.unit_name", d.con);


            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                pest_control_img = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }
    //download

    protected void pest_control_img_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select image_name from pay_android_working_image where Id = '" + id + "' and image_type='Pest Control Images'  ");
        downloadpastecfile(original_photo);
    }

    protected void downloadpastecfile(string filename)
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
                System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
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

    protected void gv_pest_control_RowDataBound(object sender, GridViewRowEventArgs e)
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

    //fire Extinguisher

    protected void fireextinguisher_count()
    {

        d.con.Open();
        try
        {

            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gridview_fire_extinguisher.Visible = true;
            gridview_fire_extinguisher.DataSource = null;

            //gv_billing_history.DataBind();
            //d.con.Open();
            //int month = int.Parse(txt_month_year.Text.Substring(0, 2));
            //int year = int.Parse(txt_month_year.Text.Substring(3));

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "'  and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'    AND branch_status = 0";
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and left_date is null AND branch_status = 0";
                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "'  and left_date is null AND branch_status = 0";
                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = "and pay_employee_master.client_code='" + ddl_client_name.SelectedValue + "' and pay_employee_master.client_wise_state='" + ddl_state.SelectedValue + "' and pay_employee_master.unit_code='" + ddl_unit.SelectedValue + "'   AND branch_status = 0";
                        }
                    }
                }
            }

            else { where_Login = ""; }


            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);
                dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }
            dt_status1.Fill(ds_status1);
            if (ds_status1.Tables[0].Rows.Count > 0)
            {
                fireExtinguisher = ds_status1.Tables[0].Rows.Count.ToString();

            }

        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }
    }


    protected void displayfire()
    {

        d.con.Open();
        try
        {
            gridview_fire_extinguisher.DataSource = null;
            gridview_fire_extinguisher.DataBind();
            DataSet ds_status = new DataSet();
            MySqlDataAdapter dt_status = null;
            DataSet ds_status1 = new DataSet();
            MySqlDataAdapter dt_status1 = null;
            string where_Login = "";
            gridview_fire_extinguisher.Visible = true;
            gridview_fire_extinguisher.DataSource = null;

            if (Session["login_type"].ToString() == "HO" || Session["login_type"].ToString() == "Region" || Session["login_type"].ToString() == "Zone" || Session["login_type"].ToString() == "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";

                    if (ddl_client_name.SelectedValue != "Select" && Session["login_type"].ToString() == "Zone")
                    {
                        where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";
                    }

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_fire_extinguisher.state_name='" + ddl_state.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";

                        if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL" && Session["login_type"].ToString() == "Zone")
                        {
                            where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_fire_extinguisher.state_name='" + ddl_state.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";
                        }

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_fire_extinguisher.state_name='" + ddl_state.SelectedValue + "' AND pay_fire_extinguisher.unit_code='" + ddl_unit.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";

                            if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "" && Session["login_type"].ToString() == "Zone")
                            {
                                where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "'  AND pay_unit_master.ZONE='" + Session["ZONE_NAME"].ToString() + "' AND pay_fire_extinguisher.state_name='" + ddl_state.SelectedValue + "' AND pay_fire_extinguisher.unit_code='" + ddl_unit.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";
                            }
                        }
                    }
                }
            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                if (ddl_client_name.SelectedValue != "Select")
                {
                    where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";

                    if (ddl_state.SelectedValue != "Select" && ddl_state.SelectedValue != "ALL")
                    {
                        where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_fire_extinguisher.state_name='" + ddl_state.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";

                        if (ddl_unit.SelectedValue != "Select" && ddl_unit.SelectedValue != "ALL" && ddl_unit.SelectedValue != "")
                        {
                            where_Login = " pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' AND pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' AND pay_fire_extinguisher.state_name='" + ddl_state.SelectedValue + "' AND pay_fire_extinguisher.unit_code='" + ddl_unit.SelectedValue + "' ORDER BY state_name, UNIT_NAME, expiry_date ";
                        }
                    }
                }
            }

            else { where_Login = ""; }
            if (Session["login_type"].ToString() == "HO")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }
            else if (Session["login_type"].ToString() == "Region")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where " + where_Login + "", d.con);
                //  dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);


            }
            else if (Session["login_type"].ToString() == "Zone")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where " + where_Login + "", d.con);
                // dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }
            else if (Session["login_type"].ToString() == "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where " + where_Login + "", d.con);
                // dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);


            }
            else if (Session["login_type"].ToString() != "HO" && Session["login_type"].ToString() != "Region" && Session["login_type"].ToString() != "Zone" && Session["login_type"].ToString() != "Unit")
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where " + where_Login + "", d.con);
                //dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }
            else
            {
                dt_status = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where " + where_Login + "", d.con);
                // dt_status1 = new MySqlDataAdapter("select pay_fire_extinguisher.id, pay_fire_extinguisher.state_name,UNIT_NAME ,fire_ex_type ,weight_in_kg ,DATE_FORMAT(expiry_date,'%d/%m/%Y') as 'expiry_date',weight_in_kg,vender_name,vender_no,fire_upload from pay_fire_extinguisher  INNER JOIN `pay_client_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_client_master`.`comp_code` AND `pay_fire_extinguisher`.`client_code` = `pay_client_master`.`client_code` INNER JOIN `pay_unit_master` ON `pay_fire_extinguisher`.`comp_code` = `pay_unit_master`.`comp_code` AND `pay_fire_extinguisher`.`unit_code` = `pay_unit_master`.`unit_code` where pay_fire_extinguisher.comp_code = '" + Session["comp_code"].ToString() + "' and pay_client_master.client_code = '" + ddl_client_name.SelectedValue + "' order by UNIT_NAME ", d.con);

            }

            dt_status.Fill(ds_status);
            if (ds_status.Tables[0].Rows.Count > 0)
            {
                gridview_fire_extinguisher.DataSource = ds_status;
                gridview_fire_extinguisher.DataBind();
                fireExtinguisher = ds_status.Tables[0].Rows.Count.ToString();
            }


        }


        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }


    }

    protected void gridview_fire_extinguisher_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        e.Row.Cells[1].Visible = false;
        string imageUrl;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView dr = (DataRowView)e.Row.DataItem;

            if (dr["fire_upload"].ToString() != "")
            {
                imageUrl = "~/fire_extinguisher/" + dr["fire_upload"];
                (e.Row.FindControl("fire_upload") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                if (dr["fire_upload"].ToString().ToUpper().Contains(".PDF"))
                {
                    imageUrl = "~/Images/pdf_format.jpg";
                    (e.Row.FindControl("fire_upload") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }
                if (dr["fire_upload"].ToString().ToUpper().Contains(".ZIP"))
                {
                    imageUrl = "~/Images/winzip.png";
                    (e.Row.FindControl("fire_upload") as System.Web.UI.WebControls.Image).ImageUrl = imageUrl;
                }

            }
        }

    }
    protected void btn_viewfireextinguisher_Click(object sender, EventArgs e)
    {
        try
        {
            string path_view1 = (sender as LinkButton).CommandArgument;

            Response.ContentType = "Application/pdf";
            //Get the physical path to the file.
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path_view1));
            // Write the file directly to the HTTP content output stream.
            Response.Redirect(path_view1);
            Response.End();
        }
        catch { }
    }
    protected void fireex_img_Click(object sender, EventArgs e)
    {
        GridViewRow grdrow1 = (GridViewRow)((LinkButton)sender).NamingContainer;
        string id = grdrow1.Cells[1].Text;
        string original_photo = d.getsinglestring("select fire_upload from pay_fire_extinguisher where Id = '" + id + "' ");
        downloadfirefile(original_photo);
    }

    protected void downloadfirefile(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\fire_extinguisher\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\fire_extinguisher\\" + filename);
                Response.WriteFile(path2);
                System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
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

    protected void btn_show_dc_img_Click(object sender, EventArgs e)
    {
        if (ddl_client_name.SelectedValue != "Select" && ddl_client_name.SelectedValue != "ALL")
        {
            deep_clean_img();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name !!!.');", true);
        }
    }
    protected void btn_show_pc_img_Click(object sender, EventArgs e)
    {
        if (ddl_client_name.SelectedValue != "Select" && ddl_client_name.SelectedValue != "ALL")
        {
            pestcontrl_img();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name !!!.');", true);
        }
    }
    protected void btn_cln_img_Click(object sender, EventArgs e)
    {
        if (ddl_client_name.SelectedValue != "Select" && ddl_client_name.SelectedValue != "ALL")
        {
            display_work_images();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select client name !!!.');", true);
        }
    }
    protected void clear_all()
    {
        Response.Redirect("client_dashboard.aspx");
    }

}















