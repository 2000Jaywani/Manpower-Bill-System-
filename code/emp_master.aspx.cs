using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using System.Net.Mail;
using System.Configuration;
using CrystalDecisions.Shared;
using System.Text;
using System.Security.Cryptography;

public partial class emp_master : System.Web.UI.Page
{
    DAL d = new DAL();
    DAL d1 = new DAL();
    DAL d2 = new DAL();
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {   //commented by chaitali
            //panel2.Visible = false;
            //panel3.Visible = false;
            //panel4.Visible = false;
            //panel5.Visible = false;
            //panel6.Visible = false;
            //panel7.Visible = false;
            //panel8.Visible = false;
            ViewState["designation"] = "";
            panel_adhar_card.Visible = false;
            string Action = Request.QueryString["A"];
            
            if (Action == "" || Action == null)
            {
                Reject.Visible = true;
                div_reject.Visible = true;
                Reject.Text = "Oops !!! Something Went Wrong. Please close the page.";
                hide_all();
                return;
            }
            else
            {
                designation.Visible = false;
                if (Action.Contains("IHMS"))
                {
                    Accept.Visible = true;
                    div_accept.Visible = true;
                    Accept.Text = "Welcome IH&MS";
                    btn_save_as_drift.Visible = false;
                    designation.Visible = true;
                }
                else if (d.getsinglestring("select send_email_flag from pay_rm_emp_details where id ='" + Action + "'") == "0")
                {
                    Accept.Visible = true;
                    div_accept.Visible = true;
                    Accept.Text = "Welcome " + (d.getsinglestring("select emp_name from pay_rm_emp_details where id ='" + Action + "'")).ToUpper();
                    btn_save_as_drift.Visible = false;
                }
                else if (d.getsinglestring("select send_email_flag from pay_rm_emp_details where id ='" + Action + "'") == "1")
                {
                    Accept.Visible = true;
                    div_accept.Visible = true;
                    Accept.Text = "Welcome " + (d.getsinglestring("select emp_name from pay_rm_emp_details where id ='" + Action + "'")).ToUpper();
                }
                else if (d.getsinglestring("select send_email_flag from pay_rm_emp_details where id ='" + Action + "'") == "4")
                {
                    string type = Request.QueryString["B"];
                    if (type == "Accept")
                    {
                        Accept.Visible = true;
                        div_accept.Visible = true;
                        hide_all();
                        string emp_name = "", email_id = "", designation1 = "";
                        //chaitali change for full name
                        MySqlCommand cmd_item1 = new MySqlCommand("select CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',email_id,designation from pay_rm_emp_details where id= " + Action, d1.con);
                        d1.con.Open();
                        try
                        {
                            MySqlDataReader dr_item1 = cmd_item1.ExecuteReader();
                            while (dr_item1.Read())
                            {
                                emp_name = dr_item1[0].ToString();
                                email_id = dr_item1[1].ToString();
                                designation1 = dr_item1[2].ToString();
                                Accept.Text = emp_name.ToUpper() + " have successfully Accepted the offer.";
                            }
                            dr_item1.Close();
                            d1.con.Close();
                        }
                        catch (Exception ex) { throw ex; }
                        finally
                        {
                            d1.con.Close();
                        }

                        if (email_id != "" && designation1 != "")
                        {
                            SendHtmlappointletterEmail(Action, emp_name, email_id, designation1, "");
                            d.operation("update pay_rm_emp_details set send_email_flag ='14', last_updated=now(),appo_letter_sent_datetime=now() where id=" + Action);
                        }
                        return;
                    }
                    else if (type == "Reject")
                    {
                        Reject.Visible = true;
                        div_reject.Visible = true;
                        Reject.Text = (d.getsinglestring("update pay_rm_emp_details set send_email_flag=6, last_updated = now(),Offer_Letter_Rejected_datetime=now() where send_email_flag=4 and id ='" + Action + "'; select emp_name from pay_rm_emp_details where id ='" + Action + "'")).ToUpper() + " have Rejected the offfer.";
                        hide_all();
                        return;
                    }
                }
                else if (d.getsinglestring("select send_email_flag from pay_rm_emp_details where id ='" + Action + "'") == "14")
                {
                    string type = Request.QueryString["B"];
                    if (type == "Accept")
                    {
                        Accept.Visible = true;
                        div_accept.Visible = true;
                        Accept.Text = (d.getsinglestring("update pay_rm_emp_details set send_email_flag=12, last_updated = now(),appo_letter_accepted_datetime=now() where send_email_flag=14 and id ='" + Action + "'; select emp_name from pay_rm_emp_details where id ='" + Action + "'")).ToUpper() + " have successfully Accepted the Appointment.";
                        hide_all();
                        // SendHtmlFormattedEmail(Action);
                        lnk_movte_emp_Click(Action);
                        return;
                    }
                    else if (type == "Reject")
                    {
                        Reject.Visible = true;
                        div_reject.Visible = true;
                        Reject.Text = (d.getsinglestring("update pay_rm_emp_details set send_email_flag=13, last_updated = now(),appo_letter_rejected_datetime=now() where send_email_flag=14 and id ='" + Action + "'; select emp_name from pay_rm_emp_details where id ='" + Action + "'")).ToUpper() + " have Rejected the offfer.";
                        hide_all();
                        return;
                    }
                }
                else if (d.getsinglestring("select send_email_flag from pay_rm_emp_details where id ='" + Action + "'") == "3")
                {
                    if (Request.QueryString["C"].ToString() == "ZM")
                    {
                        btn_save_as_drift.Visible = false;
                        btn_update.Visible = false;
                        Accept.Visible = true;
                        div_accept.Visible = true;
                        Accept.Text = "Welcome " + (d.getsinglestring("select emp_name from pay_rm_emp_details where id ='" + Action + "'")).ToUpper();
                    }
                }
                else if (d.getsinglestring("select send_email_flag from pay_rm_emp_details where id ='" + Action + "'") == "9")
                {
                        btn_save_as_drift.Visible = false;
                        btn_update.Visible = true;
                        Accept.Visible = true;
                        div_accept.Visible = true;
                        Accept.Text = "Welcome " + (d.getsinglestring("select emp_name from pay_rm_emp_details where id ='" + Action + "'")).ToUpper();
                }
                else 
                {
                    Reject.Visible = true;
                    div_reject.Visible = true;
                    Reject.Text = "Your Application is Under Review, IHMS Team will Contact you.";
                    text_clear();
                    hide_all();
                    return;
                }
            }
            load_data(Action.Replace("IHMS",""));
            ViewState["type_req"] = Action;
            state_name();
            images_ex();
        }
        panel_adhar_card.Visible = false;
        first_upload.Visible=false;
        second_upload.Visible=false;
        third_upload.Visible = false;

