<%@ Page Language="C#" AutoEventWireup="true" CodeFile="emp_master.aspx.cs" Inherits="emp_master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<html>
<head>
    <title>Employee Self Service</title>


    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />
    <meta charset="utf-8" />
    <script src="js/jquery-1.12.3.min.js"></script>
    <script src="Scripts/jquery-1.11.3.js"></script>
    <script src="js/bootstrap.js" type="text/javascript"></script>
    <script src="Scripts/datetimepicker.js"></script>
    <script src="Scripts/jquery-ui-1.8.20.min.js"></script>
    <script src="Scripts/jquery-ui-1.8.20.js"></script>
    <script src="Scripts/jquery-1.7.1.js"></script>
    <script src="Scripts/jquery-ui.min.js"></script>
    <script src="js/bootstrap.min.js"></script>
    <script src="js/jquery.blockUI.js"></script>
    <link href="Scripts/bootstrap.min.css" rel="stylesheet" />
    <link href="Scripts/jquery-ui.css" rel="stylesheet" />
    <link href="css/new_stylesheet.css" rel="stylesheet" />

    <link href="css/GridViewFreezeStyle.css" rel="stylesheet" type="text/css" />
    <link href="datatable/dataTables.bootstrap.min.css" rel="stylesheet" />
    <link href="datatable/buttons.bootstrap.min.css" rel="stylesheet" />
    <script src="datatable/jquery.dataTables.min.js"></script>
    <script src="datatable/dataTables.bootstrap.min.js"></script>
    <script src="datatable/dataTables.buttons.min.js"></script>
    <script src="datatable/buttons.bootstrap.min.js"></script>
    <script src="datatable/vfs_fonts.js"></script>
    <script src="datatable/buttons.html5.min.js"></script>
    <script src="datatable/buttons.print.min.js"></script>
    <script src="datatable/buttons.colVis.min.js"></script>



    <script type="text/javascript">

        $(function () {
            $("#dialog").dialog({

                autoOpen: false,
                modal: true,
                height: 500,
                width: 500,
                title: "Zoomed Image",
                ForeColor: "#004C99",

                buttons: [{ text: "Close", click: function () { $(this).dialog("close") } }],
            });

            $("[id*=Image22]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });
            

            $("[id*=Image21]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });


            $("[id*=ImageButton1]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });
            

            $("[id*=Image25]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });

            $("[id*=Img_other1]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });
            

            $("[id*=Image_other2]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });
            $("[id*=Image_other3]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });

            $("[id*=Image_other4]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });



        });
        
        //for Pan card
        function validate_pan(emailField) {
            var reg = /([A-Z]){5}([0-9]){4}([A-Z]){1}$/;

            if (reg.test(emailField.value) == false) {
                alert('Invalid Pan Number');
                return false;
            }
            return true;

        }


        //for email id
        function validateEmail(emailField) {
            var reg = /^([A-Za-z0-9_\-\.])+\@([A-Za-z0-9_\-\.])+\.([A-Za-z]{2,4})$/;

            if (reg.test(emailField.value) == false) {
                alert('Invalid Email Address');
                return false;
            }
            return true;

        }

        function pageLoad() {

            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '-18Y',
                yearRange: '-110:-18',
                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-date .ui-datepicker-month .ui-datepicker-year :selected").val();

                }
            });
            $(".date-picker").attr("readonly", "false");

            $(".confirm_date").datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                //yearRange: '1950',
                onSelect: function (selected) {
                    $(".date_join").datepicker("option", "minDate", selected)
                }
            });


            $(".date_join").datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                yearRange: '2020:2023',
                onSelect: function (selected) {
                    $(".confirm_date").datepicker("option", "maxDate", selected)
                    $(".date_join").datepicker("option", "minDate", selected)
                }
            });
            $(".date_join").attr("readonly", "true");

        }
        function pincode_validation() {
            var txt_pin = document.getElementById('<%=txt_presentpincode.ClientID %>');

            if (txt_pin.value.length != 6) {
                alert("Please Enter Pin Number Minimum 6 Digit");
                aField = document.getElementById('<%=txt_presentpincode.ClientID %>');
                setTimeout("aField.focus()", 50);
                return false;
            }
        }
        function isNumber(evt) {
            if (null != evt) {
                evt = (evt) ? evt : window.event;
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                    return false;
                }
            }
            return true;
        }
        function AllowAlphabet_address(e) {
            if (null != e) {
                isIE = document.all ? 1 : 0
                keyEntry = !isIE ? e.which : e.keyCode;
                if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry < '31') || ((keyEntry >= '48') && (keyEntry <= '57')) ||
                    (keyEntry == '32') || (keyEntry == '38') || ((keyEntry == '39') && (keyEntry == '34')) || (keyEntry == '44') || ((keyEntry >= '45') && (keyEntry <= '47')) ||
                    (keyEntry == '58') || (keyEntry == '59') || (keyEntry == '61') || (keyEntry == '92'))
                    return true;
                else {
                    // alert('Please Enter Only Character values.');
                    return false;
                }
            }
        }
        function AllowAlphabet(e) {
            isIE = document.all ? 1 : 0
            keyEntry = !isIE ? e.which : event.keyCode;
            if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry == '32') || keyEntry == '45' || (keyEntry == '8') || (keyEntry == '9') || (keyEntry == '46'))
                return true;
            else {
                // alert('Please Enter Only Character values.');
                return false;
            }
        }
        function isNumber_bank(evt) {
            if (null != evt) {
                evt = (evt) ? evt : window.event;
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                if (charCode > 31 && (charCode < 47 || charCode > 57)) {
                    return false;
                }
            }
            return true;
        }
        function AllowAlphabet_Number10(e) {
            if (null != e) {

                isIE = document.all ? 1 : 0
                keyEntry = !isIE ? e.which : e.keyCode;
                if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry < '31') || ((keyEntry >= '48') && (keyEntry <= '57')) || (keyEntry == '32') || (keyEntry == '9') || (keyEntry == '46') || (keyEntry == '44'))

                    return true;
                else {
                    // alert('Please Enter Only Character values.');
                    return false;
                }
            }
        }

        $(document).ready(function () {
            var evt = null;
            isNumber(evt);
            isNumber_bank(evt);

        });
        function valid_ifcs() {
            var txt_pfifsccode = document.getElementById('<%=txt_ifsccode.ClientID %>');
              if (txt_pfifsccode.value.length != 11) {
                  alert("Please Enter Valid IFSC Code");
                  txt_pfifsccode.focus();
                  return false;
              }
          }
          function save_validation() {
              var ddl_title = document.getElementById('<%=ddl_title.ClientID %>');
              var Selected_ddl_title = ddl_title.options[ddl_title.selectedIndex].text;
              if (Selected_ddl_title == "Select") {
                  alert("Please Select Title");
                  ddl_title.focus();
                  return false;
              }

            var txt_eename = document.getElementById('<%=txt_eename.ClientID %>');
            if (txt_eename.value.length == "") {
                alert("please Enter First Employee Name");
                txt_eename.focus();
                return false;
            }
            var txt_last_name = document.getElementById('<%=txt_last_name.ClientID %>');
              if (txt_last_name.value.length == "") {
                alert("please Enter Employee Last Name");
                txt_last_name.focus();
                return false;
            }
            var txt_eefatharname = document.getElementById('<%=txt_eefatharname.ClientID %>');
            if (txt_eefatharname.value.length == "") {
                alert("please Enter employee's Father/Husband Name");
                txt_eefatharname.focus();
                return false;
            }
            var txt_birthdate = document.getElementById('<%=txt_birthdate.ClientID %>');
            if (txt_birthdate.value.length == "") {
                alert("please Select Birth Date");
                txt_birthdate.focus();
                return false;
            }
            var ddl_gender = document.getElementById('<%=ddl_gender.ClientID %>');
            var Selected_ddl_gender = ddl_gender.options[ddl_gender.selectedIndex].text;
            if (Selected_ddl_gender == "Select") {
                alert("Please Select Gender");
                ddl_gender.focus();
                return false;
            }
            var txt_date_joining = document.getElementById('<%=txt_date_joining.ClientID %>');
              if (txt_date_joining.value.length == "") {
                alert("please Select Date Of Joining");
                txt_date_joining.focus();
                return false;
            }
			var txt_presnt_add = document.getElementById('<%=txt_presnt_add.ClientID %>');
              if (txt_presnt_add.value.length == "") {
                  alert("please Enter Present Address");
                  txt_presnt_add.focus();
                  return false;
              }
              var txt_presentaddress = document.getElementById('<%=txt_presentaddress.ClientID %>');
              var Selected_txt_presentaddress = txt_presentaddress.options[txt_presentaddress.selectedIndex].text;
              if (Selected_txt_presentaddress == "Select") {
                  alert("please Enter Present City");
                  txt_presentaddress.focus();
                  return false;
              }
           
            var val = txt_mobilenumber.value
            if (/^\d{10}$/.test(val)) {
                // value is ok, use it
            } else {
                alert("Invalid Mobile Number;Mobile Number must be ten digits")
                txt_mobilenumber.focus()
                return false
            }
            if (txt_mobilenumber.value.length != 10)
            {
                alert("Please Enter Mobile Number");
                txt_mobilenumber.focus();
                return false;
            }
          
var txt_ptaxnumber = document.getElementById('<%=txt_ptaxnumber.ClientID %>');
            var val = txt_ptaxnumber.value
            if (/^\d{12}$/.test(val)) {
                // value is ok, use it
            } else {
                alert("Invalid Aadhar Number;Aadhar Number must be 12 digits")
                txt_ptaxnumber.focus()
                return false
            }
            if (txt_ptaxnumber.value.length != 12) {
                alert("Please Enter Aadhar Number");
                txt_ptaxnumber.focus();
                return false;
            }
            var txt_pan_new_num = document.getElementById('<%=txt_pan_new_num.ClientID %>');
            if (txt_pan_new_num.value.length == "") {
                alert("please Enter Pan Number");
                txt_pan_new_num.focus();
                return false;
            }
            var txt_bankholder = document.getElementById('<%=txt_bankholder.ClientID %>');
            if (txt_bankholder.value.length == "") {
                alert("please Select Bank Holder Name");
                txt_bankholder.focus();
                return false;
            }
            var txt_originalbankaccountno = document.getElementById('<%=txt_originalbankaccountno.ClientID %>');
            if (txt_originalbankaccountno.value.length == "") {
                alert("Please Select Bank Account Number");
                txt_originalbankaccountno.focus();
                return false;
            }
            var txt_ifsccode = document.getElementById('<%=txt_ifsccode.ClientID %>');
            if (txt_ifsccode.value.length == "") {
                alert("Please Enter Bank IFSC Number");
                txt_ifsccode.focus();
                return false;
            }


              var emailField = document.getElementById('<%=txt_pan_new_num.ClientID %>');
              var reg = /([A-Z]){5}([0-9]){4}([A-Z]){1}$/;

              if (reg.test(emailField.value) == false) {
                  alert('Invalid Pan Number');
                  return false;
              }
              return true;
              
              
            return true;
        }
    </script>
    <style>
        .grid-view {
            max-height: 600px;
            height: auto;
        }

        .grid-view8 {
            max-height: 300px;
            height: auto;
            overflow-x: auto;
            overflow-y: auto;
        }

        .dt-buttons.btn-group {
            display: none;
        }

        .DTFC_LeftBodyWrapper {
            margin-top: -12px;
            overflow: hidden;
        }

        #ctl00_cph_righrbody_gv_attendance_filter {
            display: none;
        }
    </style>

    <style>
        .row {
            margin: 0px;
        }

        .nt_style {
            color: red;
            font: bold;
            text-align: center;
        }

        .text-red {
            color: red;
        }

        .wid {
            width: 120px;
        }

        .DTFC_LeftBodyLiner {
            overflow-x: hidden;
            top: -13px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container-fluid">

            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:Panel ID="Panel1" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                <div class="panel-heading">
                    <div class="row">
                        <div class="col-sm-1"></div>
                        <div class="col-sm-9">
                            <div style="text-align: center; color: #fff; font-size: small;"><b>Employee Self Service</b></div>
                        </div>
                        <div class="col-sm-2 text-right">
                            <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                                <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                            </asp:LinkButton>
                        </div>
               </div>
            </div>
            <br />
            <div class="row text-center">
            <div id="div_accept" style="text-align: center;font-size:x-large;" runat="server" visible="false" class="col-sm-12 col-xs-12 alert alert-success">
                <asp:Label ID="Accept" runat="server" Text="" Visible="false"></asp:Label>
            </div>
            <div id="div_reject" style="text-align: center" runat="server" visible="false" class="col-sm-12 col-xs-12 alert alert-danger">
                <asp:Label ID="Reject" runat="server" Text="" Visible="false"></asp:Label>
           
                    </div>
                </div>
                <br />
                <asp:Panel ID="panel_adhar_card" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                    <div class="row">
                        <br />
                        <div class="col-sm-3 col-xs-12"></div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Label runat="server" ID="lable_search" Font-Bold="true" Text="Enter Adhar Card Number :"></asp:Label>
                            <asp:TextBox runat="server" CssClass="form-control" ID="txt_search_adhar" MaxLength="12"></asp:TextBox>
                        </div>
                        <div class="col-sm-2 col-xs-12" style="margin-top: 1.2em;">
                            <asp:Button ID="btn_search" runat="server" class="btn btn-primary" Text="Apply" OnClick="btn_search_Click" />
                        </div>
                    </div>
                    <br />
                </asp:Panel>
                <asp:Panel ID="panel2" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                    <br />
                    <div class="container">
                        <div class="row">
                            <div class="col-sm-2 col-xs-12 ">
                                <b>Title :</b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_title" runat="server" class="form-control">
                                    <asp:ListItem Value="Select">Select</asp:ListItem>
                                    <asp:ListItem Value="Mr">Mr</asp:ListItem>
                                    <asp:ListItem Value="Mrs">Mrs</asp:ListItem>
                                     <asp:ListItem Value="Ms">Ms</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>First Name :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_eename" runat="server" CausesValidation="True" class="form-control text_box"
                                    MaxLength="50" meta:resourcekey="txt_eenameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Middle Name :</b>
                                <asp:TextBox ID="txt_middle_name" runat="server" CausesValidation="True" class="form-control text_box"
                                    MaxLength="50" meta:resourcekey="txt_eenameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Last Name :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_last_name" runat="server" CausesValidation="True" class="form-control text_box"
                                    MaxLength="50" meta:resourcekey="txt_eenameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12 ">
                                <b>Father / Husband Name : </b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_eefatharname" runat="server" CausesValidation="True" class="form-control text_box"
                                    MaxLength="50" meta:resourceKey="txt_eefatharnameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12 ">
                                <b>Relation :</b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_relation" runat="server" class="form-control">
                                    <asp:ListItem Value="Select">Select</asp:ListItem>
                                    <asp:ListItem Value="Father">Father</asp:ListItem>
                                    <asp:ListItem Value="Husband">Husband</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Date of Birth :</b>    <span class="text-red">*</span>

                                <asp:TextBox ID="txt_birthdate" runat="server" class="form-control date-picker"></asp:TextBox>
                            </div>

                            <div class="col-sm-2 col-xs-12">
                                <b>Gender :</b><span class="text-red">*</span>

                                <asp:DropDownList ID="ddl_gender" runat="server" class="form-control">
                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Male" Value="M"></asp:ListItem>
                                    <asp:ListItem Text="Female" Value="F"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                             <div class="col-sm-2 col-xs-12">
                                <b>Email-Id:  </b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_email" runat="server" class="form-control text_box" onblur="validateEmail(this);" MaxLength="70" meta:resourceKey="txt_email"></asp:TextBox>
                            </div>

                            <div class="col-sm-2 col-xs-12">
                                <b>Date of joining :</b>    <span class="text-red">*</span>

                                <asp:TextBox ID="txt_date_joining" runat="server" class="form-control date_join"></asp:TextBox>
                            </div>
                            <div id="designation" runat="server">
                             <div class="col-sm-2 col-xs-12">
                                <b>Designation :</b><span class="text-red">*</span>
                                   <asp:DropDownList ID="ddl_designation" runat="server" class="form-control" OnSelectedIndexChanged="ddl_designation_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Value="select">Select</asp:ListItem>
                                        <asp:ListItem Value="SO">Sales Officer</asp:ListItem>
                                        <asp:ListItem Value="JSO">Junior Sales Officer</asp:ListItem>
                                        <asp:ListItem Value="HA">Health Associate</asp:ListItem>
                                    </asp:DropDownList>
                            </div>
                                 <div class="col-sm-1 col-xs-12 " id="level_ddl" runat="server">
                                    <b>Days :</b><span class="text-red">*</span>
                                     <%--<asp:TextBox ID="ddl_level" runat="server" MaxLength="2" class="form-control text_box" onkeypress="return isNumber_bank(event);"></asp:TextBox>--%>
                                      <asp:DropDownList ID="ddl_level" runat="server" class="form-control">
                                        <asp:ListItem Value="">Select</asp:ListItem>
                                        <asp:ListItem Value="3">3</asp:ListItem>
                                        <asp:ListItem Value="5">5</asp:ListItem>
                                        <asp:ListItem Value="7">7</asp:ListItem>
                                        <asp:ListItem Value="10">10</asp:ListItem>
                                       <asp:ListItem Value="15">15</asp:ListItem>
                                       <asp:ListItem Value="20">20</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                    </div>
                    <br />
                </asp:Panel>
                <asp:Panel ID="panel3" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                    <br />
                    <div class="container">
                        <asp:UpdatePanel ID="UpdatePanel8" UpdateMode="Conditional" runat="server">
                                          <ContentTemplate>
                        <div class="row">
                             <div class="col-sm-2 col-xs-12">
                                <b>Present Address :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_presnt_add"
                                    runat="server" MaxLength="225" class="form-control pr_add text_box"
                                    onkeypress="return AllowAlphabet_address(event)"
                                    meta:resourcekey="txt_presentaddressResource1"></asp:TextBox><td class="labels">
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>State : </b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_state" runat="server" class="form-control" Width="100%" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>

                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>City :</b><span class="text-red">*</span>
                                <asp:DropDownList ID="txt_presentaddress" runat="server" class="form-control" Width="100%">
                                                      </asp:DropDownList>
                            </div>
                            

                            <div class="col-sm-2 col-xs-12">
                                <b>Pin code :</b><span class="text-red">*</span>
                                <asp:TextBox
                                    ID="txt_presentpincode" runat="server" class="form-control pr_pin text_box" onchange="return pincode_validation()"
                                    onkeypress="return isNumber(event)" MaxLength="6" meta:resourcekey="txt_presentpincodeResource1"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Mobile Number1 : </b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_mobilenumber" runat="server" class="form-control pr_mbno text_box"
                                    onkeypress="return isNumber(event)" MaxLength="10"
                                    meta:resourcekey="txt_mobilenumberResource1"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Mobile Number2 : </b>
                                <asp:TextBox ID="pre_mobileno_1" runat="server" class="form-control pr_mbno text_box"
                                    onkeypress="return isNumber(event)" MaxLength="10"
                                    meta:resourcekey="txt_mobilenumberResource1"></asp:TextBox>
                            </div>
                        </div>
                    </ContentTemplate>
                            </asp:UpdatePanel>
                    </div>
                    <br />
                </asp:Panel>
                <asp:Panel ID="panel4" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                    <br />
                    <div class="container">
                        <div class="row">
                            
                            <div class="col-sm-3 col-xs-12">
                                <b>Aadhar Card :</b> <span class="text-red">*</span>

                                <asp:TextBox ID="txt_ptaxnumber" onkeypress="return isNumber(event,this);" runat="server" class="form-control text_box" MaxLength="12"
                                    meta:resourcekey="txt_ptaxnumberResource1"></asp:TextBox>
                            </div>

                            <div class="col-sm-3 col-xs-12">
                                <b>PAN Number : </b><span class="text-red">*</span>

                                <asp:TextBox ID="txt_pan_new_num" runat="server" class="form-control" Width="100%"  MaxLength="10"
                                    meta:resourcekey="txt_joiningdateResource1" ></asp:TextBox>
                            </div>
                            <div class="col-sm-4 col-xs-12">
                                <b>Nationality :  </b><span class="text-red">*</span>

                                <asp:TextBox ID="txt_Nationality" runat="server" CssClass="form-control txt_Nationality"
                                    class="text_box" Text="INDIAN" onkeypress="return AllowAlphabet(event)" MaxLength="20"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <br />
                </asp:Panel>
                <asp:Panel ID="panel5" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                    <br />
                    <div class="container">
                        <div class="row">
                            <div class="col-sm-3 col-xs-12">
                                <b>Bank Account Holder Name :</b>  <span style="color: red">*</span>


                                <asp:TextBox ID="txt_bankholder" runat="server" class="form-control text_box" MaxLength="50" meta:resourcekey="txt_pfbanknameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-3 col-xs-12">
                                <b>Bank Name : </b><span class="text-red">*</span>

                                <asp:TextBox ID="txt_bankname" runat="server" class="form-control text_box" MaxLength="50" meta:resourcekey="txt_pfbanknameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-3 col-xs-12">
                                <b>Bank A/C Number :</b><span style="color: red">*</span>


                                <asp:TextBox ID="txt_originalbankaccountno" runat="server" class="form-control text_box"
                                    meta:resourceKey="txt_employeeaccountnumberResource1" MaxLength="20" onkeypress="return isNumber_bank(event);"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>IFSC Code :</b><span style="color: red">*</span>
                            </div>

                            <div class="col-sm-3 col-xs-12">
                                <asp:TextBox ID="txt_ifsccode" runat="server" class="form-control text_box" MaxLength="11"
                                    meta:resourceKey="txt_pfifsccodeResource1" onkeypress="return AllowAlphabet_Number(event,this);" onchange="return valid_ifcs();"></asp:TextBox>
                            </div>
                            
                            <div class="col-sm-3 col-xs-12">
                                <b>Nominee Name :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_nomineename" runat="server" class="form-control text_box"
                                    meta:resourceKey="txt_pfnomineenameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-3 col-xs-12">
                                <b>Nominee Relation :</b>
                               <%-- <asp:TextBox ID="txt_pfnomineerelation" runat="server" class="form-control text_box" MaxLength="20" meta:resourceKey="txt_pfnomineerelationResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>--%>
                            <asp:DropDownList ID="txt_pfnomineerelation" runat="server" class="form-control">
                                          <asp:ListItem Text="Select Nominee Relation" Value="0"></asp:ListItem>
                                          <asp:ListItem Text="Father" Value="F"></asp:ListItem>
                                          <asp:ListItem Text="Mother" Value="M"></asp:ListItem>
                                        <asp:ListItem Text="Brother" Value="B"></asp:ListItem>
                                    <asp:ListItem Text="Sister" Value="S"></asp:ListItem>
                                    <asp:ListItem Text="Wife" Value="W"></asp:ListItem>
                                <asp:ListItem Text="Husband" Value="H"></asp:ListItem>
                                 <asp:ListItem Text="Son" Value="Son"></asp:ListItem>
                                      </asp:DropDownList>
                            </div>
                            <div class="col-sm-3 col-xs-12">
                                <b>Nominee Birth Date :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_bdate" runat="server" class="form-control date-picker" meta:resourceKey="txt_pfbdateResource1" Width="294"></asp:TextBox>

                            </div>
                            
                            
                        </div>
                    </div>
                    <br />
                </asp:Panel>
                <asp:Panel ID="panel6" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                    <br />
                    <div class="container">
                        <div class="row">
                            <div class="col-sm-6 col-xs-12">
                                <b>Qualification1 :</b>

                                <asp:TextBox ID="txt_qualification_1" runat="server" CssClass="form-control" class="text_box" placeholder="10'th" ReadOnly="true"  onkeypress="return AllowAlphabet_address(event)" MaxLength="20"></asp:TextBox>
                            </div>
                            <div class="col-sm-4 col-xs-12">
                                <b>Year of passing :</b>

                                <asp:TextBox ID="txt_year_of_passing_1" onkeypress="return isNumber(event)" MaxLength="4" class="text_box" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>


                          <div class="col-sm-2 col-xs-12" id="first_upload" runat="server">
                                        <span><b>File to Upload :</b></span>
                                        <asp:FileUpload ID="document1_file" runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" />
                                        <b style="color: #f00; text-align: center">Note :</b> <span style="font-size: 8px; font-weight: bold;">Only JPG, PNG and PDF files will be uploaded.</span>
                                    </div>




                        </div>
                        <div class="row">
                            <br />
                            <div class="col-sm-6 col-xs-12">
                                <b>Qualification2 :</b>
                                <asp:TextBox ID="txt_qualification_2" runat="server" CssClass="form-control" class="text_box" MaxLength="15" onkeypress="return AllowAlphabet_address(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-4 col-xs-12">
                                <b>Year of passing :</b>
                                <br />
                                <asp:TextBox ID="txt_year_of_passing_2" onkeypress="return isNumber(event)" class="text_box" MaxLength="4" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                             <div class="col-sm-2 col-xs-12" id="second_upload" runat="server">
                                        <span><b>File to Upload :</b></span>
                                        <asp:FileUpload ID="document2_file" runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" />
                                        <b style="color: #f00; text-align: center">Note :</b> <span style="font-size: 8px; font-weight: bold;">Only JPG, PNG and PDF files will be uploaded.</span>
                                    </div>
                        </div>
                        <div class="row">
                            <br />
                            <div class="col-sm-6 col-xs-12">
                                <b>Qualification3 :</b>
                                <asp:TextBox ID="txt_qualification_3" runat="server" CssClass="form-control" class="text_box"
                                    onkeypress="return AllowAlphabet_address(event)" MaxLength="20"></asp:TextBox>
                            </div>
                            <div class="col-sm-4 col-xs-12">
                                <b>Year of passing :</b>
                                <br />
                                <asp:TextBox ID="txt_year_of_passing_3" onkeypress="return isNumber(event)" class="text_box"
                                    runat="server" CssClass="form-control" MaxLength="4"></asp:TextBox>
                            </div>
                             <div class="col-sm-2 col-xs-12" id="third_upload" runat="server">
                                        <span><b>File to Upload :</b></span>
                                        <asp:FileUpload ID="document3_file" runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" />
                                        <b style="color: #f00; text-align: center">Note :</b> <span style="font-size: 8px; font-weight: bold;">Only JPG, PNG and PDF files will be uploaded.</span>
                                    </div>
                        </div>
                    </div>
                    <br />
                </asp:Panel>
                <asp:Panel ID="panel7" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                    <br />
                    <div class="container">
                         <div id="dialog"></div>

                        <div class="col-sm-2 col-xs-12">
                            <b>Original Photo(Passport Size) :</b><span class="text-red">*</span>&nbsp;&nbsp;Note : This Photo will be printed on your ID Card.
                            <br /> 
                            <asp:Label ID="lbl_originalphoto" runat="server" Text="Employee Photo Uploaded" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="originalphoto" runat="server" meta:resourcekey="photo_uploadResource1" />
                           <%-- <asp:LinkButton ID="link_originalphoto" Text="Download" runat="server" CommandArgument="_20"></asp:LinkButton>--%>
                        <asp:LinkButton ID="image21_click" Text="Download" runat="server" OnClick="image21_click_Click" ></asp:LinkButton>
                             </div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Image ID="Image21" runat="server" Width="100px" Height="100px" ImageUrl="~/Images/placeholder.png" Style="margin-left: 10em;" />
                        </div>
                        <div class="col-sm-2"></div>
                        <div class="col-sm-2 col-xs-12">
                            <b>Original Aadhar Card :</b><span class="text-red">*</span>
                            <br />
                            <asp:Label ID="lbl_originaladharcard" runat="server" Text="Employee AADHAR Card Uploaded" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="original_adharcard_upload" runat="server" meta:resourcekey="bank_uploadResource1" />

                            <asp:LinkButton ID="link_image22" Text="Download" runat="server" OnClick="link_image22_Click" ></asp:LinkButton>

                           <%-- <asp:LinkButton ID="link_original_adharcard_upload" Text="Download" runat="server" CommandArgument="_21"></asp:LinkButton>--%>
                        </div>
                        <div class="col-sm-2 col-xs-12">

                          <asp:Image ID="Image22" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image2Resource1" Width="100px" Height="100px" ImageUrl="~/Images/passbook.jpg" />
                        </div>
                        
                        <div class="col-sm-2 col-xs-12">
                            <b>Pan Card :</b><span class="text-red">*</span>
                            <br />
                            <asp:Label ID="l_adhar_pan_upload" runat="server" Text="Employee PAN Card Uploaded" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="adhar_pan_upload" runat="server" meta:resourcekey="adhar_pan_uploadResource1" />

                            <asp:LinkButton ID="link_imagebutton" Text="Download" runat="server" OnClick="link_imagebutton_Click" ></asp:LinkButton>
                          <%--  <asp:LinkButton ID="link_adhar_pan_upload" Text="Download" runat="server" CommandArgument="_2"></asp:LinkButton>--%>
                            <br />

                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Image ID="ImageButton1" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image1Resource1" Width="100px" Height="100px" ImageUrl="~/Images/pan.jpg" />
                        </div>
                        <div class="col-sm-2"></div>
                        <div class="col-sm-2 col-xs-12">
                            <b>Bank Passbook / Cheque : </b><span class="text-red">*</span>
                            <br />
                            <asp:Label ID="lbl_bank_passbook" runat="server" Text="Bank Passbook" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="bank_passbook" runat="server" meta:resourcekey="Police_document_uploadResource1" />
                        
                             <asp:LinkButton ID="link_bank" Text="Download" runat="server" OnClick="link_bank_Click" ></asp:LinkButton>
                            
                              <%--  <asp:LinkButton ID="link_bank_passbook" Text="Download" runat="server" CommandArgument="_24"></asp:LinkButton>--%>
                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Image ID="Image25" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image13Resource1" Width="100px" Height="100px" ImageUrl="~/Images/certificate.jpg" />
                        </div>




                         <div class="col-sm-2 col-xs-12">
                            <b> Education Proof : </b><span class="text-red">*</span>
                            <br />
                            <asp:Label ID="lbl_other1" runat="server" Text="Other1" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="other_1" runat="server" meta:resourcekey="Police_document_uploadResource1" />
                        
                             <asp:LinkButton ID="link_other1" Text="Download" runat="server" OnClick="link_other1_Click" ></asp:LinkButton>
                            
                              <%--  <asp:LinkButton ID="link_bank_passbook" Text="Download" runat="server" CommandArgument="_24"></asp:LinkButton>--%>
                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Image ID="Img_other1" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image13Resource1" Width="100px" Height="100px" ImageUrl="~/Images/certificate.jpg" />
                        </div>

                        <div class="col-sm-2"></div>

                         <div class="col-sm-2 col-xs-12">
                            <b> Address Proof : </b><span class="text-red">*</span>
                            <br />
                            <asp:Label ID="lbl_other2" runat="server" Text="Other1" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="other_2" runat="server" meta:resourcekey="Police_document_uploadResource1" />
                        
                             <asp:LinkButton ID="link_other2" Text="Download" runat="server" OnClick="link_other2_Click"></asp:LinkButton>
                            
                              <%--  <asp:LinkButton ID="link_bank_passbook" Text="Download" runat="server" CommandArgument="_24"></asp:LinkButton>--%>
                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Image ID="Image_other2" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image13Resource1" Width="100px" Height="100px" ImageUrl="~/Images/certificate.jpg" />
                        </div>




                           <div class="col-sm-2 col-xs-12">
                            <b> Other3 : </b>
                            <br />
                            <asp:Label ID="lbl_other3" runat="server" Text="Other1" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="other_3" runat="server" meta:resourcekey="Police_document_uploadResource1" />
                        
                             <asp:LinkButton ID="link_other3" Text="Download" runat="server" OnClick="link_other3_Click" ></asp:LinkButton>
                            
                              <%--  <asp:LinkButton ID="link_bank_passbook" Text="Download" runat="server" CommandArgument="_24"></asp:LinkButton>--%>
                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Image ID="Image_other3" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image13Resource1" Width="100px" Height="100px" ImageUrl="~/Images/certificate.jpg" />
                        </div>

                        <div class="col-sm-2"></div>

                         <div class="col-sm-2 col-xs-12">
                            <b> Other4 : </b>
                            <br />
                            <asp:Label ID="lbl_other4" runat="server" Text="Other1" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                            <asp:FileUpload ID="other_4" runat="server" meta:resourcekey="Police_document_uploadResource1" />
                        
                             <asp:LinkButton ID="link_other4" Text="Download" runat="server"  OnClick="link_other4_Click"></asp:LinkButton>
                            
                              <%--  <asp:LinkButton ID="link_bank_passbook" Text="Download" runat="server" CommandArgument="_24"></asp:LinkButton>--%>
                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <asp:Image ID="Image_other4" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image13Resource1" Width="100px" Height="100px" ImageUrl="~/Images/certificate.jpg" />
                        </div>






                       <%-- ////--%>
                        <div class="col-sm-2 col-xs-12" style="visibility:hidden">
                            <b>Scanned Offer Letter :</b>
                            <br />
                            <asp:Label ID="Label1" runat="server" Text="Sanned Offer Letter" ForeColor="#00ff00" Visible="false"></asp:Label>
                        </div>
                        <div class="col-sm-1 col-xs-12" style="visibility:hidden">
                            <asp:FileUpload ID="FileUpload1" runat="server" meta:resourcekey="Police_document_uploadResource1" />
                           <%-- <asp:LinkButton ID="LinkButton2" Text="Download" runat="server" CommandArgument="_24"></asp:LinkButton>--%>
                        </div>
                        <div class="col-sm-2 col-xs-12" style="visibility:hidden">
                            <asp:ImageButton ID="ImageButton2" Style="margin-left: 10em;" runat="server" meta:resourcekey="Image13Resource1" Width="100px" Height="100px" ImageUrl="~/Images/certificate.jpg" />
                        </div>

                    </div>

                </asp:Panel>
                <asp:Panel ID="panel8" runat="server" CssClass="panel panel-primary" Style="background-color: beige;">
                    <br />
                    <div class="row text-center">
                        <%-- <asp:Button ID="btn_save" runat="server" Text="Save" OnClientClick="return save_validation();" class="btn btn-primary"
                              OnClick="btn_save_Click" />--%>
                        <asp:Button ID="btn_save_as_drift" runat="server" Text="Save As Draft " class="btn btn-primary"
                            OnClick="btn_SaveAsdraft_Click"/>
                        <asp:Button ID="btn_update" runat="server" Text="Final Send" class="btn btn-primary"
                            OnClick="btn_update_Click" OnClientClick="return save_validation();"/>
                        <asp:Button
                            ID="btncloselow" runat="server" class="btn btn-danger" OnClick="btncloselow_Click"
                            Text="Close" CausesValidation="False"
                            meta:resourcekey="btncloseResource1" />
                    </div>
                    <br />
                </asp:Panel>

               
                <br />



            </asp:Panel>
        </div>
    </form>
</body>
</html>







