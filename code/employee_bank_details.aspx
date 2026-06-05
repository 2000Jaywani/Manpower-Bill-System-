<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="employee_bank_details.aspx.cs" Inherits="employee_details" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content runat="server" ContentPlaceHolderID="cph_title">
    <title>employee bank details - Level II</title>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="cph_header">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />
    <meta charset="utf-8" />
    <script src="js/jquery-1.12.3.min.js"></script>
    <script src="Scripts/jquery-1.11.3.js"></script>
    <script src="js/bootstrap.js" type="text/javascript"></script>
    <script src="Scripts/datetimepicker.js"></script>
    <script src="Scripts/jquery-ui-1.8.20g.min.js"></script>
    <script src="Scripts/jquery-ui-1.8.20.js"></script>
    <script src="Scripts/jquery-1.7.1.js"></script>
    <script src="Scripts/jquery-ui.min.js"></script>
    <script src="js/bootstrap.min.js"></script>
    <script src="js/jquery.blockUI.js"></script>
    <link href="Scripts/bootstrap.min.css" rel="stylesheet" />
    <link href="Scripts/jquery-ui.css" rel="stylesheet" />
    <link href="css/new_stylesheet.css" rel="stylesheet" />
    <script src="Scripts/sweetalert.min.js"></script>
    <link href="css/sweetalert.css" rel="stylesheet" type="text/css" />
    <link href="css/GridViewFreezeStyle.css" rel="stylesheet" type="text/css" />
    <link href="css/select2.min.css" rel="stylesheet" />
    <script src="js/select2.min.js"></script>
    <%-- GridView CSV --%>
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
    <%-- GridView CSV --%>
    <style type="text/css">
        .text-red {
            color: #f00;
        }

        .HeaderFreez {
            position: relative;
            top: expression(this.offsetParent.scrollTop);
            z-index: 10;
        }

        button, input, optgroup, select, textarea {
            color: inherit;
            margin: 0 0 0 0px;
        }

        * {
            box-sizing: border-box;
        }

        .tab-section {
            background-color: #fff;
        }

        .form-control {
            display: inline;
        }

        .grid-view {
            height: auto;
            overflow: scroll;
        }
    </style>
    <%-- GridView CSV --%>
    <script type="text/javascript">

        $(document).ready(function () {
            var table = $('#<%=gv_bck_senior.ClientID%>').DataTable({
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
              .appendTo('#<%=gv_bck_senior.ClientID%>_wrapper .col-sm-6:eq(0)');

            $.fn.dataTable.ext.errMode = 'none';


        });
    </script>
    <%-- GridView CSV --%>
    <script type="text/javascript">
        function pageLoad() {
            $('#<%=ddl_client.ClientID%>').change(function () {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            });
            $('#<%=ddl_state.ClientID%>').change(function () {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            });
            $('[id*=chk_all_emp]').click(function () {
                $("[id*='chk_emp']").attr('checked', this.checked);
            });
            $('[id*=chk_all_emp_senior]').click(function () {
                $("[id*='chk_emp_senior']").attr('checked', this.checked);
            });

        }
        function unblock() {
            $.unblockUI();
        }
        $(function () {
            $("#dialog").dialog({
                title: "Zoomed Image",
                autoOpen: false,
                modal: true,
                height: 500,
                width: 500,
                title: "Zoomed Image",
                buttons: [{ text: "Close", click: function () { $(this).dialog("close") } }],
            });
            $("[id*=ImageButton3]").click(function () {
//alert("giii");
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
               // alert("giii");
                //height:200;
                //width: 200;
            });

            $("[id*=bank_passbook]").click(function () {
                //alert("giii");
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                // alert("giii");
                //height:200;
                //width: 200;
            });

        });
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
       
        function allowAlphaNumericSpace(e) {
            var code = ('charCode' in e) ? e.charCode : e.keyCode;
            if (!(code == 32) && // space
              !(code > 47 && code < 58) && // numeric (0-9)
              !(code > 64 && code < 91) && // upper alpha (A-Z)
              !(code > 96 && code < 123)) { // lower alpha (a-z)
                e.preventDefault();
            }
        }
        function AllowAlphabet_Number(e) {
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
        function AllowAlphabet(e) {
            isIE = document.all ? 1 : 0
            keyEntry = !isIE ? e.which : event.keyCode;
            if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry == '46') || (keyEntry == '32') || keyEntry == '45' || (keyEntry == '8'))
                return true;
            else {
                // alert('Please Enter Only Character values.');
                return false;
            }
        }
        function email(e) {
            if (null != e) {

                isIE = document.all ? 1 : 0
                keyEntry = !isIE ? e.which : e.keyCode;
                if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry < '31') || ((keyEntry >= '48') && (keyEntry <= '57')) || (keyEntry == '32') || (keyEntry == '9') || (keyEntry == '64') || (keyEntry == '46'))

                    return true;
                else {
                    return false;
                }
            }
        }
        function Req_validation() {

            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            if (Selected_ddl_state == "Select") {
                alert("Please Select State Name");
                ddl_state.focus();
                return false;
            }
            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var Selected_ddl_unitcode = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;

            if (Selected_ddl_unitcode == "Select") {
                alert("Please Select Branch Name");
                ddl_unitcode.focus();
                return false;
            }


            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
        function validation_aprove() {
            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            if (Selected_ddl_state == "Select") {
                alert("Please Select State Name");
                ddl_state.focus();
                return false;
            }
            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var Selected_ddl_unitcode = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;

            if (Selected_ddl_unitcode == "Select") {
                alert("Please Select Branch Name");
                ddl_unitcode.focus();
                return false;
            }

            var val = confirm("Are you Sure You Want to Approve Record")
            if (val == true) {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
                return true;
            }
            else {
                return false;
            }

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;

        }
        //suraj
        function validation_reg() {

            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            if (Selected_ddl_state == "Select") {
                alert("Please Select State Name");
                ddl_state.focus();
                return false;
            }
            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var Selected_ddl_unitcode = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;

            if (Selected_ddl_unitcode == "Select") {
                alert("Please Select Branch Name");
                ddl_unitcode.focus();
                return false;
            }

            var val = confirm("Are you Sure You Want to Reject Record")
            if (val == true) {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
                return true;
            }
            else {
                return false;
            }

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
       
        function isNumber_dot(evt) {
            if (null != evt) {
                evt = (evt) ? evt : window.event;
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode < 46 || charCode > 46)) {
                    return false;
                }
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="cph_righrbody">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="container-fluid">
        <asp:Panel ID="Panel1" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Employee Bank Details - Level II</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
            <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 25px 25px 25px 25px; margin-left: 15px; margin-right: 15px; margin-bottom: 20px; margin-top: 20px">
                <br />
                <div class="row">
                    <div class="col-sm-2 col-xs-12 text-left">
                        <b>Client Name :   </b>
                        <asp:DropDownList ID="ddl_client" class="form-control" runat="server" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-2 col-xs-12">
                        <b>State Name : </b>
                        <asp:DropDownList ID="ddl_state" runat="server" class="form-control" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-2 col-xs-12">
                        <b>Branch Name : </b>
                        <asp:DropDownList ID="ddl_unitcode" class="form-control" runat="server">
                        </asp:DropDownList>
                    </div>
                    <br />
                    <div class="col-sm-2 col-xs-12">
                        <asp:Button ID="btn_show" runat="server" class="btn btn-primary" Text="Show" OnClick="btn_show_Click" OnClientClick=" return Req_validation();" />
                    </div>
                </div>
                <br />
                <br />
                <div class="row">
                    <div class="col-sm-8">
                    </div>
                    <div class="col-sm-1 col-sm-12">
                    </div>
                    <div class="col-sm-3 col-sm-12">
                        <asp:Panel ID="panel_link" runat="server">
                            <br />


                            <table class="table table-striped" border="1" style="border-color: #c7c5c5">
                                <tr>
                                    <th><a data-toggle="modal" href="#approve_admin"><font color="red"><b><%= appro_emp_count %></b></font>Bank Details Pending for Approval</a></th>
                                </tr>
                                <tr>
                                    <th><a data-toggle="modal" href="#approve_bank"><font color="red"><b><%= appro_emp_bank %></b></font>Bank Details Aprroved By First Level</a></th>
                                </tr>
                                <tr>
                                    <th><a data-toggle="modal" href="#rejected_bank_emp"><font color="red"><b><%= rejected_bank_emp %></b></font>Bank Details Rejected By Finance</a></th>
                                </tr>
                                <tr>
                                    <th><a data-toggle="modal" href="#approve_senior"><font color="red"><b><%= approve_senior %></b></font>Bank Details Approve By Senior</a></th>
                                </tr>
                            </table>

                        </asp:Panel>
                    </div>
                    <div class="modal fade" id="approve_admin" role="dialog" data-dismiss="modal" href="#lost">

                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 style="text-align: center">Employee  Approve By Admin</h4>
                                </div>

                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-sm-12" style="padding-left: 1%;">
                                            <asp:GridView ID="gv_appro_emp_count" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <Columns>
                                                    <asp:BoundField DataField="Client_Name" HeaderText="Client Name" SortExpression="Client_Name" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                                                    <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />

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
                    <div class="modal fade" id="approve_bank" role="dialog" data-dismiss="modal" href="#lost">

                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 style="text-align: center">Employee BankDetails Aprroved  By Fiance</h4>
                                </div>

                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-sm-12" style="padding-left: 1%;">
                                            <asp:GridView ID="gv_appro_emp_bank" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <Columns>
                                                    <asp:BoundField DataField="Client_Name" HeaderText="Client Name" SortExpression="Client_Name" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                                                    <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />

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
                    <div class="modal fade" id="rejected_bank_emp" role="dialog" data-dismiss="modal" href="#lost">

                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 style="text-align: center">Employee BankDetails Rejected By Fiance</h4>
                                </div>

                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-sm-12" style="padding-left: 1%;">
                                            <asp:GridView ID="gv_rejected_bank_emp" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <Columns>
                                                    <asp:BoundField DataField="Client_Name" HeaderText="Client Name" SortExpression="Client_Name" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                                                    <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                    <asp:BoundField DataField="bankdetail_reject_reason" HeaderText="Reject Reason" SortExpression="bankdetail_reject_reason" />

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
                        <div class="modal fade" id="approve_senior" role="dialog" data-dismiss="modal" href="#lost">

                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 style="text-align: center">Employee BankDetails Approve By Senior</h4>
                                </div>

                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-sm-12" style="padding-left: 1%;">
                                            <asp:GridView ID="gv_senior_approve" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <Columns>
                                                    <asp:BoundField DataField="Client_Name" HeaderText="Client Name" SortExpression="Client_Name" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                                                    <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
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
            </div>
            <br />
            <br />
            <asp:Panel ID="senior_bk_panel" runat="server" Visible="false" CssClass="grid-view">
                <div class="row text-center">
                    <h3>Senior Approve Bank Details</h3>
                </div>
                <asp:GridView ID="gv_bck_senior" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnRowDataBound="gv_bck_senior_RowDataBound" DataKeyNames="emp_code" OnPreRender="gv_bck_senior_PreRender">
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
                        <asp:TemplateField HeaderText="Sr No.">
                            <ItemStyle Width="20px" />
                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text="<%# Container.DataItemIndex+1 %>" Width="20px"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chk_all_emp_senior" runat="server" Text=" SELECT " />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk_emp_senior" runat="server" CssClass="center-block" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME"
                            SortExpression="emp_name" />
                        <asp:BoundField DataField="STATE_NAME" HeaderText="STATE NAME"
                            SortExpression="STATE_NAME" />
                        <asp:BoundField DataField="UNIT_NAME" HeaderText="BRANCH NAME"
                            SortExpression="UNIT_NAME" />
                        <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE ID"
                            SortExpression="emp_code" />
                        <asp:BoundField DataField="Employee_type" HeaderText="EMPLOYEE TYPE"
                            SortExpression="Employee_type" />
                        <asp:BoundField DataField="BANK_HOLDER_NAME" HeaderText="BANK HOLDER NAME"
                            SortExpression="BANK_HOLDER_NAME" />
                        <asp:BoundField DataField="PF_BANK_NAME" HeaderText="BANK NAME"
                            SortExpression="PF_BANK_NAME" />
                        <asp:BoundField DataField="original_bank_account_no" HeaderText="ACCOUNT NO"
                            SortExpression="original_bank_account_no" />
                        <asp:BoundField DataField="PF_IFSC_CODE" HeaderText="IFSC CODE"
                            SortExpression="PF_IFSC_CODE" />
                         <asp:BoundField DataField="status" HeaderText="Status"
                            SortExpression="status" />
                        <asp:TemplateField HeaderText="BANK PASSBOOK">
                            <ItemTemplate>
                                <asp:Image ID="bank_passbook" runat="server" Height="50" Width="50" />
                            </ItemTemplate>

                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="DOWNLOAD PASSBOOK">
                            <ItemStyle Font-Bold="true" />
                            <ItemTemplate>
                                <asp:LinkButton ID="link_dwn" Text="Download" runat="server" CommandArgument='<%#Eval("bank_passbook") %>' OnCommand="link_dwn_Command" Style="margin-left: 24px"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="REJECT REASON">
                            <ItemStyle Width="50px" />
                            <ItemTemplate>
                                <asp:TextBox runat="server" ID="reject_reason" Width="180px" CssClass="form-control"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <div class="row text-center">
                    <asp:Button ID="btn_bck_senior_approve" runat="server" class="btn btn-primary" Text="Approve" OnClick="btn_bck_senior_approve_Click" OnClientClick="return confirm('Are you sure You want Approve Record?')" />
                    <asp:Button ID="btn_bk_senior_reject" runat="server" class="btn btn-primary" Text="Reject" OnClick="btn_bk_senior_reject_Click" OnClientClick="return confirm('Are you sure You want Reject Record?')" />
                </div>
            </asp:Panel>
            <br />
            <br />
        </asp:Panel>
    </div>
</asp:Content>
