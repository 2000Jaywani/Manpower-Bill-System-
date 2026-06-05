<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="softcopy_email_send.aspx.cs" Inherits="softcopy_email_send" Title="Send Soft Copy Mail" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Soft Copy Send Email</title>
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
    <script src="js/select2.min.js"></script>
    <link href="css/select2.min.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
 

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
    <script src="datatable/vfs_fonts.js"></script>
    <script src="datatable/buttons.html5.min.js"></script>
    <script src="datatable/buttons.print.min.js"></script>
    <script src="datatable/buttons.colVis.min.js"></script>
    <script src="datatable/pdfmake.min.js"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            $(".date-pickers").datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                yearRange: '1950',
                minDate: 0
            });


             $(".date-pickers").attr("readonly", "true");

            var table = $('#<%=gv_send_mail.ClientID%>').DataTable({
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
                ]

             });

             table.buttons().container()
                 .appendTo('#<%=gv_send_mail.ClientID%>_wrapper .col-sm-6:eq(0)');
             $.fn.dataTable.ext.errMode = 'none';


            var table = $('#<%=email_bill.ClientID%>').DataTable({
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
                ]

            });

            table.buttons().container()
                .appendTo('#<%=email_bill.ClientID%>_wrapper .col-sm-6:eq(0)');
            $.fn.dataTable.ext.errMode = 'none';

        });

        function email(e) {
            if (null != e) {

                isIE = document.all ? 1 : 0
                keyEntry = !isIE ? e.which : e.keyCode;
                if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry < '31') || ((keyEntry >= '48') && (keyEntry <= '57')) || (keyEntry == '32') || (keyEntry == '9') || (keyEntry == '64') || (keyEntry == '44') || (keyEntry == '59') || (keyEntry == '46'))

                    return true;
                else {
                    return false;
                }
            }

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
    </script>

    <script type="text/javascript">
        function mail_send() {

            var ddl_client_name = document.getElementById('<%=ddl_client_name.ClientID %>');
            var Selected_ddl_client_name = ddl_client_name.options[ddl_client_name.selectedIndex].text;
            if (Selected_ddl_client_name == "Select") {
                alert("Please Select Client Name");
                ddl_client_name.focus();
                return false;
            }
            var ddl_Bill_type = document.getElementById('<%=ddl_Bill_type.ClientID %>');
            var Selected_ddl_Bill_type = ddl_Bill_type.options[ddl_Bill_type.selectedIndex].text;
            if (Selected_ddl_Bill_type == "Select") {
                alert("Please Select bill type");
                ddl_Bill_type.focus();
                return false;
            }

            var ddl_checklist_billing = document.getElementById('<%=ddl_checklist_billing.ClientID %>');
            var Selected_ddl_checklist_billing = ddl_checklist_billing.options[ddl_checklist_billing.selectedIndex].text;
            if (Selected_ddl_checklist_billing == "Select") {

                alert("Please Select billing");
                ddl_checklist_billing.focus();
                return false;
            }

            var ddlregion = document.getElementById('<%=ddlregion.ClientID %>');
            if (ddlregion != null) {
                var Selected_ddlregion = ddlregion.options[ddlregion.selectedIndex].text;
                if (Selected_ddlregion == "Select" && Selected_ddl_checklist_billing == "Regionwise") {
                    alert("Please Select Region");
                    ddlregion.focus();
                    return false;
                }
            }

            var ddl_state_name = document.getElementById('<%=ddl_state_name.ClientID %>');
            var Selected_ddl_state_name = ddl_state_name.options[ddl_state_name.selectedIndex].text;
            if (Selected_ddl_state_name == "Select") {
                alert("Please Select State Name");
                ddl_state_name.focus();
                return false;
            }

            var ddl_designation = document.getElementById('<%=ddl_designation.ClientID %>');
            if (ddl_designation != null) {
                var Selected_ddl_designation = ddl_designation.options[ddl_designation.selectedIndex].text;
                if (Selected_ddl_designation == "ALL" && Selected_ddl_checklist_billing == "Statewisedesignation") {
                    alert("Please Select Satewise Designation");
                    ddl_designation.focus();
                    return false;
                }
            }

            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            if (ddl_unitcode != null) {
                var Selected_ddl_unitcode = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;
                if (Selected_ddl_unitcode == "Select" && Selected_ddl_checklist_billing == "Branchwise") {
                    alert("Please Select Branch Name");
                    ddl_unitcode.focus();
                    return false;
                }
            }
            var txt_frmmail = document.getElementById('<%=txt_frmmail.ClientID %>');
            if (txt_frmmail.value == "") {
                alert("Please Enter from mail");
                txt_frmmail.focus();
                return false;
            }
            var txt_frmmail = document.getElementById('<%=txt_frmmail.ClientID %>');
            var filter = /^([a-zA-Z0-9_.-])+@(([a-zA-Z0-9-])+.)+([a-zA-Z0-9]{2,4})+$/;
            if (!filter.test(txt_frmmail.value)) {
                alert('Please provide a valid email address');
                txt_frmmail.focus;
                return false;
            }
            var txt_passwrd = document.getElementById('<%=txt_passwrd.ClientID %>');
            if (txt_passwrd.value == "") {
                alert("Please Enter Password");
                txt_passwrd.focus();
                return false;
            }
            var txt_tomail = document.getElementById('<%=txt_tomail.ClientID %>');
            if (txt_tomail.value == "") {
                alert("Please Enter To mail");
                txt_tomail.focus();
                return false;
            }
            var txt_tomail = document.getElementById('<%=txt_tomail.ClientID %>');
            var filter = /^([a-zA-Z0-9_.-])+@(([a-zA-Z0-9-])+.)+([a-zA-Z0-9]{2,4})+$/;
            if (!filter.test(txt_tomail.value)) {
                alert('Please provide a valid email address');
                txt_tomail.focus;
                return false;
            }

        }
        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
        });
    </script>

    <%--==================================validation for menu 2 pay_outstanding_email_details ==============================================--%>
    <script type="text/javascript">

        function user_menuValid() {
            var ddl_state_name = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_state_name = ddl_state_name.options[ddl_state_name.selectedIndex].text;

            var txt_from_mail_1 = document.getElementById('<%=txt_from_mail_1.ClientID %>');
            var txt_from_mail_1 = document.getElementById('<%=txt_from_mail_1.ClientID %>');
            var txt_mail_pass_2 = document.getElementById('<%=txt_mail_pass_2.ClientID %>');
            var txt_to_mail_3 = document.getElementById('<%=txt_to_mail_3.ClientID %>');
            var txt_ccmail_4 = document.getElementById('<%=txt_ccmail_4.ClientID %>');
            var txt_bcmail_5 = document.getElementById('<%=txt_bcmail_5.ClientID %>');
            var txt_thanksregards_6 = document.getElementById('<%=txt_thanksregards_6.ClientID %>');
            var txt_contact_7 = document.getElementById('<%=txt_contact_7.ClientID %>');
            var txt_designation_8 = document.getElementById('<%=txt_designation_8.ClientID %>');
            var txt_companyname_9 = document.getElementById('<%=txt_companyname_9.ClientID %>');
            var txt_biling_10 = document.getElementById('<%=txt_biling_10.ClientID %>');
            var txt_billtagline_11 = document.getElementById('<%=txt_billtagline_11.ClientID %>');
            var txt_attendencetagline_12 = document.getElementById('<%=txt_attendencetagline_12.ClientID %>');

            if (Selected_ddl_state_name == "Select") {
                alert("Please Select Client Name");
                ddl_state_name.focus();
                return false;
            }
            //email
            if (txt_from_mail_1.value == "") {
                alert("Please Enter from mail");
                txt_from_mail_1.focus();
                return false;
            }
            var filter = /^([a-zA-Z0-9_.-])+@(([a-zA-Z0-9-])+.)+([a-zA-Z0-9]{2,4})+$/;
            if (!filter.test(txt_from_mail_1.value)) {
                alert('Please provide a valid email address');
                txt_from_mail_1.focus;
                return false;
            }

            if (txt_mail_pass_2.value == "") {
                alert("Please Enter properly password.......");
                txt_mail_pass_2.focus();
                return false;
            }
            if (txt_to_mail_3.value == "") {
                alert("Please Enter properly to mail.......");
                txt_to_mail_3.focus();
                return false;
            }
            if (txt_ccmail_4.value == "") {
                alert("Please Enter properly CC mail.......");
                txt_ccmail_4.focus();
                return false;
            }
            if (txt_bcmail_5.value == "") {
                alert("Please Enter properly BC mail.......");
                txt_bcmail_5.focus();
                return false;
            }
            if (txt_thanksregards_6.value == "") {
                alert("Please Enter proper Thanks reason.......");
                txt_thanksregards_6.focus();
                return false;
            }
            if (txt_contact_7.value == "") {
                alert("Please Enter 10 digits Contact Number.......");
                $("#menu2").removeClass("fade in active");
                txt_contact_7.focus();
                return false;
            }
            if (txt_designation_8.value == "") {
                alert("Please Enter Properly Designation .......");
                txt_designation_8.focus();
                return false;
            }
            if (txt_companyname_9.value == "") {
                alert("Please Enter Properly Company Name .......");
                txt_companyname_9.focus();
                return false;
            }
            if (txt_biling_10.value == "") {
                alert("Please Enter Properly Billing Cycle .......");
                txt_biling_10.focus();
                return false;
            }

            if (txt_billtagline_11.value == "") {
                alert("Please Enter Properly Billing Tag Line .......");
                txt_billtagline_11.focus();
                return false;
            }
            if (txt_attendencetagline_12.value == "") {
                alert("Please Enter Properly Attendence Tag Line .......");
                txt_attendencetagline_12.focus();
                return false;
            }

        }
    </script>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="panel-body">
            <div class="row">
                <asp:Panel ID="Panel3" runat="server" CssClass="panel panel-primary">
                    <div class="panel-heading">
                        <div class="row">
                            <div class="col-sm-1"></div>
                            <div class="col-sm-9">
                                <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>SoftCopy Send Email</b></div>
                            </div>
                            <div class="col-sm-2 text-right">
                                <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                                    <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div id="tabs" style="background: beige; border-color: gray">
            <asp:HiddenField ID="hidtab" Value="0" runat="server" />
            <ul>
                <li><a id="A1" href="#menu1" runat="server">Softcopy E-Mail Master</a></li>
                <li><a id="A2" href="#menu2" runat="server">Outstanding Payment E-Mail Master</a></li>
            </ul>

            <div id="menu1">
                <div class="panel-body">
                    <asp:Panel ID="panel1" runat="server" CssClass="panel panel-primary" Style="background: #f3f1fe; border-color: #c4c0c0">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-2 col-xs-12">
                                    <b>Client Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_client_name" class="form-control pr_state js-example-basic-single" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_client_name_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2 col-xs-12">
                                    <b>Select Bill Type:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_Bill_type" runat="server" class="form-control" OnSelectedIndexChanged="ddl_Bill_type_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-2 col-md-2  col-xs-12">
                                    <b>Billing:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_checklist_billing" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_checklist_billing_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div id="div_region" runat="server" class="col-sm-2 col-xs-12 region">
                                    <b>Region:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddlregion" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlregion_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>State Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_state_name" runat="server" DataTextField="STATE" DataValueField="STATE" class="form-control text_box" OnSelectedIndexChanged="ddl_state_name_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div id="div_branch" runat="server" class="col-sm-2 col-xs-12 text-left">
                                    <b>Branch Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_unitcode" runat="server" DataTextField="STATE" DataValueField="STATE" class="form-control text_box">
                                    </asp:DropDownList>
                                </div>
                                <div id="div_designation" runat="server" class="col-sm-2 col-xs-12 region">
                                    <b>Statewise Designation:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_designation" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>From Mail Id:</b><span style="color: red">*</span>
                                    <asp:TextBox ID="txt_frmmail" class="form-control" runat="server" onkeypress="return email(event)"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Password:</b><span style="color: red">*</span>
                                    <asp:TextBox ID="txt_passwrd" class="form-control" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>To Mail Id:</b><span style="color: red">*</span>
                                    <asp:TextBox ID="txt_tomail" class="form-control" runat="server" onkeypress="return email(event)"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>CC Mail Id:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_cc_mail" class="form-control" TextMode="MultiLine" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <asp:TextBox ID="txt_sub_mail" class="form-control" TextMode="MultiLine" runat="server" Visible="false"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <asp:TextBox ID="txt_mail_body" class="form-control" TextMode="MultiLine" runat="server" Visible="false"></asp:TextBox>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="row">
                                <div class="row text-center">
                                    <asp:Button ID="btn_Save" runat="server" CssClass="btn btn-primary" Text="Save" OnClientClick="return mail_send();" OnClick="btn_Save_Click" />
                                    <asp:Button ID="btn_clear" runat="server" class="btn btn-primary" Text=" clear " OnClick="btn_clear_Click" OnClientClick="return " />
                                </div>
                            </div>

                            <asp:Panel ID="Panel20" runat="server">
                                <div style="height: 400px; overflow: auto">
                                    <asp:GridView ID="gv_send_mail" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" OnPreRender="gv_send_mail_PreRender"
                                        AutoGenerateColumns="False">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                        <EditRowStyle BackColor="#999999" />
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
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="client_code" HeaderText="Client Code" SortExpression="client_code" Visible="false" />
                                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                            <asp:BoundField DataField="billing_type" HeaderText="Bill Type" SortExpression="billing_type" />
                                            <asp:BoundField DataField="billing_wise" HeaderText="Billing Wise" SortExpression="billing_wise" />
                                            <asp:BoundField DataField="region" HeaderText="Region" SortExpression="region" />
                                            <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                            <asp:BoundField DataField="grade_code" HeaderText="Designation" SortExpression="grade_code" />
                                            <asp:BoundField DataField="unit_code" HeaderText="Unit Code" SortExpression="unit_code" Visible="false" />
                                            <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                                            <asp:BoundField DataField="from_email_id" HeaderText="From Email Id" SortExpression="from_email_id" />
                                            <asp:BoundField DataField="password" HeaderText="Password" SortExpression="password" />
                                            <asp:BoundField DataField="to_email_id" HeaderText="To mail " SortExpression="to_email_id" />
                                            <asp:BoundField DataField="cc_mail_id" HeaderText="CC Mail" SortExpression="cc_mail_id" />
                                            <asp:BoundField DataField="subject" HeaderText="subject" SortExpression="subject" Visible="false" />
                                            <asp:TemplateField HeaderText="Edit">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btn_edit" Text="Edit" runat="server" CssClass="btn btn-primary" OnClick="btn_edit_Click" Style="color: white"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                </div>
                            </asp:Panel>
                        </div>
                    </asp:Panel>
                </div>
            </div>


            <div id="menu2">
                <div class="panel-body">
                    <asp:Panel ID="panel4" runat="server" CssClass="panel panel-primary" Style="background: #f3f1fe; border-color: #c4c0c0">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-2 col-xs-12">
                                    <b>Client Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_client" class="form-control pr_state js-example-basic-single" runat="server" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>From Mail Id:</b><span style="color: red">*</span>
                                    <asp:TextBox ID="txt_from_mail_1" class="form-control" runat="server" onkeypress="return email(event)"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Password:</b><span style="color: red">*</span>
                                    <asp:TextBox ID="txt_mail_pass_2" class="form-control" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>To Mail :</b><span style="color: red">*</span>
                                    <asp:TextBox ID="txt_to_mail_3" class="form-control" runat="server" onkeypress="return email(event)"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>CC Mail Id:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_ccmail_4" class="form-control" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>BC Mail Id:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_bcmail_5" class="form-control" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Thanks & Regards:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_thanksregards_6" class="form-control" runat="server"></asp:TextBox>
                                </div>

                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Contact:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_contact_7" class="form-control" onkeypress="return isNumber(event)" MaxLength="10" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Designation:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_designation_8" class="form-control" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Company Name:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_companyname_9" class="form-control" Text="IH&MS" ReadOnly="true" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Billing Cycle:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_biling_10" class="form-control" ReadOnly="true" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Billing Tagline:</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_billtagline_11" runat="server" class="form-control"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>Attendance Tagline :</b><span style="color: red"></span>
                                    <asp:TextBox ID="txt_attendencetagline_12" runat="server" class="form-control"></asp:TextBox>
                                </div>

                            </div>
                            <br />
                            <br />
                            <div class="row">
                                <div class="row text-center">
                                    <asp:Button ID="Button_save" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btn_save_click11" OnClientClick="return user_menuValid();" />
                                    <asp:Button ID="Button_clear" runat="server" class="btn btn-primary" Text="clear" OnClick="Button_clear_Click" />
                                </div>
                            </div>
                            <br />
                            <%-----------------------------------------------------Creating gridview in live data showing--------------------------------------%>
                            <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; border: 1px solid white">
                                <asp:Panel ID="Panel2" runat="server" class="panel-body">
                                    <asp:GridView ID="email_bill" class="table" runat="server" HeaderStyle-CssClass="FixedHeader" AutoGenerateColumns="false" ForeColor="#333333" Font-Size="X-Small" OnSelectedIndexChanged="email_bill_SelectedIndexChanged1"
                                        OnRowDataBound="email_bill_RowDataBound" OnPreRender="email_bill_PreRender">
                                       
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
                                            <asp:TemplateField HeaderText="SR.NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_2" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:BoundField DataField="comp_code" HeaderText="Comp Code" SortExpression="comp_code" />       --%>
                                            <asp:BoundField DataField="client_code" HeaderText="Client Code" SortExpression="client_code" />
                                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                            <asp:BoundField DataField="from_mail" HeaderText="From Mail" SortExpression="from_mail" />
                                            <asp:BoundField DataField="from_mail_pw" HeaderText="From mail password" SortExpression="from_mail_pw" />
                                            <asp:BoundField DataField="to_mail" HeaderText="To Mail" SortExpression="to_mail" />
                                            <asp:BoundField DataField="cc_mail" HeaderText="CC mail" SortExpression="cc_mail" />
                                            <asp:BoundField DataField="bcc_mail" HeaderText="BCC mail" SortExpression="bcc_mail" />
                                            <asp:BoundField DataField="thanks_n_reguards" HeaderText="Thanks & Regards" SortExpression="thanks_n_reguards" />
                                            <asp:BoundField DataField="contact" HeaderText="Contact" SortExpression="contact" />
                                            <asp:BoundField DataField="designation" HeaderText="Designation" SortExpression="designation" />
                                            <asp:BoundField DataField="comp_name" HeaderText="Company Name" SortExpression="comp_name" />
                                            <asp:BoundField DataField="billing_cycle" HeaderText="Billing Cycle" SortExpression="billing_cycle" />
                                            <asp:BoundField DataField="billing_tag_line" HeaderText="Billing Tag Line" SortExpression="billing_tag_line" />
                                            <asp:BoundField DataField="attendance_tag_line" HeaderText="Attendence Tag Line" SortExpression="attendance_tag_line" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>



                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
