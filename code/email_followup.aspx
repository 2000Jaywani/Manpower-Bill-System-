<%@ Page Title="E-Mail Follow-up" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="email_followup.aspx.cs" Inherits="email_followup" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_header" runat="Server">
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
    <script src="datatable/jszip.min.js"></script>
    <script src="datatable/vfs_fonts.js"></script>
    <script src="datatable/buttons.html5.min.js"></script>
    <script src="datatable/buttons.print.min.js"></script>
    <script src="datatable/buttons.colVis.min.js"></script>

    <style>
        .auto-style1
        {
            color: #FFFFFF;
        }

        .text-red
        {
            color: #f00;
        }

        h2
        {
            border-radius: 5px;
        }

        .grid-view
        {
            height: auto;
            max-height: 300px;
            overflow-y: auto;
            overflow-x: hidden;
        }

        h5
        {
            font-weight: bold;
            font-size: 15px;
        }


        .table
        {
            width: 50%;
            max-width: none;
        }
    </style>


</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <script type="text/javascript">
        function ValidateEmailID(txtEmailID) {
            var filter = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
            if (txtEmailID.value == "") {
                txtEmailID.style.border = "";
                return true;
            }
            else if (filter.test(txtEmailID.value)) {
                txtEmailID.style.border = "";
                return true;
            }
            else {
                txtEmailID.style.borderColor = "red";
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        function unblock() {
            $.unblockUI();
        }
        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
        });
        function pageLoad() {

            //Start sachin send mail validations

            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: 0,
                yearRange: "1990:+100",
                showButtonPanel: true,
                dateFormat: 'mm/yy',
                onClose: function (dateText, inst) {
                    $('.ui-datepicker-calendar').detach();
                    var month = $("#ui-datepicker-div .ui-datepicker-month :selected").val();
                    var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                    $(this).datepicker('setDate', new Date(year, month, 1));

                }
            }).click(function () {
                $('.ui-datepicker-calendar').hide();
            });

            $(".date-picker").attr("readonly", "true");


            $(".date-picker22").datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                yearRange: '1951',
            });

            $(".date-picker22").attr("readonly", "true");
            // end arrears        
        }
        function send_mail_validation() {

            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            var to_mail = document.getElementById('<%=txt_to_mail.ClientID %>');

            var cc_mail = document.getElementById('<%=txt_cc_mail.ClientID %>');

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            if (to_mail.value == "") {
                alert("Please Enter To Mail");
                to_mail.focus();
                return false;

            }

            if (cc_mail.value == "") {
                alert("Please Enter CC Mail");
                cc_mail.focus();
                return false;

            }
        }

        function send_mail_validation2() {

            var txt_month = document.getElementById('<%=txt_month_year.ClientID %>');

            var ddl_client = document.getElementById('<%=ddl_upload_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            var to_mail = document.getElementById('<%=txt_upload_to_mail.ClientID %>');

            var cc_mail = document.getElementById('<%=txt_upload_cc_mail.ClientID %>');

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            if (to_mail.value == "") {
                alert("Please Enter To Mail");
                to_mail.focus();
                return false;

            }

            if (cc_mail.value == "") {
                alert("Please Enter CC Mail");
                cc_mail.focus();
                return false;

            }
        }

        function view_outstanding_validation() {

            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }
        }

        function report_download_validation() {

            var txt_month = document.getElementById('<%=txt_month_year.ClientID %>');

            var ddl_client = document.getElementById('<%=ddl_upload_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (txt_month.value == "") {
                alert("Please Select month & year ");
                txt_month.focus();
                return false;
            }

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }
        }

        function ValidateEmail() {
            var email = document.getElementById("txt_to_mail").value;
            var lblError = document.getElementById("lblError");
            lblError.innerHTML = "";
            var expr = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
            if (!expr.test(email)) {
                lblError.innerHTML = "Invalid email address.";
            }
        }
        //END sachin send mail validations

        // Sachin E-Invoice Validations

        function send_mail_validation3() {

            var ddl_client = document.getElementById('<%=ddl_einvoice_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            var txt_month = document.getElementById('<%=txt_einvoice_date.ClientID %>');
            var bill_upload = document.getElementById('<%=photo_upload.ClientID %>');

            var to_mail = document.getElementById('<%=txt_e_tomail.ClientID %>');
            var cc_mail = document.getElementById('<%=txt_e_cc_mail.ClientID %>');

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            if (txt_month.value == "") {
                alert("Please Select Date");
                txt_month.focus();
                return false;

            }

            if (bill_upload.value == "") {
                alert("Please Upload Document ");
                bill_upload.focus();
                return false;
            }

            if (to_mail.value == "") {
                alert("Please Enter To Mail");
                to_mail.focus();
                return false;

            }

            if (cc_mail.value == "") {
                alert("Please Enter CC Mail");
                cc_mail.focus();
                return false;

            }

        }

        function Req_validation_manual_payment_process_p() {


            var isValid_re = false;
            {

                var gridView3 = document.getElementById('<%= gv_show_invoice.ClientID %>');
                for (var i = 1; i < gridView3.rows.length; i++) {
                    var inputs = gridView3.rows[i].getElementsByTagName('input');
                    if (inputs != null) {
                        if (inputs[0].type == "checkbox") {
                            if (inputs[0].checked) {
                                isValid_re = true;
                                return true;
                            }
                        }
                    }
                }
                alert("Please select atleast one Record ");
                return false;

            }
            ($.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } }))
            return true;
        }

        function unblock() {
            $.unblockUI();
        }

        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=gv_show_invoice.ClientID%>');
            });

            $('[id*=chk_header_material]').click(function () {
                $("[id*='chk_record_material']").attr('checked', this.checked);
            });


        });

        //END   

        // Rohini Manual mail Validations

        function send_mail_validation4() {

            var ddl_client = document.getElementById('<%=ddl_manual_email_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            var ddl_state = document.getElementById('<%=ddl_state_name.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            var ddl_branch_name = document.getElementById('<%=ddl_branch_name.ClientID %>');
            var Selected_ddl_branch_name = ddl_branch_name.options[ddl_branch_name.selectedIndex].text;

            var cc_mail = document.getElementById('<%=txt_cc_mail_id.ClientID %>');
            var to_subject = document.getElementById('<%=TextBox1.ClientID %>');

            var to_mail = document.getElementById('<%=mail1.ClientID %>');
            var to_regards1 = document.getElementById('<%=TextBox2.ClientID %>');

            var to_regards2 = document.getElementById('<%=TextBox3.ClientID %>');
            var to_regards3 = document.getElementById('<%=TextBox4.ClientID %>');


            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }
            if (Selected_ddl_state == "Select") {
                alert("Please Select State Name");
                ddl_state.focus();
                return false;

            }

            if (Selected_ddl_branch_name == "Select") {
                alert("Please Select Branch_Name");
                ddl_branch_name.focus();
                return false;
            }
            if (cc_mail.value == "") {
                alert("Please Enter cc mail");
                cc_mail.focus();
                return false;
            }
            if (to_subject.value == "") {
                alert("Please Enter subject");
                to_subject.focus();
                return false;

                if (to_mail.value == "") {
                    alert("Please Enter the mail body ");
                    to_mail.focus();
                    return false;
                }

                if (to_regards1.value == "") {
                    alert("Please Enter Designation & Company name");
                    to_regards1.focus();
                    return false;
                }
                if (to_regards2.value == "") {
                    alert("Please Enter contact No.");
                    to_regards2.focus();
                    return false;
                }
                if (to_regards3.value == "") {
                    alert("Please Enter email address");
                    to_regards3.focus();
                    return false;
                }
            }

            // END

        }

    </script>
    <script type="text/javascript">

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_show_invoice.ClientID%>').DataTable({
                "responsive": true,
                "sPaginationType": "full_numbers",
                scrollY: "210px",
                scrollX: true,
                scrollCollapse: true,
                paging: true,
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
                ],

            });

            table.buttons().container()
               .appendTo('#<%=gv_show_invoice.ClientID%>_wrapper .col-sm-6:eq(0)');

        });

    </script>
    <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Panel4" runat="server" CssClass="panel panel-primary" Style="border-color: gray;">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase">
                            <b>E-Mail
                            Follow-up</b>
                        </div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;"
                            Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
            <br />
            <div class="container-fluid">
                <div id="tabs" style="background: #f3f1fe; padding: 25px 25px 25px 25px; border: 1px solid #e2e2dd;
                    margin-bottom: 25px; margin-top: 25px; border-radius: 10px">
                    <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                    <ul>
                        <li><a href="#menu0"><b>Attendance E-mail Follow-up</b></a></li>
                        <li><a href="#menu1"><b>Billing Upload format</b></a></li>
                        <li><a href="#menu2"><b>Send E-Invoice</b></a></li>
                        <li><a href="#menu3"><b>Send Manual Email</b></a></li>
                    </ul>
                    <div id="menu0">
                        <div class="container-fluid">
                            <asp:Panel runat="server" ID="Panel9" CssClass="panel panel-primary" Style="border-color: white;
                                background: white">

                                <div class="row">
                                    <br />
                                    <div class="col-sm-3 col-md-offset-2 ">
                                        <b>Client Name :</b>
                                        <asp:DropDownList ID="ddl_client" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>TO MAIL :</b>
                                        <span id="lblError" style="color: red"></span>
                                        <asp:TextBox ID="txt_to_mail" runat="server" onkeyup="ValidateEmailID(this);" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>CC MAIL :</b>
                                        <asp:TextBox ID="txt_cc_mail" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_view" runat="server" CssClass="btn btn-primary convience" Text="View"
                                            OnClick="btn_view_Click" OnClientClick="return view_outstanding_validation();" />
                                    </div>
                                    <div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_send_mail" runat="server" CssClass="btn btn-block btn-primary"
                                            Text="Send Mail" OnClick="btn_send_mail_Click" OnClientClick="return send_mail_validation();"
                                            Style="width: auto" />
                                    </div>
                                    <%--<div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_update" runat="server" CssClass="btn btn-block btn-primary" Text="Update" OnClick="btn_update_Click" OnClientClick="return send_mail_validation();" Style="width: auto" />
                                    </div>--%>
                                    <br />
                                    <br />
                                </div>
                                <br />
                                <br />
                            </asp:Panel>
                            <asp:Panel ID="panel_gv_attendance_fallup" runat="server" Visible="false" CssClass="grid-view"
                                Style="overflow-x: auto;">
                                <h4 class="text-center">Attendance Follow-up</h4>
                                <div class="container-fluid">
                                    <asp:GridView ID="gv_attendance_fallup" CssClass="table" runat="server" AutoGenerateColumns="false"
                                        Font-Size="X-Small" BackColor="White"
                                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="100%">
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
                                            <asp:TemplateField HeaderText="Sr No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME" SortExpression="client_name" />
                                            <asp:BoundField DataField="month" HeaderText="MONTH-YEAR" SortExpression="month" />
                                            <asp:BoundField DataField="previous_cnt" HeaderText="PREVIOUS MONTH" SortExpression="previous_cnt" />
                                            <asp:BoundField DataField="App_by_fin_cnt" HeaderText="APPROVE BY FINANCE" SortExpression="App_by_fin_cnt" />
                                            <asp:BoundField DataField="App_by_admin_cnt" HeaderText="APPROVE BY ADMIN" SortExpression="App_by_admin_cnt" />
                                            <asp:BoundField DataField="App_by_adm_mngr_cnt" HeaderText="APPROVE BY ADMIN MANAGER"
                                                SortExpression="App_by_adm_mngr_cnt" />
                                            <asp:BoundField DataField="pend_cnt" HeaderText="PENDING" SortExpression="pend_cnt" />
                                        </Columns>
                                    </asp:GridView>
                                    <br />
                                </div>
                            </asp:Panel>
                        </div>
                        <br />
                    </div>
                    <div id="menu1">
                        <div class="container-fluid">
                            <asp:Panel runat="server" ID="Panel1" CssClass="panel panel-primary" Style="border-color: white;
                                background: white">

                                <div class="row">
                                    <br />
                                    <div class=" col-md-2 col-xs-12">
                                        <b>Select Month :</b><span class="text-red">*</span>
                                        <asp:TextBox ID="txt_month_year" Class="form-control date-picker" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Client Name :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_upload_client" runat="server" OnSelectedIndexChanged="ddl_upload_client_SelectedIndexChanged"
                                            CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>TO MAIL :</b>
                                        <span id="Span1" style="color: red"></span>
                                        <asp:TextBox ID="txt_upload_to_mail" runat="server" onkeyup="ValidateEmailID(this);"
                                            CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>CC MAIL :</b>
                                        <asp:TextBox ID="txt_upload_cc_mail" runat="server" TextMode="MultiLine"  CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_report_download" runat="server" CssClass="btn btn-primary convience"
                                            Text="Report" OnClick="btn_report_download_Click" OnClientClick="return report_download_validation();"
                                            Style="width: auto" />
                                    </div>
                                    <div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_upload_send_mail" runat="server" CssClass="btn btn-block btn-primary"
                                            Visible="false" Text="Send Mail" OnClick="btn_upload_send_mail_Click" OnClientClick="return report_download_validation();"
                                            Style="width: auto" />
                                    </div>
                                    <%--<div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_update" runat="server" CssClass="btn btn-block btn-primary" Text="Update" OnClick="btn_update_Click" OnClientClick="return send_mail_validation();" Style="width: auto" />
                                    </div>--%>
                                    <br />
                                    <br />
                                </div>
                                <br />
                                <br />
                            </asp:Panel>
                            <asp:Panel ID="panel2" runat="server" Visible="false" CssClass="grid-view" Style="overflow-x: auto;">
                                <h4 class="text-center">Attendance Follow-up</h4>
                                <div class="container-fluid">
                                    <asp:GridView ID="GridView1" CssClass="table" runat="server" AutoGenerateColumns="false"
                                        Font-Size="X-Small" BackColor="White"
                                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="100%">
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
                                            <asp:TemplateField HeaderText="Sr No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME" SortExpression="client_name" />
                                            <asp:BoundField DataField="month" HeaderText="MONTH-YEAR" SortExpression="month" />
                                            <asp:BoundField DataField="previous_cnt" HeaderText="PREVIOUS MONTH" SortExpression="previous_cnt" />
                                            <asp:BoundField DataField="App_by_fin_cnt" HeaderText="APPROVE BY FINANCE" SortExpression="App_by_fin_cnt" />
                                            <asp:BoundField DataField="App_by_admin_cnt" HeaderText="APPROVE BY ADMIN" SortExpression="App_by_admin_cnt" />
                                            <asp:BoundField DataField="App_by_adm_mngr_cnt" HeaderText="APPROVE BY ADMIN MANAGER"
                                                SortExpression="App_by_adm_mngr_cnt" />
                                            <asp:BoundField DataField="pend_cnt" HeaderText="PENDING" SortExpression="pend_cnt" />
                                        </Columns>
                                    </asp:GridView>
                                    <br />
                                </div>
                            </asp:Panel>
                        </div>
                        <br />
                    </div>
                    <div id="menu2">
                        <div class="container-fluid">
                            <asp:Panel runat="server" ID="Panel3" CssClass="panel panel-primary" Style="border-color: white;
                                background: white">
                                <div class="row text-center">
                                    <br />
                                    <div class="col-sm-2 col-xs-12 col-md-offset-2">
                                        <b>Client Name :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_einvoice_client" runat="server" OnSelectedIndexChanged="ddl_einvoice_client_SelectedIndexChanged"
                                            AutoPostBack="true" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class=" col-md-2 col-xs-12">
                                        <b>Select Month :</b><span class="text-red">*</span>
                                        <asp:TextBox ID="txt_einvoice_date" Class="form-control date-picker22"
                                            runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Attachment :</b><span class="text-red">*</span>
                                        <asp:FileUpload ID="photo_upload" runat="server" meta:resourcekey="photo_uploadResource1"
                                            CssClass="text_box" />
                                    </div>
                                    <div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_einvoice_submit" runat="server" CssClass="btn
                    btn-primary convience"
                                            Text="Submit" OnClick="btn_einvoice_submit_Click" OnClientClick="return
                    send_mail_validation3();"
                                            Style="width: auto" />
                                    </div>
                                </div>
                                <div class="row text-center">
                                    <div class="col-sm-2 col-xs-12 col-md-offset-2">
                                        <b>TO MAIL :</b>
                                        <asp:TextBox ID="txt_e_tomail" runat="server" TextMode="MultiLine"
                                            CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>CC MAIL :</b>
                                        <asp:TextBox ID="txt_e_cc_mail" runat="server" TextMode="MultiLine"
                                            CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <br />
                                    <br />
                                </div>
                                <br />
                                <br />

                                <br />
                            </asp:Panel>
                            <br />
                            <br />
                        </div>



                        <%--Start gv_manual_payment_process --%>
                        <div class="container-fluid" runat="server" id="panel_einvoice_gv">
                            <asp:GridView ID="gv_show_invoice" class="table" runat="server" BackColor="White"
                                ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id"
                                AutoGenerateColumns="False" OnRowCommand="gv_show_invoice_RowCommand" OnPreRender="gv_show_invoice_PreRender"
                                OnRowDataBound="gv_show_invoice_RowDataBound">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="White" ForeColor="#000066" />
                                <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White"
                                    CssClass="text-uppercase" />
                                <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                                <RowStyle ForeColor="#000066" BackColor="#ffffff" />
                                <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#00547E" />
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chk_header_material" runat="server"
                                                Text="SELECT RECORD" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk_record_material" runat="server"
                                                CssClass="center-block" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="id" HeaderText="ID" SortExpression="id" />
                                    <asp:TemplateField HeaderText="Sr No.">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_srnumber" runat="server" Text='<%#
                    Container.DataItemIndex+1 %>'
                                                Width="20px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="client_name" HeaderText="Client Name"
                                        SortExpression="client_name" />
                                    <asp:BoundField DataField="e_invoice_date" HeaderText="Invoice
                    Date"
                                        SortExpression="e_invoice_date" />
                                    <asp:BoundField DataField="e_invoice_file" HeaderText="File
                    Name"
                                        SortExpression="e_invoice_file" />
                                    <asp:BoundField DataField="upload_date" HeaderText="Uploaded
                    DateTime"
                                        SortExpression="upload_date" />
                                    <asp:BoundField DataField="status" HeaderText="Send Status"
                                        SortExpression="status" />
                                    <asp:TemplateField HeaderText="DOWNLOAD">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_download_uploaded_einvoice"
                                                runat="server" CausesValidation="false" Style="color: white" OnCommand="lnk_download_uploaded_einvoice_Command"
                                                CommandArgument='<%# Eval("e_invoice_file")%>'><img alt="" height="30"  src="Images/e_download.png"
                    width="30" /></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <div class="row">
                                <div class="row text-center">
                                    <div class=" col-sm-1 col-xs-12 col-md-offset-2">
                                        <asp:Button ID="btn_einvoice_send" runat="server" CssClass="btn
                    btn-block btn-primary"
                                            Visible="false" Text="Send Mail" OnClick="btn_einvoice_send_Click"
                                            Style="width: auto" OnClientClick="return Req_validation_manual_payment_process_p();" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--END gv_manual_payment_process --%>
                    </div>
                    <div id="menu3">
                        <div class="container-fluid">
                            <asp:Panel runat="server" ID="Panel5" CssClass="panel panel-primary" Style="border-color: white;
                                background: white">

                                <div class="row text-center">
                                    <div class="col-sm-1"></div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Branch Staus :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_branch_status" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="1">All</asp:ListItem>
                                            <asp:ListItem Value="2">Attendance Pending</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-sm-2 col-xs-12">
                                        <b>Client Name :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_manual_email_client" runat="server" OnSelectedIndexChanged="ddl_manual_email_client_SelectedIndexChanged2"
                                            AutoPostBack="true" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>State :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_state_name" runat="server" OnSelectedIndexChanged="ddl_state_name_SelectedIndexChanged"
                                            AutoPostBack="true" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>Branch Name :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_branch_name" runat="server" OnSelectedIndexChanged="ddl_branch_name_SelectedIndexChanged"
                                            AutoPostBack="true" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="col-sm-6 col-xm-12 ">
                                <div class="row">
                                    <div class="col-sm-4 col-xs-12">
                                        <b>CC MAIL :</b>
                                        <asp:TextBox ID="txt_cc_mail_id" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <asp:Label ID="Label3" runat="server" Text='Subject:' Width="150"></asp:Label><br />
                                <asp:TextBox ID="TextBox1" CssClass="form-control " runat="server" TextMode="singleline"
                                    row='20' Columns='10' placeholder="Enter Subject"></asp:TextBox><br />
                                <asp:Label ID="Label11" runat="server" Text='Dear Sir/Mam,' Width="150"></asp:Label><br />
                                <br />
                                <asp:Label ID="Label12" runat="server" Text=' Greeting from IHMS.....' Width="200"></asp:Label>
                                <asp:TextBox ID="mail1" CssClass="form-control " runat="server" TextMode="multiline"
                                    row='50' Columns='20' placeholder="Enter Mail Body"></asp:TextBox>

                                <div class="row">
                                    <div class="col-sm-4 col-xm-12" style="margin-top: 10px;">
                                        <asp:Label ID="Label1" runat="server" Text='  Thanks & Regards' TextType="bold" Width="200"></asp:Label>
                                        <asp:TextBox ID="TextBox2" CssClass="form-control " runat="server"
                                            row='20' Columns='10' placeholder="Designation & company name"></asp:TextBox>
                                        <asp:TextBox ID="TextBox3" CssClass="form-control " runat="server" TextMode="singleline"
                                            row='20' Columns='10' placeholder="Contat Number"></asp:TextBox>
                                        <asp:TextBox ID="TextBox4" CssClass="form-control " runat="server" TextMode="singleline"
                                            row='20' Columns='10' placeholder="Email address"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Attachment :</b><span class="text-red">*</span>
                                        <asp:FileUpload ID="FileUpload_mail" runat="server" meta:resourcekey="photo_uploadResource1"
                                            CssClass="text_box" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class=" col-sm-1 col-xs-12" style="margin-top: 14px;">
                                        <asp:Button ID="btn_mail_send" runat="server" CssClass="btn btn-block btn-primary"
                                            Text="Send" OnClick="btn_mail_send_Click" Style="width: auto" OnClientClick="" />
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





