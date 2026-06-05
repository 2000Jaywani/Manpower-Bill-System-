<%@ Page Language="C#" AutoEventWireup="true" CodeFile="bm_employee_details.aspx.cs" Inherits="bm_employee_details" MasterPageFile="~/MasterPage.master" EnableEventValidation="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

  <asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Cluster Manager Desk</title>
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
        <script src="js/dataTables.fixedColumns.min.js"></script>
   <link href="css/fixedColumns.dataTables.min.css" rel="stylesheet" type="text/css" />
    <style>
        .grid-view {
            overflow-x: hidden;
            overflow-y: hidden;
            font-family: Verdana;
        }

        .grid-view {
            max-height: 600px;
            height: auto;
            overflow-x: auto;
            overflow-y: auto;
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
    <script type="text/javascript">
        function unblock() {
            $.unblockUI();
        }
        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
            var st = $(this).find("input[id*='HiddenField1']").val();
            if (st == null)
                st = 0;


        });

        $(document).ready(function () {


            var table = $('#<%=gv_attendance.ClientID%>').DataTable({
                "responsive": true,
                "sPaginationType": "full_numbers",
                scrollY: "310px",
                scrollX: true,
                scrollCollapse: true,
                paging: false,
                fixedColumns: {
                    leftColumns: 2,

                }


            });

            table.buttons().container()
              .appendTo('#<%=gv_attendance.ClientID%>_wrapper .col-sm-6:eq(0)');





            $.fn.dataTable.ext.errMode = 'none';

            var table = $('#<%=gv_RMEmployee_Details.ClientID%>').DataTable({
                "responsive": true,
                "sPaginationType": "full_numbers",
                buttons: [
                  {
                      extend: 'csv',
                      exportOptions: {
                          columns: ':visible'
                      }
                  },
                  {
                      extend: 'print',
                      exportOptions: {
                          columns: ':visible'
                      }
                  },
                  {
                      extend: 'copyHtml5',
                      exportOptions: {
                          columns: ':visible'
                      }
                  },
                  'colvis'
                ]

            });

            table.buttons().container()
              .appendTo('#<%=gv_RMEmployee_Details.ClientID%>_wrapper .col-sm-6:eq(0)');


            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: "1990:+0",
                showButtonPanel: true,
                dateFormat: 'mm/yy',
                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-month :selected").val();
                    var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                    $(this).datepicker('setDate', new Date(year, month, 1));
                }
            });
            $('.date-picker').focus(function () {
                $(".ui-datepicker-calendar").hide();

            });
            $(".date-picker").attr("readonly", "true");
            //vikas01/11

            $(".date-picker1").datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: 0,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                onSelect: function (selected) {
                    //$(".date-picker").datepicker("option", "minDate", selected)
                }
            });


            $(".date-picker1").attr("readonly", "true");

            function R_validation2() {

                var r = confirm("Are you Sure You Want to Reject Branch");
                if (r == true) {

                    $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

                }
                else {
                    alert("Record not Available");
                }
                return r;
            }

        });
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
        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
            var st = $(this).find("input[id*='HiddenField1']").val();
            if (st == null)
                st = 0;


        });
        function validate() {

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            return true;


        }

        function open_ess_validation() {


            var txt_eename = document.getElementById('<%=txt_eename.ClientID %>');
         if (txt_eename.value == "") {
             alert("Please Enter Employee Name");
             txt_eename.focus();
             return false;
         }
         var txt_mobile = document.getElementById('<%=txt_mobile.ClientID %>');
            var val = txt_mobile.value
            if (/^\d{10}$/.test(val)) {
                // value is ok, use it
            } else {
                alert("Invalid Mobile Number;Mobile Number must be ten digits")
                txt_mobile.focus()
                return false
            }
            if (txt_mobile.value.length != 10) {
                alert("Please Enter Mobile Number");
                txt_mobile.focus();
                return false;
            }
            var txt_email = document.getElementById('<%=txt_email.ClientID %>');
         if (txt_email.value == "") {
             alert("Please Enter Email Id");
             txt_email.focus();
             return false;
         }
         var filter = /^([a-zA-Z0-9_.-])+@(([a-zA-Z0-9-])+.)+([a-zA-Z0-9]{2,4})+$/;
         if (!filter.test(txt_email.value)) {
             alert('Please provide a valid email address');
             txt_email.focus;
             return false;
         }
         var ddl_designation = document.getElementById('<%=ddl_designation.ClientID %>');
            var Selected_ddl_designation = ddl_designation.options[ddl_designation.selectedIndex].text;


         if (Selected_ddl_designation == "Select") {
             alert("Please Select Designtion");
             ddl_designation.focus();
             return false;
         }
         var ddl_rm = document.getElementById('<%=ddl_rm.ClientID %>');
         var Selected_ddl_rm = ddl_rm.options[ddl_rm.selectedIndex].text;

         var ddl_unit = document.getElementById('<%=ddl_unit.ClientID %>');
            var Selected_ddl_unit = ddl_unit.options[ddl_unit.selectedIndex].text;

            if (Selected_ddl_designation != "Health Associate") {
                if (Selected_ddl_unit == "Select") {
                    alert("Please Select Branch Name");
                    ddl_unit.focus();
                    return false;
                }
            }

         if (Selected_ddl_designation == "Health Associate") {
             if (Selected_ddl_rm == "Select") {
                 alert("Please Select RM");
                 ddl_rm.focus();
                 return false;
             }
         }
         var ddl_level = document.getElementById('<%=ddl_level.ClientID %>');
         var Selected_ddl_level = ddl_level.options[ddl_level.selectedIndex].text;

         if (Selected_ddl_designation == "Junior Sales Officer") {
             if (Selected_ddl_level == "Select") {
                 alert("Please Select Days");
                 ddl_level.focus();
                 return false;
             }
         }

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;

        }
        function valid_upload() {
            var document1_file = document.getElementById('<%=document1_file.ClientID %>');
            if (document1_file.value == "") {
                alert("Please Upload File");
                document1_file.focus();
                return false;
            }
            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
        function valid_upload1() {

            var document1_upload = document.getElementById('<%=FileUpload1.ClientID %>');
            if (document1_upload.value == "") {
                alert("Please Upload File");
                document1_upload.focus();
                return false;
            }



        }

        function send_link_validation() {
           



            var txt_eename = document.getElementById('<%=txt_eename.ClientID %>');
            if (txt_eename.value == "") {
                alert("Please Enter Employee Name");
                txt_eename.focus();
                return false;
            }
            var txt_mobile = document.getElementById('<%=txt_mobile.ClientID %>');
            var val = txt_mobile.value
            if (/^\d{10}$/.test(val)) {
                // value is ok, use it
            } else {
                alert("Invalid Mobile Number;Mobile Number must be ten digits")
                txt_mobile.focus()
                return false
            }
            if (txt_mobile.value.length != 10) {
                alert("Please Enter Mobile Number");
                txt_mobile.focus();
                return false;
            }

         var txt_email = document.getElementById('<%=txt_email.ClientID %>');
            if (txt_email.value == "") {
                alert("Please Enter Email Id");
                txt_email.focus();
                return false;
            }
            var filter = /^([a-zA-Z0-9_.-])+@(([a-zA-Z0-9-])+.)+([a-zA-Z0-9]{2,4})+$/;
            if (!filter.test(txt_email.value)) {
                alert('Please provide a valid email address');
                txt_email.focus;
                return false;
            }
            var ddl_designation = document.getElementById('<%=ddl_designation.ClientID %>');
         var Selected_ddl_designation = ddl_designation.options[ddl_designation.selectedIndex].text;


            if (Selected_ddl_designation == "Select") {
                alert("Please Select Designtion");
                ddl_designation.focus();
                return false;
            }
            var ddl_rm = document.getElementById('<%=ddl_rm.ClientID %>');
            var Selected_ddl_rm = ddl_rm.options[ddl_rm.selectedIndex].text;

            var ddl_unit = document.getElementById('<%=ddl_unit.ClientID %>');
            var Selected_ddl_unit = ddl_unit.options[ddl_unit.selectedIndex].text;

            if (Selected_ddl_designation != "Health Associate") {
                if (Selected_ddl_unit == "Select") {
                    alert("Please Select Branch Name");
                    ddl_unit.focus();
                    return false;
                }
            }

            if (Selected_ddl_designation == "Health Associate") {
                if (Selected_ddl_rm == "Select") {
                    alert("Please Select RM");
                    ddl_rm.focus();
                    return false;
                }
            }

            var ddl_level = document.getElementById('<%=ddl_level.ClientID %>');
            var Selected_ddl_level = ddl_level.options[ddl_level.selectedIndex].text;
        
            if (Selected_ddl_designation == "Junior Sales Officer") {
             if (Selected_ddl_level == "Select") {
                 alert("Please Select Days");
                 ddl_level.focus();
                 return false;
             }
         }
         $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
         return true;

        }
        function Req_validation() {


            var txttodate = document.getElementById('<%=txttodate.ClientID %>');
            if (txttodate.value == "") {
                alert("Please Select Month/Year");
                txttodate.focus();
                return false;
            }
            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;

        }
    </script>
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

    <script>
        function openWindow() {
            window.open("html/reliance_image_upload.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }

    </script>
       <style>
           .grid-view {
               overflow-x: hidden;
               overflow-y: hidden;
               font-family: Verdana;
           }

           .grid-view {
               max-height: 600px;
               height: auto;
               overflow-x: auto;
               overflow-y: auto;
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
       <script>
           function ShowPopup() {
               $("#btnShowPopup").click();
           }
           function callfnc() {
               document.getElementById('<%= Button5.ClientID %>').click();
        }

        $(function () {


            $('.details').click(function () {

                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            });

        });
    </script>
        <style type="text/css">
        .Background {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .Popup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
        }

        .lbl {
            font-size: 16px;
            font-style: italic;
            font-weight: bold;
        }

       
    </style>
      </asp:Content>
 <asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel_heading" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-lg-11 col-md-11 col-sm-11 col-xs-12">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Cluster Manager Desk</b> </div>
                    </div>
                    <div class="col-lg-1 col-md-1 col-sm-1 col-xs-12 text-right">
                        <asp:LinkButton ID="panImgLnkBtn" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <div id="tabs" style="background: beige;">
                <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                <ul>
                    <li><a id="A2" href="#menu0" runat="server">Send Link</a></li>
                    <li><a id="A9" href="#menu1" runat="server">Approval</a></li>
                    <li><a href="#menu2" id="A1" runat="server">Summary Report</a></li>
                </ul>
               <div id="menu0">
            <div class="panel-body">
                <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding:15px 15px 15px 15px; margin-bottom:20px; margin-top:20px">
                    <div class="row">
                        <div class="col-sm-2 col-xs-12">
                            <b>Branch Name :</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_unit" runat="server" class="form-control">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <b>Select RM Name :</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_rm" runat="server" class="form-control">
                                <%--<asp:ListItem Value="select">Select</asp:ListItem>--%>
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-2 col-xs-12">
                            <b>Employee Name :</b><span class="text-red">*</span>
                            <asp:TextBox ID="txt_eename" runat="server" CausesValidation="True" class="form-control text_box"
                                MaxLength="50" meta:resourcekey="txt_eenameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                        </div>
                        <div class="col-sm-2 col-xs-12 ">
                            <b>Mobile No. : </b><span class="text-red">*</span>
                            <asp:TextBox ID="txt_mobile" runat="server" CausesValidation="True" class="form-control text_box"
                                meta:resourceKey="txt_eefatharnameResource1" onkeypress="return isNumber(event)" MaxLength="10"></asp:TextBox>
                        </div>
                        <div class="col-sm-2 col-xs-12 ">
                            <b>Email ID : </b><span class="text-red">*</span>
                            <asp:TextBox ID="txt_email" runat="server" CausesValidation="True" class="form-control text_box"
                                MaxLength="50" meta:resourceKey="txt_eefatharnameResource1"></asp:TextBox>
                        </div>
                        <div class="col-sm-2 col-xs-12 ">
                            <b>Designation :</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_designation" runat="server" class="form-control" OnSelectedIndexChanged="ddl_designation_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="select">Select</asp:ListItem>
                                <asp:ListItem Value="SO">Sales Officer</asp:ListItem>
                                <asp:ListItem Value="JSO">Junior Sales Officer</asp:ListItem>
                                <asp:ListItem Value="HA">Health Associate</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                     <br />
                    <div class="row">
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
                    <br />
                    <br />
                     <div class="row text-center">
                <asp:Button ID="btn_submit" runat="server" class="btn btn-primary" OnClick="btn_submit_Click" Text=" Send Link" style="width:100px;" OnClientClick="return send_link_validation();" />
                    <asp:Button ID="btn_open_ess" runat="server" class="btn btn-primary" OnClick="btn_open_ess_Click" Text=" Add Details" style="width:120px;" OnClientClick ="return open_ess_validation();"/>
                <asp:Button ID="btnclose" runat="server" class="btn btn-danger" Text="Clear" OnClick="btnclose_Click" />
                         </div>
           
                </div>
            </div>
            <br />

            
                          
                </div> 
                <div id="menu1">
                    <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding:15px 15px 15px 15px; margin-bottom:20px; margin-top:20px">
                <div class="row">
                      <div class="col-sm-2 col-xs-12">
                                <b>Select Type For Approval :</b><span class="text-red">*</span>
                               <asp:DropDownList ID="ddl_approval_type" runat="server" class="form-control" OnSelectedIndexChanged="ddl_approval_type_SelectedIndexChanged" AutoPostBack="true">
                                  <asp:ListItem Value="select">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Offer Letter Approval</asp:ListItem>
                                    <asp:ListItem Value="2">Attedance Approval</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                    <div class="col-sm-2 col-xs-12" id="rm_ddl" runat="server">
                                <b>Select RM:</b><span class="text-red">*</span>
                               <asp:DropDownList ID="ddl_rm_offer_letter" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_rm_offer_letter_SelectedIndexChanged">
                                  <asp:ListItem Value="select">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                    </div>
                     <br />
                        <br />
                             <asp:Panel ID="Panel_1" runat="server" CssClass="grid-view">
                 <div class="container-fluid">
                                <div class="row text-center">
                                    <h3>Employee Details</h3>
                                </div>
                                <asp:GridView ID="gv_RMEmployee_Details" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table"
                                     OnRowDataBound="gv_RMEmployeeExcel_RowDataBound" DataKeyNames="emp_name" OnPreRender="gv_RMEmployee_Details_PreRender">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <EditRowStyle BackColor="#999999" />

                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" Width="50" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                    <Columns>
                                       <%-- <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chk_gv_header" runat="server" Text=" SELECT " />
                                                
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_client" runat="server" CssClass="center-block" />
                                            </ItemTemplate>
                                        <%--</asp:TemplateField>--%>
                                         <asp:BoundField DataField="cluster_name" HeaderText="CLUSTER NAME"
                                            SortExpression="cluster_name" />
                                         <asp:BoundField DataField="rm_name" HeaderText="RM NAME"
                                            SortExpression="rm_name" />
                                         <asp:BoundField DataField="so_jso_name" HeaderText="SO/JSO NAME"
                                            SortExpression="so_jso_name" />
                                        <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE"
                                            SortExpression="emp_code" />
                                        <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME"
                                            SortExpression="emp_name" />
                                        <asp:BoundField DataField="date_of_birth" HeaderText="DOB"
                                            SortExpression="date_of_birth" />
                                        <asp:BoundField DataField="designation" HeaderText="Designation"
                                            SortExpression="designation" />
                                        <asp:BoundField DataField="gender" HeaderText="Gender"
                                            SortExpression="gender" />
                                        <asp:BoundField DataField="email_id" HeaderText="Email id"
                                            SortExpression="email_id" />
                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile No"
                                            SortExpression="mob_no2" />
                                       <%-- <asp:TemplateField HeaderText="OFFER ">
                                            <ItemStyle Width="20px" />
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_reject" runat="server" Style="color: white;width:120px;" CausesValidation="false" Text="Approve" CommandArgument='<%#Eval("id")+","+Eval("email_id")+","+Eval("emp_name") %>' CommandName="reject" OnCommand="lnk_reject_Command" CssClass="btn btn-primary" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:BoundField DataField="id" HeaderText="ID"
                                            SortExpression="id" />
                                         <asp:BoundField DataField="send_email_flag" HeaderText="STATUS"
                                            SortExpression="send_email_flag" />
                                        <asp:BoundField DataField="last_updated" HeaderText="Last Updated"
                                            SortExpression="last_updated" />
                                        <asp:BoundField DataField="In_Bucket" HeaderText="In Bucket"
                                        SortExpression="In_Bucket" />
                                          <asp:BoundField DataField="rejected_reason" HeaderText="Rejected Reason"
                                        SortExpression="rejected_reason" />
                                         <asp:TemplateField HeaderText="View History">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkView" CssClass="details" OnClick="lnkView_Click"><h5>View History</h5></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                     </div>
                            </asp:Panel>
                            <div class="row text-center">
                    <%--Please dont delete this 3 Buttons...Vinod --%>
                    <asp:Button ID="Button2" runat="server" CssClass="hidden" Text="Claim Expense" />
                    <asp:Button ID="Button3" runat="server" CssClass="hidden" Text="Add New Travelling Plan" />
                    <asp:Button ID="Button5" runat="server" CssClass="hidden" OnClick="Button4_Click" />

                   
                    <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel4" TargetControlID="Button3"
                        CancelControlID="Button4" BackgroundCssClass="Background">
                    </cc1:ModalPopupExtender>
                    <asp:Panel ID="Panel4" runat="server" CssClass="Popup" Style="display: none; border-radius:10px; padding:10px 10px 10px 10px">
                        <iframe style="width: 800px; height: 500px; background-color: #fff;" id="Iframe1" src="offer_letter_details.aspx" runat="server"></iframe>
                        <div class="row text-center">
                            <asp:Button ID="Button4" CssClass="btn btn-danger" OnClick="Button4_Click1" OnClientClick="callfnc()" runat="server" Text="Close" />
                        </div>

                        <br />

                    </asp:Panel>
                </div>
                        <asp:Panel ID="Panel_2" runat="server">
                             <div class="container-fluid">

                        <div class="row">
                            <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>--%>
                            <div class="col-sm-2 col-xs-12">
                                <b>Month / Year :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txttodate" runat="server" Visible="true" class="form-control date-picker text_box"></asp:TextBox>

                            </div>
                             <div class="col-sm-2 col-xs-12">
                                <b>Branch Name :</b> <span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_branch_name" onchange="validate();" AutoPostBack="true"  runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_branch_name_SelectedIndexChanged">
                                   <%-- <asp:ListItem Value="0">Select</asp:ListItem>--%>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>RM Name :</b> <span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_rm_bm" onchange="validate();" AutoPostBack="true"  runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_rm_bm_SelectedIndexChanged">
                                   <%-- <asp:ListItem Value="0">Select</asp:ListItem>--%>
                                </asp:DropDownList>
                            </div>
                           <%-- <div class="col-sm-2 col-xs-12">
                                <b>Client Name :</b> <span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_client" onchange="validate();" DataValueField="client_code" DataTextField="client_name" AutoPostBack="true" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>State :</b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_state" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true" />
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Branch Name :</b> <span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_unitcode" runat="server" class="form-control text_box">
                                </asp:DropDownList>
                            </div>--%>
                            <%--</ContentTemplate>
                </asp:UpdatePanel>--%>

                            <div class="col-sm-4 col-xs-12">
                                <br />
                                <asp:Button ID="emp_btn_process" runat="server" Text="Process" class="btn btn-primary" OnClientClick="return Req_validation();" OnClick="emp_btn_process_Click" />
                                <asp:Button ID="btn_attendance" runat="server" Text="Download Attendance" Style="width:220px;" class="btn btn-primary" OnClientClick="return req_validation();" OnClick="btn_attendance_Click" width="22%"/>


                               <asp:Button ID="btn_add_emp" runat="server" Text="Add Employee" class="btn btn-primary" Visible="false" />
                               <%-- <asp:Button ID="btn_reports" runat="server" Text="Reports" class="btn btn-primary" OnClick="btn_reports_Click" />--%>
                                <asp:Button ID="Button1" runat="server" Text="Close" class="btn btn-danger" OnClick="Button1_Click" />
                            </div>



                            <cc1:ModalPopupExtender ID="ModalPopupExtender2" runat="server" PopupControlID="Panel9" TargetControlID="btn_add_emp"
                                CancelControlID="Button9" BackgroundCssClass="Background">
                            </cc1:ModalPopupExtender>
                            <asp:Panel ID="Panel9" runat="server" CssClass="Popup" Style="display: none">
                                <iframe style="width: 800px; height: 350px; background-color: #fff;" id="Iframe2" src="add_emp.aspx" runat="server"></iframe>
                                <div class="row text-center">
                                    <asp:Button ID="Button9" CssClass="btn btn-danger" OnClientClick="callfnc2()" runat="server" Text="Close" />
                                </div>

                                <br />

                            </asp:Panel>
                            <div class="container-fluid">

                      <%--  <div class="row">--%>
                            <div class="col-sm-8 col-xs-12"></div>
                            <div class="col-sm-4 col-xs-12">
                                <div style="max-height: 200px; overflow-y: auto; overflow-x: hidden;">
                                    <asp:Panel ID="Notification_panel" runat="server">

                                      <table border="1" class="table table-striped">
                                            <tr style="background-color: #eeeaea">
                                                <th>Emp Count</th>
                                                <th style="text-align: center">Notification</th>
                                                 <th>RM Count</th>
                                               <%-- <th>Emp Count</th>--%>
                                            </tr>
                                            <tr>
                                                <asp:Panel ID="panel_deployment1" runat="server">
                                                    <td class="nt_style"><%=approve_by_rm %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_approve_rm"><b>Attedance Approve By RM</b></a></td>
                                                     <td class="nt_style"><%=by_rm %></td>
                                                    
                                                </asp:Panel>
                                            </tr>
                                            <tr>
                                                <asp:Panel ID="panel_clo_branch" runat="server">
                                                    <td class="nt_style"><%=approve_by_bm %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_approve_bm"><b>Attedance Approve By BM</b></a></td>
                                                    <td class="nt_style"><%=by_bm %></td>
                                                </asp:Panel>
                                            </tr>
                                            <tr>
                                                <asp:Panel ID="pnl_branch" runat="server">
                                                    <td class="nt_style"><%=rejected_by_bm%></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_rejected_bm"><b>Attedance Rejected By BM</b></a></td>
                                                    <td class="nt_style"><%=by_bm_reject %></td>
                                                </asp:Panel>
                                            </tr>
                                             <tr>
                                                <asp:Panel ID="ad_panel" runat="server">
                                                    <td class="nt_style"><%=atte_not_approve_rm%></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_not_approve_rm"><b>Attedance Not Approve By RM</b></a></td>
                                                   <td class="nt_style"><%=not_approve_rm%></td>
                                                </asp:Panel>
                                            </tr>
                                                <%-- <tr>
                                                <asp:Panel ID="approval_panel" runat="server">
                                                    <td class="nt_style"><%=appro_attendannce%></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#approve_attendance"><b>Branches Approved By Admin</b></a></td>
                                                    <td class="nt_style"><%=Emp_appro_attendannce %></td>
                                                </asp:Panel>
                                            </tr>

                                            <tr>
                                                <asp:Panel ID="approval_finance_panel" runat="server">
                                                    <td class="nt_style"><%=appro_attendannce_finanace%></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#approve_attendance_finance"><b>Branches Approved By Finance</b></a></td>
                                                    <td class="nt_style"><%=Emp_appro_attendannce_finanace %></td>
                                                </asp:Panel>
                                            </tr>

                                            <tr>
                                                <asp:Panel ID="reject_panel" runat="server">
                                                    <td class="nt_style"><%=reject_attendance %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#reject_attendance"><b>Branches Reject By Finance</b></a></td>
                                                    <td class="nt_style"><%=Emp_reject_attendance %></td>
                                                </asp:Panel>
                                            </tr>--%>
                                        </table>
                                    </asp:Panel>
                                </div>
                            </div>
                       <%-- </div>--%>
                    </div>

                        </div>
                    </div>
                    <br />
                   
                    <br />
                    <div class="container" style="width: 80%">
                        <asp:Panel ID="Panel6" runat="server" Style="overflow-y: auto; max-height: 250px; overflow-x: hidden">
                            <asp:GridView ID="gv_fullmonthot" runat="server" AutoGenerateColumns="false" ForeColor="#333333" class="table" GridLines="Both" OnRowDataBound="gv_fullmonthot_RowDataBound" DataKeyNames="emp_code">
                                <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                            <RowStyle ForeColor="#000066" BackColor="#ffffff" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr. No.">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SELECT EMPLOYEE" ItemStyle-Width="25%">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk_client" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%-- vikas 01/11/2018--%>
                                    <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE" SortExpression="emp_code" />

                                    <%--<asp:TemplateField HeaderText="Emp Code" >
                            <ItemTemplate>
                               <asp:TextBox runat="server" ID="emp_code" Width="100px" ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                    <asp:BoundField DataField="unit_code" HeaderText="Branch Name" SortExpression="unit_code" Visible="false" />
                                    <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME" SortExpression="emp_name" />
                                    <asp:BoundField DataField="designation" HeaderText="Designation" SortExpression="designation" />
                                    <asp:BoundField DataField="Employee_type" HeaderText="TYPE" SortExpression="Employee_type" />
                                    <asp:TemplateField HeaderText="LEFT DATE">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="left_date_date" Width="100px" CssClass="form-control date-picker1" Text='<%# Eval("LEFT_DATE") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="LEFT REASON">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txt_emp_sample_left_reson" Width="100px" CssClass="form-control" Text='<%# Eval("LEFT_REASON") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="emp_code1" HeaderText="EMPLOYEE CODE1" SortExpression="emp_code1" />
                                    <asp:BoundField DataField="rm_bm_reject_reason" HeaderText="REJECT REASON" SortExpression="rm_bm_reject_reason" />



                                </Columns>
                            </asp:GridView>


                        </asp:Panel>
                        <br />
                        <asp:Panel ID="Panel10" runat="server">
                            <div class="row text-center">
                                <asp:Button ID="btn_process" runat="server" class="btn btn-primary" OnClick="btn_process_Click" Text="Submit" />
                            </div>
                        </asp:Panel>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <asp:Panel ID="Panel1" runat="server" Width="100%" CssClass="panel panel-primary" Style="border-color: #d0cdcd; background: beige;">

                            <asp:HiddenField ID="hidden_month" runat="server" />
                            <asp:HiddenField ID="hidden_year" runat="server" />
                            <div>
                                <div class="col-sm-3 col-xs-12">

                                    <h5 class="text-left"><a data-toggle="modal" href="#myModal">Color Desc</a></h5>
                                </div>
                                <div class="col-sm-6 col-xs-12">
                                    <h4 class="text-center">
                                        <asp:LinkButton ID="LinkButton2" Text=" < " OnClientClick="validate();" OnClick="LinkButton2_Click" runat="server" />&nbsp;&nbsp;
                                                <asp:Label ID="lbl_month_year" runat="server" Text="" />
                                        &nbsp;&nbsp;
                                                    <asp:LinkButton ID="LinkButton3" Text=" > "
                                                        OnClick="LinkButton3_Click" OnClientClick="validate();" runat="server" />
                                    </h4>
                                </div>
                            </div>
                            <div class="container-fluid">
                                <asp:GridView ID="gv_attendance" runat="server" class="table" AutoGenerateColumns="False" CellPadding="1"
                                    ForeColor="#333333" OnPreRender="gv_attendance_PreRender" OnRowDataBound="shiftcalendar_RowDataBound"
                                    DataKeyNames="emp_code" Width="100%" Height="50%" Style="border-collapse: collapse;">
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                            <RowStyle ForeColor="#000066" BackColor="#ffffff" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                    <Columns>
                                        <asp:TemplateField ControlStyle-Width="45px" HeaderText="Sr. No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ControlStyle-Width="45px" HeaderText="Employee Code">
                                            <ItemTemplate>
                                                <asp:Label ID="lblempcode" runat="server" Text='<%# Eval("EMP_CODE")%>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:BoundField DataField="EMP_NAME" HeaderText="Employee Name" SortExpression="EMP_NAME" ItemStyle-Width="45%" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="TOT_DAYS_PRESENT" HeaderText="Present Days" SortExpression="TOT_DAYS_PRESENT" ItemStyle-Width="45%" />
                                        <asp:BoundField DataField="TOT_DAYS_ABSENT" HeaderText="Absent Days" SortExpression="TOT_DAYS_ABSENT" />
                                        <asp:BoundField DataField="TOT_LEAVES" HeaderText="Leaves" SortExpression="TOT_LEAVES" />
                                        <asp:BoundField DataField="WEEKLY_OFF" HeaderText="Weeks Off" SortExpression="WEEKLY_OFF" />
                                        <asp:BoundField DataField="HOLIDAYS" HeaderText="Holidays" SortExpression="HOLIDAYS" />
                                        <asp:BoundField DataField="TOT_WORKING_DAYS" HeaderText="Month Days" SortExpression="TOT_WORKING_DAYS" />

                                        <asp:TemplateField HeaderStyle-BackColor="#0066FF" HeaderText="OT Hours" ControlStyle-Width="45px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_ot_hours" runat="server" Text='<%# Eval("ot_hours")%>' Width="50" onkeypress="return isNumberKey(event,this.id)"></asp:TextBox>
                                                <br />
                                                <asp:TextBox ID="txt_total_ot_hours" runat="server" Width="49px" Text='<%# Eval("TOTAL_OT") %>' Style="margin-top: 1em; visibility: hidden;"></asp:TextBox>

                                            </ItemTemplate>
                                            <HeaderStyle BackColor="#0066FF" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid1" runat="server" Text='<%# Eval("DAY01") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid2" runat="server" Text='<%# Eval("DAY02") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid3" runat="server" Text='<%# Eval("DAY03") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id4">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid4" runat="server" Text='<%# Eval("DAY04") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id5">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid5" runat="server" Text='<%# Eval("DAY05") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id6">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid6" runat="server" Text='<%# Eval("DAY06") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id7">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid7" runat="server" Text='<%# Eval("DAY07") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id8">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid8" runat="server" Text='<%# Eval("DAY08") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id9">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid9" runat="server" Text='<%# Eval("DAY09") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id10">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid10" runat="server" Text='<%# Eval("DAY10") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id11">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid11" runat="server" Text='<%# Eval("DAY11") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id12">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid12" runat="server" Text='<%# Eval("DAY12") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id13">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid13" runat="server" Text='<%# Eval("DAY13") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id14">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid14" runat="server" Text='<%# Eval("DAY14") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id15">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid15" runat="server" Text='<%# Eval("DAY15") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id16">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid16" runat="server" Text='<%# Eval("DAY16") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id17">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid17" runat="server" Text='<%# Eval("DAY17") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id18">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid18" runat="server" Text='<%# Eval("DAY18") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id19">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid19" runat="server" Text='<%# Eval("DAY19") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id20">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid20" runat="server" Text='<%# Eval("DAY20") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id21">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid21" runat="server" Text='<%# Eval("DAY21") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id22">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid22" runat="server" Text='<%# Eval("DAY22") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id23">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid23" runat="server" Text='<%# Eval("DAY23") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id24">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid24" runat="server" Text='<%# Eval("DAY24") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id25">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid25" runat="server" Text='<%# Eval("DAY25") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id26">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid26" runat="server" Text='<%# Eval("DAY26") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id27">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid27" runat="server" Text='<%# Eval("DAY27") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id28">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid28" runat="server" Text='<%# Eval("DAY28") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id29">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid29" runat="server" Text='<%# Eval("DAY29") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id30">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid30" runat="server" Text='<%# Eval("DAY30") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id31">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid31" runat="server" Text='<%# Eval("DAY31") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="1">
                                            <ItemTemplate>
                                                <asp:DropDownList AppendDataBoundItems="true" ID="DropDownList1" runat="server" SelectedValue='<%# Bind("DAY01") %>'>
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <asp:TextBox ID="txt_ot_1" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY01") %>' Style="margin-top: 1em;"></asp:TextBox>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList1" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY01") %>' Width="100%">
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="2">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList2" runat="server" SelectedValue='<%# Bind("DAY02") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />
                                                <asp:TextBox ID="txt_ot_2" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY02") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList2" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY02") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="3">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList3" runat="server" SelectedValue='<%# Bind("DAY03") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>

                                                <asp:TextBox ID="txt_ot_3" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY03") %>' Style="margin-top: 1em;"></asp:TextBox><%-- --%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList3" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY03") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="4">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList4" runat="server" SelectedValue='<%# Bind("DAY04") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_4" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY04") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList4" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY04") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="5">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList5" runat="server" SelectedValue='<%# Bind("DAY05") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_5" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY05") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList5" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY05") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="6">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList6" runat="server" SelectedValue='<%# Bind("DAY06") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_6" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY06") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList6" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY06") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="7">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList7" runat="server" SelectedValue='<%# Bind("DAY07") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_7" runat="server" Text='<%# Eval("OT_DAILY_DAY07") %>' Style="margin-top: 1em;" Width="49px"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList7" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY07") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="8">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList8" runat="server" SelectedValue='<%# Bind("DAY08") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_8" runat="server" Text='<%# Eval("OT_DAILY_DAY08") %>' Width="49px" Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList8" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY08") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="9">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList9" runat="server" SelectedValue='<%# Bind("DAY09") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_9" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY09") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList9" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY09") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="10">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList10" runat="server" SelectedValue='<%# Bind("DAY10") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_10" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY10") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList10" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY10") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="11">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList11" runat="server" SelectedValue='<%# Bind("DAY11") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_11" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY11") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>
                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList11" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY11") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="12">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList12" runat="server" SelectedValue='<%# Bind("DAY12") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_12" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY12") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList12" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY12") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="13">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList13" runat="server" SelectedValue='<%# Bind("DAY13") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_13" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY13") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList13" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY13") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="14">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList14" runat="server" SelectedValue='<%# Bind("DAY14") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_14" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY14") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList14" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY14") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="15">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList15" runat="server" SelectedValue='<%# Bind("DAY15") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_15" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY15") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList15" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY15") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="16">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList16" runat="server" SelectedValue='<%# Bind("DAY16") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_16" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY16") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList16" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY16") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="17">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList17" runat="server" SelectedValue='<%# Bind("DAY17") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_17" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY17") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList17" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY17") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="18">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList18" runat="server" SelectedValue='<%# Bind("DAY18") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_18" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY18") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList18" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY18") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="19">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList19" runat="server" SelectedValue='<%# Bind("DAY19") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_19" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY19") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList19" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY19") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="20">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList20" runat="server" SelectedValue='<%# Bind("DAY20") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_20" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY20") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList20" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY20") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="21">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList21" runat="server" SelectedValue='<%# Bind("DAY21") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_21" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY21") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList21" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY21") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="22">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList22" runat="server" SelectedValue='<%# Bind("DAY22") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_22" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY22") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList22" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY22") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="23">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList23" runat="server" SelectedValue='<%# Bind("DAY23") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_23" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY23") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList23" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY23") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="24">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList24" runat="server" SelectedValue='<%# Bind("DAY24") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_24" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY24") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>
                                                <br />
                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList24" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY24") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="25">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList25" runat="server" SelectedValue='<%# Bind("DAY25") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>

                                                <asp:TextBox ID="txt_ot_25" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY25") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList25" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY25") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="26">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList26" runat="server" SelectedValue='<%# Bind("DAY26") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>

                                                <asp:TextBox ID="txt_ot_26" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY26") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>


                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList26" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY26") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="27">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList27" runat="server" SelectedValue='<%# Bind("DAY27") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_27" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY27") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList27" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY27") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="28">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList28" runat="server" SelectedValue='<%# Bind("DAY28") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_28" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY28") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%--Text='<%# Eval("OT_DAILY_DAY28") %>'--%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList28" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY28") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="29">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList29" runat="server" SelectedValue='<%# Bind("DAY29") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_29" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY29") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%--Text='<%# Eval("OT_DAILY_DAY29") %>'--%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList29" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY29") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="30">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList30" runat="server" SelectedValue='<%# Bind("DAY30") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_30" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY30") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>
                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList30" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY30") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="31">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList31" runat="server" SelectedValue='<%# Bind("DAY31") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                </asp:DropDownList>
                                                <br />
                                                <br />

                                                <asp:TextBox ID="txt_ot_31" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY31") %>' Style="margin-top: 1em;"></asp:TextBox>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList31" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY31") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </div>


                            <%--</ContentTemplate></asp:UpdatePanel>--%>
                            <br />
                            <div class="row text-center" id="btn_visibility" runat="server">
                            <%--<div align="center">--%>
                                <br />
                                <asp:Button ID="btn_save" runat="server" Text="Save" class="btn btn-primary" OnClick="btn_save_Click" OnClientClick="return req_validation();" />&nbsp;&nbsp;
                                <asp:Button ID="btn_approve" runat="server" Text="Approve" class="btn btn-primary" OnClick="btn_approve_Click" OnClientClick="return R_validation();" width="06%"/>&nbsp;&nbsp;
                                   <asp:Button ID="btn_reject_gv" runat="server" Text="Reject" class="btn btn-primary" OnClick="btn_reject_gv_Click" OnClientClick="return R_validation();" width="06%"/>&nbsp;&nbsp;&nbsp;&nbsp;
                                  <b>Reject Reason :</b>
                                      <asp:TextBox ID="txt_reject_reason" Style="width:15%;margin-left:57%;" runat="server" class="form-control text_box" onkeypress="return  isNumber1(event)" MaxLength="200"></asp:TextBox>
                              
                                </div>
                            <br />
                            <br />

                            <asp:Panel ID="att_upload_panel" runat="server">
                                <div class="row" id="files_upload" runat="server">
                                    <div class="col-sm-2 col-xs-12"></div>
                                    <div class="col-sm-2 col-xs-12"></div>
                                        <b>Description :</b>
                                      <asp:TextBox ID="txt_document1" runat="server" class="form-control text_box" onkeypress="return  isNumber1(event)" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <span class="text_margin"><b>File to Upload :</b></span>

                                        <asp:FileUpload ID="document1_file" runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" />
                                        <b style="color: #f00; text-align: center">Note :</b> Only JPG, PNG,JPEG and PDF files will be uploaded.
                                    </div>
                                    <div class="col-sm-3 col-xs-12 text-left" style="padding-top: 1%">
                                        <asp:Button ID="upload" runat="server" class="btn btn-primary" Text=" Upload " OnClientClick="return valid_upload();" OnClick="upload_Click" />
                                    </div>
                                    <%--<div class="col-sm-2 col-xs-12"><b style="color: #f00; text-align: center">Note :</b> Only JPG, PNG,JPEG and PDF files will be uploaded.</div>--%>

                                    <br />
                                    
                                </div>
                                <br />
                            </asp:Panel>



                        </asp:Panel>


                        <asp:Panel runat="server" ID="Panel21">


                            <asp:Button ID="btn_attendance_upload" runat="server" Text="Download Report" OnClick="btn_attendance_upload_Click" class="btn btn-primary" width="15%"/>

                            <div class=" col-sm-4 col-xs-12" style="margin-top: 9px;">
                                File :<span class="text-red">*</span>
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                            </div>

                            <asp:Button ID="btn_report_update" runat="server" Text="Update Report" OnClick="btn_report_update_Click" class="btn btn-primary " OnClientClick="return valid_upload1();" width="15%"/>

                        </asp:Panel>
                    </div>
                    <br />
                    <div class="container-fluid">
                        <asp:Panel ID="gv_reject_panel" runat="server" CssClass="grid-view panel panel-primary" Style="overflow-x: hidden; background-color: beige; border-color: #d0cdcd">

                            <div class="row text-center">
                                <h3>Reject Attendance By Finance</h3>
                            </div>
                            <div class="container">
                                <asp:GridView ID="grid_reject_attendace" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnRowDataBound="grid_reject_attendace_RowDataBound" DataKeyNames="" OnPreRender="grid_reject_attendace_PreRender">
                                   <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                            <RowStyle ForeColor="#000066" BackColor="#ffffff" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                    <Columns>


                                        <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME"
                                            SortExpression="client_name" />
                                        <asp:BoundField DataField="state_name" HeaderText="STATE NAME"
                                            SortExpression="state_name" />
                                        <asp:BoundField DataField="branch_name" HeaderText="BRANCH NAME"
                                            SortExpression="branch_name" />
                                        <asp:BoundField DataField="month_year" HeaderText="MONTH YEAR"
                                            SortExpression="month_year" />
                                        <asp:BoundField DataField="file_name" HeaderText="Attendance_file"
                                            SortExpression="file_name" />
                                        <asp:TemplateField HeaderText="DOWNLOAD">
                                            <ItemStyle Width="20px" />
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_attendance" runat="server" CausesValidation="false" Text="Attendance Sheet" CommandArgument='<%# Eval("file_name") +","+ Eval("branch_name")%>' OnCommand="lnkDownload_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="rejected_reason" HeaderText="REJECTED REASON"
                                            SortExpression="rejected_reason" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </div>
                    <br />
                    <asp:Panel ID="gv_approve_panel" runat="server" CssClass="grid-view">

                        <div class="row text-center">
                            <h3>Approve Attendance By Finance</h3>
                        </div>
                        <div class="container">
                            <asp:GridView ID="grid_approve_attendace" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnRowDataBound="grid_reject_attendace_RowDataBound" DataKeyNames="" OnPreRender="grid_reject_attendace_PreRender">
                                 <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                            <RowStyle ForeColor="#000066" BackColor="#ffffff" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                <Columns>


                                    <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME"
                                        SortExpression="client_name" />
                                    <asp:BoundField DataField="state_name" HeaderText="STATE NAME"
                                        SortExpression="state_name" />
                                    <asp:BoundField DataField="branch_name" HeaderText="BRANCH NAME"
                                        SortExpression="branch_name" />
                                    <asp:BoundField DataField="month_year" HeaderText="MONTH YEAR"
                                        SortExpression="month_year" />
                                    <asp:BoundField DataField="file_name" HeaderText="Attendance_file"
                                        SortExpression="file_name" />
                                    <asp:TemplateField HeaderText="DOWNLOAD">
                                        <ItemStyle Width="20px" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_attendance" runat="server" CausesValidation="false" Text="Attendance Sheet" CommandArgument='<%# Eval("file_name") +","+ Eval("branch_name")%>' OnCommand="lnkDownload_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="gv_deployment_panel" runat="server" CssClass="grid-view">

                        <div class="row text-center">
                            <h3>Branch Having No Deployment</h3>
                        </div>
                        <asp:GridView ID="gv_deployment" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table">
                             <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                            <RowStyle ForeColor="#000066" BackColor="#ffffff" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                            <Columns>


                                <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME"
                                    SortExpression="client_name" />
                                <asp:BoundField DataField="STATE_NAME" HeaderText="STATE NAME"
                                    SortExpression="STATE_NAME" />
                                <asp:BoundField DataField="UNIT_NAME" HeaderText="BRANCH NAME"
                                    SortExpression="UNIT_NAME" />
                                <asp:TemplateField HeaderText="APPROVE BRANCH">
                                    <ItemStyle Width="20px" />
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnk_approve" runat="server" CausesValidation="false" Text="APPROVE" CommandArgument='<%# Eval("unit_code")%>' OnCommand="lnk_deployment_Command" CssClass="btn btn-primary" OnClientClick="return confirm('Are you sure You want to  Approve Branch?')"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HOLD BRANCH">
                                    <ItemStyle Width="20px" />
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnk_reject" runat="server" CausesValidation="false" Text="HOLD" CommandArgument='<%#Eval("unit_code") %>' OnCommand="lnk_hold_Command" CssClass="btn btn-primary" OnClientClick="return confirm('Are you sure You want to  Hold Branch?')"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

                    </asp:Panel>
                    <div class="modal fade" id="myModal" role="dialog">
                        <div class="modal-dialog">
                            <div class="modal-content" style="width: 680px;">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4>Color Description</h4>
                                </div>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-sm-12" style="padding-left: 1%;">
                                            <table class="table table-bordered">
                                                <tr style="background-color: #d0cdcd; text-align: center; font-weight: bold;">
                                                    <td style="background-color: #fff;">Status</td>
                                                    <td>Present </td>
                                                    <td>Absent  </td>
                                                    <td>Half Day  </td>
                                                    <td>Casual Leave  </td>
                                                    <td>Paternity Leaves </td>
                                                    <td>Maternity Leave  </td>
                                                    <td>Privilege Leave  </td>
                                                    <td>Weekly Off  </td>
                                                    <td>Holiday </td>
                                                    <%--<td>Company Off    </td>--%>
                                                </tr>
                                                <tr style="text-align: center; font-weight: bold;">
                                                    <td style="background-color: #fff;">Symbol</td>
                                                    <td style="background-color: LimeGreen">P</td>
                                                    <td style="background-color: red;">A</td>
                                                    <td style="background-color: orange;">HD</td>
                                                    <td style="background-color: yellow;">CL</td>
                                                    <td style="background-color: Aqua;">PH</td>
                                                    <td style="background-color: Wheat;">ML</td>
                                                    <td style="background-color: YellowGreen;">PL</td>
                                                    <td style="background-color: Violet;">W</td>
                                                    <td style="background-color: Pink;">H</td>
                                                    <%--<td style="background-color: Peru;">CO</td>--%>
                                                </tr>

                                            </table>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                        </div>
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                        <div class="col-sm-4">
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal fade" id="Div1" role="dialog">
                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 400px; height: auto">
                                        <div class="modal-header">
                                            <div class="modal-body">
                                                <div class="row">
                                                    <div class="col-sm-12" style="padding-left: 1%;">
                                                        <asp:GridView ID="gv_emp_details" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false">
                                                            <Columns>
                                                                <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="modal fade" id="atte_approve_rm" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Attedance Approve By RM</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel4_4" runat="server" CssClass="grid-view8">
                                                <asp:GridView ID="gv_branch_approve_by_rm" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                           <asp:BoundField DataField="Emp_code" HeaderText="Employee Code" SortExpression="Emp_code" />
                                                         <asp:BoundField DataField="Emp_name" HeaderText="Employee Name" SortExpression="Emp_name" />
                                                         <asp:BoundField DataField="rm_bm_approval_status" HeaderText="Approval Status" SortExpression="rm_bm_approval_status" />


                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>


                                        <div class="modal-footer">
                                            <div class="row text-center">
                                                <div class="col-sm-4">
                                                </div>
                                                <div class="col-sm-4">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                                </div>
                                                <div class="col-sm-4">
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="modal fade" id="atte_rejected_bm" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Attedance Rejected By BM</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel5" runat="server" CssClass="grid-view8">
                                                <asp:GridView ID="gv_branch_reject_by_bm" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                          <asp:BoundField DataField="Emp_code" HeaderText="Employee Code" SortExpression="Emp_code" />
                                                         <asp:BoundField DataField="Emp_name" HeaderText="Employee Name" SortExpression="Emp_name" />
                                                         <asp:BoundField DataField="rm_bm_approval_status" HeaderText="Approval Status" SortExpression="rm_bm_approval_status" />


                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="modal-footer">
                                            <div class="row text-center">
                                                <div class="col-sm-4">
                                                </div>
                                                <div class="col-sm-4">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                                </div>
                                                <div class="col-sm-4">
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="modal fade" id="atte_approve_bm" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Attedance Approve By BM</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel7" runat="server" CssClass="grid-view">
                                                <asp:GridView ID="gv_branch_approve_by_bm" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="Emp_code" HeaderText="Employee Code" SortExpression="Emp_code" />
                                                         <asp:BoundField DataField="Emp_name" HeaderText="Employee Name" SortExpression="Emp_name" />
                                                         <asp:BoundField DataField="rm_bm_approval_status" HeaderText="Approval Status" SortExpression="rm_bm_approval_status" />

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="modal-footer">
                                            <div class="row text-center">
                                                <div class="col-sm-4">
                                                </div>
                                                <div class="col-sm-4">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                                </div>
                                                <div class="col-sm-4">
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                           
                              <div class="modal fade" id="atte_not_approve_rm" role="dialog" data-dismiss="modal" href="#lost">

                    <div class="modal-dialog">
                        <div class="modal-content" style="width: 458px;">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4>Attedance Not Approve By RM</h4>
                            </div>

                            <div class="modal-body">
                                <asp:Panel ID="Panel23" runat="server" CssClass="grid-view">
                                    <asp:GridView ID="gv_branch_not_approve_by_rm" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                               <asp:BoundField DataField="Emp_code" HeaderText="Employee Code" SortExpression="Emp_code" />
                                                         <asp:BoundField DataField="Emp_name" HeaderText="Employee Name" SortExpression="Emp_name" />
                                                         <asp:BoundField DataField="rm_bm_approval_status" HeaderText="Approval Status" SortExpression="rm_bm_approval_status" />


                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>

                            </div>

                            <div class="modal-footer">
                                <div class="row text-center">
                                    <div class="col-sm-4">
                                    </div>
                                    <div class="col-sm-4">
                                        <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                    </div>
                                    <div class="col-sm-4">
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>

                            <div class="modal fade" id="approve_attendance_finance" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Branches Approve By Finance</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel11" runat="server" CssClass="grid-view8">
                                                <asp:GridView ID="gv_appr_att_finance" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="CUNIT" HeaderText="Branches" SortExpression="CUNIT" />

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="modal-footer">
                                            <div class="row text-center">
                                                <div class="col-sm-4">
                                                </div>
                                                <div class="col-sm-4">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                                </div>
                                                <div class="col-sm-4">
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <br />
                            </div>
                             <div class="modal fade" id="approve_attendance" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Branches  Approve By Admin</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel8" runat="server" CssClass="grid-view8">
                                                <asp:GridView ID="gv_approved_attendance" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="CUNIT" HeaderText="Branches" SortExpression="CUNIT" />

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="modal-footer">
                                            <div class="row text-center">
                                                <div class="col-sm-4">
                                                </div>
                                                <div class="col-sm-4">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                                </div>
                                                <div class="col-sm-4">
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>


                            <div class="modal fade" id="Div6" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Branches  Approve By Admin</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel16" runat="server" CssClass="grid-view8">
                                                <asp:GridView ID="gv_approve_admin_conv" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="CUNIT" HeaderText="Branches" SortExpression="CUNIT" />

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="modal-footer">
                                            <div class="row text-center">
                                                <div class="col-sm-4">
                                                </div>
                                                <div class="col-sm-4">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                                </div>
                                                <div class="col-sm-4">
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>

                        </ContentTemplate>

                    </asp:UpdatePanel>
                            </asp:Panel>
                        </div>
                </div>
                <div id="menu2">
                    <div class="row">
                        <div class="col-sm-2 col-xs-12" id="Div2" runat="server">
                                <b>Select RM:</b><span class="text-red">*</span>
                               <asp:DropDownList ID="ddl_rm_summary" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_rm_summary_SelectedIndexChanged">
                                 <%-- <asp:ListItem Value="select">Select</asp:ListItem>--%>
                                </asp:DropDownList>
                            </div>
                    </div>
                      <div class="row">
                         <div style="max-height: 500px; overflow-y: auto; width: 100%; margin-left: 30em">

                        <asp:Panel ID="panel_link"  runat="server">

                            

                                <div class="col-sm-3 col-sm-12">
                                    <table class="table table-striped" border="1" style="border-color: #c7c5c5">


                                          <tr style="background-color: #bfbcbc; font-size: 12px; font-weight: bold;">

                                                <th style="text-align: center">Count</th>
                                                <th style="text-align: center">Notification</th>
                                                
                                            </tr>

                                        <tr>
                                            <asp:Panel ID="panel_deployment" runat="server">
                                                    <td class="nt_style"><%=link_send %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#link_send_offer"><b>Total Link Send</b></a></td>
                                                   
                                                </asp:Panel>

                                           <%-- <th><a data-toggle="modal" href="#link_send_offer"><font color="red"><b><%= link_send %></b></font>Total Link Send </a></th>--%>
                                        </tr>
                                        
                                        <tr>
                                            <asp:Panel ID="panel2" runat="server">
                                                    <td class="nt_style"><%=emp_details_uploaded %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#emp_details_uploaded_offer""><b>Employee Data Uploaded</b></a></td>
                                                   
                                                </asp:Panel>



                                            <%--<th><a data-toggle="modal" href="#emp_details_uploaded_offer"><font color="red"><b><%= emp_details_uploaded %></b></font>Employee Data Uploaded </a></th>--%>
                                        </tr>

                                         <tr>

                                              <asp:Panel ID="panel_3" runat="server">
                                                    <td class="nt_style"><%=offer_letter_send %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_send_id""><b>Offer Letter Send </b></a></td>
                                                   
                                                </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_send_id"><font color="red"><b><%= offer_letter_send %></b></font>Offer Letter Send  </a></th>--%>
                                        </tr>


                                         <tr>

                                              <asp:Panel ID="panel_4" runat="server">
                                                    <td class="nt_style"><%=offer_letter_accepted %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_accepted_id""><b>Offer Letter Accepted </b></a></td>
                                                   
                                                </asp:Panel>



                                          <%--  <th><a data-toggle="modal" href="#offer_letter_accepted_id"><font color="red"><b><%= offer_letter_accepted %></b></font>Offer Letter Accepted  </a></th>--%>
                                        </tr>


                                           <tr>

                                               <asp:Panel ID="panel_5" runat="server">
                                                    <td class="nt_style"><%=offer_letter_rejected %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_rejected_id""><b>Offer Letter Rejected </b></a></td>
                                                   
                                                </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_rejected_id"><font color="red"><b><%= offer_letter_rejected %></b></font>Offer Letter Rejected  </a></th>--%>
                                        </tr>

                                          <tr>

                                                <asp:Panel ID="panel_6" runat="server">
                                                    <td class="nt_style"><%=total_Joining %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#total_Joining_id""><b>Joining Completed  </b></a></td>
                                                   
                                                </asp:Panel>



                                           <%-- <th><a data-toggle="modal" href="#total_Joining_id"><font color="red"><b><%= total_Joining %></b></font>Joining Completed </a></th>--%>
                                        </tr>


                                          <tr>
                                                <asp:Panel ID="panel_7" runat="server">
                                                    <td class="nt_style"><%=remaining %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#remaining_id""><b>Joining Pending  </b></a></td>
                                                   
                                                </asp:Panel>


                                           <%-- <th><a data-toggle="modal" href="#remaining_id"><font color="red"><b><%= remaining %></b></font>Joining Pending </a></th>--%>
                                        </tr>

                                          <tr>

                                               <asp:Panel ID="panel_8" runat="server">
                                                    <td class="nt_style"><%=kyc_rejected %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#kyc_rejected_id""><b>KYC Rejected</b></a></td>
                                                   
                                                </asp:Panel>


                                           <%-- <th><a data-toggle="modal" href="#kyc_rejected_id"><font color="red"><b><%= kyc_rejected %></b></font>KYC Rejected  </a></th>--%>
                                        </tr>

                                    </table>
                                </div>

                                 

                            </asp:Panel>
                             </div>



                        <div class="modal fade" id="link_send_offer" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Link Send</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_link_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>


                        <div class="modal fade" id="emp_details_uploaded_offer" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Total Link Send</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_emp_details_uploaded" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                             <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>



                           <div class="modal fade" id="offer_letter_send_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Offer Letter Send</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_offer_letter_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                             <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>



                                       <div class="modal fade" id="offer_letter_accepted_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Offer Letter Accepted</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_offer_letter_accepted" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                             <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>



                         <div class="modal fade" id="remaining_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Joining Pending</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_remaining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                             <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>


                        <div class="modal fade" id="offer_letter_rejected_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Offer Letter Rejected</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_offer_letter_rejected" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                             <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

                                    <div class="modal fade" id="total_Joining_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Joining Completed</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_total_Joining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                             <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>


                             <div class="modal fade" id="kyc_rejected_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">KYC Rejected</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_kyc_rejected" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                             <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                            <asp:BoundField DataField="rejected_by" HeaderText="Rejected By" SortExpression="rejected_by" />
                                           

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row text-center">
                                <div class="col-sm-4">
                                </div>
                                <div class="col-sm-4">
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                </div>
                                <div class="col-sm-4">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>


                        </div>
                </div>
                </div>
            </asp:Panel>
        </div>
                </asp:Content>

