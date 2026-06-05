<%@ Page Language="C#" AutoEventWireup="true" CodeFile="zm_employee_details.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="zm_employee_details" EnableEventValidation="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<html><head>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Zonal Desk</title>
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

        /*#ctl00_cph_righrbody_gv_attendance_filter {
            display: none;
        }*/
    </style>
    <script type="text/javascript">
        function unblock() {
            $.unblockUI();
        }


        $(document).ready(function () {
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


            $('[id*=chk_gv_header]').click(function () {
                $("[id*='chk_client_record']").attr('checked', this.checked);
            });
            $('[id*=chk_gv]').click(function () {
                $("[id*='chk_client']").attr('checked', this.checked);
            });
        });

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
        function validateCheckBoxes() {
            var isValid = false;
            var gridView = document.getElementById('<%= gv_approve_attendace.ClientID %>');
            for (var i = 1; i < gridView.rows.length; i++) {
                var inputs = gridView.rows[i].getElementsByTagName('input');
                if (inputs != null) {
                    if (inputs[0].type == "checkbox") {
                        if (inputs[0].checked) {
                            isValid = true;
                            if (R_validation()) {
                                return true;
                            }
                            return false;
                        }
                    }
                }
            }
            alert("Please select atleast one Branch");
            return false;

        }


        function validateCheckBoxes_reject() {
            var isValid = false;
            var gridView = document.getElementById('<%= gv_approve_attendace.ClientID %>');
            for (var i = 1; i < gridView.rows.length; i++) {
                var inputs = gridView.rows[i].getElementsByTagName('input');
                if (inputs != null) {
                    if (inputs[0].type == "checkbox") {
                        if (inputs[0].checked) {
                            isValid = true;
                            if (R_validation_reject()) {
                                return true;
                            }
                            return false;
                        }
                    }
                }
            }
            alert("Please select atleast one Branch");
            return false;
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

            var ddl_zone_state = document.getElementById('<%=ddl_zone_state.ClientID %>');
            var Selected_ddl_zone_state = ddl_zone_state.options[ddl_zone_state.selectedIndex].text;

            if (Selected_ddl_zone_state == "Select") {
                alert("Please Select State");
                ddl_zone_state.focus();
                return false;
            }

            var ddl_zone_unit_code = document.getElementById('<%=ddl_zone_unit_code.ClientID %>');
            var Selected_ddl_zone_unit_code = ddl_zone_unit_code.options[ddl_zone_unit_code.selectedIndex].text;

            if (Selected_ddl_zone_unit_code == "Select") {
                alert("Please Select Branch");
                ddl_zone_unit_code.focus();
                return false;
            }

            var ddl_branch_manager = document.getElementById('<%=ddl_branch_manager.ClientID %>');
                var Selected_ddl_branch_manager = ddl_branch_manager.options[ddl_branch_manager.selectedIndex].text;

                if (Selected_ddl_branch_manager == "Select") {
                    alert("Please Select Branch Manager");
                    ddl_branch_manager.focus();
                    return false;
                }

                var ddl_rm = document.getElementById('<%=ddl_rm.ClientID %>');
                var Selected_ddl_rm = ddl_rm.options[ddl_rm.selectedIndex].text;

                if (Selected_ddl_rm == "Select") {
                    alert("Please Select RM");
                    ddl_rm.focus();
                    return false;
                }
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

            var ddl_level = document.getElementById('<%=ddl_level.ClientID %>');

            if (ddl_level == "" || ddl_level == "0") {
                alert("Please Enter Days");
                ddl_level.focus();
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
</asp:Content>
<%--</head><body>--%>
<%--<form runat="server">--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel_heading" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-lg-11 col-md-11 col-sm-11 col-xs-12">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Zonal Desk</b> </div>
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
                    <li><a id="A9" href="#menu1" runat="server">Summary Report</a></li>
                    <li><a href="#menu2" id="A1" runat="server">Approval</a></li>
                </ul>
                <div id="menu0">
                    <div class="panel-body">
                        <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 15px 15px 15px 15px; margin-bottom: 20px; margin-top: 20px">
                            <div class="row">
                                <div class="col-sm-2 col-xs-12 " runat="server">
                                    <b>State Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_zone_state" runat="server" class="form-control" OnSelectedIndexChanged="ddl_zone_state_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2 col-xs-12 " runat="server">
                                    <b>Branch Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_zone_unit_code" runat="server" class="form-control" OnSelectedIndexChanged="ddl_zone_unit_code_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2 col-xs-12 " runat="server">
                                    <b>Branch Manager :</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_branch_manager" runat="server" class="form-control" OnSelectedIndexChanged="ddl_branch_manager_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2 col-xs-12 " runat="server">
                                    <b>RM Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_rm" runat="server" class="form-control">
                                    </asp:DropDownList>
                                </div>

                            </div>
                            <br />
                            <div class="row">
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
                                <div class="col-sm-3 col-xs-12 ">
                                    <asp:Button ID="btn_submit" runat="server" class="btn btn-primary" OnClick="btn_submit_Click" Text=" Send Link" Style="width: 100px;" OnClientClick="return open_ess_validation();" />
                                    <asp:Button ID="btn_open_ess" runat="server" class="btn btn-primary" OnClick="btn_open_ess_Click" Text=" Add Details" Style="width: 120px;" OnClientClick="return open_ess_validation();" />
                                    <asp:Button ID="btnclose" runat="server" class="btn btn-danger" Text="Clear" OnClick="btnclose_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                </div>
                <div id="menu1">
                    <br />
                    <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 15px 15px 15px 15px; margin-bottom: 20px; margin-top: 20px">
                        <div class="row">
                            <div id="Div1" class="col-sm-2 col-xs-12 " runat="server">
                                <b>State Name:</b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_link_state" runat="server" class="form-control" OnSelectedIndexChanged="ddl_link_state_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div id="Div2" class="col-sm-2 col-xs-12 " runat="server">
                                <b>Branch Name:</b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_link_unit" runat="server" class="form-control" OnSelectedIndexChanged="ddl_link_unit_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                        </div>
                    </div>
                    <br />
                    <div class="row">
                        <div class="col-sm-4 "></div>
                        <div class="row text-center">

                            <asp:Panel ID="panel_link" runat="server">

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
                                        </tr>

                                        <tr>
                                            <asp:Panel ID="panel_2" runat="server">
                                                <td class="nt_style"><%=emp_details_uploaded %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#emp_details_uploaded_offer"><b>Employee Data Uploaded</b></a></td>

                                            </asp:Panel>
                                        </tr>

                                        <tr>
                                            <asp:Panel ID="panel_3" runat="server">
                                                <td class="nt_style"><%=offer_letter_send %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_send_id"><b>Offer Letter Send </b></a></td>

                                            </asp:Panel>
                                        </tr>

                                        <tr>
                                            <asp:Panel ID="panel_4" runat="server">
                                                <td class="nt_style"><%=offer_letter_accepted %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_accepted_id"><b>Offer Letter Accepted </b></a></td>

                                            </asp:Panel>
                                        </tr>

                                        <tr>
                                            <asp:Panel ID="panel_5" runat="server">
                                                <td class="nt_style"><%=offer_letter_rejected %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_rejected_id"><b>Offer Letter Rejected </b></a></td>
                                            </asp:Panel>
                                        </tr>

                                        <tr>
                                            <asp:Panel ID="panel_6" runat="server">
                                                <td class="nt_style"><%=total_Joining %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#total_Joining_id"><b>Joining Completed  </b></a></td>

                                            </asp:Panel>
                                        </tr>

                                        <tr>
                                            <asp:Panel ID="panel_7" runat="server">
                                                <td class="nt_style"><%=remaining %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#remaining_id"><b>Joining Pending  </b></a></td>

                                            </asp:Panel>

                                        </tr>

                                        <tr>

                                            <asp:Panel ID="panel_8" runat="server">
                                                <td class="nt_style"><%=kyc_rejected %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#kyc_rejected_id"><b>KYC Rejected</b></a></td>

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
                                                <asp:GridView ID="gv_link_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />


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
                                                <asp:GridView ID="gv_emp_details_uploaded" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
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
                                                <asp:GridView ID="gv_offer_letter_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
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
                                                <asp:GridView ID="gv_offer_letter_accepted" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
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
                                                <asp:GridView ID="gv_remaining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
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
                                                <asp:GridView ID="gv_offer_letter_rejected" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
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
                                                <asp:GridView ID="gv_total_Joining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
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
                                                <asp:GridView ID="gv_kyc_rejected" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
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
                    <br />
                    <br />
                </div>
                <div id="menu2">
                    <div class="panel-body">
                        <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 15px 15px 15px 15px; margin-bottom: 20px; margin-top: 20px">

                            <div class="row">
                                 <div class="col-sm-2 col-xs-12 ">
                                    <b>Give Approval :</b>
                                    <asp:DropDownList ID="ddl_give_approval" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_give_approval_SelectedIndexChanged">
                                        <asp:ListItem Value="select">Select</asp:ListItem>
                                        <asp:ListItem Value="attendance">Attendance</asp:ListItem>
                                        <asp:ListItem Value="offer_letter">Offer Letter</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-sm-2 col-xs-12" id="date_picker" runat="server">
                                        <b>Month / Year :</b><span class="text-red" style="color: red">*</span>
                                        <asp:TextBox ID="txttodate" runat="server" Visible="true" class="form-control date-picker text_box"></asp:TextBox>

                                    </div>
                                <div id="state_name" class="col-sm-2 col-xs-12 " runat="server">
                                    <b>State Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_approval_state" runat="server" class="form-control" OnSelectedIndexChanged="ddl_approval_state_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div id="branch_name" class="col-sm-2 col-xs-12 " runat="server">
                                    <b>Branch Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_approval_unit_code" runat="server" class="form-control" OnSelectedIndexChanged="ddl_approval_unit_code_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                               
                                <div class="col-sm-4 col-xs-12">
                                    <br />
                                    <asp:Button ID="btn_attend_show" runat="server" Text="Show" class="btn btn-primary"  OnClick="btn_attend_show_Click" />
                                      <asp:Button ID="btn_client_attend" Visible="false" runat="server" Width="40%" Text="Client Attendance" class="btn btn-primary"  OnClick="btn_attend_Click" />
                                </div>
                                <br />
                                <br />
                                
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="row">
                          <div class="container-fluid">

                      <%--  <div class="row">--%>
                            <div class="col-sm-8 col-xs-12"></div>
                            <div class="col-sm-4 col-xs-12">
                                <div style="max-height: 200px; overflow-y: auto; overflow-x: hidden;margin-top:-50px;">
                                    <asp:Panel ID="Notification_panel" runat="server">

                                      <table border="1" class="table table-striped">
                                            <tr style="background-color: #eeeaea">
                                                <th> Count</th>
                                                <th style="text-align: center">Notification</th>
                                               <%-- <th>Emp Count</th>--%>
                                            </tr>
                                            <tr>
                                                <asp:Panel ID="panel_deployment1" runat="server">
                                                    <td class="nt_style"><%=approve_by_bm %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_approve_bm"><b>Attedance Approve By BM</b></a></td>
                                                 <%--   <td class="nt_style">approve_by_rm</td>--%>
                                                </asp:Panel>
                                            </tr>
                                            <tr>
                                                <asp:Panel ID="panel_clo_branch" runat="server">
                                                    <td class="nt_style"><%=approve_by_zm %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_approve_zm"><b>Attedance Approve By ZM</b></a></td>
                                                    <%--<td class="nt_style"><%=approve_by_bm %></td>--%>
                                                </asp:Panel>
                                            </tr>
                                            <tr>
                                                <asp:Panel ID="pnl_branch" runat="server">
                                                    <td class="nt_style"><%=rejected_by_zm%></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_rejected_zm"><b>Attedance Rejected By ZM</b></a></td>
                                                   <%-- <td class="nt_style"><%=rejected_by_bm %></td>--%>
                                                </asp:Panel>
                                            </tr>
                                        <tr>
                                                <asp:Panel ID="ad_panel" runat="server">
                                                    <td class="nt_style"><%=atte_not_approve_bm%></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#atte_not_approve_bm"><b>Attedance Not Approve By BM</b></a></td>
                                                   <%-- <td class="nt_style"><%=not_approve_by_rm %></td>--%>
                                                </asp:Panel>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </div>
                            </div>
                       <%-- </div>--%>
                    </div>
                    </div>
                    <asp:Panel ID="gv_attendance_panel" runat="server" Visible="false" CssClass="grid-view">
                        <div class="container-fluid">
                            <div class="row text-center" id="hd" runat="server" visible="false">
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

                                  
                                    <asp:BoundField DataField="cluster_name" HeaderText="CLUSTER NAME"
                                        SortExpression="cluster_name" />
                                    <asp:BoundField DataField="rm_name" HeaderText="RM NAME"
                                            SortExpression="rm_name" />
                                    <asp:BoundField DataField="so_jso_name" HeaderText="SO/JSO Name"
                                        SortExpression="so_jso_name" />
                                      <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE"
                                        SortExpression="emp_code" />
                                    <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME"
                                        SortExpression="emp_name" />
                                    <asp:BoundField DataField="designation" HeaderText="DESIGNATION"
                                        SortExpression="designation" />
                                    <asp:BoundField DataField="joining_date" HeaderText="JOINING DATE"
                                        SortExpression="joining_date" />
                                    <asp:BoundField DataField="email_id" HeaderText="EMAIL ID"
                                        SortExpression="email_id" />
                                    <asp:BoundField DataField="mob_no2" HeaderText="MOBILE NO"
                                        SortExpression="mob_no2" />
                                    <asp:TemplateField HeaderText="APPROVE ">
                                        <ItemStyle Width="20px" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_approve" runat="server" Style="color: white; width: 120px;" CausesValidation="false" Text="Approve" CommandArgument='<%#Eval("id")+","+Eval("email_id")+","+Eval("emp_name")+","+Eval("designation") %>' CommandName="approve" OnCommand="lnk_approve_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                            <asp:LinkButton ID="lnk_edit" runat="server" Style="color: white; width: 120px;" CausesValidation="false" Text="View Emp" CommandArgument='<%#Eval("id")%>' CommandName="reject" OnCommand="lnk_edit_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                            <asp:LinkButton ID="lnk_Delete" runat="server" Style="color: white; width: 120px;" OnClientClick="return confirm('Are you sure ?');" CausesValidation="false" Text="Delete" CommandArgument='<%#Eval("id")%>' CommandName="Delete" OnCommand="lnk_Delete_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="REJECT ">
                                        <ItemStyle Width="20px" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_reject" runat="server" Style="color: white; width: 120px;" CausesValidation="false" Text="Reject" CommandArgument='<%#Eval("id")+","+Eval("email_id")+","+Eval("emp_name") %>' CommandName="reject" OnCommand="lnk_reject_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="id" HeaderText="ID"
                                        SortExpression="id" />
                                    
                                    <asp:BoundField DataField="send_email_flag" HeaderText="STATUS"
                                        SortExpression="send_email_flag" />
                                    <asp:BoundField DataField="last_updated" HeaderText="LAST UPDATED"
                                            SortExpression="last_updated" />
                                     <asp:TemplateField HeaderText="REJECT REASON">
                                            <ItemStyle Width="50px" />
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="rejected_reason" Text='<%# Eval("rejected_reason") %>' Width="180px" CssClass="form-control"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      <asp:BoundField DataField="In_Bucket" HeaderText="In_Bucket"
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
                            <div class="row text-center">
                    <%--Please dont delete this 3 Buttons...Vinod --%>
                    <asp:Button ID="Button1" runat="server" CssClass="hidden" Text="Claim Expense" />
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
                            <div class="row text-center">
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="Panel1" runat="server" CssClass="grid-view" Visible="false">

                        <div class="row text-center">
                            <h3>Approve Attendance By BM and RM</h3>
                        </div>
                        <asp:GridView ID="gv_approve_attendace" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnRowDataBound="gv_approve_attendace_RowDataBound" DataKeyNames="unit_code">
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
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chk_gv" runat="server" Text=" SELECT " />
                                        <asp:ImageButton ID="zip_download" Width="25" OnClick="zip_download_Click" runat="Server" ImageUrl="~/Images/winzip.png" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_client" runat="server" CssClass="center-block" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME"
                                    SortExpression="client_name" />
                                <asp:BoundField DataField="state_name" HeaderText="STATE NAME"
                                    SortExpression="state_name" />
                                <asp:BoundField DataField="branch_name" HeaderText="BRANCH NAME"
                                    SortExpression="branch_name" />
                                <asp:BoundField DataField="month_year" HeaderText="MONTH YEAR"
                                    SortExpression="month_year" />
                                <asp:BoundField DataField="rm_bm_approval_status" HeaderText="CURRENT STATUS"
                                    SortExpression="rm_bm_approval_status" />
                               <%-- <asp:BoundField DataField="attendance_file" HeaderText="Attendance_file"
                                    SortExpression="attendance_file" />--%>
                               <%-- <asp:TemplateField HeaderText="DOWNLOAD">
                                    <%-- <ItemStyle Width="50px" />
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnk_attendance" runat="server" Width="90%" CausesValidation="false" Text="Attendance Sheet" CommandArgument='<%#Eval("attendance_file")+","+Eval("branch_name") %>' OnCommand="lnkDownload_Command" CssClass="btn btn-primary" Style="color: white"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                               <%-- <asp:BoundField DataField="id" HeaderText="ID"
                                    SortExpression="id" />--%>

                                <asp:BoundField DataField="unit_code" HeaderText="unit_code"
                                    SortExpression="unit_code" />
                                 <asp:BoundField DataField="cluster_code" HeaderText="CLUSTER CODE"
                                    SortExpression="cluster_code" />
                                 <asp:BoundField DataField="cluster_name" HeaderText="ClUSTER NAME"
                                    SortExpression="cluster_name" />
                                 <asp:BoundField DataField="rm_code" HeaderText="RM CODE"
                                    SortExpression="rm_code" />
                                <asp:BoundField DataField="rm_name" HeaderText="RM NAME"
                                    SortExpression="rm_name" />
                                
                                   <asp:TemplateField HeaderText="REJECT REASON">
                                    <ItemStyle Width="50px" />
                                    <ItemTemplate>
                                        <asp:TextBox runat="server" ID="reject_reason" Text='<%# Eval("reject_reason") %>' Width="180px" CssClass="form-control"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                        <div class="row text-center">
                            <asp:Button ID="btn_attend_approve" Visible="false" runat="server" class="btn btn-primary" OnClick="btn_attend_approve_Click" Text="Approve" OnClientClick="return validateCheckBoxes();" />

                            <asp:Button ID="btn_reject_gv" Visible="false" runat="server" OnClick="btn_reject_gv_Click" class="btn btn-primary" Text="Reject" OnClientClick="return validateCheckBoxes_reject();" />
                        </div>
                    </asp:Panel>
                    <br />
                    <br />
                       <div class="modal fade" id="atte_approve_bm" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Attedance Approve By BM</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel_4_4" runat="server" CssClass="grid-view8">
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
                            <div class="modal fade" id="atte_rejected_zm" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Attedance Rejected By ZM</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel5" runat="server" CssClass="grid-view8">
                                                <asp:GridView ID="gv_branch_reject_by_zm" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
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
                            <div class="modal fade" id="atte_approve_zm" role="dialog" data-dismiss="modal" href="#lost">

                                <div class="modal-dialog">
                                    <div class="modal-content" style="width: 458px;">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4>Attedance Approve By ZM</h4>
                                        </div>

                                        <div class="modal-body">
                                            <asp:Panel ID="Panel7" runat="server" CssClass="grid-view">
                                                <asp:GridView ID="gv_branch_approve_by_zm" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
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
                           
                              <div class="modal fade" id="atte_not_approve_bm" role="dialog" data-dismiss="modal" href="#lost">

                    <div class="modal-dialog">
                        <div class="modal-content" style="width: 458px;">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4>Attedance Not Approve By BM</h4>
                            </div>

                            <div class="modal-body">
                                <asp:Panel ID="Panel23" runat="server" CssClass="grid-view">
                                    <asp:GridView ID="gv_branch_not_approve_by_bm" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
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
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
<%--</form></body></html>--%>

