<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="employee_email_update.aspx.cs" Inherits="employee_email_update"  Title="Send Soft Copy Mail" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
            if (ddl_client_name_email.value == "Select") {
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


     <script type="text/javascript">

         $(document).ready(function () {
             $.fn.dataTable.ext.errMode = 'none';
             var table = $('#<%=gvd_emp_detil_email.ClientID%>').DataTable({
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
               .appendTo('#<%=gvd_emp_detil_email.ClientID%>_wrapper .col-sm-6:eq(0)');

        });

    </script>

    <%--tab 2 rm email_details--%>

      <script type="text/javascript">

          $(document).ready(function () {
              $.fn.dataTable.ext.errMode = 'none';
              var table = $('#<%=gv_rm_email_details.ClientID%>').DataTable({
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
                .appendTo('#<%=gv_rm_email_details.ClientID%>_wrapper .col-sm-6:eq(0)');

         });

    </script>

    
    <script type="text/javascript">
        //$(document).ready(function () {
        //    var st = $(this).find("input[id*='hidtab']").val();
        //    if (st == null)
        //        st = 0;
        //    $('[id$=tabs]').tabs({ selected: st });
        //});

        function mail_rm_employee() {
            var ddl_client_name_2 = document.getElementById('<%=ddl_client_name_2.ClientID %>');
            if (ddl_client_name_2.value == "Select") {
                alert("Please Enter Client Name");
                ddl_client_name_2.focus();
                return false;
            }

            var ddl_state_name_2 = document.getElementById('<%=ddl_state_name_2.ClientID %>');
            if (ddl_state_name_2.value == "") {
                alert("Please Enter State Name ");
                ddl_state_name_2.focus();
                return false;
            }

            var ddl_branch_name_2 = document.getElementById('<%=ddl_branch_name_2.ClientID %>');
            if (ddl_branch_name_2.value == "") {
                alert("Please Enter Branch Name");
                ddl_branch_name_2.focus();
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
                <li><b><a id="A2" href="#menu2" runat="server">Mail Update</a></b></li>
               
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

                                <div id="div_btn" runat="server" class="col-sm-2 col-xs-12 text-left" style="margin-top:10px;">
                                    <asp:Button ID="btn_Save_email" runat="server" CssClass="btn btn-large" Text="Check Employee" OnClientClick="return mail_Send_employee();"  OnClick="btn_Save_email_Click"  />
                                 </div>
                            </div>
                            <br />
                        </div>
                    </asp:Panel>
                </div>

         <div class="container" id="div_gdv_emp_email_dtil_1" runat="server" visible="false" style="width: 1280px;" >
              <asp:Panel ID="pnl_gvd_emp_email_1" runat="server" class="panel panel-primary" Style="background: white; padding: 25px 25px 25px 25px; border: 1px solid #e2e2dd;">
                   <asp:GridView ID="gvd_emp_detil_email" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" AutoGenerateColumns="false" OnPreRender="gvd_emp_detil_email_PreRender" ViewStateMode="Enabled" >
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

                                                    <asp:TemplateField HeaderText="Sr. No.">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="EMP_CODE" HeaderText="EMPLOYEE CODE" SortExpression="EMP_CODE" />
                                                    <asp:BoundField DataField="Unit_name" HeaderText="BRANCH NAME" SortExpression="Unit_name" />
                                                    <asp:BoundField DataField="STATE_NAME" HeaderText="STATE NAME" SortExpression="STATE_NAME" />
                                                    <asp:BoundField DataField="EMP_NAME" HeaderText="EMPLOYEE NAME" SortExpression="EMP_NAME" />
                                                    <asp:BoundField DataField="GRADE_CODE" HeaderText="EMPLOYEE DESIGNATION" SortExpression="GRADE_CODE" />
                                                    <asp:BoundField DataField="JOINING_DATE" HeaderText="JOINING DATE" SortExpression="JOINING_DATE" />
                                                   <%-- <asp:BoundField DataField="LOCATION" HeaderText="LOCATION" SortExpression="LOCATION" />--%>
                                                   
                                                    <%--<----------//text box employee mail updation----->--%>
                                                    <asp:TemplateField HeaderText="EMPLOYEE EMAIL ID">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_emplyee_id_email" runat="server" CssClass="form-control"  Style="width: auto" Text='<%# Eval("EMP_EMAIL_ID") %>'  CausesValidation="false" ></asp:TextBox>
                                                           <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txt_emplyee_id_email" runat="server" ErrorMessage="please enter proper email id" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Please Enter Valid Email id"  ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txt_emplyee_id_email" />
                                                            </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--<----------//link button update in gridview------>--%>
                                                    <asp:TemplateField HeaderText="UPDATE">
                                                    <ItemTemplate>
                                                     <asp:LinkButton ID="lnk_employee_email_details_1" CausesValidation="false" runat="server" Width="100%"  Text="UPDATE" Style="color: white" OnCommand="lnk_employee_email_details_1_Command" CommandArgument='<%# Eval("EMP_EMAIL_ID")%>' CssClass="btn btn-primary" ></asp:LinkButton>
                                                       
                                                   </ItemTemplate>
                                                   </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>
                          
                                        </asp:Panel>
                                    </div>
                                    
                                </div>

           <%-- MENU 2 --%>

               <div id="menu2">
                <div class="panel-body">
                    <asp:Panel ID="panel_2" runat="server" CssClass="panel panel-primary" Style="background: #f3f1fe; border-color: #c4c0c0">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-2 col-xs-12">
                                    <b>Client Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_client_name_2" class="form-control pr_state js-example-basic-single" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_client_name_2_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                               
                                <div class="col-sm-2 col-xs-12 text-left">
                                    <b>State Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_state_name_2" runat="server"  class="form-control text_box"  AutoPostBack="true" OnSelectedIndexChanged="ddl_state_name_2_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div id="btn_brch_2" runat="server" class="col-sm-2 col-xs-12 text-left">
                                    <b>Branch Name:</b><span style="color: red">*</span>
                                    <asp:DropDownList ID="ddl_branch_name_2" runat="server"  class="form-control text_box">
                                    </asp:DropDownList>
                                </div>

                                <div id="btn_2" runat="server" class="col-sm-2 col-xs-12 text-left" style="margin-top:10px;">
                                    <asp:Button ID="btn_save_menu_2" runat="server" CssClass="btn btn-large" Text="Check Employee" OnClick="btn_save_menu_2_Click" OnClientClick="return mail_rm_employee(); " />
                                 </div>
                            </div>
                            <br />
                        </div>
                    </asp:Panel>
                </div>

         <div class="container" id="div_gv_rm_email_details" runat="server" visible="false" style="width: 1280px;" >
              <asp:Panel ID="pnl_rm_email_details" runat="server" class="panel panel-primary" Style="background: white; padding: 25px 25px 25px 25px; border: 1px solid #e2e2dd;">
                   <asp:GridView ID="gv_rm_email_details" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px"  DataKeyNames="Id"  AutoGenerateColumns="false" OnPreRender="gv_rm_email_details_PreRender" ViewStateMode="Enabled" >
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

                                                    <asp:TemplateField HeaderText="SR.NO.">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                               

                                                    <asp:BoundField DataField="Id" HeaderText="ID" SortExpression="Id" />
                                                    <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME" SortExpression="client_name" />
                                                    <asp:BoundField DataField="state_name" HeaderText="STATE NAME" SortExpression="state_name" />
                                                    <asp:BoundField DataField="unit_code" HeaderText="UNIT CODE" SortExpression="unit_code" />
                                                    <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME" SortExpression="emp_name" />
                                                    <asp:BoundField DataField="designation" HeaderText="DESIGNATION" SortExpression="designation" />
                                                   
                                                    <asp:TemplateField HeaderText="EMPLOYEE EMAIL ID">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_emplyee_rm_details" runat="server" CssClass="form-control"  Style="width: auto" Text='<%# Eval("email_id") %>'  CausesValidation="false" ></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Please Enter Valid Email id"  ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txt_emplyee_rm_email" />
                                                            </ItemTemplate>
                                                    </asp:TemplateField>
                                                
                                                    <asp:TemplateField HeaderText="UPDATE">
                                                    <ItemTemplate>
                                                     <asp:LinkButton ID="lnk_rm_email_details_2" CausesValidation="false" runat="server" Width="100%"  Text="UPDATE" Style="color: white" OnCommand="lnk_rm_email_details_2_Command" CommandArgument='<%# Eval("email_id")%>' CssClass="btn btn-primary" ></asp:LinkButton>
                                                     </ItemTemplate>
                                                   </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>
                          
                                        </asp:Panel>
                                    </div>
                                    
                                </div>

                             </div>
                       </div>

</asp:Content>

