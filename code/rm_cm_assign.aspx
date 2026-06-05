<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rm_cm_assign.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="rm_cm_assign" EnableEventValidation="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>RM CM Assigning</title>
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
        function pageLoad() {
            function unblock() {
                $.unblockUI();
            }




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
            $('[id$=Div7]').tabs({ selected: st });

            var st = $(this).find("input[id*='HiddenField2']").val();
            if (st == null)
                st = 0;
            $('[id$=Div15]').tabs({ selected: st });
 
            var st = $(this).find("input[id*='HiddenField3']").val();
            if (st == null)
                st = 0;
            $('[id$=Div28]').tabs({ selected: st });

        });
        
        function validate() {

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

        $(function () {


            $('.details').click(function () {

                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            });

        });
        function rm_val() {

            var r = confirm("Are you Sure You Want to Assign RM");

            if (r == true) {

                var ddl_rm_client = document.getElementById('<%=ddl_rm_client.ClientID %>');
                var Selected_ddl_rm_client = ddl_rm_client.options[ddl_rm_client.selectedIndex].text;

                if (Selected_ddl_rm_client == "Select") {
                    alert("Please Select Client Name");
                    ddl_rm_client.focus();
                    return false;
                }

                var ddl_rm_zone = document.getElementById('<%=ddl_rm_zone.ClientID %>');
                var Selected_ddl_ddl_rm_zone = ddl_rm_zone.options[ddl_rm_zone.selectedIndex].text;

                if (Selected_ddl_ddl_rm_zone == "Select" || Selected_ddl_ddl_rm_zone == "") {
                    alert("Please Select Zone Name");
                    ddl_rm_zone.focus();
                    return false;
                }


                

                var ddl_rm_exit = document.getElementById('<%=ddl_rm_exit.ClientID %>');
                var Selected_ddl_rm_exit = ddl_rm_exit.options[ddl_rm_exit.selectedIndex].text;

                if (Selected_ddl_rm_exit == "Select" || Selected_ddl_rm_exit == "") {
                    alert("Please Select Existing RM For Change");
                    ddl_rm_exit.focus();
                    return false;
                }

                var ddl_rm_new = document.getElementById('<%=ddl_rm_new.ClientID %>');
                var Selected_ddl_rm_new = ddl_rm_new.options[ddl_rm_new.selectedIndex].text;

                if (Selected_ddl_rm_new == "Select" || Selected_ddl_rm_new == "") {
                    alert("Please Select Existing RM For Assigning");
                    ddl_rm_new.focus();
                    return false;
                }
                if (Selected_ddl_rm_new == Selected_ddl_rm_exit) {
                    alert("Please Select Different Existing RM For Assigning");
                    ddl_rm_new.focus();
                    return false;
                }

                var txt_rm_left_date = document.getElementById('<%=txt_rm_left_date.ClientID %>');
                if (txt_rm_left_date.value == "") {
                    alert("Please Select Left Date");
                    txt_rm_left_date.focus();
                    return false;
                }
                return true;
            }
            else {
                return false;
            }
        }
        function so_val() {

            var s = confirm("Are you Sure You Want to Assign SO");

            if (s == true) {

                var ddl_so_client = document.getElementById('<%=ddl_so_jso_client.ClientID %>');
                var Selected_ddl_so_client = ddl_so_client.options[ddl_so_client.selectedIndex].text;

                if (Selected_ddl_so_client == "Select") {
                    alert("Please Select Client Name");
                    ddl_so_client.focus();
                    return false;
                }

                var ddl_so_zone = document.getElementById('<%=ddl_so_jso_zone.ClientID %>');
                var Selected_ddl_ddl_so_zone = ddl_so_zone.options[ddl_so_zone.selectedIndex].text;

                if (Selected_ddl_ddl_so_zone == "Select" || Selected_ddl_ddl_so_zone == "") {
                    alert("Please Select Zone Name");
                    ddl_so_zone.focus();
                    return false;
                }

                var ddl_so_exit = document.getElementById('<%=ddl_so_exit.ClientID %>');
                var Selected_ddl_so_exit = ddl_so_exit.options[ddl_so_exit.selectedIndex].text;

                if (Selected_ddl_so_exit == "Select" || Selected_ddl_so_exit == "") {
                    alert("Please Select Existing SO For Change");
                    ddl_so_exit.focus();
                    return false;
                }

                var ddl_employee_type1 = document.getElementById('<%=ddl_employee_type1.ClientID %>');
                var Selected_ddl_employee_type1 = ddl_employee_type1.options[ddl_employee_type1.selectedIndex].text;

                if (Selected_ddl_employee_type1 == "Select" || Selected_ddl_employee_type1 == "") {
                    alert("Please Select Employee Type For Assigning");
                    ddl_employee_type1.focus();
                    return false;
                }

                var ddl_employee_new1 = document.getElementById('<%=ddl_employee_new1.ClientID %>');
                var Selected_ddl_employee_new1 = ddl_employee_new1.options[ddl_employee_new1.selectedIndex].text;

                if (Selected_ddl_employee_new1 == "Select" || Selected_ddl_employee_new1 == "") {
                    alert("Please Select Existing Employee For Assigning");
                    ddl_employee_new1.focus();
                    return false;
                }

                if (Selected_ddl_employee_new1 == Selected_ddl_so_exit) {
                    alert("Please Select Different Existing Employee For Assigning");
                    ddl_employee_new1.focus();
                    return false;
                }
                var txt_so_left_date = document.getElementById('<%=txt_so_left_date.ClientID %>');
                if (txt_so_left_date.value == "") {
                    alert("Please Select Left Date");
                    txt_so_left_date.focus();
                    return false;
                }

                return true;
            }
            else {
                return false;
            }
        }

        function jso_val() {

            var j = confirm("Are you Sure You Want to Assign JSO");

            if (j == true) {

                var ddl_jso_client = document.getElementById('<%=ddl_so_jso_client.ClientID %>');
                var Selected_ddl_jso_client = ddl_jso_client.options[ddl_jso_client.selectedIndex].text;

                if (Selected_ddl_jso_client == "Select") {
                    alert("Please Select Client Name");
                    ddl_jso_client.focus();
                    return false;
                }

                var ddl_jso_zone = document.getElementById('<%=ddl_so_jso_zone.ClientID %>');
                var Selected_ddl_ddl_jso_zone = ddl_jso_zone.options[ddl_jso_zone.selectedIndex].text;

                if (Selected_ddl_ddl_jso_zone == "Select" || Selected_ddl_ddl_jso_zone == "") {
                    alert("Please Select Zone Name");
                    ddl_jso_zone.focus();
                    return false;
                }

                var ddl_jso_exit = document.getElementById('<%=ddl_jso_exit.ClientID %>');
                var Selected_ddl_jso_exit = ddl_jso_exit.options[ddl_jso_exit.selectedIndex].text;

                if (Selected_ddl_jso_exit == "Select" || Selected_ddl_jso_exit == "") {
                    alert("Please Select Existing JSO For Change");
                    ddl_jso_exit.focus();
                    return false;
                }

                var ddl_employee_type2 = document.getElementById('<%=ddl_employee_type2.ClientID %>');
                var Selected_ddl_employee_type2 = ddl_employee_type2.options[ddl_employee_type2.selectedIndex].text;

                if (Selected_ddl_employee_type2 == "Select" || Selected_ddl_employee_type2 == "") {
                    alert("Please Select Employee Type For Assigning");
                    ddl_employee_type2.focus();
                    return false;
                }

                var ddl_employee_new2 = document.getElementById('<%=ddl_employee_new2.ClientID %>');
                var Selected_ddl_employee_new2 = ddl_employee_new2.options[ddl_employee_new2.selectedIndex].text;

                if (Selected_ddl_employee_new2 == "Select" || Selected_ddl_employee_new2 == "") {
                    alert("Please Select Existing Employee For Assigning");
                    ddl_employee_new2.focus();
                    return false;
                }

                if (Selected_ddl_employee_new2 == Selected_ddl_jso_exit) {
                    alert("Please Select Different Existing Employee For Assigning");
                    ddl_employee_new2.focus();
                    return false;
                }

                var txt_jso_left_date = document.getElementById('<%=txt_jso_left_date.ClientID %>');
                if (txt_jso_left_date.value == "") {
                    alert("Please Select Left Date");
                    txt_jso_left_date.focus();
                    return false;
                }

                return true;
            }
            else {
                return false;
            }
        }

        function ha_val() {

            var h = confirm("Are you Sure You Want to Assign HA");

            if (h == true) {

                var ddl_ha_client = document.getElementById('<%=ddl_ha_client.ClientID %>');
                var Selected_ddl_ha_client = ddl_ha_client.options[ddl_ha_client.selectedIndex].text;

                if (Selected_ddl_ha_client == "Select") {
                    alert("Please Select Client Name");
                    ddl_ha_client.focus();
                    return false;
                }

                var ddl_ha_zone = document.getElementById('<%=ddl_ha_zone.ClientID %>');
                var Selected_ddl_ddl_ha_zone = ddl_ha_zone.options[ddl_ha_zone.selectedIndex].text;

                if (Selected_ddl_ddl_ha_zone == "Select" || Selected_ddl_ddl_ha_zone == "") {
                    alert("Please Select Zone Name");
                    ddl_ha_zone.focus();
                    return false;
                }

                var ddl_ha_unit = document.getElementById('<%=ddl_ha_unit.ClientID %>');
                var Selected_ddl_ddl_ha_unit = ddl_ha_unit.options[ddl_ha_unit.selectedIndex].text;

                if (Selected_ddl_ddl_ha_unit == "Select" || Selected_ddl_ddl_ha_unit == "") {
                    alert("Please Select Branch Name");
                    ddl_ha_unit.focus();
                    return false;
                }

                var ddl_ha_exit = document.getElementById('<%=ddl_ha_exit.ClientID %>');
                var Selected_ddl_ha_exit = ddl_ha_exit.options[ddl_ha_exit.selectedIndex].text;

                if (Selected_ddl_ha_exit == "Select" || Selected_ddl_ha_exit == "") {
                    alert("Please Select Existing HA For Change");
                    ddl_ha_exit.focus();
                    return false;
                }

                var ddl_employee_type3 = document.getElementById('<%=ddl_employee_type3.ClientID %>');
                var Selected_ddl_employee_type3 = ddl_employee_type3.options[ddl_employee_type3.selectedIndex].text;

                if (Selected_ddl_employee_type3 == "Select" || Selected_ddl_employee_type3 == "") {
                    alert("Please Select Employee Type For Assigning");
                    ddl_employee_type3.focus();
                    return false;
                }

                var ddl_employee_new3 = document.getElementById('<%=ddl_employee_new3.ClientID %>');
                var Selected_ddl_employee_new3 = ddl_employee_new3.options[ddl_employee_new3.selectedIndex].text;

                if (Selected_ddl_employee_new3 == "Select" || Selected_ddl_employee_new3 == "") {
                    alert("Please Select Employee For Assigning");
                    ddl_employee_new3.focus();
                    return false;
                }

                if (Selected_ddl_employee_new3 == Selected_ddl_ha_exit) {
                    alert("Please Select Different Existing Employee For Assigning");
                    ddl_employee_new3.focus();
                    return false;
                }

                return true;
            }
            else {
                return false;
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel_heading" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-lg-11 col-md-11 col-sm-11 col-xs-12">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Assign Desk</b> </div>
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
                    <li><a id="A1" href="#menu1" runat="server">RM Assining</a></li>
                    <li><a id="A2" href="#menu2" runat="server">CM Assining</a></li>
                    <li><a id="A3" href="#menu3" runat="server">SO/JSO Assining</a></li>
                    <li><a id="A8" href="#menu4" runat="server">HA Assining</a></li>
                </ul>


                <div id="menu1">
                    <br />

                    <div class="row">
                        <div id="Div1" class="col-sm-2 col-xs-12 " runat="server">
                            <b>Client Name:</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_rm_client" runat="server" class="form-control" OnSelectedIndexChanged="ddl_rm_client_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div id="Div5" class="col-sm-2 col-xs-12 " runat="server">
                            <b>Zone Name:</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_rm_zone" runat="server" class="form-control" OnSelectedIndexChanged="ddl_rm_zone_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div id="rm">
                        <div id="Div7" style="background: beige;">
                            <asp:HiddenField ID="HiddenField1" Value="0" runat="server" />
                            <ul>
                                <li><a id="A4" href="#e1" runat="server">RM Replace</a></li>

                                <li><a id="A5" href="#e2" runat="server">RM Cluster Change</a></li>
                            </ul>
                            <br />

                            <div id="e1">
                                <div class="row">
                                    <div id="Div3" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Existing RM For Change:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_rm_exit" runat="server" class="form-control" >
                                        </asp:DropDownList>
                                    </div>
                                    <div id="Div4" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Existing RM For Assigning:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_rm_new" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2 col-xs-12" id="date_picker" runat="server">
                                        <b>Left Date For RM:</b>
                                        <asp:TextBox ID="txt_rm_left_date" runat="server" Visible="true" class="form-control date-picker1 text_box"></asp:TextBox>

                                    </div>
                                    <div class="col-sm-3 col-xs-12">
                                        <br />
                                        <asp:Button ID="btn_rm_assign" runat="server" Text="Assign" class="btn btn-primary" OnClick="btn_rm_assign_Click" OnClientClick="return rm_val()" />
                                    </div>
                                </div>
                            </div>
                            <div id="e2">
                                <div class="row">
                                    <div id="Div8" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Cluster For Change:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_rm_cluster_for_change" runat="server" OnSelectedIndexChanged="ddl_rm_cluster_for_change_SelectedIndexChanged" class="form-control" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div id="Div9" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Cluster Change For RM:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_rm_cluster" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div id="Div10" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Cluster For Assigning:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_rm_cluster_for_assign" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3 col-xs-12">
                                        <br />
                                        <asp:Button ID="btn_rm_cluster_change" runat="server" Text="Change Cluster" Width="60%" class="btn btn-primary" OnClick="btn_rm_cluster_change_Click" />
                                    </div>

                                </div>
                            </div>
                            <br />
                            <br />
                        </div>
                    </div>
                    <br />
                    <br />

                </div>
                <div id="menu2">
                    <div class="panel-body">
                        <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 15px 15px 15px 15px; margin-bottom: 20px; margin-top: 20px">

                            <div class="row">
                                <div id="Div2" class="col-sm-2 col-xs-12 " runat="server">
                                    <b>Client Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_cm_client" runat="server" class="form-control" OnSelectedIndexChanged="ddl_cm_client_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div id="state_name" class="col-sm-2 col-xs-12 " runat="server">
                                    <b>State Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_cm_state" runat="server" class="form-control" OnSelectedIndexChanged="ddl_cm_state_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div id="branch_name" class="col-sm-2 col-xs-12 " runat="server">
                                    <b>Branch Name:</b><span class="text-red">*</span>
                                    <asp:DropDownList ID="ddl_cm_unit_code" runat="server" class="form-control" OnSelectedIndexChanged="ddl_cm_unit_code_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>

                                <div class="col-sm-4 col-xs-12">
                                    <br />
                                    <asp:Button ID="btn_cm_assign" runat="server" Text="Assign" class="btn btn-primary" OnClick="btn_cm_assign_Click" />
                                </div>
                                <br />
                                <br />

                            </div>
                        </div>
                    </div>


                    <br />
                    <br />

                </div>
                <div id="menu3">
                    <br />

                    <div class="row">
                        <div id="Div12" class="col-sm-2 col-xs-12 " runat="server">
                            <b>Client Name:</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_so_jso_client" runat="server" class="form-control" OnSelectedIndexChanged="ddl_so_jso_client_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div id="Div11" class="col-sm-2 col-xs-12 " runat="server">
                            <b>Zone Name:</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_so_jso_zone" runat="server" class="form-control" OnSelectedIndexChanged="ddl_so_jso_zone_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div id="so_jso">
                        <div id="Div15" style="background: beige;">
                            <asp:HiddenField ID="HiddenField2" Value="0" runat="server" />
                            <ul>
                                <li><a id="A6" href="#e3" runat="server">SO Replace</a></li>

                                <li><a id="A7" href="#e4" runat="server">JSO Replace</a></li>
                            </ul>
                            <br />
                            <div id="Div20">
                                <div id="e3">
                                    <div class="row">
                                        <div id="Div17" class="col-sm-2 col-xs-12 " runat="server">
                                            <b>Existing SO For Change:</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_so_exit" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div id="Div18" class="col-sm-2 col-xs-12 " runat="server">
                                            <b>Existing Type For Assigning:</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_employee_type1" runat="server" class="form-control" OnSelectedIndexChanged="ddl_employee_type1_SelectedIndexChanged" AutoPostBack="true">
                                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                                <asp:ListItem Value="SO">SO</asp:ListItem>
                                                <asp:ListItem Value="JSO">JSO</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div id="Div13" class="col-sm-2 col-xs-12 " runat="server">
                                            <b>Assign To:</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_employee_new1" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-2 col-xs-12" id="Div19" runat="server">
                                            <b>Left Date For SO:</b>
                                            <asp:TextBox ID="txt_so_left_date" runat="server" Visible="true" class="form-control date-picker1 text_box"></asp:TextBox>

                                        </div>
                                        <div class="col-sm-3 col-xs-12">
                                            <br />
                                            <asp:Button ID="btn_so_assign" runat="server" Text="Assign" class="btn btn-primary" OnClick="btn_so_assign_Click" OnClientClick="return so_val()" />
                                        </div>
                                    </div>

                                </div>
                                <asp:HiddenField ID="subtab2" Value="0" runat="server" />
                                <div id="e4">
                                    <div class="row">
                                        <div id="Div21" class="col-sm-2 col-xs-12 " runat="server">
                                            <b>Existing JSO For Change:</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_jso_exit" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div id="Div16" class="col-sm-2 col-xs-12 " runat="server">
                                            <b>Existing Type For Assigning:</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_employee_type2" runat="server" class="form-control" OnSelectedIndexChanged="ddl_employee_type2_SelectedIndexChanged" AutoPostBack="true">
                                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                                <asp:ListItem Value="SO">SO</asp:ListItem>
                                                <asp:ListItem Value="JSO">JSO</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div id="Div22" class="col-sm-2 col-xs-12 " runat="server">
                                            <b>Assign To:</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_employee_new2" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-2 col-xs-12" id="Div23" runat="server">
                                            <b>Left Date For JSO:</b>
                                            <asp:TextBox ID="txt_jso_left_date" runat="server" Visible="true" class="form-control date-picker1 text_box"></asp:TextBox>

                                        </div>
                                        <div class="col-sm-3 col-xs-12">
                                            <br />
                                            <asp:Button ID="btn_jso_assign" runat="server" Text="Assign" class="btn btn-primary" OnClick="btn_jso_assign_Click" OnClientClick="return jso_val();" />
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <div id="menu4">
                    <br />

                    <div class="row">
                        <div id="Div25" class="col-sm-2 col-xs-12 " runat="server">
                            <b>Client Name:</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_ha_client" runat="server" class="form-control" OnSelectedIndexChanged="ddl_ha_client_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div id="Div26" class="col-sm-2 col-xs-12 " runat="server">
                            <b>Zone Name:</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_ha_zone" runat="server" class="form-control" OnSelectedIndexChanged="ddl_ha_zone_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div id="Div14" class="col-sm-2 col-xs-12 " runat="server">
                            <b>Branch Name:</b><span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_ha_unit" runat="server" class="form-control" OnSelectedIndexChanged="ddl_ha_unit_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div id="ha">
                        <div id="Div28" style="background: beige;">
                            <asp:HiddenField ID="HiddenField3" Value="0" runat="server" />
                            <ul>
                                <li><a id="A9" href="#e5" runat="server">HA Replace</a></li>
                            </ul>
                            <br />

                            <div id="Div29">
                                <div class="row">
                                    <div id="Div30" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Existing HA For Change:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_ha_exit" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div id="Div31" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Existing Type For Assigning:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_employee_type3" runat="server" class="form-control" OnSelectedIndexChanged="ddl_employee_type3_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="SO">SO</asp:ListItem>
                                            <asp:ListItem Value="JSO">JSO</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div id="Div32" class="col-sm-2 col-xs-12 " runat="server">
                                        <b>Assign To:</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_employee_new3" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <%--<div class="col-sm-2 col-xs-12" id="Div34" runat="server">
                                        <b>Left Date For SO:</b>
                                        <asp:TextBox ID="txt_ha_left_date" runat="server" Visible="true" class="form-control date-picker1 text_box"></asp:TextBox>

                                    </div>--%>
                                    <div class="col-sm-3 col-xs-12">
                                        <br />
                                        <asp:Button ID="btn_ha_assign" runat="server" Text="Assign" class="btn btn-primary" OnClick="btn_ha_assign_Click" OnClientClick="return ha_val()" />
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
