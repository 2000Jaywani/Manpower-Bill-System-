<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="cash_voucher1.aspx.cs" Inherits="cash_voucher1" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Cash Voucher1</title>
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

         $(document).ready(function () {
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



             /////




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







         function cash_voucher() {

             var txtRs = document.getElementById('<%=txtRs.ClientID %>');
             if (txtRs.value == "") {
                 alert("Please Enter Amount");
                 txtRs.focus();
                 return false;
             }


             var txt_cash_voucher_date = document.getElementById('<%=txt_cash_voucher_date.ClientID %>');
             if (txt_cash_voucher_date.value == "") {
                 alert("Please Select Date");
                 txt_cash_voucher_date.focus();
                 return false;
             }

             var txt_receiver_name = document.getElementById('<%=txt_receiver_name.ClientID %>');
             if (txt_receiver_name.value == "") {
                 alert("Please Enter Receiver Name");
                 txt_receiver_name.focus();
                 return false;
             }

             //var ddl_debt = ddl_debt.options[ddl_debt.selectedIndex].text;
             //if (ddl_debt.value = " ") {
             //    alert("Please select from list");
             //    ddl_debt.focus();
             //    return false;
             //}
             var ddl_debt = document.getElementById('<%=ddl_debt.ClientID %>');
             var Selected_ddl_debt = ddl_debt.options[ddl_debt.selectedIndex].text;
             if (Selected_ddl_debt == "Select") {

                 alert("Please Select Debited Reason From List");
                 ddl_debt.focus();
                 return false;
             }
             var txt_narration = document.getElementById('<%=txt_narration.ClientID %>');
             if (txt_narration.value == "") {
                 alert("Please write narration");
                 txt_narration.focus();
                 return false;
             }



               <%--var soft_copy_file = document.getElementById('<%=soft_copy_file.ClientID %>');
             if (soft_copy_file.value == "") {
                 alert("Please Select File");
                 soft_copy_file.focus();
                 return false;
             }--%>

             //else {
             //    alert("Record Saved Successfully");
             //}

             //if (ddl_debt != "Select") {




             //}


             $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
             return true;

         }



         function validate_pay() {
             var r = confirm("Are you Sure You Want to Approve This Record");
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


     </script>
     <style>
        .grid-view {
            height: auto;
            max-height: 500px;
            overflow-x: hidden;
            overflow-y: auto;
        }

        .grid {
            height: auto;
            max-height: 200px;
            overflow-x: hidden;
            overflow-y: auto;
        }
    </style>
    <style>
        .label_text {
            font-size: 14px;
            font-weight: bold;
            margin-bottom: 10px;
        }

        .auto-style1 {
            color: #FFFFFF;
        }

        h2 {
            border-radius: 5px;
        }


        h5 {
            font-size: 15px;
        }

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
            padding-top: 5px;
            padding-left: 5px;
            padding-right: 5px;
            z-index: 101;
        }

        .text-red {
            color: #f00;
        }
    </style>
   

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Panel1" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Cash Voucher</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <br />
        <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; border: 1px solid white">
        <br />
        <div class="row">
            <div class="col-sm-2 col-xs-12 text-left">
                <b>Amount</b>
                <asp:Label ID="Label1" runat="server" ForeColor="Red" Text=" * "></asp:Label>
            <asp:TextBox ID="txtRs" Visible="true" runat="server" class="form-control text_box"   onkeypress=" return isnumber(event)"  ></asp:TextBox><br/>
        </div>
        <div class="col-sm-2 col-xs-12">
                 <b> Date :</b><span style="color: red">*</span>
                 <asp:TextBox ID="txt_cash_voucher_date" runat="server" MaxLength="10" class="form-control date-pickers" ControlToValidate="txt_cash_voucher_date"  ErrorMessage="Please select current Date "  ValuetoCompare='<%# DateTime.Now.ToString("d") %>' Font-Size="10px" SetFocusOnError="True"></asp:TextBox>
        </div>
        <div class="col-sm-2 col-xs-12 text-left">
            <b>Name of receiver</b>
            <asp:Label ID="Label2" runat="server" ForeColor="Red" Text=" * "></asp:Label>
            <asp:TextBox ID="txt_receiver_name" Visible="true" runat="server" class="form-control text_box"  onkeypress=" return alphabet(event)"  MaxLength="50" ></asp:TextBox>
           </div>
         <div class="col-sm-2 col-xs-12 text-left">
             <b>Debited To</b>
             <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="*"></asp:Label>
             <asp:DropDownList ID="ddl_debt" runat="server" CssClass="form-control text_box" Width="100%">
                     <asp:ListItem Value="0">Select</asp:ListItem>
                     <asp:ListItem Value="OFFICE Expenses">OFFICE EXPENSES</asp:ListItem>
                     <asp:ListItem Value="LEGAL EXPENSES">LEGAL EXPENSES</asp:ListItem>
                     <asp:ListItem Value="COMPUTER_PRINTER EXPENSES">COMPUTER_PRINTER EXPENSES</asp:ListItem>
                     <asp:ListItem Value="TRAVELLING EXPENSES">TRAVELLING EXPENSES</asp:ListItem>
                     <asp:ListItem Value="FOOD AND REFRESHMENT EXPENSES">FOOD AND REFRESHMENT EXPENSES</asp:ListItem>
                     <asp:ListItem Value="POSTAGE AND TELEGRAM EXPENSES">POSTAGE AND TELEGRAM EXPENSES</asp:ListItem>
                     <asp:ListItem Value="OTHERS">OTHERS</asp:ListItem>
            </asp:DropDownList>    
         </div>
         <div class="col-sm-2 col-xs-12">
                <b>Narration</b>
                <asp:Label ID="Label4" runat="server" ForeColor="Red" Text=" * "></asp:Label>
                <asp:TextBox ID="txt_narration" runat="server" class="form-control text_box" MaxLength="300" TextMode="MultiLine"  ></asp:TextBox>
         </div>
            <div class="col-sm-2 col-xs-12">
                 <asp:Label ID="Label6" runat="server" ForeColor="Red" Text=""></asp:Label>
                 <span class="text_margin"><b>File to Upload :</b></span>
                 <asp:FileUpload ID="soft_copy_file" runat="server" meta:resourcekey="photo_uploadResource1"  CssClass="text_box"/>
                  <b style="color: #f00; text-align: left">Note :</b> Only JPG, PNG,JPEG and PDF files will be uploaded.
         </div>

                <div class="col-sm-2 col-xs-12" style="visibility:hidden">
                           <b> id :</b>
                                <asp:TextBox ID="txt_id" runat="server" class="form-control "></asp:TextBox>
                        </div>



    </div>
   <div class="row">
        <div class="row text-center">
            <asp:Button ID="btn_Save" runat="server" CssClass="btn btn-primary"
                                Text="Save" OnClientClick="return cash_voucher();" OnClick="btn_Save_Click"  />
            <asp:Button ID="btnclose" runat="server" class="btn btn-danger" Text="Close" OnClick="btnclose_Click"/>
<%--            <asp:Button ID="btn_update_other" runat="server" class="btn btn-primary" Text=" Update " OnClick="btn_update_other_Click" Width="13%" Visible="false"/>--%>
            <asp:Button ID="btn_update" runat="server" class="btn btn-primary" Text=" Update " OnClientClick="return "  OnClick="btn_update_Click"  />

        </div>
    </div>
    <br />
    <br />
    <asp:Panel ID="Panel20" runat="server" Style="overflow-x: auto;">
        <asp:GridView ID="gv_cash_voucher" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None"  BorderWidth="1px" CellPadding="1"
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
                            <asp:TemplateField  HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btn_delete" runat="server" CausesValidation="false"  AutoPostBack="true" CommandArgument='<%# Eval("id") %>'  OnCommand="btn_delete_Command" OnClientClick="return confirm('Are you sure you want to delete this Record?');" >
                                                    <img alt="" height="15"  src="Images/delete_icon.png" width="15" /></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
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

                            <asp:BoundField DataField="request_date" HeaderText="Request Date" SortExpression="request_date"/>
                            <asp:BoundField DataField="narration" HeaderText="Narration" SortExpression="narration" />
                            <asp:BoundField DataField="debited_to" HeaderText="Debited  To" SortExpression="debited_to" />
                            <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                            
                            <asp:TemplateField HeaderText="Image">
                                            <ItemTemplate>
                                                <asp:Image ID="soft_copy_file" runat="server" Height="50" Width="50" />
                                                <br />
                                                <asp:LinkButton ID="soft_copy_file1" Text="Download" runat="server" OnClick="link_soft_copy_Click" ForeColor="Red"></asp:LinkButton>
                                            </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btn_edit" Text="Edit" runat="server" CssClass="btn btn-primary" Style="color:white" OnClick="btn_edit_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="reason Of rejection">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server" TextMode="MultiLine" ReadOnly="true" Text='<%# Eval("rejection_reason") %>'></asp:TextBox>
                                        </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                    </asp:GridView>
                            <div class="row text-center" id="btn_approve_by" runat="server">
                            <asp:Button ID="btn_approve" CssClass="btn btn-primary"   runat="server" Text="Approve" width="06%" OnClick="btn_approve_Click" OnClientClick="return validate_pay();"/>  
                            <asp:Button ID="Button1" runat="server" class="btn btn-large" OnClick="btn_tally_report_Click"  Text="Report" OnClientClick="return Valid_date()" />
  
                            </div>
                </asp:Panel>
          </div>
       </div>
</asp:Content>
