<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="license_approval.aspx.cs" Inherits="license_approval" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content runat="server" ContentPlaceHolderID="cph_title">
    <title>license approval</title>
</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="cph_header">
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
    <script src="Scripts/sweetalert.min.js"></script>
    <link href="css/sweetalert.css" rel="stylesheet" type="text/css" />
    <link href="css/GridViewFreezeStyle.css" rel="stylesheet" type="text/css" />
    <link href="css/select2.min.css" rel="stylesheet" />
    <script src="js/select2.min.js"></script>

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

    <script type="text/javascript">
        function unblock() {
            $.unblockUI();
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


        function pageLoad() {
           
            $('[id*=chk_all_emp]').click(function () {
                $("[id*='chk_emp']").attr('checked', this.checked);
            });
            $('[id*=chk_all_emp_senior]').click(function () {
                $("[id*='chk_emp_senior']").attr('checked', this.checked);
            });

            $('[id*=chk_all_emp_report]').click(function () {
                $("[id*='chk_emp_report']").attr('checked', this.checked);
            });
           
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
            $("[id*=pan_card]").click(function () {
                //alert("giii");
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                // alert("giii");
                //height:200;
                //width: 200;
            });

            $("[id*=admin_upload]").click(function () {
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

        function gv_aprrove_val() {

            var isValid = false;
            var gridView = document.getElementById('<%= gv_license.ClientID %>');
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
            alert("Please select atleast one Record");
            return false;

            var r = confirm("Are you Sure You Want to Approve Record");
            if (r == true) {

                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            }
            else {
                alert("Record not Available");
            }
            return r;
        }

        function gv_reject_val() {

            var isValid = false;
            var gridView = document.getElementById('<%= gv_license.ClientID %>');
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
            alert("Please select atleast one Record");
            return false;

            var r = confirm("Are you Sure You Want to Reject Record");
            if (r == true) {

                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            }
            else {
                alert("Record not Available");
            }
            return r;
        }
        function R_validation() {

            var r = confirm("Are you Sure You Want to Approve Record");
            if (r == true) {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            }
            else {
                alert("Record not Available");
            }
            return r;
        }

        function R_validation_reject() {

            var r = confirm("Are you Sure You Want to Reject Record");
            if (r == true) {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            }
            else {
                alert("Record not Available");
            }
            return r;
        }
        function Search_Gridview(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=gv_license.ClientID %>");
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
        function Search_Gridview1(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=GridView_integration_report.ClientID %>");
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
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="cph_righrbody">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="container-fluid">
        <asp:Panel ID="Panel1" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Licensing Department</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
            <div id="tabs" style="background: beige;">
                <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                <ul>
                    <li><a id="A1" href="#menu0" runat="server">Approval</a></li>
                    <li><a id="A2" href="#menu1" runat="server">Integration Report</a></li>
                    
                </ul>
          <%--<div id="dialog"></div>--%>
                <div id="menu0">
             <div class="container-fluid">
            <div class="row">
                        <div class="col-sm-2 col-xs-12 ">
                            <b>Select Type :</b><span class="text-red"> *</span>
                            <asp:DropDownList ID="ddl_type" OnSelectedIndexChanged="ddl_type_SelectedIndexChanged" runat="server" AutoPostBack="true" class="form-control">
                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                <asp:ListItem Value="ALL">ALL</asp:ListItem>
                                <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                <asp:ListItem Value="Rejected">Rejected</asp:ListItem>

                            </asp:DropDownList>
                        </div>
                    </div>
            <br />
                 </div>
            <div class="container-fluid" style="width: 100%">
                 <div class="row" id="search_key" runat="server">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12">
                                   <b> Search :</b>
                        <asp:TextBox runat="server" ID="txt_search" CssClass=" form-control" onkeyup="Search_Gridview(this)" />
                                </div>
                            </div>

            <asp:Panel ID="gv_license_panel" runat="server" CssClass="grid-view" Style="overflow-y: auto; max-height: 500px; overflow-x: hidden">

                <div class="row text-center">
                    <h3>Licensing Approval</h3>
                </div>
                <asp:GridView ID="gv_license" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnRowDataBound="gv_license_RowDataBound"  OnPreRender="gv_license_PreRender" DataKeyNames="emp_code,email_id,emp_name,designation">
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
                                <asp:CheckBox ID="chk_all_emp" runat="server" Text=" SELECT " />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk_emp" runat="server" CssClass="center-block" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="zm_name" HeaderText="ZM NAME"
                            SortExpression="zm_name" />
                        <asp:BoundField DataField="cluster_name" HeaderText="CLUSTER NAME"
                            SortExpression="cluster_name" />
                         <asp:BoundField DataField="rm_name" HeaderText="RM NAME"
                            SortExpression="rm_name" />
                        <asp:BoundField DataField="employee_code" HeaderText="EMPLOYEE CODE"
                            SortExpression="employee_code" />
                        <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME"
                            SortExpression="emp_name" />
                         <asp:BoundField DataField="designation" HeaderText="Designation"
                            SortExpression="designation" />
                        <asp:BoundField DataField="pan_number" HeaderText="PAN NO."
                            SortExpression="pan_number" />
                        <asp:BoundField DataField="status" HeaderText="STATUS"
                            SortExpression="status" />
                        <asp:TemplateField HeaderText="PAN CARD">
                            <ItemTemplate>
                                <asp:Image ID="pan_card" runat="server" Height="50" width="60"/>
                                 <asp:LinkButton ID="link_dwn" Text="Download" runat="server" CommandArgument='<%#Eval("pan_card") %>' OnCommand="link_dwn_Command" ></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                           <asp:TemplateField HeaderText="PAN VERIFICATION PROOF">
                            <ItemTemplate>
                                <asp:Image ID="admin_upload" runat="server" Height="50" Width="50" />
                                <asp:LinkButton ID="link_admin_dwn" Text="Download" runat="server" CommandArgument='<%#Eval("admin_upload") %>' OnCommand="link_admin_dwn_Command"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="REJECT REASON">
                            <ItemStyle Width="50px" />
                            <ItemTemplate>
                                <asp:TextBox runat="server" ID="reject_reason" Text='<%# Eval("license_reject_reason") %>' Width="180px" CssClass="form-control"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                           <asp:BoundField DataField="licensing_approve_date" HeaderText="Licenseing Approved Date "
                            SortExpression="licensing_approve_date" />
                         <asp:BoundField DataField="In_Bucket" HeaderText="In Bucket"
                                        SortExpression="In_Bucket" />
                         <asp:TemplateField HeaderText="View History">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkView" CssClass="details" OnClick="lnkView_Click"><h5>View History</h5></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                          <asp:BoundField DataField="emp_code" HeaderText="emp_code"
                            SortExpression="emp_code" />
                        
                    </Columns>
                </asp:GridView>
                <div class="row text-center">
                    <asp:Button ID="btn_bk_aprrove" runat="server" class="btn btn-primary" Text="Approve" OnClick="btn_bk_aprrove_Click" OnClientClick="return gv_aprrove_val();" />
                    <asp:Button ID="btn_bk_reject" runat="server" class="btn btn-primary" Text="Reject" OnClick="btn_bk_reject_Click" OnClientClick="return gv_reject_val();" />
                <asp:Button ID="btn_download_excel" runat="server" class="btn btn-primary" OnClick="btn_download_excel_Click" Text=" Download Excel" Width="230px"/>
                </div>
            </asp:Panel>
            <br />
                </div>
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
                    </div>
                <div id="menu1">
                       <div class="container-fluid" style="width: 100%">
                           <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; margin-top:20px; margin-left:30px; margin-bottom:20px; margin-right:30px; border: 1px solid #ddd9d9 ; padding:25px 25px 25px 25px;overflow-x:auto">
                 <div class="row" id="Div1" runat="server">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12">
                                   <b> Search :</b>
                        <asp:TextBox runat="server" ID="TextBox1" CssClass=" form-control" onkeyup="Search_Gridview1(this)" />
                                </div>
                            </div>

            <asp:Panel ID="Panel2" runat="server" CssClass="grid-view" Style="overflow-y: auto; max-height: 500px; overflow-x: hidden">

                <div class="row text-center">
                    <h3>Download Integration Report</h3>
                </div>
                <div class="row">
                 <div id="Div3" class="col-sm-2 col-xs-12" runat="server">
                          <b>Designation Type :</b>
                       <asp:DropDownList ID="ddl_type_dl" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_type_dl_SelectedIndexChanged" AutoPostBack="true" >
                                    <asp:ListItem Value="Select">Select</asp:ListItem>
                                    <asp:ListItem Value="1">SO/JSO</asp:ListItem>
                                    <asp:ListItem Value="2">HA</asp:ListItem>
                                </asp:DropDownList>
                        </div>
                    </div>
                <br />
                <br />
                <asp:GridView ID="GridView_integration_report" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" 
                    DataKeyNames="emp_code" OnRowDataBound="GridView_integration_report_RowDataBound">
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
                                <asp:CheckBox ID="chk_all_emp_report" runat="server" Text=" SELECT " />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk_emp_report" runat="server" CssClass="center-block" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE"
                            SortExpression="emp_code" />
                        <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME"
                            SortExpression="emp_name" />
                         <asp:BoundField DataField="designation" HeaderText="Designation"
                            SortExpression="designation" />
                        <asp:BoundField DataField="pan_number" HeaderText="PAN NO."
                            SortExpression="pan_number" />
                        <asp:BoundField DataField="state_name" HeaderText="STATE NAME"
                            SortExpression="state_name" />
                        <asp:BoundField DataField="status" HeaderText="status"
                            SortExpression="status" />
                    </Columns>
                </asp:GridView>

            </asp:Panel>
                                               <div class="row text-center">
                    <asp:Button ID="btn_integration_report" runat="server" class="btn btn-primary" Text="Integration Report" OnClick="btn_integration_report_Click" Style="width:30%;" />
                     </div>
                               </div>
            <br />
                           <br />
                           <br />
                           <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; margin-top:20px; margin-left:30px; margin-bottom:20px; margin-right:30px; border: 1px solid #ddd9d9 ; padding:25px 25px 25px 25px;overflow-x:auto">
                           <asp:Panel ID="Panel3" runat="server" CssClass="grid-view" Style="overflow-y: auto; max-height: 500px; overflow-x: hidden">

                <div class="row text-center">
                    <h3>Upload Integration Report</h3>
                </div>
                 <div class="col-sm-2 col-xs-12" id="first_upload" runat="server">
                                        <span><b>File to Upload :</b></span>
                                        <asp:FileUpload ID="document1_file" runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" />
                                        <b style="color: #f00; text-align: center">Note :</b> <span style="font-size: 8px; font-weight: bold;">Only JPG, PNG and PDF files will be uploaded.</span>
                                    </div>
                               <asp:Button ID="btn_upload" runat="server" class="btn btn-primary" Text="UPLOAD" />
            </asp:Panel>
                               </div>
                </div>
                </div>
                </div>
        </asp:Panel>
    </div>
</asp:Content>