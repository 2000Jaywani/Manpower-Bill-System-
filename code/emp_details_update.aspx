<%@ Page Language="C#"  MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="emp_details_update.aspx.cs" Inherits="emp_details_update" Title="Employee Email Details" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Employee_Email_Details</title>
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
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
        });

        function mail_Send_employee() {
            var ddl_client_name_email = document.getElementById('<%=ddl_client_name_email.ClientID %>');
            if (ddl_client_name_email.value == "") {
                alert("Please Enter Client Name");
                ddl_client_name_email.focus();
                return false;
            }
    
            var ddl_state_name_email = document.getElementById('<%=ddl_state_name_email.ClientID %>');
            if (ddl_state_name_email.value == "") {
            alert("Please Enter State Name ");
            ddl_state_name_email.focus();
            return false;
        }

            var ddl_unitcode_email = document.getElementById('<%=ddl_unitcode_email.ClientID %>');
            if (ddl_unitcode_email.value == "") {
            alert("Please Enter Branch Name");
            ddl_unitcode_email.focus();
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
                                <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Employee Email Details Update.</b></div>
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
                <li><b><a id="A1" href="#menu1" runat="server">Employee Mail Update</a></b></li>
               
            </ul>

            <div id="menu1">
                <div class="panel-body">
                    <asp:Panel ID="panel1" runat="server" CssClass="panel panel-primary" Style="background: #f3f1fe; border-color: #c4c0c0">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-2 col-xs-12">
                                    <b>Client Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_client_name_email" class="form-control pr_state js-example-basic-single" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_client_name_email_SelectedIndexChanged" >
                                    </asp:DropDownList>
                                </div>
                               
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>State Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_state_name_email" runat="server"  class="form-control text_box"  AutoPostBack="true" OnSelectedIndexChanged="ddl_state_name_email_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div id="div_branch" runat="server" class="col-sm-2 col-xs-12 text-left">
                                    <b>Branch Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_unitcode_email" runat="server"  class="form-control text_box">
                                    </asp:DropDownList>
                                </div>

                                <div runat="server" class="col-sm-2 col-xs-12 text-left">
                                    <asp:Button ID="btn_Save_email" runat="server" CssClass="btn btn-large" Text="check employee" OnClientClick="return mail_Send_employee();"  OnClick="btn_Save_email_Click"  />
                                 </div>
                            </div>
                            <br />
                        </div>
                    </asp:Panel>
                </div>

                <br /><br /><br />

         <div class="container" id="div_gdv_emp_email_dtil_1" runat="server" visible="false" style="width:1000px;">
              <asp:Panel ID="pnl_gvd_emp_email_1" runat="server" class="panel panel-primary" Style="background: white; padding: 25px 25px 25px 25px; border: 1px solid #e2e2dd; margin-bottom: 20px; margin-top: 20px;">
                   <asp:GridView ID="gvd_emp_detil_email" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnPreRender="gvd_emp_detil_email_PreRender" OnSelectedIndexChanged="gvd_emp_detil_email_SelectedIndexChanged" OnRowDataBound="gvd_emp_detil_email_RowDataBound" >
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

                                                    <%--<asp:TemplateField HeaderText="SELECT INVOICE" ItemStyle-Width="05%">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chk_hdesk_actn_1" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>--%>


                                                    <asp:TemplateField HeaderText="Sr. No.">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="EMP_CODE" HeaderText="ID" SortExpression="id" />
                                                    <asp:BoundField DataField="UNIT_CODE" HeaderText="STATE" SortExpression="state" />
                                                    <asp:BoundField DataField="EMP_CURRENT_STATE" HeaderText="CLIENT NAME " SortExpression="client_name" />
                                                    <asp:BoundField DataField="DESIGNATION_CODE" HeaderText="BRANCH NAME" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="JOINING_DATE" HeaderText="DESCRIPTION" SortExpression="description" />
                                                    <asp:BoundField DataField="LOCATION" HeaderText="QUERY HEAD" SortExpression="query_head" />
                                                    <asp:BoundField DataField="EMP_EMAIL_ID" HeaderText="QUERY DATE" SortExpression="query_date" />
                                                  </Columns>
                                            </asp:GridView>

                                        </asp:Panel>
                                    </div>
                                    
                                     <div class="row text-center" runat="server" id="btn_update_employee_email">
                                     <asp:Button ID="btn_update_employe_email" runat="server" CssClass="btn btn-primary" Text="Update" OnClick="btn_update_employe_email_Click" />
                                     </div>

                                </div>
                             </div>
                       </div>

</asp:Content>
