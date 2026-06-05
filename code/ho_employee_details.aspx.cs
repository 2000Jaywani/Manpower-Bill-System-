using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO.Compression;
using System.Web;
using System.IO;

public partial class zm_employee_details : System.Web.UI.Page
{
    DAL d1 = new DAL();
    DAL d = new DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["COMP_CODE"] == null || Session["COMP_CODE"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }


        if (!IsPostBack)
        {
            System.Data.DataTable dt_item1 = new System.Data.DataTable();
            MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select zone from pay_zone_master where type = 'zone' and comp_code='" + Session["comp_code"] + "' and client_code='" + Session["client_code"].ToString() + "' ORDER BY zone", d1.con);
            d1.con.Open();
            try
            {
                cmd_item1.Fill(dt_item1);
                if (dt_item1.Rows.Count > 0)
                {
                    ddl_zone.DataSource = dt_item1;
                    ddl_zone.DataTextField = dt_item1.Columns[0].ToString();
                    ddl_zone.DataValueField = dt_item1.Columns[0].ToString();
                    ddl_zone.DataBind();
                }
                ddl_zone.Items.Insert(0, "ALL");
                dt_item1.Dispose();
                d1.con.Close();
                ddl_so_jso.Items.Insert(0, "ALL");
                ddl_rm.Items.Insert(0, "ALL");
                ddl_cluster.Items.Insert(0, "ALL");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                d1.con.Close();

            }
        }
    }

    public void getGrideview()
    {
        string where = "";
        gv_emp_details.DataSource = null;
        gv_emp_details.DataBind();
        try
        {
            if (ddl_zone.SelectedValue != "ALL")
            {
                where = " and pay_rm_emp_details.zonal_code = '" + ddl_zone.SelectedValue + "' ";
            }

            if (ddl_cluster.SelectedValue != "ALL")
            {
                where = where + " and pay_rm_emp_details.cluster_code = '" + ddl_cluster.SelectedValue + "' ";
            }

            if (ddl_rm.SelectedValue != "ALL")
            {
                where = where + " and pay_rm_emp_details.rm_code = '" + ddl_rm.SelectedValue + "' ";
            }
            if (ddl_so_jso.SelectedValue != "ALL")
            {
                where = where + " and pay_rm_emp_details.so_jso_code = '" + ddl_so_jso.SelectedValue + "' ";
            }

            if (ddl_status.SelectedValue != "ALL")
            {
                where = where + " and pay_rm_emp_details.send_email_flag = '" + ddl_status.SelectedValue + "' ";
            }

            //MySqlDataAdapter dr = new MySqlDataAdapter("select pay_rm_emp_details.id,emp_code,emp_name, father_name,date_of_birth,pay_rm_emp_details.designation,gender,email_id,mob_no2,salary_amount,send_email_flag, date_format(last_updated,'%d/%m/%Y %h:%i:%s %p') as last_updated,date_format(joining_date,'%d/%m/%Y') as joining_date,rejected_reason as 'rejected_reason' from  pay_rm_emp_details where pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' " + where + " order by last_updated desc", d1.con);
            MySqlDataAdapter dr = new MySqlDataAdapter("SELECT pay_rm_emp_details.id, pay_zone_master.Zone, pay_zone_master.Field2 AS 'Zone Head', pay_zone_master.field3 AS 'Zone Head Mobile No', pay_cluster_details.cluster_name AS 'Cluster Head', pay_cluster_details.cluster_mob_no AS 'Cluster Head Mobile No', pay_unit_master.unit_name as 'Location Name', pay_unit_master.client_branch_code as 'Location Code', pay_rm_details.rm_name AS 'Regional Manager', pay_rm_details.b_rm_code AS 'Regional Manager Code', pay_rm_details.rm_mobileno AS 'Regional Manager Mobile No', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.emp_name) as 'SO/JSO NAME', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.designation) as 'DEG', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.emp_code) as 'SO/JSO EMP CODE', if(pay_rm_emp_details.designation='HA','',date_format(pay_rm_emp_details.joining_date,'%d/%m/%Y')) as 'SO/JSO DOJ', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.mob_no2) as 'SO/JSO MOBILE NO', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.email_id) as 'SO/JSO EMAIL ID', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.adhar_no) as 'SO/JSO AADHAR NO', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.pan_number) as 'SO/JSO PAN NO', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.present_address) as 'SO/JSO ADDRESS', if(pay_rm_emp_details.designation='HA','',pay_rm_emp_details.city) as 'SO/JSO DISTRICT', if(pay_rm_emp_details.designation='HA','',pay_employee_master.EMP_current_pin) as 'SO/JSO PIN CODE', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.emp_name,'') as 'HA NAME', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.pin_code,'') as 'HA EMP CODE', if(pay_rm_emp_details.designation='HA',date_format(pay_rm_emp_details.joining_date,'%d/%m/%Y'),'') as 'HA DOJ', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.mob_no2,'') as 'HA MOBILE NO', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.email_id,'') as 'HA EMAIL ID', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.adhar_no,'') as 'HA AADHAR NO', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.pan_number,'') as 'HA PAN NO', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.present_address,'') as 'HA ADDRESS', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.city,'') as 'HA DISTRICT', if(pay_rm_emp_details.designation='HA',pay_rm_emp_details.pin_code,'') as 'HA PIN CODE', send_email_flag as STATUS, '' as BUCKET FROM pay_rm_emp_details left outer join pay_zone_master on pay_rm_emp_details.zonal_code = pay_zone_master.zone and pay_zone_master.type = 'zone' AND pay_zone_master.client_code = pay_rm_emp_details.client_code left outer JOIN pay_cluster_details ON pay_zone_master.zone = pay_cluster_details.zone_name AND pay_zone_master.client_code = pay_cluster_details.client_code and pay_rm_emp_details.cluster_code = pay_cluster_details.cluster_code left outer JOIN pay_rm_details ON pay_rm_details.emp_code = pay_rm_emp_details.rm_code AND pay_rm_details.client_code = pay_cluster_details.client_code left outer join pay_employee_master on pay_rm_emp_details.so_jso_code = pay_employee_master.emp_code left outer join pay_unit_master on pay_rm_details.unit_code = pay_unit_master.unit_code and pay_rm_details.comp_code = pay_unit_master.comp_code WHERE pay_rm_emp_details.comp_code='" + Session["comp_code"] + "' and pay_rm_emp_details.client_code='" + Session["client_code"].ToString() + "' " + where + " ORDER BY pay_rm_emp_details.emp_name, pay_rm_emp_details.designation", d1.con);
            d1.con.Open();
            DataTable dt = new DataTable();
            //DataSet DS1 = new DataSet();
            dr.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                gv_emp_details.DataSource = dt;
                gv_emp_details.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Record Found');", true);
            }

            d1.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d1.con.Close(); }


    }
    protected void gv_emp_details_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            RM_Email_Format rm_email = new RM_Email_Format();
            e.Row.Cells[35].Text = rm_email.status_bucket(e.Row.Cells[34].Text);
            e.Row.Cells[34].Text = rm_email.status_text(e.Row.Cells[34].Text);
        }
        e.Row.Cells[2].Visible = false;
    }
    protected void ddl_zone_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_so_jso.Items.Clear();
        ddl_rm.Items.Clear();
        ddl_cluster.Items.Clear();

        ddl_so_jso.Items.Insert(0, "ALL");
        ddl_rm.Items.Insert(0, "ALL");

        gv_emp_details.DataSource = null;
        gv_emp_details.DataBind();

        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select cluster_code, cluster_name from pay_cluster_details where zone_name = '" + ddl_zone.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code='" + Session["client_code"].ToString() + "' ORDER BY cluster_name", d1.con);
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_cluster.DataSource = dt_item1;
                ddl_cluster.DataValueField = dt_item1.Columns[0].ToString();
                ddl_cluster.DataTextField = dt_item1.Columns[1].ToString();
                ddl_cluster.DataBind();
            }
            ddl_cluster.Items.Insert(0, "ALL");
            dt_item1.Dispose();
            d1.con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d1.con.Close();
        }

    }
    protected void ddl_cluster_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_so_jso.Items.Clear();
        ddl_rm.Items.Clear();

        ddl_so_jso.Items.Insert(0, "ALL");

        gv_emp_details.DataSource = null;
        gv_emp_details.DataBind();

        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select emp_code, rm_name from pay_rm_details where cluster_code= '" + ddl_cluster.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code='" + Session["client_code"].ToString() + "' ORDER BY rm_name", d1.con);
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_rm.DataSource = dt_item1;
                ddl_rm.DataValueField = dt_item1.Columns[0].ToString();
                ddl_rm.DataTextField = dt_item1.Columns[1].ToString();
                ddl_rm.DataBind();
            }
            ddl_rm.Items.Insert(0, "ALL");
            dt_item1.Dispose();
            d1.con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d1.con.Close();
        }
    }
    protected void ddl_rm_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddl_so_jso.Items.Clear();

        gv_emp_details.DataSource = null;
        gv_emp_details.DataBind();

        System.Data.DataTable dt_item1 = new System.Data.DataTable();
        MySqlDataAdapter cmd_item1 = new MySqlDataAdapter("select emp_code, concat(emp_name,' ', ifnull(father_name,''), '-', designation) from pay_rm_emp_details where designation in ('SO', 'JSO') and send_email_flag = 11 and rm_code= '" + ddl_rm.SelectedValue + "' and comp_code='" + Session["comp_code"] + "' and client_code='" + Session["client_code"].ToString() + "' ORDER BY emp_name", d1.con);
        d1.con.Open();
        try
        {
            cmd_item1.Fill(dt_item1);
            if (dt_item1.Rows.Count > 0)
            {
                ddl_so_jso.DataSource = dt_item1;
                ddl_so_jso.DataValueField = dt_item1.Columns[0].ToString();
                ddl_so_jso.DataTextField = dt_item1.Columns[1].ToString();
                ddl_so_jso.DataBind();
            }
            ddl_so_jso.Items.Insert(0, "ALL");
            dt_item1.Dispose();
            d1.con.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d1.con.Close();
        }
    }
    protected void btn_show_Click(object sender, EventArgs e)
    {
        getGrideview();
    }
    protected void gv_emp_details_PreRender(object sender, EventArgs e)
    {
        try
        {
            gv_emp_details.UseAccessibleHeader = false;
            gv_emp_details.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void lnk_download_Command(object sender, CommandEventArgs e)
    {
        string emp_code = e.CommandArgument.ToString();

        if (!System.IO.Directory.Exists((System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_dir"))))
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_dir"));
        }
        else
        {
            string[] filePaths = Directory.GetFiles(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_dir"));
            foreach (string filePath in filePaths)
                File.Delete(filePath);
        }

        string clientdir = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\" + emp_code + "_dir");
        string zip_file = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_dir\\" + emp_code + "_zip.zip");

        try
        {
            //check if dir exists
            bool exists = System.IO.Directory.Exists(clientdir);

            if (exists)
            {
                var dir = new DirectoryInfo(clientdir);
                dir.Delete(true);
            }
            System.IO.Directory.CreateDirectory(clientdir);
            int cnt = 0;
            MySqlCommand cmd1 = new MySqlCommand("SELECT original_photo as 'Photo',original_adhar_card as Adhar_Card,EMP_ADHAR_PAN as 'Pan_Card',bank_passbook as 'Bank_Passbook',offer_letter, other1, other2, other3, other4, document_file_1,document_file_2,document_file_3, admin_upload FROM pay_rm_emp_details WHERE id='" + emp_code + "' ", d1.con);
            d1.con.Open();
            MySqlDataReader dr = cmd1.ExecuteReader();
            if (dr.Read())
            {
                for (int i = 0; i <= 12; i++)
                {
                    if (dr.GetValue(i).ToString().Length > 2)
                    {
                        if (File.Exists(Server.MapPath("~\\EMP_Images\\" + dr.GetValue(i).ToString())))
                        {
                            cnt = 1;
                           string extension = Path.GetExtension(Server.MapPath("~\\EMP_Images\\" + dr.GetValue(i).ToString()));
                           File.Copy(Server.MapPath("~\\EMP_Images\\" + dr.GetValue(i).ToString()), clientdir + "\\" + dr.GetName(i).ToString() + extension, true);
                        }

                    }
                }
            }
            d1.con.Close();

            //zip file if exits delete
            if (System.IO.File.Exists(zip_file))
            {
                File.Delete(zip_file);
            }

            if (cnt == 1)
            {
                ZipFile.CreateFromDirectory(clientdir, zip_file);
                Response.Clear();
                Response.ContentType = "Application/octet-stream";
                Response.AppendHeader("Content-Disposition", "attachment; filename= " + emp_code + "_zip.zip");
                Response.TransmitFile(zip_file);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No files to download');", true);
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
            var dir = new DirectoryInfo(clientdir);
            dir.Delete(true);
        }
    }
    protected void btn_daily_report_Click(object sender, EventArgs e)
    {
        int counter = 0;
        daily_report_fun(1);
    }
    public class MyTemplate1 : ITemplate
    {

        ListItemType type;
        LiteralControl lc;
        DataSet ds;
        int counter;
        //string status;
        //string manual_invoice_type;
        int i = 0;
        static int ctr;
        public MyTemplate1(ListItemType type, DataSet ds, int counter)
        {
            this.type = type;
            this.ds = ds;
            this.counter = counter;
            ctr = 0;
        }
        public void InstantiateIn(Control container)
        {

            switch (type)
            {
                case ListItemType.Header:
                    if (counter == 1)
                    {
                        lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=27 align=center> Daily report </th><tr><th>SR. NO.</th><th>Zone</th><th>Zonal Name</th><th>Cluster Name</th><th>RM Name</th><th>RM Code</th><th>Location Code</th><th>SO/JSO Name</th><th>SO/JSO Code for HA</th><th>State Name</th><th>Branch Name</th><th>Employee Designation</th><th>Employee Name</th><th>Employee Code</th><th>Date Of Birth</th><th>Email ID</th><th>Present Address</th><th>PinCode</th><th>Mobile Number</th><th>Joining Date</th><th>Adhar Number</th><th>Pan Number</th><th>Status</th><th>Remarks</th><th>IHMS Approved Date</th><th>Emp Joined Date</th><th>Rejected Reason</th></tr>");
                    }
                    else if (counter == 2)
                    {
                        lc = new LiteralControl("<table border=1><table border=1><th bgcolor=yellow colspan=27 align=center> Daily report </th><tr><th>SR. NO.</th><th>Zone</th><th>Zonal Name</th><th>Cluster Name</th><th>RM Name</th><th>RM Code</th><th>Location Code</th><th>SO/JSO Name</th><th>SO/JSO Code for HA</th><th>State Name</th><th>Branch Name</th><th>Employee Designation</th><th>Employee Name</th><th>Employee Code</th><th>Date Of Birth</th><th>Email ID</th><th>Present Address</th><th>PinCode</th><th>Mobile Number</th><th>Joining Date</th><th>Adhar Number</th><th>Pan Number</th><th>Status</th><th>Remarks</th><th>IHMS Approved Date</th><th>Emp Joined Date</th><th>Rejected Reason</th></tr>");
                    }
                    break;
                case ListItemType.Item:
                    if (counter == 1)
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["zone_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["zm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cluster_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Client_branch_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["unit_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["designation"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["ha_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["date_of_birth"] + "</td><td>" + ds.Tables[0].Rows[ctr]["email_id"] + "</td><td>" + ds.Tables[0].Rows[ctr]["present_address"] + "</td><td>" + ds.Tables[0].Rows[ctr]["pin_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["mob_no1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["adhar_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["PAN_Number"] + "</td><td>" + ds.Tables[0].Rows[ctr]["status"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Remark"] + "</td><td>" + ds.Tables[0].Rows[ctr]["IHMS_Approved_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Employee_Joined_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rejected_reason"] + "</td></tr>");
                    }
                    else if (counter == 2)
                    {
                        lc = new LiteralControl("<tr><td>" + (ctr + 1) + "</td><td>" + ds.Tables[0].Rows[ctr]["zone_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["zm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["cluster_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rm_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Client_branch_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["so_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["state_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["unit_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["designation"] + "</td><td>" + ds.Tables[0].Rows[ctr]["emp_name"] + "</td><td>" + ds.Tables[0].Rows[ctr]["ha_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["date_of_birth"] + "</td><td>" + ds.Tables[0].Rows[ctr]["email_id"] + "</td><td>" + ds.Tables[0].Rows[ctr]["present_address"] + "</td><td>" + ds.Tables[0].Rows[ctr]["pin_code"] + "</td><td>" + ds.Tables[0].Rows[ctr]["mob_no1"] + "</td><td>" + ds.Tables[0].Rows[ctr]["joining_date"] + "</td><td>" + ds.Tables[0].Rows[ctr]["adhar_no"] + "</td><td>" + ds.Tables[0].Rows[ctr]["PAN_Number"] + "</td><td>" + ds.Tables[0].Rows[ctr]["status"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Remark"] + "</td><td>" + ds.Tables[0].Rows[ctr]["IHMS_Approved_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["Employee_Joined_datetime"] + "</td><td>" + ds.Tables[0].Rows[ctr]["rejected_reason"] + "</td></tr>");
                    }
                    ctr++;
                    break;
                case ListItemType.Footer:
                    lc = new LiteralControl("</table>");
                    ctr = 0;
                    break;
            }
            container.Controls.Add(lc);
        }
    }
    protected void btn_full_daily_report_Click(object sender, EventArgs e)
    {
        daily_report_fun(2);
    }
    protected void daily_report_fun(int counter)
    {
        try
        {
            string sql = "";
            string where = "";
            string yesterdays_date = "";
            string where1 = "";
            if (counter == 1)
            {
                yesterdays_date = d.getsinglestring("SELECT DATE_FORMAT(DATE_SUB(curdate(), INTERVAL 1 DAY),'%Y-%d-%m')");
                sql = "SELECT pay_rm_emp_details.id,pay_employee_master.emp_code,zonal_code,pay_cluster_details.cluster_name,pay_rm_details.rm_name,'' as 'Location code',b_rm_code as 'rm_code',(pay_employee_master.emp_name) AS 'so_name', (pay_employee_master.emp_code) AS 'so_code',(pay_rm_emp_details.emp_code) AS 'ha_code',pay_rm_emp_details.state_name,pay_unit_master.unit_name,pay_rm_emp_details.designation,pay_rm_emp_details.emp_code,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',pay_rm_emp_details.PAN_Number,email_id,present_address,pin_code,mob_no1,CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'Status',CASE WHEN send_email_flag = '0' THEN 'Link Not Sent' WHEN send_email_flag = '1' THEN 'Link Sent' WHEN send_email_flag = '2' THEN 'Emp Data Updated' WHEN send_email_flag = '3' THEN 'IHMS Approved' WHEN send_email_flag = '4' THEN 'Offer Letter Sent' WHEN send_email_flag = '5' THEN 'Offer Letter Accepted' WHEN send_email_flag = '6' THEN 'Offer Letter Rejected' WHEN send_email_flag = '7' THEN 'ZM Approved' WHEN send_email_flag = '8' THEN 'ZM Rejected' WHEN send_email_flag = '9' THEN 'IH&MS Rejected' WHEN send_email_flag = '10' THEN 'Joining Letter Sent' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'Appointment Letter Accepted' WHEN send_email_flag = '13' THEN 'Appointment Letter Rejected' WHEN send_email_flag = '14' THEN 'Appointment Letter Sent' WHEN send_email_flag = '15' THEN 'Approved by Licensing Team' WHEN send_email_flag = '16' THEN 'Rejected by Licensing Team' END AS 'Remark',Client_branch_code,date_of_birth,pay_rm_emp_details.JOINING_DATE,adhar_no,zone_name,IHMS_Approved_datetime,Employee_Joined_datetime, user_name AS 'zm_name',rejected_reason FROM pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code LEFT OUTER JOIN pay_rm_details ON pay_rm_details.emp_code = pay_rm_emp_details.rm_code  LEFT OUTER JOIN pay_cluster_details ON pay_rm_details.cluster_code = pay_cluster_details.cluster_code LEFT JOIN pay_employee_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code AND pay_employee_master.emp_code = pay_rm_emp_details.so_jso_code  INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code AND pay_user_master.client_zone = pay_cluster_details.zone_name AND login_id LIKE 'ICZ%' WHERE pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' AND (send_email_flag != '0' && send_email_flag != 8) " + where1 + " and last_updated between str_to_date(' " + yesterdays_date + " 18:00:00','%Y-%d-%m %H:%i:%s') and now()  ORDER BY last_updated DESC";
            }
            else if (counter == 2)
            {
                sql = "SELECT pay_rm_emp_details.id,pay_employee_master.emp_code,zonal_code,pay_cluster_details.cluster_name,pay_rm_details.rm_name,'' as 'Location code',b_rm_code as 'rm_code',(pay_employee_master.emp_name) AS 'so_name', (pay_employee_master.emp_code) AS 'so_code',(pay_rm_emp_details.emp_code) AS 'ha_code',pay_rm_emp_details.state_name,pay_unit_master.unit_name,pay_rm_emp_details.designation,pay_rm_emp_details.emp_code,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',pay_rm_emp_details.PAN_Number,email_id,present_address,pin_code,mob_no1,CASE WHEN send_email_flag = '0' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '1' THEN 'In Bucket of Employee' WHEN send_email_flag = '2' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '3' THEN 'In Bucket of Licesing Team' WHEN send_email_flag = '4' THEN 'In Bucket of Employee' WHEN send_email_flag = '5' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '6' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '7' THEN 'In Bucket of ZM' WHEN send_email_flag = '8' THEN 'In Bucket of BM' WHEN send_email_flag = '9' THEN 'In Bucket of Employee' WHEN send_email_flag = '10' THEN 'In Bucket of Employee' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '13' THEN 'In Bucket of IHMS Admin' WHEN send_email_flag = '14' THEN 'In Bucket of Employee' WHEN send_email_flag = '15' THEN 'In Bucket of ZM' WHEN send_email_flag = '16' THEN 'In Bucket of IHMS Admin' END AS 'Status',CASE WHEN send_email_flag = '0' THEN 'Link Not Sent' WHEN send_email_flag = '1' THEN 'Link Sent' WHEN send_email_flag = '2' THEN 'Emp Data Updated' WHEN send_email_flag = '3' THEN 'IHMS Approved' WHEN send_email_flag = '4' THEN 'Offer Letter Sent' WHEN send_email_flag = '5' THEN 'Offer Letter Accepted' WHEN send_email_flag = '6' THEN 'Offer Letter Rejected' WHEN send_email_flag = '7' THEN 'ZM Approved' WHEN send_email_flag = '8' THEN 'ZM Rejected' WHEN send_email_flag = '9' THEN 'IH&MS Rejected' WHEN send_email_flag = '10' THEN 'Joining Letter Sent' WHEN send_email_flag = '11' THEN 'Employee Joined' WHEN send_email_flag = '12' THEN 'Appointment Letter Accepted' WHEN send_email_flag = '13' THEN 'Appointment Letter Rejected' WHEN send_email_flag = '14' THEN 'Appointment Letter Sent' WHEN send_email_flag = '15' THEN 'Approved by Licensing Team' WHEN send_email_flag = '16' THEN 'Rejected by Licensing Team' END AS 'Remark',Client_branch_code,date_of_birth,pay_rm_emp_details.JOINING_DATE,adhar_no,zone_name,IHMS_Approved_datetime,Employee_Joined_datetime, user_name AS 'zm_name',rejected_reason FROM pay_rm_emp_details INNER JOIN pay_unit_master ON pay_rm_emp_details.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.unit_code = pay_unit_master.unit_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code LEFT OUTER JOIN pay_rm_details ON pay_rm_details.emp_code = pay_rm_emp_details.rm_code  LEFT OUTER JOIN pay_cluster_details ON pay_rm_details.cluster_code = pay_cluster_details.cluster_code LEFT JOIN pay_employee_master ON pay_employee_master.comp_code = pay_unit_master.comp_code AND pay_rm_emp_details.client_code = pay_unit_master.client_code AND pay_employee_master.emp_code = pay_rm_emp_details.so_jso_code  INNER JOIN pay_user_master ON pay_user_master.comp_code = pay_rm_emp_details.comp_code AND pay_user_master.client_code = pay_rm_emp_details.client_code AND pay_user_master.client_zone = pay_cluster_details.zone_name AND login_id LIKE 'ICZ%' WHERE pay_rm_emp_details.comp_code = '" + Session["comp_code"].ToString() + "' AND (send_email_flag != '0' && send_email_flag != 8) " + where1 + "  ORDER BY last_updated DESC";
            }
            MySqlDataAdapter adp1 = new MySqlDataAdapter(sql, d.con);
            DataSet ds = new DataSet();
            adp1.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Clear();
                Response.Buffer = true;
                if (counter == 1)
                {
                    Response.AddHeader("content-disposition", "attachment;filename=Daily_Report" + ".xls");
                }
                else if (counter == 2)
                {
                    Response.AddHeader("content-disposition", "attachment;filename=Daily_full_Report" + ".xls");
                }
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Repeater Repeater1 = new Repeater();
                Repeater1.DataSource = ds;
                Repeater1.HeaderTemplate = new MyTemplate1(ListItemType.Header, ds, counter);
                Repeater1.ItemTemplate = new MyTemplate1(ListItemType.Item, ds, counter);
                Repeater1.FooterTemplate = new MyTemplate1(ListItemType.Footer, null, counter);
                Repeater1.DataBind();

                System.IO.StringWriter stringWrite = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
                Repeater1.RenderControl(htmlWrite);

                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(stringWrite.ToString());
                Response.Flush();
                Response.End();
                d.con1.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No Matching Records Found.');", true);
                return;
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            d.con1.Close();
        }
    }
    protected void btn_monthwise_kyc_Click(object sender, EventArgs e)
    {
        string emp_code = "", emp_name = "", id = "";
        int cnt = 0;
        DataTable dt = new DataTable();
        MySqlCommand cmd = new MySqlCommand("select pay_rm_emp_details.id,pay_employee_master.emp_code,pay_employee_master.emp_name from  pay_employee_master inner join pay_rm_emp_details on pay_rm_emp_details.emp_code = pay_employee_master.emp_code where  pay_employee_master.comp_code = '" + Session["COMP_CODE"].ToString() + "' and pay_employee_master.client_code='BJH' and pay_employee_master.JOINING_DATE between str_to_date('01/" + txt_date.Text + "','%d/%m/%Y') and str_to_date('31/" + txt_date.Text + "','%d/%m/%Y') ", d.con);
        MySqlDataAdapter dt_item1 = new MySqlDataAdapter(cmd);
        dt_item1.Fill(dt);

        string clientdir1 = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_zip_dir\\temp_dir");
        string zip_name = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_zip_dir\\temp_dir.zip");

        if (!System.IO.Directory.Exists((System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_zip_dir\\temp_dir"))))
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_zip_dir\\temp_dir"));
        }
        else
        {
            string[] filePaths = Directory.GetFiles(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_zip_dir\\temp_dir"));
            foreach (string filePath in filePaths)
                File.Delete(filePath);
        }
        try
        {

            foreach (DataRow r in dt.Rows)
            {
                id = r[0].ToString();
                emp_code = r[1].ToString();
                emp_name = r[2].ToString();


                string clientdir = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\" + emp_code + "_" + emp_name + "_dir");
                string zip_file = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\temp_zip_dir\\temp_dir\\" + emp_code + "_" + emp_name + "_zip.zip");

                try
                {
                    //check if dir exists
                    bool exists = System.IO.Directory.Exists(clientdir);

                    if (exists)
                    {
                        var dir = new DirectoryInfo(clientdir);
                        dir.Delete(true);
                    }
                    System.IO.Directory.CreateDirectory(clientdir);

                    MySqlCommand cmd1 = new MySqlCommand("SELECT original_photo as 'Photo',original_adhar_card as Adhar_Card,EMP_ADHAR_PAN as 'Pan_Card',bank_passbook as 'Bank_Passbook',offer_letter, other1, other2, other3, other4, document_file_1,document_file_2,document_file_3, admin_upload FROM pay_rm_emp_details WHERE id='" + id + "' ", d1.con);
                    d1.con.Open();
                    MySqlDataReader dr = cmd1.ExecuteReader();
                    if (dr.Read())
                    {
                        for (int i = 0; i <= 12; i++)
                        {
                            if (dr.GetValue(i).ToString().Length > 2)
                            {
                                if (File.Exists(Server.MapPath("~\\EMP_Images\\" + dr.GetValue(i).ToString())))
                                {
                                    cnt = 1;
                                    string extension = Path.GetExtension(Server.MapPath("~\\EMP_Images\\" + dr.GetValue(i).ToString()));
                                    File.Copy(Server.MapPath("~\\EMP_Images\\" + dr.GetValue(i).ToString()), clientdir + "\\" + dr.GetName(i).ToString() + extension, true);
                                }

                            }
                        }
                    }
                    d1.con.Close();

                    ////zip file if exits delete
                    //if (System.IO.File.Exists(zip_file))
                    //{
                    //    File.Delete(zip_file);
                    //}

                    if (cnt == 1)
                    {
                        ZipFile.CreateFromDirectory(clientdir, zip_file);
                        //Response.Clear();
                        //Response.ContentType = "Application/octet-stream";
                        //Response.AppendHeader("Content-Disposition", "attachment; filename= " + emp_code + "_" + emp_name + "_zip.zip");
                        //Response.TransmitFile(zip_file);
                        //Response.End();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No files to download');", true);
                    }
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                    var dir = new DirectoryInfo(clientdir);
                    dir.Delete(true);
                }
            }
            //zip file if exits delete
            if (System.IO.File.Exists(zip_name))
            {
                File.Delete(zip_name);
            }

            if (cnt == 1)
            {
                ZipFile.CreateFromDirectory(clientdir1, zip_name);
                Response.Clear();
                Response.ContentType = "Application/octet-stream";
                Response.AppendHeader("Content-Disposition", "attachment; filename=All_Employee_KYC_" + txt_date.Text + ".zip");
                Response.TransmitFile(zip_name);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No files to download');", true);
            }
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
            var dir = new DirectoryInfo(clientdir1);
            dir.Delete(true);
        }
    }
}