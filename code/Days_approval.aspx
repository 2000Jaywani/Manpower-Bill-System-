<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Days_approval.aspx.cs" Inherits="Days_approval" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Attendance Approval</title>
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
    <script src="datatable/vfs_fonts.js"></script>
    <script src="datatable/buttons.html5.min.js"></script>
    <script src="datatable/buttons.print.min.js"></script>
    <script src="datatable/buttons.colVis.min.js"></script>
    <script type="text/javascript">

        function pageLoad() {


            $(document).ready(function () {
                var st = $(this).find("input[id*='hidtab']").val();
                if (st == null)
                    st = 0;
                $('[id$=tabs]').tabs({ selected: st });
            });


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




            $('[id*=chk_gv_header]').click(function () {
                $("[id*='chk_client_record']").attr('checked', this.checked);
            });
            $('[id*=chk_gv]').click(function () {
                $("[id*='chk_client']").attr('checked', this.checked);
            });


            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_rm_approval.ClientID%>').DataTable({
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
                    .appendTo('#<%=gv_rm_approval.ClientID%>_wrapper .col-sm-6:eq(0)');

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


        function process_validation() {

            var txt_date = document.getElementById('<%=txt_date.ClientID %>');

            if (txt_date.value == "") {
                alert("Please Select Month/Year ");
                txt_date.focus();
                return false;
            }


            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name ");
                ddl_client.focus();
                return false;
            }

            
            return true;

        }

        // validation on rm approve btn
        function approval_r_m() {
            var r = confirm("Are you Sure You Want to Approve This Record");
            if (r == true) {




                var isValid_re = false; {

                    var gridView3 = document.getElementById('<%= gv_rm_approval.ClientID %>');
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
             else {
                 return false;
             }
         }



        // validation on rm reject btn

        function rejection_r_m() {
            var r = confirm("Are you Sure You Want to Reject This Record");
            if (r == true) {




                var isValid_re = false; {

                    var gridView3 = document.getElementById('<%= gv_rm_approval.ClientID %>');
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
            else {
                return false;
            }
        }






        function Req_validation() {

            var ddl_client_attend = document.getElementById('<%=ddl_client_attend.ClientID %>');
            var Selected_ddl_client = ddl_client_attend.options[ddl_client_attend.selectedIndex].text;

            var txttodate = document.getElementById('<%=txttodate.ClientID %>');
            if (txttodate.value == "") {
                alert("Please Select Month/Year");
                txttodate.focus();
                return false;
            }
            if (Selected_ddl_client == "Select") {
                alert("Please Select Client");
                ddl_client_attend.focus();
                return false;
            }
            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            if (Selected_ddl_state == "Select") {
                alert("Please Select State");
                ddl_state.focus();
                return false;
            }

            return true;

        }

        function r_m_validation() {

            var txt_date_r_m = document.getElementById('<%=txt_date_r_m.ClientID %>');
            if (txt_date_r_m.value == "") {
                alert("Please Select Month/Year");
                txt_date_r_m.focus();
                return false;
            }



            var ddl_client_r_m = document.getElementById('<%=ddl_client_r_m.ClientID %>');
            var Selected_ddl_client_r_m = ddl_client_r_m.options[ddl_client_r_m.selectedIndex].text;


            if (Selected_ddl_client_r_m == "Select") {
                alert("Please Select Client Name");
                ddl_client_r_m.focus();
                return false;
            }
            var ddl_state_r_m = document.getElementById('<%=ddl_state_r_m.ClientID %>');
            var Selected_ddl_state_r_m = ddl_state_r_m.options[ddl_state_r_m.selectedIndex].text;

            if (Selected_ddl_state_r_m == "Select") {
                alert("Please Select State Name");
                ddl_state_r_m.focus();
                return false;
            }

            var ddl_branch_r_m = document.getElementById('<%=ddl_branch_r_m.ClientID %>');
            var Selected_ddl_branch_r_m = ddl_branch_r_m.options[ddl_branch_r_m.selectedIndex].text;

            if (Selected_ddl_branch_r_m == "Select") {
                alert("Please Select Branch Name");
                ddl_branch_r_m.focus();
                return false;
            }


            var ddl_invoice_slot = document.getElementById('<%=ddl_invoice_slot.ClientID %>');
            var Selected_ddl_invoice_slot = ddl_invoice_slot.options[ddl_invoice_slot.selectedIndex].text;


            if (Selected_ddl_invoice_slot == "Select") {
                alert("Please Select Invoice Slot");
                ddl_invoice_slot.focus();
                return false;
            }


            return true;




        }



        function Search_Gridview(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=gv_check_days_record.ClientID %>");
            var rowData;
            for (var i = 1; i < tblData.rows.length; i++) {
                rowData = tblData.rows[i].innerHTML;
                var styleDisplay = 'none';
                for (var j = 0; j < strData.length; j++) {
                    if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                        styleDisplay = '';
                    else {
                        styleDisplay = 'none';
                        break;
                    }
                }
                tblData.rows[i].style.display = styleDisplay;
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="server">
    <div class="container-fluid">
        <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
        <asp:Panel ID="Panel1" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="text-align: center; color: #fff; font-size: small;"><b>Attendance Approval</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
            <div class="container-fluid">
                <div id="tabs" style="background: beige; border-color: gray">
                    <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                    <ul>
                        <li><a id="A1" href="#menu1" runat="server">Last Seven Days Approval</a></li>
                        <li><a href="#menu2">Attendance Approval</a></li>
                        <li><a href="#menu3">R&M Approval</a></li>


                    </ul>
                    <div id="menu1">
                        <div class="panel-body">
                            <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 25px 25px 25px 25px; margin-bottom: 20px; margin-top: 20px">

                                <div class="row">
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Month/Year</b>
                                        <asp:TextBox ID="txt_date" runat="server" class="form-control date-picker"></asp:TextBox>
                                    </div>

                                    <div class="col-sm-2 col-xs-12">
                                        <b>Client Name :</b>
                                        <asp:DropDownList ID="ddl_client" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2 col-xs-12 ">
                                        <asp:Button ID="btn_process" runat="server" class="btn btn-primary" Text="Process" OnClick="btn_process_Click" OnClientClick="return  process_validation();" />
                                    </div>
                                    <br />
                                </div>
                                <br />
                            </div>
                            <br />
                            <%-- <div class="row">--%>
                            <div class="container-fluid" id="check_days" runat="server" style="width: 100%;">
                                <div class="row" id="check_invoice" runat="server">
                                    <div class="col-sm-10 col-xs-12"></div>
                                    <div class="col-sm-2 col-xs-12">
                                        Search :
                        <asp:TextBox runat="server" ID="txt_search" CssClass=" form-control" onkeyup="Search_Gridview(this)" />
                                    </div>
                                </div>
                                <br />

                                <asp:Panel ID="Panel6" runat="server" BackColor="#f3f1fe" Style="overflow-y: auto; max-height: 250px; overflow-x: hidden">
                                    <asp:GridView ID="gv_check_days_record" class="table" OnPreRender="gv_check_days_record_PreRender" OnRowDataBound="gv_check_days_record_RowDataBound"
                                        HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" DataKeyNames="Emp_code"
                                        ShowFooter="false"
                                        data-toggle="modal"
                                        BorderColor="#CCCCCC" BorderStyle="None"
                                        BorderWidth="1px" Width="100%">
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
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="chk_gv_header" runat="server" Text=" SELECT " />
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk_client_record" runat="server" CssClass="center-block" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="client" HeaderText="Client name" SortExpression="client" />
                                            <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                            <asp:BoundField DataField="unit_name" HeaderText="Unit Name" SortExpression="unit_name" />
                                            <asp:BoundField DataField="unit_code" HeaderText="unit Name" SortExpression="unit_code" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="emp_code" HeaderText="Employee Code" SortExpression="emp_code" />
                                            <asp:BoundField DataField="TOT_DAYS_PRESENT" HeaderText="Present Days" SortExpression="TOT_DAYS_PRESENT" />
                                            <asp:BoundField DataField="TOT_DAYS_ABSENT" HeaderText="Absent Days" SortExpression="TOT_DAYS_ABSENT" />

                                            <%-- <asp:TemplateField HeaderText="Approve">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btn_approve" Text="Approve" runat="server" CssClass="btn btn-primary" Style="color:white" OnClick="btn_approve_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                                            
                                    </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="Hold">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btn_hold" Text="Hold" runat="server" CssClass="btn btn-primary" Style="color: white" OnClick="btn_hold_Click" OnClientClick="return confirm('Are you sure want to Hold The Record?');"></asp:LinkButton>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reason">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_reason" runat="server" CssClass="form-control" Width="150" Text='<%# Eval("last_day_hold_reason") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />

                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                                <div class="row text-center">
                                    <asp:Button ID="btn_approve" runat="server" class="btn btn-primary" Text="Approve" OnClick="btn_approve_Click" OnClientClick="return confirm('Are you sure want to Approve The Records?');" />
                                </div>
                            </div>
                            <%-- </div>--%>
                            <br />
                        </div>
                    </div>
                    <div id="menu2">

                        <div class="panel-body">
                            <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 25px 25px 25px 25px; margin-bottom: 20px; margin-top: 20px">

                                <div class="row">
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Month / Year :</b><span class="text-red" style="color: red">*</span>
                                        <asp:TextBox ID="txttodate" runat="server" Visible="true" class="form-control date-picker text_box"></asp:TextBox>

                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Client Name :</b> <span class="text-red" style="color: red">*</span>
                                        <asp:DropDownList ID="ddl_client_attend" DataValueField="client_code" DataTextField="client_name" AutoPostBack="true" OnSelectedIndexChanged="ddl_client_attend_SelectedIndexChanged" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>State :</b><span class="text-red" style="color: red">*</span>
                                        <asp:DropDownList ID="ddl_state" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true" />
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Branch Name :</b> <span class="text-red" style="color: red">*</span>
                                        <asp:DropDownList ID="ddl_unitcode" runat="server" class="form-control text_box">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-4 col-xs-12">
                                        <br />
                                        <asp:Button ID="btn_attend_show" runat="server" Text="Show" class="btn btn-primary" OnClientClick="return Req_validation();" OnClick="btn_attend_show_Click" />
                                        <asp:Button ID="btn_client_attend" Visible="false" runat="server" Width="40%" Text="Client Attendance" class="btn btn-primary" OnClientClick="return Req_validation();" OnClick="btn_attend_Click" />
                                        <asp:Button ID="btn_report" runat="server" Width="20%" Text="Report" class="btn btn-primary" OnClientClick="return Req_validation();" OnClick="btn_report_Click" />
                                    </div>


                                </div>

                                <br />
                                <br />
                                <div class="col-sm-6 col-xs-12">


                                    <div style="max-height: 150px; overflow-y: auto; width: 70%; margin-left: 80em">
                                        <asp:Panel ID="Notification_panel" runat="server">

                                            <table border="1" class="table table-striped">

                                                <tr style="background-color: #bfbcbc; font-size: 12px; font-weight: bold;">

                                                    <th>Branch Count</th>
                                                    <th style="text-align: center">Notification</th>
                                                    <th>Emp Count</th>
                                                </tr>
                                                <tr>
                                                    <asp:Panel ID="panel_deployment" runat="server">
                                                        <td class="nt_style"><%=deployment %></td>
                                                        <td style="font: bold;"><a data-toggle="modal" href="#branch_deployment"><b>Branches Having  No  Deployment</b></a></td>
                                                        <td class="nt_style">0</td>
                                                    </asp:Panel>
                                                </tr>
                                                <tr>
                                                    <asp:Panel ID="panel_clo_branch" runat="server">
                                                        <td class="nt_style"><%=closed_branch %></td>
                                                        <td style="font: bold;"><a data-toggle="modal" href="#branch_close"><b>Branches Have  Closed </b></a></td>
                                                        <td class="nt_style"><%=Emp_closed_branch %></td>
                                                    </asp:Panel>
                                                </tr>
                                                <tr>
                                                    <asp:Panel ID="remaining_panel" runat="server">
                                                        <td class="nt_style"><%=Message%></td>
                                                        <td style="font: bold;"><a data-toggle="modal" href="#attendance"><b>Branches Not Approved By Admin</b></a></td>
                                                        <td class="nt_style"><%=Emp_Message %></td>
                                                    </asp:Panel>
                                                </tr>
                                                <tr>
                                                    <asp:Panel ID="policy_panel" runat="server">
                                                        <td class="nt_style"><%=policy%></td>
                                                        <td style="font: bold;"><a data-toggle="modal" href="#div_policy"><b>Branches Policy Remaining</b></a></td>
                                                        <td class="nt_style"></td>
                                                    </asp:Panel>
                                                </tr>
                                                <tr>
                                                    <asp:Panel ID="approval_panel" runat="server">
                                                        <td class="nt_style"><%=appro_attendannce%></td>
                                                        <td style="font: bold;"><a data-toggle="modal" href="#approve_attendance"><b>Branches Approved By Admin</b></a></td>
                                                        <td class="nt_style"><%=Emp_appro_attendannce %></td>
                                                    </asp:Panel>
                                                </tr>
                                                <tr>
                                                    <asp:Panel ID="ad_panel" runat="server">
                                                        <td class="nt_style"><%=admin_manager_approve%></td>
                                                        <td style="font: bold;"><a data-toggle="modal" href="#admin_manager"><b>Branches Approved By Admin Manager</b></a></td>
                                                        <td class="nt_style"><%=emp_admin_manager_approve %></td>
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
                                                </tr>


                                            </table>
                                        </asp:Panel>

                                    </div>
                                </div>
                                <div class="modal fade" id="reject_attendance" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 720px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches Reject Attendance</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel2" runat="server" CssClass="grid-view">
                                                    <asp:GridView ID="gv_reject_attendance" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                        <Columns>
                                                            <asp:BoundField DataField="CUNIT" HeaderText="Branch Name" SortExpression="CUNIT" />
                                                            <asp:BoundField DataField="Rejected_Reason" HeaderText="Rejected Reason" SortExpression="Rejected_Reason" />
                                                            <asp:BoundField DataField="Rejected_Date" HeaderText="Rejected Date" SortExpression="Rejected_Date" />
                                                            <asp:BoundField DataField="Rejected_By" HeaderText="Rejected By" SortExpression="Rejected_By" />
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
                                <div class="modal fade" id="branch_deployment" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 458px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches Having  No Deployment</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel3" runat="server" CssClass="grid-view">
                                                    <asp:GridView ID="gv_branch_deployment" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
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
                                <div class="modal fade" id="branch_close" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 458px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches Have Closed</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel7" runat="server" CssClass="grid-view">
                                                    <asp:GridView ID="gv_branch_close" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                        <Columns>
                                                            <asp:BoundField DataField="CUNIT" HeaderText="Branches" SortExpression="CUNIT" />
                                                            <asp:BoundField DataField="branch_close_date" HeaderText="Branche Closing Date" SortExpression="branch_close_date" />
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
                                <div class="modal fade" id="approve_attendance" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 458px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches With Approve Attendance</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel4" runat="server" CssClass="grid-view">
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
                                <div class="modal fade" id="admin_manager" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 458px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches Approved By Admin Manager</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel10" runat="server" CssClass="grid-view">
                                                    <asp:GridView ID="gv_admin_manager_approve" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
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
                                <div class="modal fade" id="attendance" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 458px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches Having No Attendance</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel5" runat="server" CssClass="grid-view">
                                                    <asp:GridView ID="gv_remain_attendance" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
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
                                <div class="modal fade" id="div_policy" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 458px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches With No Billing Policy.</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel8" runat="server" CssClass="grid-view">
                                                    <asp:GridView ID="grd_policy" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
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
                                <div class="modal fade" id="approve_attendance_finance" role="dialog" data-dismiss="modal" href="#lost">

                                    <div class="modal-dialog">
                                        <div class="modal-content" style="width: 458px;">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4>Branches  Approve By Finance</h4>
                                            </div>

                                            <div class="modal-body">
                                                <asp:Panel ID="Panel9" runat="server" CssClass="grid-view">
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

                                </div>

                            </div>

                        </div>
                        <asp:Panel ID="gv_attendance_panel" runat="server" CssClass="grid-view" Visible="false">

                            <div class="row text-center">
                                <h3>Approve Attendance By Admin</h3>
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
                                    <asp:BoundField DataField="status" HeaderText="CURRENT STATUS"
                                        SortExpression="status" />
                                    <asp:BoundField DataField="attendance_file" HeaderText="Attendance_file"
                                        SortExpression="attendance_file" />
                                    <asp:TemplateField HeaderText="DOWNLOAD">
                                        <%-- <ItemStyle Width="50px" />--%>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_attendance" runat="server" Width="90%" CausesValidation="false" Text="Attendance Sheet" CommandArgument='<%#Eval("attendance_file")+","+Eval("branch_name") %>' OnCommand="lnkDownload_Command" CssClass="btn btn-primary" Style="color: white"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="REJECT REASON">
                                        <ItemStyle Width="50px" />
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="reject_reason" Text='<%# Eval("rejected_reason") %>' Width="180px" CssClass="form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="FEEDBACK LINK">
                                        <ItemStyle Width="50px" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_fb" runat="server" Text="View Feedback Report" OnClick="lbtn_fb_Click" CommandArgument='<%#Eval("unit_code")%>' ForeColor="Blue" Font-Bold="True"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="id" HeaderText="ID"
                                        SortExpression="id" />

                                    <asp:BoundField DataField="unit_code" HeaderText="unit_code"
                                        SortExpression="unit_code" />
                                </Columns>
                            </asp:GridView>
                            <div class="container" style="width: 60%; margin-top: 2%;">
                                <asp:Panel ID="pnl_feedback_report" runat="server" CssClass="grid-view">
                                    <asp:GridView ID="grd_feedback" class="table" runat="server" BackColor="White" OnRowDataBound="grd_feedback_RowDataBound"
                                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                                        AutoGenerateColumns="False" Width="100%">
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
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="feedback" HeaderText="Particular" SortExpression="feedback" />
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <asp:Label ID="good" runat="server" Text='GOOD' Width="50px"></asp:Label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk_good" runat="server" CssClass="center-block"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <asp:Label ID="satisfactory" runat="server" Text='Satisfactory' Width="100px"></asp:Label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk_satisfactory" runat="server" CssClass="center-block"  />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <asp:Label ID="need_improvement" runat="server" Text='Need Improvement' Width="100px"></asp:Label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk_need_improvement" runat="server" CssClass="center-block"   />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="any_other_remark" HeaderText="Any Other Remark" SortExpression="any_other_remark" />
                                            <asp:BoundField DataField="unit_code" HeaderText="unit_code" SortExpression="unit_code" />
                                        </Columns>
                                    </asp:GridView>
                                    <div class="row text-center">
                                        <asp:Button ID="btn_fb_approve" Visible="false" runat="server" class="btn btn-primary" Text="Approve Feedback"  OnClick="btn_fb_approve_Click"  Style="margin-bottom: 15px; width: 20%;" />
                                        <asp:Button ID="btn_fb_reject" Visible="false" runat="server" class="btn btn-primary" Text="Reject Feedback"  OnClick="btn_fb_reject_Click"  Style="margin-bottom: 15px; width: 20%;" />
                                    </div>
                                </asp:Panel>
                            </div>
                            <div class="row text-center">
                                <asp:Button ID="btn_attend_approve" Visible="false" runat="server" class="btn btn-primary" OnClick="btn_attend_approve_Click" Text="Approve" OnClientClick="return validateCheckBoxes();" />

                                <asp:Button ID="btn_reject_gv" Visible="false" runat="server" OnClick="btn_reject_gv_Click" class="btn btn-primary" Text="Reject" OnClientClick="return validateCheckBoxes_reject();" />
                            </div>
                        </asp:Panel>
                    </div>

                    <div id="menu3">

                        <div class="row">



                            <div class="col-sm-2 col-xs-12">
                                <b>Month / Year :<span class="text-red">*</span></b>
                                <asp:TextBox ID="txt_date_r_m" runat="server" Visible="true" class="form-control date-picker text_box"></asp:TextBox>

                            </div>



                            <div class="col-sm-2 col-xs-12">
                                <b>Client Name :</b> <span class="text-red" style="color: red">*</span>
                                <asp:DropDownList ID="ddl_client_r_m" DataValueField="client_code" DataTextField="client_name" AutoPostBack="true" OnSelectedIndexChanged="ddl_client_r_m_SelectedIndexChanged" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>State :</b><span class="text-red" style="color: red">*</span>
                                <asp:DropDownList ID="ddl_state_r_m" runat="server" OnSelectedIndexChanged="ddl_state_r_m_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" />
                            </div>


                            <div class="col-sm-2 col-xs-12">
                                <b>Branch Name : <span class="text-red">*</span></b>
                                <asp:DropDownList ID="ddl_branch_r_m" runat="server" class="form-control text_box">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-2 col-xs-10">
                                <b>Invoice Slot :<span class="text-red">*</span></b>
                                <asp:DropDownList ID="ddl_invoice_slot" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="Select">Select</asp:ListItem>
                                    <asp:ListItem Value="1_to_15">1 to 15</asp:ListItem>
                                    <asp:ListItem Value="16_to_30">16 to 30</asp:ListItem>
                                </asp:DropDownList>
                            </div>


                            <br />
                            <div class="col-sm-2 col-xs-12">
                                <asp:Button ID="btn_show_r_m" runat="server" Text="Show" class="btn btn-primary" OnClick="btn_show_r_m_Click" OnClientClick="return r_m_validation(); " />

                            </div>


                        </div>


                        <br />

                        <asp:Panel ID="gv_r_m" runat="server" CssClass="grid-view" Style="overflow-x: auto;">

                            <div class="row text-center">
                                <h3>R&M Approve By HO</h3>
                            </div>
                            <asp:GridView ID="gv_rm_approval" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnPreRender="gv_rm_approval_PreRender" OnRowDataBound="gv_rm_approval_RowDataBound">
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
                                    <asp:BoundField DataField="ID" HeaderText="ID"
                                        SortExpression="ID" />
                                    <asp:TemplateField HeaderText="Sr No.">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chk_gv_header_r_m" runat="server" Text=" SELECT " />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk_client" runat="server" CssClass="center-block" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="state_name" HeaderText="STATE NMAE"
                                        SortExpression="state_name" />
                                    <asp:BoundField DataField="unit_name" HeaderText="BRANCH NAME"
                                        SortExpression="unit_name" />
                                    <asp:BoundField DataField="help_req_number" HeaderText="HELP REQ NUMBER"
                                        SortExpression="help_req_number" />
                                    <asp:BoundField DataField="booked_date" HeaderText="BOOKING DATE"
                                        SortExpression="booked_date" />

                                    <asp:BoundField DataField="vendor_invoice_date" HeaderText="VENDOR INVOICE DATE"
                                        SortExpression="vendor_invoice_date" />

                                    <asp:BoundField DataField="vendor_invoice_no" HeaderText="VENDOR INVOICE NO"
                                        SortExpression="vendor_invoice_no" />

                                    <asp:BoundField DataField="GST_applicable_rm" HeaderText="GST Applicable "
                                        SortExpression="GST_applicable_rm" />

                                    <asp:BoundField DataField="party_name" HeaderText="PARTY NAME"
                                        SortExpression="party_name" />

                                    <asp:BoundField DataField="gross_amount" HeaderText="GROSS AMOUNT "
                                        SortExpression="gross_amount" />


                                    <asp:BoundField DataField="vendor_cgst" HeaderText="CGST"
                                        SortExpression="vendor_cgst" />


                                    <asp:BoundField DataField="vendor_Sgst" HeaderText="SGST"
                                        SortExpression="vendor_Sgst" />

                                    <asp:BoundField DataField="vendor_igst" HeaderText="IGST"
                                        SortExpression="vendor_igst" />

                                    <asp:BoundField DataField="amount" HeaderText="AMOUNT"
                                        SortExpression="amount" />

                                    <asp:BoundField DataField="bank_holder_name" HeaderText="BANK HOLDER NAME"
                                        SortExpression="bank_holder_name" />

                                    <asp:BoundField DataField="bank_acc_no" HeaderText="BANK ACC NUMBER "
                                        SortExpression="bank_acc_no" />

                                    <asp:BoundField DataField="ifsc_code" HeaderText="IFSC CODE "
                                        SortExpression="ifsc_code" />
                                        <asp:BoundField DataField="branch_pc_code" HeaderText="PC Code "
                                        SortExpression="branch_pc_code" />

                                    <asp:BoundField DataField="r_m_status" HeaderText="STATUS "
                                        SortExpression="r_m_status" />

                                    <asp:TemplateField HeaderText="DOWNLOAD">
                                        <ItemStyle Width="20px" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_R_M_download_gv" runat="server" CausesValidation="false" Text="Download" CommandArgument='<%#Eval("image_name") %>' OnCommand="lnk_R_M_download_gv_Command" CssClass="btn btn-primary" Style="color: white"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="REJECT REASON">
                                        <ItemStyle Width="50px" />
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="reject_reason" Text='<%# Eval("reject_reason") %>' Width="180px" CssClass="form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>

                        </asp:Panel>

                        <br />

                        <div class="row text-center" id="btn_r_m" runat="server">

                            <asp:Button ID="btn_r_m_aprrove" runat="server" class="btn btn-primary" Text="Approve" OnClientClick="return approval_r_m();" OnClick="btn_r_m_aprrove_Click" />
                            <asp:Button ID="btn_r_m_reject" runat="server" Text="Reject" OnClick="btn_r_m_reject_Click" OnClientClick="return rejection_r_m();" class="btn btn-primary" />

                        </div>



                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

</asp:Content>