        // btn_update.Visible = false;

        
    }

    private void hide_all()
    {
        panel2.Visible = false;
        panel3.Visible = false;
        panel4.Visible = false;
        panel5.Visible = false;
        panel6.Visible = false;
        panel7.Visible = false;
        panel8.Visible = false;
        btn_update.Visible = false;
    }


    protected void btn_search_Click(object sender, EventArgs e)
    {
        string validatedAdharCard = d.getsinglestring("select P_TAX_NUMBER from pay_employee_master where P_TAX_NUMBER='" + txt_search_adhar.Text.ToString() + "'");
        if (validatedAdharCard != "" && validatedAdharCard != null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please contact to this no 12345677 !!!')", true);
            return;
        }
        else
        {
            panel_adhar_card.Visible = false;
            panel2.Visible = true;
            panel3.Visible = true;
            panel4.Visible = true;
            panel5.Visible = true;
            panel6.Visible = true;
            panel7.Visible = true;
            panel8.Visible = true;
            btn_update.Visible = true;
            //txt_ptaxnumber.Text = txt_search_adhar.Text;
        }

    }
    
    protected void btncloselow_Click(object sender, EventArgs e)
    {
        panel_adhar_card.Visible = false;
        panel2.Visible = false;
        panel3.Visible = false;
        panel4.Visible = false;
        panel5.Visible = false;
        panel6.Visible = false;
        panel7.Visible = false;
        panel8.Visible = false;

    }


    protected void text_clear()
    {

        txt_eename.Text = "";
        txt_middle_name.Text = "";
        txt_last_name.Text = "";
        ddl_title.SelectedValue = "Select";
        txt_eefatharname.Text = "";
        ddl_relation.SelectedValue = "Select";
        txt_birthdate.Text = "";
        ddl_gender.SelectedValue = "Select";
        // txt_attendanceid.Text ="";
        txt_email.Text = "";
        state_name();
        txt_presentaddress.SelectedIndex = 0;
        txt_presentpincode.Text = "";
        txt_mobilenumber.Text = "";
        pre_mobileno_1.Text = "";

        txt_ptaxnumber.Text = "";
        txt_pan_new_num.Text = "";
        txt_Nationality.Text = "";
        txt_bankholder.Text = "";
        txt_bankname.Text = "";
        txt_originalbankaccountno.Text = "";
        txt_ifsccode.Text = "";

        txt_nomineename.Text = "";
        txt_pfnomineerelation.SelectedIndex = 0;
        txt_bdate.Text = "";

        txt_qualification_1.Text = "";
        txt_year_of_passing_1.Text = "";
        txt_qualification_2.Text = "";
        txt_year_of_passing_2.Text = "";
        txt_qualification_3.Text = "";
        txt_year_of_passing_3.Text = "";
        txt_date_joining.Text = "";


    }
    protected void load_gv()
    {
        d.con.Open();
        try
        {
            DataSet ds = new DataSet();
            MySqlDataAdapter cmd_item = new MySqlDataAdapter("select id,emp_code,client_name,state_name,unit_code,designation,emp_name,adhar_no from pay_rm_emp_details", d.con);
            cmd_item.Fill(ds);
            //gv_check_emp_detail.DataSource = ds.Tables[0];
            //gv_check_emp_detail.DataBind();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    protected void load_data(string emp_code)
    {

        panel_adhar_card.Visible = false;
        panel2.Visible = true;
        panel3.Visible = true;
        panel4.Visible = true;
        panel5.Visible = true;
        panel6.Visible = true;
        panel7.Visible = true;
        panel8.Visible = true;
        btn_update.Visible = true;
        MySqlCommand cmd_item1 = new MySqlCommand("SELECT client_name,state_name,level,designation,emp_name,father_name,relation,date_of_birth,gender,working_hrs,email_id,city,pin_code,mob_no1,mob_no2,date_format(joining_date,'%d/%m/%Y'),adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,ifsc_code,NFD_IFD,nominee_name,nominee_relation,nominee_birth_date,nominee_address,qualification1,year_of_passing1,qualification2,year_of_passing2,qualification3,year_of_passing3,state_name,present_address,date_format(joining_date,'%d/%m/%Y'),title,middle_name,last_name FROM pay_rm_emp_details where id='" + emp_code + "'", d1.con);
        d1.con.Open();
        try
        {
            MySqlDataReader dr = cmd_item1.ExecuteReader();
            while (dr.Read())
            {
                ViewState["designation"] = dr.GetValue(3).ToString();
                ddl_designation.SelectedValue = dr.GetValue(3).ToString();
                if (ViewState["designation"].ToString().Equals("JSO"))
                {
                    ddl_level.SelectedValue = dr.GetValue(2).ToString();
                }
                txt_eename.Text = dr.GetValue(4).ToString();
                txt_eefatharname.Text = dr.GetValue(5).ToString();
                ddl_relation.SelectedValue = dr.GetValue(6).ToString();
                txt_birthdate.Text = dr.GetValue(7).ToString();
                ddl_gender.SelectedValue = dr.GetValue(8).ToString();

                txt_email.Text = dr.GetValue(10).ToString();
               txt_email.ReadOnly = true;

                txt_presentpincode.Text = dr.GetValue(12).ToString();
                txt_mobilenumber.Text = dr.GetValue(13).ToString();
                pre_mobileno_1.Text = dr.GetValue(14).ToString();
                pre_mobileno_1.ReadOnly = true;
                txt_ptaxnumber.Text = dr.GetValue(16).ToString();
                txt_pan_new_num.Text = dr.GetValue(17).ToString();
                txt_Nationality.Text = dr.GetValue(18).ToString();
                txt_bankholder.Text = dr.GetValue(19).ToString();
                txt_bankname.Text = dr.GetValue(20).ToString();
                txt_originalbankaccountno.Text = dr.GetValue(21).ToString();
                txt_ifsccode.Text = dr.GetValue(22).ToString();

                txt_nomineename.Text = dr.GetValue(24).ToString();
                txt_pfnomineerelation.SelectedValue = dr.GetValue(25).ToString();
                txt_bdate.Text = dr.GetValue(26).ToString();

                txt_qualification_1.Text = dr.GetValue(28).ToString();
                txt_year_of_passing_1.Text = dr.GetValue(29).ToString();
                txt_qualification_2.Text = dr.GetValue(30).ToString();
                txt_year_of_passing_2.Text = dr.GetValue(31).ToString();
                txt_qualification_3.Text = dr.GetValue(32).ToString();
                txt_year_of_passing_3.Text = dr.GetValue(33).ToString();
                state_name();
                //chaitali change for state name
                if (!dr.GetValue(34).ToString().Equals(""))
                {
                    ddl_state.SelectedValue = dr.GetValue(34).ToString();
                    ddl_state_SelectedIndexChanged(null, null);
                }
                else { ddl_state.SelectedIndex = 0; }
                //ddl_state.SelectedValue = dr.GetValue(34).ToString();
                //ddl_state_SelectedIndexChanged(null, null);
                txt_presentaddress.SelectedValue = dr.GetValue(11).ToString();
                txt_presnt_add.Text = dr.GetValue(35).ToString();
                txt_date_joining.Text = dr.GetValue(36).ToString();
                ddl_title.SelectedValue = dr.GetValue(37).ToString();
                txt_middle_name.Text = dr.GetValue(38).ToString();
                txt_last_name.Text = dr.GetValue(39).ToString();
                //chaitaali code end

            }
            load_images(emp_code);
            dr.Close();
            d1.con.Close();
            ddl_designation_SelectedIndexChanged(null, null);
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();

        }

    }

    protected void btn_update_Click(object sender, EventArgs e)
    {
        save_data(1);
    }
    //chaitali change for state
    protected void state_name()
    {
        ddl_state.Items.Clear();
        System.Data.DataTable dt_item_state = new System.Data.DataTable();
      
        MySqlDataAdapter cmd_item_state = new MySqlDataAdapter("select distinct(STATE_NAME) from pay_unit_master ", d.con);
        d.con.Open();
        try
        {
            cmd_item_state.Fill(dt_item_state);
            if (dt_item_state.Rows.Count > 0)
            {
                ddl_state.DataSource = dt_item_state;
                ddl_state.DataTextField = dt_item_state.Columns[0].ToString();
                ddl_state.DataValueField = dt_item_state.Columns[0].ToString();
                ddl_state.DataBind();
            }
            dt_item_state.Dispose();
            d.con.Close();
            ddl_state.Items.Insert(0, new ListItem("Select"));
            
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d.con.Close();
        }
    }
    //chaitali change for to show document
    private void load_images(string l_EMP_CODE)
    {
        if (d.con1.State == ConnectionState.Open)
        {
            d.con1.Close();
            d.con1.Dispose();
            d.con1.ClearPoolAsync(d.con1);
        }
        d.con1.Open();
        try
        {
            MySqlCommand cmd1 = new MySqlCommand("SELECT original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,bank_passbook,offer_letter,other1,other2,other3,other4 FROM pay_rm_emp_details WHERE id='" + l_EMP_CODE + "' ", d.con1);
            MySqlDataReader dr = cmd1.ExecuteReader();
            if (dr.Read())
            {
                //////--------------------------------------EMP_PHOTO-----------------------------------------------------

                if (dr.GetValue(0).ToString() != "")
                {

                    Image21.ImageUrl = "~/EMP_Images/" + dr.GetValue(0).ToString();

                    //var result = dr.GetValue(0).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                    if (dr.GetValue(0).ToString().ToUpper().Contains(".PDF"))
                    {
                        Image21.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    Image21.ImageUrl = "~/Images/placeholder.png";
                }
                // adhar card
                if (dr.GetValue(1).ToString() != "")
                {

                    Image22.ImageUrl = "~/EMP_Images/" + dr.GetValue(1).ToString();

                    //var result = dr.GetValue(1).ToString().Substring(dr.GetValue(1).ToString().Length - 4);
                    if (dr.GetValue(1).ToString().ToUpper().Contains(".PDF"))
                    {
                        Image22.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    Image22.ImageUrl = "~/Images/placeholder.png";
                }
                //pan card
                if (dr.GetValue(2).ToString() != "")
                {

                    ImageButton1.ImageUrl = "~/EMP_Images/" + dr.GetValue(2).ToString();

                    //var result = dr.GetValue(2).ToString().Substring(dr.GetValue(2).ToString().Length - 4);
                    if (dr.GetValue(2).ToString().ToUpper().Contains(".PDF"))
                    {
                        ImageButton1.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    ImageButton1.ImageUrl = "~/Images/placeholder.png";
                }
                //bank pass book
                if (dr.GetValue(3).ToString() != "")
                {

                    Image25.ImageUrl = "~/EMP_Images/" + dr.GetValue(3).ToString();

                    //var result = dr.GetValue(3).ToString().Substring(dr.GetValue(3).ToString().Length - 4);
                    if (dr.GetValue(3).ToString().ToUpper().Contains(".PDF"))
                    {
                        Image25.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    Image25.ImageUrl = "~/Images/placeholder.png";
                }
                // Scanned offer letter
                if (dr.GetValue(4).ToString() != "")
                {

                    ImageButton2.ImageUrl = "~/EMP_Images/" + dr.GetValue(4).ToString();

                    //var result = dr.GetValue(4).ToString().Substring(dr.GetValue(4).ToString().Length - 4);
                    if (dr.GetValue(4).ToString().ToUpper().Contains(".PDF"))
                    {
                        ImageButton2.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    ImageButton2.ImageUrl = "~/Images/placeholder.png";
                }

                //other1

                if (dr.GetValue(6).ToString() != "")
                {

                    Img_other1.ImageUrl = "~/EMP_Images/" + dr.GetValue(6).ToString();

                    //var result = dr.GetValue(4).ToString().Substring(dr.GetValue(4).ToString().Length - 4);
                    if (dr.GetValue(6).ToString().ToUpper().Contains(".PDF"))
                    {
                        Img_other1.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    Img_other1.ImageUrl = "~/Images/placeholder.png";
                }



                //other2

                if (dr.GetValue(7).ToString() != "")
                {

                    Image_other2.ImageUrl = "~/EMP_Images/" + dr.GetValue(7).ToString();

                    //var result = dr.GetValue(4).ToString().Substring(dr.GetValue(4).ToString().Length - 4);
                    if (dr.GetValue(7).ToString().ToUpper().Contains(".PDF"))
                    {
                        Image_other2.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    Image_other2.ImageUrl = "~/Images/placeholder.png";
                }


                //other3

                if (dr.GetValue(8).ToString() != "")
                {

                    Image_other3.ImageUrl = "~/EMP_Images/" + dr.GetValue(8).ToString();

                    //var result = dr.GetValue(4).ToString().Substring(dr.GetValue(4).ToString().Length - 4);
                    if (dr.GetValue(8).ToString().ToUpper().Contains(".PDF"))
                    {
                        Image_other3.ImageUrl = "~/Images/p8df_format.jpg";

                    }
                }
                else
                {
                    Image_other3.ImageUrl = "~/Images/placeholder.png";
                }



                //other4

                if (dr.GetValue(9).ToString() != "")
                {

                    Image_other4.ImageUrl = "~/EMP_Images/" + dr.GetValue(9).ToString();

                    //var result = dr.GetValue(4).ToString().Substring(dr.GetValue(4).ToString().Length - 4);
                    if (dr.GetValue(9).ToString().ToUpper().Contains(".PDF"))
                    {
                        Image_other4.ImageUrl = "~/Images/pdf_format.jpg";

                    }
                }
                else
                {
                    Image_other4.ImageUrl = "~/Images/placeholder.png";
                }




            }
            dr.Close();
            cmd1.Dispose();
            d.con1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }
    }


    protected void ddl_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        txt_presentaddress.Items.Clear();
        MySqlCommand cmd_item1 = new MySqlCommand("SELECT city from pay_state_master where state_name='" + ddl_state.SelectedItem.ToString() + "' order by city", d2.con);
        d2.con.Open();
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CallMyFunction", "unblock()", true);
            MySqlDataReader dr_item1 = cmd_item1.ExecuteReader();
            while (dr_item1.Read())
            {
                txt_presentaddress.Items.Add(dr_item1[0].ToString());
            }
            dr_item1.Close();
            d2.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d2.con.Close();
            txt_presentaddress.Items.Insert(0, new ListItem("Select", "Select"));
            
        }
    
    }


    protected void btn_SaveAsdraft_Click(object sender, EventArgs e)
    {
        save_data(2);
    }

    private void save_data(int i)
    {
        string paramIl = HttpUtility.ParseQueryString(this.ClientQueryString).Get("A").Replace("IHMS", "");
        int number = 0;
        if (!paramIl.Equals("")) { number = int.Parse(paramIl); }

        string rmEmployeeDocumentFolder = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/EMP_Images/"));
        if (!Directory.Exists(rmEmployeeDocumentFolder))
        {
            Directory.CreateDirectory(rmEmployeeDocumentFolder);
        }

        if (originalphoto.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(originalphoto.FileName);
            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".jpeg")
            {

                string fileName = Path.GetFileName(originalphoto.PostedFile.FileName);
                originalphoto.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_01" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);

                d.operation("UPDATE pay_rm_emp_details SET original_photo = '" + number + "_01" + fileExt + "' where id =" + number);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG,PNG Photo !!!')", true);
                return;
            }

        }
        else
        {
            if (d.getsinglestring("select original_photo from pay_rm_emp_details where id =" + number).Equals("") && i == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please upload Original Photo !!!')", true);
                //  originalphoto.Focus();
                return;
            }

        }
        if (original_adharcard_upload.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(original_adharcard_upload.FileName);
            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
            {
                string fileName = Path.GetFileName(original_adharcard_upload.PostedFile.FileName);

                original_adharcard_upload.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_02" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);

                d.operation("UPDATE pay_rm_emp_details SET original_adhar_card = '" + number + "_02" + fileExt + "' where id =" + number);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
            }

        }
        else
        {
            if (d.getsinglestring("select original_adhar_card from pay_rm_emp_details where id =" + number).Equals("") && i == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please upload Original Aadhar Card !!!')", true);
                // original_adharcard_upload.Focus();
                return;
            }

        }
        if (adhar_pan_upload.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(adhar_pan_upload.FileName);

            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
            {

                string fileName = Path.GetFileName(adhar_pan_upload.PostedFile.FileName);

                adhar_pan_upload.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_03" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);

                d.operation("UPDATE pay_rm_emp_details SET EMP_ADHAR_PAN = '" + number + "_03" + fileExt + "' where id = " + number);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
            }

        }
        else
        {
            if (d.getsinglestring("select EMP_ADHAR_PAN from pay_rm_emp_details where id =" + number).Equals("") && i == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please upload Original Pan Card !!!')", true);
                //adhar_pan_upload.Focus();
                return;
            }

        }
        if (bank_passbook.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(bank_passbook.FileName);
            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg " || fileExt.ToLower() == ".msg")
            {

                string fileName = Path.GetFileName(bank_passbook.PostedFile.FileName);
                bank_passbook.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_04" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);
                d.operation("UPDATE pay_rm_emp_details SET bank_passbook = '" + number + "_04" + fileExt + "' where id = " + number);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
            }

        }
        else
        {
            if (d.getsinglestring("select bank_passbook from pay_rm_emp_details where id =" + number).Equals("") && i == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please upload Original Bank Passbook !!!')", true);
                // bank_passbook.Focus();
                return;
            }

        }

        // komal code 13-05-2021

        if (other_1.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(other_1.FileName);
            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
            {

                string fileName = Path.GetFileName(other_1.PostedFile.FileName);
                other_1.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_05" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);
                d.operation("UPDATE pay_rm_emp_details SET other1 = '" + number + "_05" + fileExt + "' where id = " + number);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
            }

        }
        else
        {
            if (d.getsinglestring("select other1 from pay_rm_emp_details where id =" + number).Equals("") && i == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please upload Other1 document !!!')", true);
                // bank_passbook.Focus();
                return;
            }

        }

        // other2 
        if (other_2.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(other_2.FileName);
            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
            {

                string fileName = Path.GetFileName(other_2.PostedFile.FileName);
                other_2.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_06" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);
                d.operation("UPDATE pay_rm_emp_details SET other2 = '" + number + "_06" + fileExt + "' where id = " + number);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
            }

        }

        // other3
        if (other_3.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(other_3.FileName);
            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
            {

                string fileName = Path.GetFileName(other_3.PostedFile.FileName);
                other_3.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_07" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);
                d.operation("UPDATE pay_rm_emp_details SET other3 = '" + number + "_07" + fileExt + "' where id = " + number);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
            }

        }



        // other4
        if (other_4.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(other_4.FileName);
            if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
            {

                string fileName = Path.GetFileName(other_4.PostedFile.FileName);
                other_4.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_08" + fileExt, true);
                File.Delete(rmEmployeeDocumentFolder + fileName);
                d.operation("UPDATE pay_rm_emp_details SET other4 = '" + number + "_08" + fileExt + "' where id = " + number);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
            }

        }



            // document_file
            if (document1_file.HasFile)
            {
                string fileExt = System.IO.Path.GetExtension(document1_file.FileName);
                if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
                {

                    string fileName = Path.GetFileName(document1_file.PostedFile.FileName);
                    document1_file.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                    File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_09" + fileExt, true);
                    File.Delete(rmEmployeeDocumentFolder + fileName);
                    d.operation("UPDATE pay_rm_emp_details SET document_file_1 = '" + number + "_09" + fileExt + "' where id = " + number);

                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
                }

            }

            if (document2_file.HasFile)
            {
                string fileExt = System.IO.Path.GetExtension(document1_file.FileName);
                if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
                {

                    string fileName = Path.GetFileName(document1_file.PostedFile.FileName);
                    document1_file.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                    File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_10" + fileExt, true);
                    File.Delete(rmEmployeeDocumentFolder + fileName);
                    d.operation("UPDATE pay_rm_emp_details SET document_file_2 = '" + number + "_10" + fileExt + "' where id = " + number);

                }
                else
                {
                   // ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
                }

            }

            if (document3_file.HasFile)
            {
                string fileExt = System.IO.Path.GetExtension(document1_file.FileName);
                if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg" || fileExt.ToLower() == ".msg")
                {

                    string fileName = Path.GetFileName(document1_file.PostedFile.FileName);
                    document1_file.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
                    File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_11" + fileExt, true);
                    File.Delete(rmEmployeeDocumentFolder + fileName);
                    d.operation("UPDATE pay_rm_emp_details SET document_file_3 = '" + number + "_11" + fileExt + "' where id = " + number);

                }
                else
                {
                   // ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG, PDF and PNG Images !!!')", true);
                }

            }




            //if (FileUpload1.HasFile)
            //{
            //    string fileExt = System.IO.Path.GetExtension(FileUpload1.FileName);
            //    if (fileExt.ToLower() == ".jpg" || fileExt.ToLower() == ".png" || fileExt.ToLower() == ".pdf" || fileExt.ToLower() == ".jpeg")
            //    {

            //        string fileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
            //        FileUpload1.PostedFile.SaveAs(rmEmployeeDocumentFolder + fileName);
            //        File.Copy(rmEmployeeDocumentFolder + fileName, rmEmployeeDocumentFolder + number + "_05" + fileExt, true);
            //        File.Delete(rmEmployeeDocumentFolder + fileName);
            //        d.operation("UPDATE pay_rm_emp_details SET offer_letter = '" + number + "_05" + fileExt + "' where id = " + number);

            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Please select only JPG. PDF and PNG Images !!!')", true);
            //    }

            //}

            if (!d.getsinglestring("select P_TAX_NUMBER from pay_employee_master where left_date is null and P_TAX_NUMBER = '" + txt_ptaxnumber.Text + "'").Equals(""))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Aadhar number already present !!!')", true);
                //txt_ptaxnumber.Focus();
                return;
            }

            if (!d.getsinglestring("select emp_new_pan_no from pay_employee_master where left_date is null and emp_new_pan_no = '" + txt_pan_new_num.Text + "'").Equals(""))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "javascript:alert('Pan number already present !!!')", true);
                //txt_pan_new_num.Focus();
                return;
            }


            int result = 0;
            if (i == 1)
            {
                result = d.operation("update pay_rm_emp_details set emp_name='" + txt_eename.Text + "',father_name='" + txt_eefatharname.Text + "',relation='" + ddl_relation.SelectedValue + "',date_of_birth='" + txt_birthdate.Text + "',gender='" + ddl_gender.SelectedValue + "', state_name = '" + ddl_state.SelectedValue + "',present_address='" + txt_presnt_add.Text + "',pin_code='" + txt_presentpincode.Text + "',mob_no1=" + (txt_mobilenumber.Text == "" ? "0" : txt_mobilenumber.Text) + ",adhar_no='" + txt_ptaxnumber.Text + "',pan_number='" + txt_pan_new_num.Text + "',nationality='" + txt_Nationality.Text + "',bank_holder_name='" + txt_bankholder.Text + "',bank_name='" + txt_bankname.Text + "',bank_ac_no='" + txt_originalbankaccountno.Text + "',ifsc_code='" + txt_ifsccode.Text + "',nominee_name='" + txt_nomineename.Text + "',nominee_relation='" + txt_pfnomineerelation.SelectedValue + "',nominee_birth_date='" + txt_bdate.Text + "',qualification1='" + txt_qualification_1.Text + "',year_of_passing1='" + txt_year_of_passing_1.Text + "',qualification2='" + txt_qualification_2.Text + "',year_of_passing2='" + txt_year_of_passing_2.Text + "',qualification3='" + txt_qualification_3.Text + "',year_of_passing3='" + txt_year_of_passing_3.Text + "',joining_date= str_to_date('" + txt_date_joining.Text + "','%d/%m/%Y'), city = '" + txt_presentaddress.SelectedValue + "', send_email_flag='2', last_updated = now(),emp_data_datetime=now() ,title='" + ddl_title.SelectedValue + "',middle_name='" + txt_middle_name.Text + "',last_name='" + txt_last_name.Text + "'   where id='" + number + "'");
            }
            else if (i == 2)
            {
                result = d.operation("update pay_rm_emp_details set emp_name='" + txt_eename.Text + "',father_name='" + txt_eefatharname.Text + "',relation='" + ddl_relation.SelectedValue + "',date_of_birth='" + txt_birthdate.Text + "',gender='" + ddl_gender.SelectedValue + "', state_name = '" + ddl_state.SelectedValue + "',present_address='" + txt_presnt_add.Text + "',pin_code='" + txt_presentpincode.Text + "',mob_no1=" + (txt_mobilenumber.Text == "" ? "0" : txt_mobilenumber.Text) + ",adhar_no='" + txt_ptaxnumber.Text + "',pan_number='" + txt_pan_new_num.Text + "',nationality='" + txt_Nationality.Text + "',bank_holder_name='" + txt_bankholder.Text + "',bank_name='" + txt_bankname.Text + "',bank_ac_no='" + txt_originalbankaccountno.Text + "',ifsc_code='" + txt_ifsccode.Text + "',nominee_name='" + txt_nomineename.Text + "',nominee_relation='" + txt_pfnomineerelation.SelectedValue + "',nominee_birth_date='" + txt_bdate.Text + "',qualification1='" + txt_qualification_1.Text + "',year_of_passing1='" + txt_year_of_passing_1.Text + "',qualification2='" + txt_qualification_2.Text + "',year_of_passing2='" + txt_year_of_passing_2.Text + "',qualification3='" + txt_qualification_3.Text + "',year_of_passing3='" + txt_year_of_passing_3.Text + "',joining_date= str_to_date('" + txt_date_joining.Text + "','%d/%m/%Y'), city = '" + txt_presentaddress.SelectedValue + "',title='" + ddl_title.SelectedValue + "',middle_name='" + txt_middle_name.Text + "',last_name='" + txt_last_name.Text + "'   where id='" + number + "'");
            }

            if (Request.QueryString["A"].ToString().Contains("IHMS") && (!(d.getsinglestring("select designation from pay_rm_emp_details  where id='" + number + "'")).Equals(ddl_designation.SelectedValue)))
            {
                d.operation("update pay_rm_emp_details set send_email_flag='2', last_updated = now(), designation = '" + ddl_designation.SelectedValue + "', level='" + (ddl_designation.SelectedValue == "JSO" ? ddl_level.SelectedValue : "") + "',emp_data_datetime=now() where id='" + number + "'");
            }

            if (result > 0)
            {
                Accept.Visible = true;
                div_accept.Visible = true;
                if (i == 1)
                {
                    Accept.Text = "Employee Details Send Successfully ";
                }
                else if (i == 2)
                {
                    Accept.Text = "Employee Data Saved to Draft Successfully ";
                }

            text_clear();
            btncloselow_Click(null, null);
        }


    }

    protected void downloadfile(string filename)
    {
        try
        {
            string path2 = Server.MapPath("~\\EMP_Images\\" + filename);

            bool code = File.Exists(path2);
            if (code == true)
            {
                Response.Clear();
                Response.ContentType = "Application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(path2));

                Response.TransmitFile("~\\EMP_Images\\" + filename);
                Response.WriteFile(path2);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.End();
                Response.Close();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File not Found!!.');", true);
            }

        }
        catch (Exception ex) { throw ex; }


    }


    protected void image21_click_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS","");
        string image21 = d.getsinglestring("select original_photo from pay_rm_emp_details where id='"+Action+"'");

        downloadfile(image21);
        
    }
    protected void link_image22_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS", "");
        string image22 = d.getsinglestring("select original_adhar_card from pay_rm_emp_details where id='" + Action + "'");

        downloadfile(image22);
    }
    protected void link_imagebutton_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS", "");
        string image23 = d.getsinglestring("select EMP_ADHAR_PAN from pay_rm_emp_details where id='" + Action + "'");

        downloadfile(image23);
    }
    protected void link_bank_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS", "");
        string image24 = d.getsinglestring("select bank_passbook from pay_rm_emp_details where id='" + Action + "'");

        downloadfile(image24);
    }


    protected void  images_ex()
    {
        
        string Action = Request.QueryString["A"].Replace("IHMS","");
        image21_click.Visible = false;
        link_image22.Visible = false;
        link_imagebutton.Visible = false;
        link_bank.Visible = false;
        link_other1.Visible = false;
        link_other2.Visible = false;
        link_other3.Visible = false;
        link_other4.Visible = false;
        d.con.Open();
        MySqlCommand cmd1 = new MySqlCommand("SELECT original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,other1,other2,other3,other4 from pay_rm_emp_details where id = '" + Action + "'", d.con);
        MySqlDataReader dr = cmd1.ExecuteReader();
        if (dr.Read())
        {
            //////--------------------------------------EMP_PHOTO-----------------------------------------------------

                if (dr.GetValue(0).ToString() != "")
                {

                // var result1 = dr.GetValue(0).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(0).ToString().ToUpper().Contains(".PDF"))
                {
                    image21_click.Visible = true;
                }
            }
            if (dr.GetValue(1).ToString() != "")
            {

                // var result1 = dr.GetValue(1).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(1).ToString().ToUpper().Contains(".PDF"))
                {
                    link_image22.Visible = true;

                }
            }
            if (dr.GetValue(2).ToString() != "")
            {

                //var result1 = dr.GetValue(2).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(2).ToString().ToUpper().Contains(".PDF"))
                {
                    link_imagebutton.Visible = true;

                    }
                }
                if (dr.GetValue(3).ToString() != "")
                {

                // var result1 = dr.GetValue(3).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(3).ToString().ToUpper().Contains(".PDF"))
                {
                    link_bank.Visible = true;

                    }
                }
                
               if (dr.GetValue(4).ToString() != "")
            {

                // var result1 = dr.GetValue(3).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(4).ToString().ToUpper().Contains(".PDF"))
                {
                    link_other1.Visible = true;

                }
            }
            if (dr.GetValue(5).ToString() != "")
            {

                // var result1 = dr.GetValue(3).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(5).ToString().ToUpper().Contains(".PDF"))
                {
                    link_other2.Visible = true;

                }
            }
            if (dr.GetValue(6).ToString() != "")
            {

                // var result1 = dr.GetValue(3).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(4).ToString().ToUpper().Contains(".PDF"))
                {
                    link_other3.Visible = true;

                }
            }
            if (dr.GetValue(7).ToString() != "")
            {

                // var result1 = dr.GetValue(3).ToString().Substring(dr.GetValue(0).ToString().Length - 4);
                if (dr.GetValue(7).ToString().ToUpper().Contains(".PDF"))
                {
                    link_other4.Visible = true;

                }
            }

            }
    }
    protected void ddl_designation_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_designation.SelectedValue == "JSO")
        {
            level_ddl.Visible = true;
        }
        else
        {
            level_ddl.Visible = false;
        }
    }


    // add uploaded komal 13-05-2021
    protected void link_other1_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS", "");
        string other_1 = d.getsinglestring("select other1 from pay_rm_emp_details where id='" + Action + "'");

        downloadfile(other_1);
    }
    protected void link_other2_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS", "");
        string other_2 = d.getsinglestring("select other2 from pay_rm_emp_details where id='" + Action + "'");

        downloadfile(other_2);
    }
    protected void link_other3_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS", "");
        string other_3 = d.getsinglestring("select other3 from pay_rm_emp_details where id='" + Action + "'");

        downloadfile(other_3);
    }
    protected void link_other4_Click(object sender, EventArgs e)
    {
        string Action = Request.QueryString["A"].Replace("IHMS", "");
        string other_4 = d.getsinglestring("select other4 from pay_rm_emp_details where id='" + Action + "'");

        downloadfile(other_4);

    }

    public void SendHtmlappointletterEmail(string id, string empName, string empEmailId, string empDesignation, string link_expire_date)
    {
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='C01' and client_code='BJH'", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mail Id and Password in Client Master.');", true);
                return;
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }

        try
        {

            crystalReport.Load(Server.MapPath("~/AppoimentLetter_new_" + empDesignation + ".rpt"));
            string header = null;
            string footer = null;
            header = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
            footer = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
            crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
            crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";

            string query = "SELECT pay_rm_emp_details.level as comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow, pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', ifnull((SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state), 0) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //string query = "SELECT pay_rm_emp_details.comp_code, EMP_NAME, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS as address, Designation as grade_code, pay_rm_emp_details.salary_amount as SALARY_PER_MONTH, pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name as STATE , pay_rm_emp_details.mob_no1 as COMPANY_CONTACT_NO, date_format(Now(),'%d/%m/%Y') AS 'System_Date' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code  WHERE pay_rm_emp_details.id=" + id;
            //if (empDesignation.Equals("JSO"))
            //{
            //    query = "SELECT pay_rm_emp_details.comp_code, UPPER(EMP_NAME) AS 'emp_name', DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) as basic_salary, (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) as vda_salary, (pay_billing_master.other_allow * pay_rm_emp_details.level/26) as other_allow, (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) as cca_salary, ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) AS 'sal_bonus', ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) AS 'sal_hra', (((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_pf', (((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) * pay_rm_emp_details.level/26) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME =pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND (pay_billing_master.basic_salary * pay_rm_emp_details.level/26) + (pay_billing_master.vda_salary * pay_rm_emp_details.level/26) + ((pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) * pay_rm_emp_details.level/26) + ((((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) * pay_rm_emp_details.level/26) + (pay_billing_master.other_allow * pay_rm_emp_details.level/26) + (pay_billing_master.cca_salary * pay_rm_emp_details.level/26) BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code INNER JOIN pay_billing_master ON pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code AND pay_rm_emp_details.comp_code = pay_billing_master.comp_code AND pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + id;
            //}

            ///crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "Offerletter");
            ReportLoad2(query, "Appointment_Letter", empName.ToUpper());

            // Response.End();

            // string currentdate2 = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss", CultureInfo.InvariantCulture);
            string body = "";


            // body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><b>Dear {UserName}, <p>Based on our discussion please find the letter of offer for the position of HA/ SO/ JSO attached herein for your kind perusal.<br /> We look forward to your kind acceptance of the same within 7 days from the receipt of this mail to help issue your letter of Appointment.<br /> Please click on the link below for providing us your confirmation.<br /></b></h2>    <br>    <table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Appointment</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Appointment</span></a></button></td></tr></table> <p> Thanks & Regards <br /> IH&MS Team</body></html>";
            body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><head><title></title><style>.accept{padding:10px;text-align:left;width:100%;background-color:#090;color:#fff;font-size: 15px;font-weight: bold;}.accept:hover{background-color:#0c0;}button a{color: #fff;}.reject{padding:10px;text-align:left;width:100%;background-color:#f00;color:#fff;font-size: 15px;font-weight: bold;}.reject:hover{background-color:#900;}.table1 th td{border:1px solid #000;}</style></head><body><br/><br/><h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\"><p>Dear {UserName},</p> <p></p> <p>We are pleased to appoint you for the position " + (empDesignation.Equals("HA") ? "Health Associate" : (empDesignation.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + ". Based on documents submitted and acceptance of your Offer letter please find attached the Appointment Letter attached herein for your kind perusal.</p> <p>For further process kindly provide your confirmation allowing us to send your Deployment Letter along with your Digital ID card.</p> <p><table  align=\"left\" cellspacing=\"5\" cellpadding=\"10\" style = \"font-family:Arial;font-size:10pt;\"><tr><td align=\"left\" style=\"background-color:#090;\"><button class=\"accept\" ><a href=\"{accept_url}\" ><span>Accept Appointment</span></a></button></td><td align=\"left\" style=\"background-color:#f00;\"><button class=\"reject\" ><a href=\"{reject_url}\" ><span>Reject Appointment</span></a></button></td></tr></table></p> <p>Looking forward to your On boarding at the given time and Wishing you all the Very Best for your Future.</p> <p></p> <p>Thanks and Regards</p> <p>Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Nisha Dave<br /> <b>Email ID :</b> supportdesk1@ihmsindia.com<br /> </p> </body> </html>";

            body = body.Replace("{accept_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Accept");//Change aspx file name here
            body = body.Replace("{reject_url}", d.check_url(ConfigurationManager.AppSettings["URL"]) + "emp_master.aspx?A=" + id + "&B=Reject");//Change aspx file name here
            body = body.Replace("{UserName}", empName); // Employee Name here


            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
                //mailMessage.From = new MailAddress("adminservices.pune@ihms.co.in");//from email id
                mailMessage.Subject = "Letter of Appointment for the post of " + empDesignation.ToUpper();
                mailMessage.Body = body;
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Appointment_Letter_" + empName + ".pdf"));

                mailMessage.IsBodyHtml = true;
                //mailMessage.To.Add(new MailAddress("vinod@celtsoft.com"));//Change To email id here
                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                //smtp.Host = ConfigurationManager.AppSettings["Host"];
                smtp.EnableSsl = true;
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = from_emailid;//from email id
                NetworkCred.Password = email_password;//from email id password
                //NetworkCred.UserName = "adminservices.pune@ihms.co.in";//from email id
                //NetworkCred.Password = "pune@321";//from email id password
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = 587;
                smtp.Send(mailMessage);
                //d.operation("update pay_rm_emp_details set send_email_flag ='1', last_updated = now() where id=" + id.ToString());
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Appointment_Letter_" + empName + ".pdf");
        }
    }
    private void ReportLoad2(string query, string downloadfilename, string emp_name)
    {
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader sda = cmd.ExecuteReader();
            dt.Constraints.Clear();
            dt.Load(sda);
            d.con.Close();

            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            //crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, true, downloadfilename);
            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Appointment_Letter_" + emp_name + ".pdf");
        }
        catch (Exception ex)
        {
            Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");
        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }

    private void lnk_movte_emp_Click( string id)
    {
        //GridViewRow grdrow1 = null;

        //string id = grdrow1.Cells[1].Text;
        //string state_name = grdrow1.Cells[6].Text;
        //string unit_name = grdrow1.Cells[7].Text;
        //string emp_name = grdrow1.Cells[9].Text;
        //string father_name = grdrow1.Cells[10].Text;
        //string relation = grdrow1.Cells[11].Text;
        //string date_of_birth = grdrow1.Cells[12].Text;
        //string gender = grdrow1.Cells[13].Text;
        //string working_hr = grdrow1.Cells[14].Text;
        //string email_id = grdrow1.Cells[15].Text;
        //string present_address = grdrow1.Cells[16].Text;
        //string city = grdrow1.Cells[17].Text;
        //string pin_code = grdrow1.Cells[18].Text;
        //string mob_no1 = grdrow1.Cells[19].Text;
        //string joining_date = grdrow1.Cells[20].Text;
        //string adhar_no = grdrow1.Cells[21].Text;
        //string pan_no = grdrow1.Cells[22].Text;
        //string nationality = grdrow1.Cells[23].Text;
        //string bank_holder_name = grdrow1.Cells[24].Text;
        //string bank_name = grdrow1.Cells[25].Text;
        //string bank_ac_no = grdrow1.Cells[26].Text;
        //string ifsc_code = grdrow1.Cells[27].Text;
        ////string original_photo = grdrow1.Cells[25].Text;
        ////string original_adhar_card = grdrow1.Cells[26].Text;
        ////string bank_passbook = grdrow1.Cells[27].Text;
        ////string EMP_ADHAR_PAN = grdrow1.Cells[28].Text;
        //string client_code = grdrow1.Cells[42].Text;
        //string unit_code = grdrow1.Cells[43].Text;
        //string designation1 = grdrow1.Cells[44].Text;
        //string rm_code = grdrow1.Cells[45].Text;
        //string level = grdrow1.Cells[46].Text;
        //string designation = grdrow1.Cells[8].Text;
        //string zone = grdrow1.Cells[2].Text;
        //string cluster_code = grdrow1.Cells[47].Text;
        ////get new emp code
        string emp_code1 = "", designation1 = "", date_of_birth = "", emp_name = "", client_code = "", unit_code = "", email_id = "", client_name = "", address = "", first_name="",middle_name="",last_name="",title="";
        MySqlCommand cmd_item1 = new MySqlCommand("select emp_code,designation,date_of_birth,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',client_code,unit_code,email_id, (select upper(client_name) from pay_client_master where pay_client_master.client_code = pay_rm_emp_details.client_code),(select concat(upper(unit_name),', ',upper(unit_city),', ',upper(state_name)) from pay_unit_master where pay_unit_master.unit_code = pay_rm_emp_details.unit_code and pay_unit_master.client_code = pay_rm_emp_details.client_code),emp_name,middle_name,last_name,title from pay_rm_emp_details where id= " + id, d1.con);
        d1.con.Open();
        try
        {
            MySqlDataReader dr_item1 = cmd_item1.ExecuteReader();
            while (dr_item1.Read())
            {
                emp_code1 = dr_item1[0].ToString();
                designation1 = dr_item1[1].ToString();
                date_of_birth = dr_item1[2].ToString();
                emp_name = dr_item1[3].ToString();
                client_code = dr_item1[4].ToString();
                unit_code = dr_item1[5].ToString();
                email_id = dr_item1[6].ToString();
                client_name = dr_item1[7].ToString();
                address = dr_item1[8].ToString();
                first_name = dr_item1[9].ToString();
                middle_name = dr_item1[10].ToString();
                last_name = dr_item1[11].ToString();
                title = dr_item1[12].ToString();
            }
            dr_item1.Close();
            d1.con.Close();
        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();
        }

        //check if emp_code already assigned
        //string emp_code1 = d.getsinglestring("select emp_code from pay_rm_emp_details where id = " + id);
        //string designation1 = d.getsinglestring("select designation from pay_rm_emp_details where id = " + id);
        //check if any missing emp_code in series
        //if (designation1.Equals("HA") && emp_code1.Trim().Equals(""))
        //{
        //    emp_code1 = d.getsinglestring("SELECT @id := cast(replace(t1.emp_code,'HA','') as unsigned) FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE cast(replace(t1.emp_code,'HA','') as unsigned) < cast(replace(t2.emp_code,'HA','') as unsigned) and t1.client_Code = 'BJH' and t1.grade_Code = 'HA'; SELECT @id1 := MIN(cast(replace(t2.emp_code,'HA','') as unsigned)) - 1 FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE cast(replace(t1.emp_code,'HA','') as unsigned) < cast(replace(t2.emp_code,'HA','') as unsigned) and t1.client_Code = 'BJH' and t1.grade_Code = 'HA'; SELECT cast(replace(t1.emp_code,'HA','') as unsigned)+1 AS 'Missing From' FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE cast(replace(t1.emp_code,'HA','') as unsigned) < cast(replace(t2.emp_code,'HA','') as unsigned) and t1.client_Code = 'BJH' and t1.grade_Code = 'HA' GROUP BY cast(replace(t1.emp_code,'HA','') as unsigned) HAVING @id < @id1 limit 1");
        //}
        //else if ((designation1.Equals("SO") || designation1.Equals("JSO")) && emp_code1.Trim().Equals(""))
        //{
        //    emp_code1 = d.getsinglestring("SELECT t1.emp_code+1 AS 'Missing From' FROM pay_employee_master AS t1, pay_employee_master AS t2 WHERE t1.emp_code < t2.emp_code and t1.client_Code = 'BJH' and t1.grade_Code in ('SO', 'JSO') GROUP BY t1.emp_code HAVING t1.emp_code < MIN(t2.emp_code) - 1 limit 1");
        //}

        //Get new emp_Code
        if (emp_code1.Trim().Equals(""))
        {
            emp_code1 = new_code(designation1);
        }

        if (emp_code1 == "77777001" || emp_code1 == "HA000001")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please try again !!');", true);
        return;}
        //string so_emp_code = "";

        //if (designation1.Equals("HA"))
        //{
        //    so_emp_code = (d.getsinglestring("select so_jso_code from pay_rm_emp_details where id = " + id));
        //}

        try
        {
            int i = 0;
            i = d.operation("insert into pay_employee_master (comp_code,emp_code,client_code,location,GRADE_CODE,EMP_NAME,EMP_FATHER_NAME,FATHER_RELATION,BIRTH_DATE,GENDER,attendance_id,EMP_EMAIL_ID,EMP_CURRENT_ADDRESS,EMP_CURRENT_PIN,EMP_MOBILE_NO,JOINING_DATE,P_TAX_NUMBER,EMP_NEW_PAN_NO,EMP_NATIONALITY,BANK_HOLDER_NAME,PF_BANK_NAME,original_bank_account_no,PF_IFSC_CODE,unit_code,EMP_CURRENT_STATE,EMP_CURRENT_CITY,EMP_PERM_STATE,EMP_PERM_CITY,EMP_BLOOD_GROUP,PF_SHEET,EMP_VISA_COUNTRY,NFD_CODE,employee_type,rm_code,legal_flag,ap_status,reject_reason,client_wise_state,so_code,designation_code,cluster_code,QUALIFICATION_1,YEAR_OF_PASSING_1,QUALIFICATION_2,YEAR_OF_PASSING_2,QUALIFICATION_3,YEAR_OF_PASSING_3,first_name,name_middle,name_last,name_title) select comp_code,'" + emp_code1 + "',client_code,state_name,designation,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name',father_name,'Father',str_to_date(date_of_birth,'%d/%m/%Y'),'M',working_hrs,email_id,present_address,pin_code,mob_no1,joining_date,adhar_no,pan_number,nationality,bank_holder_name,bank_name,bank_ac_no,ifsc_code,unit_code,state_name,city,state_name,city,'A+','No','Indian','N','Permanent',rm_code,2,'Approve By Leagal','Approve By Leagal',(Select distinct(state_name) from pay_unit_master where pay_unit_master.unit_code=pay_rm_emp_details.unit_code and pay_unit_master.comp_code = pay_rm_emp_details.comp_code),so_jso_code,level,cluster_code, qualification1,year_of_passing1,qualification2,year_of_passing2,qualification3,year_of_passing3,emp_name,middle_name,last_name,title from pay_rm_emp_details where  id = " + id);
            //move_files(id, emp_code1);

            //d.operation("insert into pay_images_master (comp_code,emp_code,original_photo,original_adhar_card,bank_passbook,EMP_ADHAR_PAN,EMP_NAME)values ('" + Session["comp_code"].ToString() + "','" + emp_code1 + "','" + original_photo + "','" + original_adhar_card + "','" + bank_passbook + "','" + EMP_ADHAR_PAN + "','" + emp_name + "')");
            d.operation("insert into pay_images_master (comp_code,emp_code,original_photo,original_adhar_card,EMP_ADHAR_PAN,bank_passbook,EMP_NAME) select comp_code,'" + emp_code1 + "', original_photo, original_adhar_card, emp_adhar_pan, bank_passbook,CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name' from pay_rm_emp_details where id = " + id);
            d.operation("insert into pay_document_details(comp_code,emp_code,client_code,unit_code,document_type) select comp_code,'" + emp_code1 + "', client_code,unit_code,'Id_Card' from pay_rm_emp_details where id = " + id);

            d.operation("INSERT INTO pay_user_master(LOGIN_ID,USER_NAME,USER_PASSWORD,flag,create_user, create_date, password_changed_date,first_login,comp_code,UNIT_FLAG,unit_code,client_code,client_zone)  select '" + emp_code1 + "',CONCAT(COALESCE(pay_rm_emp_details.`emp_name`,''),' ',COALESCE(`middle_name`,''),' ',COALESCE(`last_name`,'')) as 'emp_name','" + GetSha256FromString(date_of_birth.Replace("/", "")) + "','A','I00206',now(),now(),'0',comp_code,'" + (designation1 == "HA" ? "0" : "6") + "',unit_code,client_code,zonal_code from pay_rm_emp_details where id = " + id);

            //send userid passsword over email
            id_card(emp_code1, emp_name, unit_code, designation1);

                if (SenduserpasswordEmail(emp_code1, emp_name, date_of_birth.Replace("/", ""), email_id, designation1, client_name, address) == 0)
                {
                    throw new InvalidOperationException("Email Not sent of deployment letter.");
                }
                else
                {
                    d.operation("update pay_rm_emp_details set send_email_flag ='11', last_updated=now(), emp_code= '" + emp_code1 + "',Employee_Joined_datetime=now() where id=" + id);
                    //gridview_approve_reject();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deployment Letter / Employee Created Successfully !!');", true);
                }
            }
        
        catch (Exception ex)
        {
            d.operation("delete from pay_employee_master where emp_code = '" + emp_code1 + "'");
            d.operation("delete from pay_images_master where emp_code = '" + emp_code1 + "'");
            d.operation("delete from pay_document_details where emp_code = '" + emp_code1 + "'");
            d.operation("delete from pay_user_master where LOGIN_ID = '" + emp_code1 + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Operation Failed, Please try again');", true);
        }
        finally
        {

        }
    }
    protected string new_code(string designation)
    {
        int max_empcode = 0;
        d1.con.Open();
        int i = 0;

        if (designation == "HA")
        {
            i = 1;
        }
        else if (designation == "SO" || designation == "JSO")
        {
            i = 2;
        }


        try
        {
            MySqlCommand cmdmax = null;
            if (i == 1)
            {
                cmdmax = new MySqlCommand("SELECT MAX(CAST(SUBSTRING(EMP_CODE, 3, 7) AS UNSIGNED))+1 FROM  pay_employee_master WHERE comp_code='C01' and EMP_CODE like 'HA%'", d1.con);
            }
            else if (i == 2)
            {
                cmdmax = new MySqlCommand("SELECT MAX(CAST(emp_code AS UNSIGNED))+1 FROM pay_employee_master WHERE comp_code='C01' and EMP_CODE like '77777%'", d1.con);
            }
            MySqlDataReader drmax = cmdmax.ExecuteReader();
            if (drmax.Read())
            {
                d1.con1.Open();
                try
                {
                    string str = drmax.GetValue(0).ToString();
                    if (str == "")
                    {
                        if (i == 1)
                        {
                            return "HA000001";
                        }
                        else if (i == 2)
                        {
                            return "77777001";
                        }
                    }
                    else
                    {
                        max_empcode = int.Parse(str);
                        if (i == 2)
                        {
                            return max_empcode.ToString();
                        }
                        if (max_empcode < 10)
                        {
                            return "HA00000" + max_empcode;
                        }
                        else if (max_empcode >= 10 && max_empcode < 100)
                        {
                            return "HA0000" + max_empcode;
                        }
                        else if (max_empcode >= 100 && max_empcode < 1000)
                        {
                            return "HA000" + max_empcode;
                        }
                        else if (max_empcode >= 1000 && max_empcode < 10000)
                        {
                            return "HA00" + max_empcode;
                        }
                        else if (max_empcode >= 10000 && max_empcode < 100000)
                        {
                            return "HA0" + max_empcode;
                        }
                        else
                        {
                            return "HA" + max_empcode;
                        }

                    }

                    d1.con1.Close();
                    d1.con.Close();
                }
                catch (Exception ex) { throw ex; }
                finally
                {
                    d1.con.Close();
                    d1.con1.Close();
                }
            }
            drmax.Close();
            d1.con.Close();
            return "";

        }
        catch (Exception ex) { throw ex; }
        finally
        {
            d1.con.Close();

        }
    }

    public int SenduserpasswordEmail(string login_id, string empName, string password, string empEmailId, string designation1, string client_name, string location)
    {
        //Session["client_code"] = "BJH";
        string from_emailid = "", email_password = "";
        try
        {
            d.con.Open();
            MySqlCommand cmd = new MySqlCommand("select email_id,password from pay_client_master where comp_code='C01' and client_code='BJH'", d.con);
            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                from_emailid = dr.GetValue(0).ToString();
                email_password = dr.GetValue(1).ToString();
            }
            d.con.Close();
            if (from_emailid == "" || email_password == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mail Id and Password in Client Master.');", true);
                return 0;
            }
        }
        catch (Exception ex) { throw ex; }
        finally { d.con.Close(); }

        crystalReport.Load(Server.MapPath("~/deployment_letter_" + designation1 + ".rpt"));

        string header = null;
        string footer = null;
        header = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_header.png");
        footer = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_footer.png");
        crystalReport.DataDefinition.FormulaFields["header"].Text = @"'" + header + "'";
        crystalReport.DataDefinition.FormulaFields["footer"].Text = @"'" + footer + "'";


        string query = "SELECT emp_code AS 'id', EMP_NAME, DATE_FORMAT(JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', grade_code AS 'GRADE_CODE', concat(emp_current_city,' , ',emp_current_state) AS 'address', pay_unit_master.unit_city AS 'CITY1', pay_unit_master.state_name as state1, ctc_per_month AS 'salary_per_month', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_CONTACT_NO, pay_company_master.COMPANY_WEBSITE, emp_current_city AS 'ADDRESS1', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow,pay_billing_master.cca_salary, (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) AS 'sal_bonus', (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) AS 'sal_hra', ((pay_billing_master.sal_pf * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100))) / 100) AS 'sal_pf', ((pay_billing_master.sal_esic * (((pay_billing_master.basic_salary + pay_billing_master.vda_salary)) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100))) / 100) AS 'sal_esic', (SELECT employee_contribution FROM pay_master_lwf WHERE pay_master_lwf.STATE_NAME = pay_billing_master.billing_state) AS 'lwf', IFNULL((SELECT MIN(SLAB_AMOUNT) FROM pay_pt_slab_master WHERE STATE_NAME = pay_billing_master.billing_state AND pay_billing_master.basic_salary + pay_billing_master.vda_salary + (pay_billing_master.hra_percent_salary * (pay_billing_master.basic_salary + pay_billing_master.vda_salary) / 100) + (((pay_billing_master.basic_salary + pay_billing_master.vda_salary) * pay_billing_master.sal_bonus) / 100) + pay_billing_master.other_allow + pay_billing_master.cca_salary BETWEEN FROM_AMOUNT AND TO_AMOUNT AND (STR_TO_DATE('01/01/2018', '%d/%m/%Y') BETWEEN STR_TO_DATE(CONCAT('01/01/2018'), '%d/%m/%Y') AND STR_TO_DATE(CONCAT('01/01/2019'), '%d/%m/%Y'))), 0) AS 'PT' FROM pay_employee_master INNER JOIN pay_company_master ON pay_employee_master.comp_code = pay_company_master.comp_code inner join pay_billing_master on pay_employee_master.unit_code = pay_billing_master.billing_unit_code and pay_employee_master.comp_code = pay_billing_master.comp_code and pay_employee_master.grade_code = pay_billing_master.Designation inner join pay_unit_master on pay_employee_master.comp_code = pay_unit_master.comp_code and pay_employee_master.unit_code = pay_unit_master.unit_code where pay_employee_master.emp_code='" + login_id + "'";

        //string query = "SELECT pay_rm_emp_details.comp_code, upper(EMP_NAME) as emp_name, DATE_FORMAT(pay_rm_emp_details.JOINING_DATE, '%d/%m/%Y') AS 'JOINING_DATE', present_ADDRESS AS 'address', pay_rm_emp_details.Designation AS 'grade_code', pay_rm_emp_details.salary_amount AS 'SALARY_PER_MONTH', pay_company_master.COMPANY_NAME, pay_company_master.ADDRESS1, pay_company_master.ADDRESS2, pay_company_master.CITY, pay_company_master.STATE, pay_company_master.COMPANY_WEBSITE, pay_rm_emp_details.CITY, pay_rm_emp_details.state_name AS 'STATE', pay_rm_emp_details.mob_no1 AS 'COMPANY_CONTACT_NO', DATE_FORMAT(NOW(), '%d/%m/%Y') AS 'System_Date', pay_billing_master.basic_salary, pay_billing_master.vda_salary, pay_billing_master.other_allow,pay_billing_master.cca_salary, ((pay_billing_master.basic_salary * pay_billing_master.sal_bonus)/100) as sal_bonus, ((pay_billing_master.hra_percent_salary * pay_billing_master.basic_salary)/100) as sal_hra, ((pay_billing_master.sal_pf * pay_billing_master.basic_salary)/100) as sal_pf, ((pay_billing_master.sal_esic * pay_billing_master.basic_salary)/100) as sal_esic, vda as lwf, vda as pt FROM pay_rm_emp_details INNER JOIN pay_company_master ON pay_rm_emp_details.comp_code = pay_company_master.comp_code inner join pay_billing_master on pay_rm_emp_details.unit_code = pay_billing_master.billing_unit_code and pay_rm_emp_details.comp_code = pay_billing_master.comp_code and pay_rm_emp_details.Designation = pay_billing_master.Designation WHERE pay_rm_emp_details.id=" + login_id;
        ReportLoad(query, "Deployment_Letter", empName, 1);

        try
        {
            //string body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Dear <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Please find below your login credentials of IH&MS portal.</h2><br /> <h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\"><b><table><tr><td>Link (URL)</td><td>" + ConfigurationManager.AppSettings["URL"] + "</td></tr><tr><td>Login Id</td><td>" + login_id + "</td></tr><tr><td>Password</td><td>" + password + "</td></tr></table></b> <br />Please feel free to contact us in case of any query/clarification.</h2 ><br/><br/><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IHMS Team<br />  </h2>  </body> </html>";

            string body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"> <head> </head> <body> <p>Dear {empName},</p> <p></p> <p>We Welcome you on Board to work as " + (designation1.Equals("HA") ? "Health Associate" : (designation1.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " for our esteemed Client " + client_name + " at " + location + " location.</p> <p>We are happy to share you with your letter of Deployment and Digital ID card along with your user ID and Password.</p> <p> </p> <p></p> <p>User ID : " + login_id + "</p> <p>Password : " + password + "</p> <p></p> <p>Please open the following link for signing in with the above user ID and Password.</p> <p>Link : " + ConfigurationManager.AppSettings["URL"] + "</p> <p>Wishing you all the very Best for your future.</p> <p></p> <p>(Incase of any challenges in logging into your account kindly contact Ms. Deepali Kakade at 7276246202 or mail us at <asupportdesk@ihmsindia.com)</p> <p></p> <p>Thanks and Regards</p> <p>Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Nisha Dave<br /> <b>Email ID :</b> supportdesk1@ihmsindia.com<br /> </p> </body> </html>";
            if (designation1 == "HA")
            {
                body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"> <head> </head> <body> <p>Dear {empName},</p> <p></p> <p>We Welcome you on Board to work as " + (designation1.Equals("HA") ? "Health Associate" : (designation1.Equals("SO") ? "Sales Officer" : "Junior Sales Officer")) + " for our esteemed Client " + client_name + " at " + location + " location.</p> <p>We are happy to share you with your letter of Deployment and Digital ID card.</p> <p> </p> <p>Wishing you all the very Best for your future.</p> <p></p> <p>(Incase of any challenges in logging into your account kindly contact Ms. Deepali Kakade at 7276246202 or mail us at <asupportdesk@ihmsindia.com)</p> <p></p> <p>Thanks and Regards</p> <p>Ms. Deepali Kakade<br /> +91 7276246202<br /> <b>Email ID:</b> supportdesk@ihmsindia.com<br /> <b>Immediate Reporting :</b> Ms. Nisha<br /> <b>Email ID :</b> account1@ihmsindia.com<br /> </p> </body> </html>";
            }

            //if (designation1.Equals("HA"))
            //{
            //    body = "<!DOCTYPE html PUBLIC \" -//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"> <html xmlns=\"http://www.w3.org/1999/xhtml\"> <body> <h2 style = \"font-family:Arial;font-size:10pt; text-align:left;\">Dear <b>{empName}</b>,<br /><br /> <h2 style = \"font-family:Arial;font-size:9pt; text-align:left;\">Please find the attached deployment letter and ID Card.</h2><br /> <br />Please feel free to contact us in case of any query/clarification.</h2 ><br/><br/><h2 style =\"font-family:Arial;font-size:9pt; text-align:left;\" >~Best regards,<br />IHMS Team<br />  </h2>  </body> </html>";
            //}

            body = body.Replace("{empName}", empName); // Employee Name here

            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(from_emailid);//from email id
                mailMessage.Subject = "Deployment letter for the post of " + designation1.ToUpper();
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                mailMessage.To.Add(new MailAddress(empEmailId.ToString()));//Change To email id here
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Deployment_Letter_" + empName + ".pdf"));
                mailMessage.Attachments.Add(new Attachment(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "ID_Card_" + empName + ".pdf"));
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                smtp.EnableSsl = true;
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                NetworkCred.UserName = from_emailid;//from email id
                NetworkCred.Password = email_password;//from email id password
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = 587;
                smtp.Send(mailMessage);
            }
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Deployment_Letter_" + empName + ".pdf");
            File.Delete(System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "ID_Card_" + empName + ".pdf");
        }
        return 1;
    }
    private void id_card(string emp_code, string emp_name, string brancn, string grae)
    {
        d.con1.Open();
        try
        {
            MySqlCommand cmd4 = new MySqlCommand("select original_photo from pay_images_master where EMP_CODE ='" + emp_code + "' AND  comp_code='C01'", d.con1);
            MySqlDataReader dr4 = cmd4.ExecuteReader();
            if (dr4.Read())
            {
                string s = dr4.GetValue(0).ToString();
                if ((s == ""))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please First Submit The Original Photo of Employee');", true);
                    dr4.Close();
                    d.con1.Close();
                    return;
                }
                else
                {
                    dr4.Close();
                    d.con1.Close();
                }

            }
            dr4.Close();
            d.con1.Close();
        }
        catch (Exception ex) { throw ex; }
        finally { d.con1.Close(); }

        string comp_logo = null;
        string comp_stamppath = null;
        try
        {
            string query = null;
            crystalReport.Load(Server.MapPath("~/I_Card_client_BJH.rpt"));
            string filepath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "EMP_Images\\");
            filepath = filepath.Replace("\\", "\\\\");
            //if (Session["COMP_CODE"].ToString() == "C02")
            //{
            //    comp_logo = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_1.png");
            //    comp_stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C02_stamp.png");
            //}
            //else
            //{
                comp_logo = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_1.png");
                comp_stamppath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\C01_stamp.jpg");
            //}
            // headerpath = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\");
            comp_logo = comp_logo.Replace("\\", "\\\\");
            comp_stamppath = comp_stamppath.Replace("\\", "\\\\");
            string dept_name = System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Images\\Bagic.png").Replace("\\", "\\\\");
            query = "SELECT pay_employee_master.EMP_CODE as 'celtcode', pay_employee_master.EMP_NAME, EMP_FATHER_NAME, BIRTH_DATE, GRADE_DESC, EMP_MOBILE_NO, LOCATION AS 'ADDRESS2', EMP_CURRENT_ADDRESS AS 'ADDRESS1', EMP_CURRENT_CITY AS 'EMP_CITY', concat('DOJ : ',upper(date_format(joining_date,'%d-%M-%Y'))) as 'joining_date',concat('ID : ',pay_employee_master.emp_code) as 'EMP_CODE',upper(concat('BAGIC',' - ',pay_unit_master.unit_name)) as 'city', EMP_CURRENT_STATE AS 'STATE', concat('" + filepath + "', pay_images_master.original_photo) AS 'PF_SHEET', pay_images_master.emp_signature, (SELECT CASE WHEN EMP_BLOOD_GROUP IS NOT NULL THEN EMP_BLOOD_GROUP ELSE '' END) AS 'GENDER', (SELECT client_name FROM pay_client_master WHERE client_code = pay_employee_master.client_code) AS 'BANK_CODE','" + comp_logo + "' as COMPANY_NAME,'" + comp_stamppath + "' as COMPANY_PAN_NO, '" + dept_name + "' as dept_name FROM pay_employee_master INNER JOIN pay_grade_master ON pay_grade_master.grade_code = pay_employee_master.grade_code AND pay_grade_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_client_master ON pay_client_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_unit_master ON pay_unit_master.unit_code = pay_employee_master.unit_code AND pay_unit_master.client_code = pay_client_master.client_code AND pay_unit_master.comp_code = pay_employee_master.comp_code INNER JOIN pay_images_master ON pay_employee_master.emp_code = pay_images_master.emp_code AND pay_employee_master.comp_code = pay_images_master.comp_code WHERE pay_unit_master.comp_code = pay_employee_master.comp_code AND pay_client_master.client_code = pay_employee_master.client_code and pay_employee_master.employee_type='Permanent' and left_date is null  and pay_employee_master.emp_code = '" + emp_code + "'";
            //  d.con1.Close();
            ReportLoad1(query, emp_code, emp_name);
        }
        catch (Exception ee)
        {
            throw ee;
        }
        finally
        {
            d.con1.Close();
        }

    }
    private void ReportLoad1(string query, string emp_code, string emp_name)
    {

        try
        {

            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query);
            MySqlDataReader sda = null;
            cmd.Connection = d.con;
            d.con.Open();
            sda = cmd.ExecuteReader();
            dt.Load(sda);
            d.con.Close();
            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "ID_Card_" + emp_name + ".pdf");

        }
        catch (Exception ex)
        {
            Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");

        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }
    private void ReportLoad(string query, string downloadfilename, string emp_name, int cnt)
    {
        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            MySqlCommand cmd = new MySqlCommand(query, d.con);
            d.con.Open();
            MySqlDataReader sda = cmd.ExecuteReader();
            dt.Constraints.Clear();
            dt.Load(sda);
            d.con.Close();

            crystalReport.SetDataSource(dt);
            crystalReport.Refresh();

            if (cnt == 1)
            {
                crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(HttpContext.Current.Server.MapPath("~/."), "Downloads\\") + "Deployment_Letter_" + emp_name + ".pdf");
            }
            else if (cnt == 2)
            {
                crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, this.Response, true, "Appointment_Letter_" + emp_name + ".pdf");
            }
        }
        catch (Exception ex)
        {
            //Response.Write("<script language='javascript'>alert('" + Server.HtmlEncode(ex.Message) + "')</script>");
        }
        finally
        {
            d.con.Close();
            d1.con.Close();
            d.con1.Close();
        }
    }
    private static string GetSha256FromString(string strData)
    {
        var message = Encoding.ASCII.GetBytes(strData);
        SHA256Managed hashString = new SHA256Managed();
        string hex = "";

        var hashValue = hashString.ComputeHash(message);
        foreach (byte x in hashValue)
        {
            hex += String.Format("{0:x2}", x);
        }
        return hex;
    }
}