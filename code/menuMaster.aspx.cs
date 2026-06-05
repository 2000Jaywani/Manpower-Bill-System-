using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System;
using System.Web.UI;
using System.Web;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Threading;
using System.Net.Mail;
using System.Collections.Generic;
using System.Globalization;
using System.Collections;
using System.Text.RegularExpressions;
using System.Windows.Forms;



public partial class menuMaster : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();


    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["comp_code"] == null || Session["comp_code"].ToString() == "")
        {
            Response.Redirect("Login_Page.aspx");
        }
        if (!IsPostBack)
        {

            parent_list();
            menu_bind();
        }


    }


    protected void parent_list()
    {

        System.Data.DataTable dt_item = new System.Data.DataTable();

        MySqlDataAdapter cmd1 = new MySqlDataAdapter("Select Id,Menu_name from menus where parent is  null order by Menu_name", d.con);
       // MySqlCommand menu = new MySqlCommand("Select menus.Id,Menu_name,click_evt,onclick_Button,parent from menus inner join pay_role_master on menus.Id = pay_role_master.menu_id where pay_role_master.role_name = '" + Session["ROLE"].ToString() + "' and pay_role_master.permissions != 'I' and menus.Id!='0' AND comp_code='" + Session["comp_code"].ToString() + "' and (click_evt is not null || parent is null || description is null)", d.con1);
        d1.con.Open();
        try
        {
            cmd1.Fill(dt_item);
            if (dt_item.Rows.Count > 0)
            {
                ddl_ParentName.DataSource = dt_item;
                ddl_ParentName.DataTextField = dt_item.Columns[1].ToString();
                ddl_ParentName.DataValueField = dt_item.Columns[0].ToString();
                ddl_ParentName.DataBind();
            }
            dt_item.Dispose();

            d1.con.Close();
            ddl_ParentName.Items.Insert(0, new ListItem("Select"," "));
            
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }
    }


    protected void btn_Save_Click(object sender, System.EventArgs e)
    {

       // d1.con.Open();
       // MySqlCommand check_menu_Name = new MySqlCommand("SELECT COUNT(*) FROM [menus] WHERE ([Menu_name] = @Menu_name)", d.con);
       // check_menu_Name.Parameters.AddWithValue("@Menu_name", menuname.Text);
       //// int MenuExist = check_menu_Name.ExecuteReader();
       // MySqlDataReader reader = check_menu_Name.ExecuteReader();

       // if (reader.HasRows)
       // {
       //     ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Menu Name Already Exists... !!!');", true);
       // }
       // else
       // {
       //     ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record Saved SucessFully... !!!');", true);
       // }

       // //String.IsNullOrWhiteSpace(pagename.Text);
       // string textExt = System.IO.Path.GetExtension(pagename.Text);
       // var str = ".aspx";


        MySqlCommand cmd = new MySqlCommand("select * from menus where Menu_name = '" + menuname.Text + "'", d.con);
        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        DataSet ds1 = new DataSet();
        da.Fill(ds1);
        int i = ds1.Tables[0].Rows.Count;
        if (i > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Menu Name Already Exists... !!!');", true);
        }
        else
        {

            Regex regex = new Regex(@".aspx");
            Match match = regex.Match(pagename.Text);

            if (!match.Success)
            {
                //   MessageBox.Show("please Enter page name in .aspx");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Please Enter Page Name in .aspx... !!!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Added Successfully... !!!');", true);



                //if (containsAnyLetter==true)
                //{


                String result = Regex.Replace(pagename.Text, "[ \t\r\n]+$", "");
                pagename.Text = Regex.Replace(pagename.Text, " ", "");
                pagename.Text = pagename.Text.Replace(" ", "");
                result.Replace("+ pagename.Text + ", string.Empty);
                //string pagename  = ' "+pagename.text+"' ;
                //string pagename1 =' " +pagename.Text+"' ;
                //string trimmed = pagename1.Trimstart();
                string parent = null;
                if (ddl_ParentName.SelectedValue == "0")
                {
                    parent = null;
                }
                else
                {
                    parent = ddl_ParentName.SelectedValue.ToString();
                }
                // string sbuqry="select MAX(sequence)+1 from menus where parent="+parent+"";

                string menuid = d.getsinglestring("select MAX(sequence)+1 from menus where parent=" + parent + "");

                int menu_l = d.operation("insert into menus(Menu_name,parent,click_evt,Description,sequence)VALUES('" + menuname.Text + "','" + ddl_ParentName.SelectedValue + "','" + pagename.Text.Trim() + "','" + menuname.Text + "'  ,'" + menuid + "')");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Added Successfully... !!!')", true);

                if (menu_l > 0)
                {
                    ddl_ParentName.SelectedIndex = 0;
                    pagename.Text = "";
                    menuname.Text = "";

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Record  Added Successfully... !!!')", true);
                }
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert(' Please Enter file name in .aspx... !!!');", true);

                //}

                Response.Redirect("menuMaster.aspx");
                //}
            }
        }
    }


    public void menu_bind()
    {
            try
        {

            
            gv_menus.DataSource = null;
            gv_menus.DataBind();
            d.con.Open();
            //MySqlDataAdapter adp_grid = new MySqlDataAdapter(" select id, case when status = '0' then 'Waiting For Approval' when status = '1' then 'Self Approved' when status ='2' then 'Approved By HOD' when status ='3' then 'Approved By Authorised Signatory' when status ='4' then 'Paid' when status ='4' then 'Paid' when status ='5' then 'Rejected By HOD' when status='6' then 'Rejected By Authorised Signatory' end as 'status', cash_rs,receiver_name,debited_to,DATE_FORMAT(request_date, '%d/%m/%Y') AS 'request_date',narration,soft_copy_file,Rejection_Reason,status from pay_cash_voucher where comp_code= '" + Session["comp_code"].ToString() + "'" AND status in "(0,1,2,3,4,5,6)", d.con);
            MySqlDataAdapter adp_grid = new MySqlDataAdapter("select Menu_name,parent,click_evt,Description,sequence from menus", d.con);
            DataSet ds = new DataSet();
            adp_grid.Fill(ds);
            gv_menus.DataSource = ds;
            gv_menus.DataBind();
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

protected void gv_menus_PreRender(object sender, System.EventArgs e)
    {
        try
        {
            gv_menus.UseAccessibleHeader = false;
            gv_menus.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        catch { }
    }
    protected void gv_menus_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        for (int i = 0; i < e.Row.Cells.Count; i++)
        {
            if (e.Row.Cells[i].Text == "&nbsp;")
            {
                e.Row.Cells[i].Text = "";
            }
        }
    }
    protected void pagename_TextChanged(object sender, System.EventArgs e)
    {
        //{
        //    TextBox tb = sender as TextBox;
        //    if (tb != null)
        //    {
        //        pagename.Enabled = !string.IsNullOrWhiteSpace(tb.Text);
        //    }
        //}
    }
}



