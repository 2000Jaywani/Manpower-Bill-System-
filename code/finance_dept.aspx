<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="finance_dept.aspx.cs" Inherits="finance_dept" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Finance Dept</title>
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
    <script src="datatable/vfs_fonts.js"></script>
    <script src="datatable/buttons.html5.min.js"></script>
    <script src="datatable/buttons.print.min.js"></script>
    <script src="datatable/buttons.colVis.min.js"></script>
    <script src="datatable/pdfmake.min.js"></script>

    
     <script type="text/javascript">
         function pageLoad() {

             $(".date-picker1").datepicker({
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'dd/mm/yy',
                 yearRange: '1950',
                 onSelect: function (selected) {
                     $(".date-picker2").datepicker("option", "minDate", selected)
                 }
             });


             $(".date-picker2").datepicker({
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'dd/mm/yy',
                 yearRange: '1950',
                 onSelect: function (selected) {
                     $(".date-picker1").datepicker("option", "maxDate", selected)
                 }
             });
             $(".date-picker1").attr("readonly", "true");
             $(".date-picker2").attr("readonly", "true");
         }


         $(document).ready(function () {
             $(document).ready(function () {
                 var st = $(this).find("input[id*='hidtab']").val();
                 if (st == null)
                     st = 0;
                 $('[id$=tabs]').tabs({ selected: st });
             });
             $(document).ready(function () {
                 var st = $(this).find("input[id*='hidtab']").val();
                 if (st == null)
                     st = 0;
                 $('[id$=tabs]').tabs({ selected: st });
             });
             $(".date-pickers").datepicker({
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'dd/mm/yy',
                 yearRange: '1950',
                 minDate: 0
                 //onSelect: function (selected) {
                 //    $(".date_join").datepicker("option", "minDate", selected)
                 //}

             });
             


             $(".date-pickers").attr("readonly", "true");
             $('[id*=chk_gv_header]').click(function () {
                 $("[id*='chk_client_record']").attr('checked', this.checked);
             });
             $('[id*=chk_gv]').click(function () {
                 $("[id*='chk_client']").attr('checked', this.checked);
             });

           
             
             // prospect meet report

             var table = $('#<%=gv_cash_voucher.ClientID%>').DataTable({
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
                 .appendTo('#<%=gv_cash_voucher.ClientID%>_wrapper .col-sm-6:eq(0)');
             $.fn.dataTable.ext.errMode = 'none';

         });

         

         function isnumber(e) {
             if (null != e) {
                 isIE = document.all ? 1 : 0
                 keyEntry = !isIE ? e.which : e.keyCode;
                 if (((keyEntry >= '48') && (keyEntry <= '57')) || ((keyEntry == '39') && (keyEntry == '34')))

                     return true;
                 else {
                     // alert('Please Enter Only Character values.');
                     return false;
                 }
             }
         }
         function alphabet(e) {

             if (null != e) {
                 isIE = document.all ? 1 : 0
                 keyEntry = !isIE ? e.which : e.keyCode;
                 if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry < '31') ||
                     (keyEntry == '32') || (keyEntry == '38') || ((keyEntry == '39') && (keyEntry == '34')))

                     return true;
                 else {
                     // alert('Please Enter Only Character values.');
                     return false;
                 }
             }
         }


         function validate_pay() {
             var r = confirm("Are you Sure You Want to Pay This Record");
             if (r == true) {

                 var isValid_re = false;

                 var gridView = document.getElementById('<%= gv_cash_voucher.ClientID %>');
                     for (var i = 1; i < gridView.rows.length; i++) {
                         var inputs = gridView.rows[i].getElementsByTagName('input');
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
                     ($.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } }))
                     return true;
                 }
                 else {
                     return false;
                 }
             }


            function petty_cash() {

             var txt_add_amount = document.getElementById('<%=txt_add_amount.ClientID %>');
             if (txt_add_amount.value == "") {
                 alert("Please Enter Amount");
                 txt_add_amount.focus();
                 return false;
             }
             var txt_cash_added_by = document.getElementById('<%=txt_cash_added_by.ClientID %>');
             if (txt_cash_added_by.value == "") {
                 alert("Please Enter Name");
                 txt_cash_added_by.focus();
                 return false;
             }

             var txt_cash_added_date = document.getElementById('<%=txt_cash_added_date.ClientID %>');
             if (txt_cash_added_date.value == "") {
                 alert("Please Select Date");
                 txt_cash_added_date.focus();
                 return false;
             }
            

             $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
             return true;

         }

        
         function openWindow() {
             window.open("html/CompanyMaster.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
         }


     </script>
    
    <script type="text/javascript">
        $(document).ready(function () {

            var table = $('#<%=gv_petty_cash.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_petty_cash.ClientID%>_wrapper .col-sm-6:eq(0)');
            $.fn.dataTable.ext.errMode = 'none';

        });

        function Valid_date() {
            var txt_from_date = document.getElementById('<%=txt_from_date.ClientID %>');
            if (txt_from_date.value == "") {
                alert("Please Select Date");
                txt_from_date.focus();
                return false;
            }
            var txt_to_date = document.getElementById('<%=txt_to_date.ClientID %>');
            if (txt_to_date.value == "") {
                alert("Please Select Date");
                txt_to_date.focus();
                return false;
            }

        }


    </script>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Panel1" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-10">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>CASH VOUCHER RECEIPT</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </asp:Panel>
        </div>
        <div id="tabs" style="background: #f3f1fe;">
              <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                    <ul>
                        <li><a data-toggle="tab" href="#home"><b>Approval</b></a></li>
                        <li><a data-toggle="tab" href="#menu2"><b>Petty Cash Bank</b></a></li>
                        <li><a data-toggle="tab" href="#menu6"><b>Report</b></a></li>

                    </ul>

             <div id="home"  style="color:black">
                <div class="row">
                    <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; border: 1px solid white">
                    <br />
                    <br />
                    <br />
                        <div class="row">
                        
                            <div class="col-sm-2 col-xs-12" >
                                <b> Available Balance </b><span class="text-red"></span> 
                                <asp:TextBox ID="txt_available_balance" runat="server" class="form-control text_box" Width="100%" ReadOnly="true" >0.00</asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <br />
                        <br />
                        <asp:Panel ID="Panel20" runat="server" Style="overflow-x: auto;" >
                        <asp:GridView ID="gv_cash_voucher" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                         DataKeyNames="soft_copy_file" OnPreRender="gv_cash_voucher_PreRender"
                        OnRowDataBound="gv_cash_voucher_RowDataBound" 
                        AutoGenerateColumns="False" Width="100%" >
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
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk_gv_header" runat="server" Text="SELECT "  />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk_client" runat="server" CssClass="center-block" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            
                            <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />
                            <asp:BoundField DataField="cash_rs" HeaderText="Amount" SortExpression="cash_rs" />
                            <asp:BoundField DataField="receiver_name" HeaderText="Receiver Name" SortExpression="receiver_name" />
                            <asp:BoundField DataField="debited_to" HeaderText="Debited  To" SortExpression="debited_to" />

                            <asp:BoundField DataField="request_date" HeaderText="Request Date" SortExpression="request_date"/>
                            <asp:BoundField DataField="narration" HeaderText="Narration" SortExpression="narration" />
                            <asp:TemplateField HeaderText="Payment Method">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddl_payment_method" runat="server" CssClass="form-control text_box" Width="100%">
                                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                                        <asp:ListItem Value="UPI">UPI</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payment Date">
                                        <ItemTemplate>
                                           <asp:TextBox ID="payment_date" runat="server" MaxLength="10" class="form-control date-pickers" Text='<%# Eval("payment_date")%>'  ></asp:TextBox>
<%--                                             <asp:RequiredFieldValidator ID="RequirePreDate" runat="server" ControlToValidate="payment_date"  ErrorMessage="Please Select  Date" ForeColor="Red" Font-Size="10px" SetFocusOnError="True"></asp:RequiredFieldValidator>--%>

<%--                                            <asp:TextBox ID="payment_date" Text='<%# Eval("payment_date")%>' runat="server" class="form-control date-pickers" ></asp:TextBox>--%>
                                        </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                            <asp:TemplateField HeaderText="Image">
                                            <ItemTemplate>
                                                <asp:Image ID="soft_copy_file" runat="server" Height="50" Width="50" />
                                                <br />
                                                <asp:LinkButton ID="soft_copy_file1" Text="Download" runat="server" OnClick="link_soft_copy_Click"  ForeColor="Red"></asp:LinkButton>
                                            </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField >
                                     <ItemTemplate>    
                                     <asp:LinkButton ID="btn_pay" Text="Pay" runat="server" CssClass="btn btn-primary" Style="color:white" CommandArgument='<%# Eval("id") %>' OnClientClick="return validate_pay();"  OnCommand="btn_pay_Command" ></asp:LinkButton>
                                     </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField >
                                     <ItemTemplate>
                                     <asp:LinkButton ID="btn_print" Text="Print" runat="server" CssClass="btn btn-primary" Style="color:white" CommandArgument='<%# Eval("id") %>'  OnClick="btn_print_Click"></asp:LinkButton>
                                     </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                   <%--<div class="row text-center">

                   <asp:Button ID="Button1" runat="server" class="btn btn-large"   Text="Report" OnClientClick="return Valid_date()" />
                    </div>--%>
                </asp:Panel>
            </div>
        </div>
</div>

              <div id="menu2"  style="color:black">
                <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; border: 1px solid white">
                    <div class="row">

                             



            <div class="col-sm-2 col-xs-12 text-left">
                <b>Add Amount:</b>
                <asp:Label ID="Label3" runat="server" ForeColor="Red" Text=" * "></asp:Label>
                <asp:TextBox ID="txt_add_amount"  runat="server"   OnTextChanged="txt_add_amount_TextChanged"  class="form-control text_box" AutoPostBack="true"  onkeypress=" return isnumber(event)"  ></asp:TextBox><br/>
            </div>
            <div class="col-sm-2 col-xs-12 text-left">
                <b>Available Balance:</b>
                <asp:Label ID="Label1" runat="server" ForeColor="Red" Text=" * "></asp:Label>
                <asp:TextBox ID="txt_available_balance1" Visible="true" ReadOnly="true" runat="server" class="form-control text_box"   onkeypress=" return isnumber(event)"  >5000</asp:TextBox><br/>
            </div>
            <div class="col-sm-2 col-xs-12 text-left">
                <b>Cash Added By</b>
                <asp:Label ID="Label2" runat="server" ForeColor="Red" Text=" * "></asp:Label>
                <asp:TextBox ID="txt_cash_added_by" Visible="true" runat="server" class="form-control text_box"  onkeypress=" return alphabet(event)"  MaxLength="50" ></asp:TextBox>
            </div>
            <div class="col-sm-2 col-xs-12">
                <b> Cash Added Date :</b><span style="color: red">*</span>
                <asp:TextBox ID="txt_cash_added_date" runat="server" MaxLength="10" class="form-control date-pickers" ></asp:TextBox>
            </div>
        </div>
                    <div class="row text-center">
            <asp:Button ID="btn_submit" runat="server" CssClass="btn btn-primary" OnClick="btn_submit_Click" Text="Submit" OnClientClick="return petty_cash();" />
            <asp:Button ID="btnclose" runat="server" class="btn btn-danger" Text="Close" OnClick="btnclose_Click"/>
        </div>
                    <asp:Panel ID="Panel2" runat="server" Style="overflow-x: auto;" >
                    <asp:GridView ID="gv_petty_cash" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                          OnPreRender="gv_petty_cash_PreRender"
                         OnRowDataBound="gv_petty_cash_RowDataBound"
                        AutoGenerateColumns="False" Width="100%" >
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
                            <%--<asp:TemplateField>
                                <%--<HeaderTemplate>
                                    <asp:CheckBox ID="chk_gv_header" runat="server" Text="SELECT "  />
                                </HeaderTemplate>--%>
                                <%--<ItemTemplate>
                                    <asp:CheckBox ID="chk_client" runat="server" CssClass="center-block" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            
                            <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id"  />
                            <asp:BoundField DataField="add_amount" HeaderText="Add Amount" SortExpression="add_amount" />
                            <asp:BoundField DataField="available_balance" HeaderText="Available Balance" SortExpression="available_balance" />
                            <asp:BoundField DataField="cash_added_by" HeaderText="Cash Added By" SortExpression="cash_added_by" />
                            <asp:BoundField DataField="cash_added_date" HeaderText="cash_added_date" SortExpression="cash_added_date" />
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
    
                </div>


          </div>
            <div id="menu6"  style="color:black">
                <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; border: 1px solid white">
                    <div class="row">
                        <div class="col-sm-1 col-xs-12">
                         <b>  From Date :</b>
                            <asp:TextBox ID="txt_from_date" class="form-control date-picker1" runat="server" style="width: 105px;"></asp:TextBox>
                        </div>
                        <div class="col-sm-1 col-xs-12">
                           <b>To Date :</b>
                            <asp:TextBox ID="txt_to_date" class="form-control date-picker2" runat="server" style="width: 105px;"></asp:TextBox>
                        </div>
                        <br />
                        <div class="col-sm-2 col-xs-12">
                              <b>  </b>
                                     <asp:DropDownList ID="ddl_report_type" runat="server" class="form-control">
                                         <asp:ListItem Value="ALL">ALL</asp:ListItem>
                                         <asp:ListItem Value="1">PAID</asp:ListItem>
                                         <asp:ListItem Value="2">UNPAID</asp:ListItem>
                                     </asp:DropDownList>
                            </div>
                        <div class="col-sm-2 col-xs-12">
                        <asp:Button ID="btn_tally_report" runat="server" class="btn btn-large"  OnClick="btn_tally_report_Click" Width="100%" Text="Report" OnClientClick="return Valid_date()" />
                        </div>   
                        <%--<div class="col-sm-2 col-xs-12">
                        <asp:Button ID="Button1" runat="server" class="btn btn-large" OnClick="btn_tally_report_Click3" Width="100%" Text="Final Report"  />
                        </div>--%>                 
                    </div>
    </div>
        
        
              





      </div>   

    </div>
</asp:Content>