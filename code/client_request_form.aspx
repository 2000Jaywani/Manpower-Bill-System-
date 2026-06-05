<%@ Page Language="C#" AutoEventWireup="true" CodeFile="client_request_form.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="client_request_form" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Client Request Form</title>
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
    <%--<script src="datatable/jquery-1.12.3.js"></script>--%>
    <script src="datatable/jquery.dataTables.min.js"></script>
    <script src="datatable/dataTables.bootstrap.min.js"></script>
    <script src="datatable/dataTables.buttons.min.js"></script>
    <script src="datatable/buttons.bootstrap.min.js"></script>
    <%-- <script src="datatable/jszip.min.js"></script>--%>
    <%-- <script src="datatable/pdfmake.min.js"></script>--%>
    <script src="datatable/vfs_fonts.js"></script>
    <script src="datatable/buttons.html5.min.js"></script>
    <script src="datatable/buttons.print.min.js"></script>
    <script src="datatable/buttons.colVis.min.js"></script>
    <script src="datatable/pdfmake.min.js"></script>

    <script type="text/javascript">



        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=txt_search_material.ClientID%>', '<%=gv_material_dispatch.ClientID%>');
            });

        });


        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=txt_search_invoice.ClientID%>', '<%=gv_invoice_dispatch.ClientID%>');
            });


        });


        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=txt_search_dublicate_id.ClientID%>', '<%=gv_dublicate_id_card.ClientID%>');
            });


          });

        
        function pageLoad()
        {
            var txt_date_request = document.getElementById('<%=txt_date_request.ClientID %>');
            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                
                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-date .ui-datepicker-month .ui-datepicker-year :selected").val();

                }
            });
            $('.date-picker1').datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',

                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-date .ui-datepicker-month .ui-datepicker-year :selected").val();

                }
            });

            $(".date-pickerk").datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                yearRange: '1950:+100',
                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-date .ui-datepicker-month .ui-datepicker-year :selected").val();

                }
            });

            $(".date-pickerk").attr("readonly", "true");


            $('.date-picker2').datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'mm/yy',

                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-date .ui-datepicker-month .ui-datepicker-year :selected").val();

                }
            });

            $(".date-picker2").attr("readonly", "true");

            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_attendance.ClientID%>').DataTable(
                   {
                       scrollY: "210px", buttons: [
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
                       fixedHeader: {
                           header: true,
                           footer: true
                       }

                   });

              table.buttons().container()
                 .appendTo('#<%=gv_attendance.ClientID%>_wrapper .col-sm-6:eq(0)');




            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_Leave.ClientID%>').DataTable(
                   {
                       scrollY: "210px", buttons: [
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
                       fixedHeader: {
                           header: true,
                           footer: true
                       }

                   });

            table.buttons().container()
               .appendTo('#<%=gv_Leave.ClientID%>_wrapper .col-sm-6:eq(0)');


        }
       

        function Search_Gridview_material(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=gv_material_dispatch.ClientID %>");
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

        function Search_Gridview_invoice(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=gv_invoice_dispatch.ClientID %>");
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

        

        function Search_Gridview_dublicate(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=gv_dublicate_id_card.ClientID %>");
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




        function material_validation()
        {

            var ddl_type = document.getElementById('<%=ddl_type.ClientID %>');
            var select_ddl_type = ddl_type.options[ddl_type.selectedIndex].text;


            if (select_ddl_type == "Select") {
                alert("Please Select Material Type");
                ddl_type.focus();
                return false;
            }


            var ddl_dispatch_through = document.getElementById('<%=ddl_dispatch_through.ClientID %>');
            var select_ddl_dispatch_through = ddl_dispatch_through.options[ddl_dispatch_through.selectedIndex].text;


            if (select_ddl_dispatch_through == "Select") {
                alert("Please Select Dispatch Through");
                ddl_dispatch_through.focus();
                return false;
            }

            var txt_material_dispatch_date = document.getElementById('<%=txt_material_dispatch_date.ClientID %>');
            if (txt_material_dispatch_date.value == "") {
                alert("Please Enter Requested On Date");
                txt_material_dispatch_date.focus();
                return false;
            }


            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var select_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;


            if (select_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var select_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;


            if (select_ddl_state == "Select") {
                alert("Please Select State Name");
                ddl_state.focus();
                return false;
            }


            var ddl_branch = document.getElementById('<%=ddl_branch.ClientID %>');
            var select_ddl_branch = ddl_branch.options[ddl_branch.selectedIndex].text;


            if (select_ddl_branch == "Select") {
                alert("Please Select Location Name");
                ddl_branch.focus();
                return false;
            }


            var ddl_employee = document.getElementById('<%=ddl_employee.ClientID %>');
            var select_ddl_employee = ddl_employee.options[ddl_employee.selectedIndex].text;


            if (select_ddl_employee == "Select") {
                alert("Please Select Employee Name");
                ddl_employee.focus();
                return false;
            }

            if (select_ddl_type == "Duplicate ID-Card") {
                var ddl_duplicate_id_card = document.getElementById('<%=ddl_duplicate_id_card.ClientID %>');
                var select_ddl_duplicate_id_card = ddl_duplicate_id_card.options[ddl_duplicate_id_card.selectedIndex].text;


                if (select_ddl_duplicate_id_card == "Select") {
                    alert("Please Select Dublicate Id Card");
                    ddl_duplicate_id_card.focus();
                    return false;
                }
            }

            if (select_ddl_type == "Duplicate ID-Card" && select_ddl_dispatch_through == "By Hand") {


                var txt_person_name_material = document.getElementById('<%=txt_person_name_material.ClientID %>');
                 if (txt_person_name_material.value == "") {
                     alert("Please Enter Person Name");
                     txt_person_name_material.focus();
                     return false;
                 }


             }
        

            var txt_uanno = document.getElementById('<%=txt_uanno.ClientID %>');
            if (txt_uanno.value == "") {
                alert("Please Enter Uniform Size");
                txt_uanno.focus();
                return false;
            }

            var ddl_unitform_set = document.getElementById('<%=ddl_unitform_set.ClientID %>');
            var select_ddl_unitform_set = ddl_unitform_set.options[ddl_unitform_set.selectedIndex].text;


            if (select_ddl_unitform_set == "Select") {
                alert("Please Select Uniform Set");
                ddl_unitform_set.focus();
                return false;
            }


            var ddl_shoes_size = document.getElementById('<%=ddl_shoes_size.ClientID %>');
            var select_ddl_shoes_size = ddl_shoes_size.options[ddl_shoes_size.selectedIndex].text;


            if (select_ddl_shoes_size == "Select") {
                alert("Please Select Shoes Size");
                ddl_shoes_size.focus();
                return false;
            }


            var ddl_shoes_set = document.getElementById('<%=ddl_shoes_set.ClientID %>');
            var select_ddl_shoes_set = ddl_shoes_set.options[ddl_shoes_set.selectedIndex].text;


            if (select_ddl_shoes_set == "Select") {
                alert("Please Select Shoes Set");
                ddl_shoes_set.focus();
                return false;
            }



            var ddl_new_id_card = document.getElementById('<%=ddl_new_id_card.ClientID %>');
            var select_ddl_new_id_card = ddl_new_id_card.options[ddl_new_id_card.selectedIndex].text;


            if (select_ddl_new_id_card == "Select") {
                alert("Please Select New Id Card");
                ddl_new_id_card.focus();
                return false;
            }

            
             


               

            var txt_person_name_material = document.getElementById('<%=txt_person_name_material.ClientID %>');
            if (txt_person_name_material.value == "") {
                alert("Please Enter Person Name");
                txt_person_name_material.focus();
                return false;
            }

          

            var txt_receiver_name = document.getElementById('<%=txt_receiver_name.ClientID %>');
            if (txt_receiver_name.value == "") {
                alert("Please Enter Receiver Name");
                txt_receiver_name.focus();
                return false;
            }


         


            var txt_shipping_address = document.getElementById('<%=txt_shipping_address.ClientID %>');
            if (txt_shipping_address.value == "") {
                alert("Please Enter Shipping Address");
                txt_shipping_address.focus();
                return false;
            }



        }


        function Invoice_validation() {

            var ddl_type = document.getElementById('<%=ddl_type.ClientID %>');
            var select_ddl_type = ddl_type.options[ddl_type.selectedIndex].text;


            if (select_ddl_type == "Select") {
                alert("Please Select Material Type");
                ddl_type.focus();
                return false;
            }


            var ddl_dispatch_through = document.getElementById('<%=ddl_dispatch_through.ClientID %>');
            var select_ddl_dispatch_through = ddl_dispatch_through.options[ddl_dispatch_through.selectedIndex].text;


            if (select_ddl_dispatch_through == "Select") {
                alert("Please Select Dispatch Through");
                ddl_dispatch_through.focus();
                return false;
            }


            var ddl_billing_type = document.getElementById('<%=ddl_billing_type.ClientID %>');
            var select_ddl_billing_type = ddl_billing_type.options[ddl_billing_type.selectedIndex].text;


            if (select_ddl_billing_type == "Select") {
                alert("Please Select Billing Type");
                ddl_billing_type.focus();
                return false;
            }

            var ddl_client_invoice = document.getElementById('<%=ddl_client_invoice.ClientID %>');
            var select_ddl_client_invoice = ddl_client_invoice.options[ddl_client_invoice.selectedIndex].text;


            if (select_ddl_client_invoice == "Select") {
                alert("Please Select Client Name");
                ddl_client_invoice.focus();
                return false;
            }

            var ddl_state_invoice = document.getElementById('<%=ddl_state_invoice.ClientID %>');
            var select_ddl_state_invoice = ddl_state_invoice.options[ddl_state_invoice.selectedIndex].text;


            if (select_ddl_state_invoice == "Select") {
                alert("Please Select State Name");
                ddl_state_invoice.focus();
                return false;
            }


            var ddl_branch_invoice = document.getElementById('<%=ddl_branch_invoice.ClientID %>');
            var select_ddl_branch_invoice = ddl_branch_invoice.options[ddl_branch_invoice.selectedIndex].text;


            if (select_ddl_branch_invoice == "Select") {
                alert("Please Select Location Name");
                ddl_branch_invoice.focus();
                return false;
            }

            var txt_invoice_month_year = document.getElementById('<%=txt_invoice_month_year.ClientID %>');
            if (txt_invoice_month_year.value == "") {
                alert("Please Enter Month/Year");
                txt_invoice_month_year.focus();
                return false;
            }

            var txt_dispatch_date_invoice = document.getElementById('<%=txt_dispatch_date_invoice.ClientID %>');
            if (txt_dispatch_date_invoice.value == "") {
                alert("Please Enter Invoice Requested On Date");
                txt_dispatch_date_invoice.focus();
                return false;
            }


            if (select_ddl_type=="By Hand") {
            var txt_person_name = document.getElementById('<%=txt_person_name.ClientID %>');
            if (txt_person_name.value == "") {
                alert("Please Enter Person Name");
                txt_person_name.focus();
                return false;
            }
        }

            var txt_shipping_add_invoice = document.getElementById('<%=txt_shipping_add_invoice.ClientID %>');
            if (txt_shipping_add_invoice.value == "") {
                alert("Please Enter Invoice Shipping Address");
                txt_shipping_add_invoice.focus();
                return false;
            }

            var txt_person_name = document.getElementById('<%=txt_person_name.ClientID %>');
            if (txt_person_name.value == "") {
                alert("Please Enter Invoice Person Name");
                txt_person_name.focus();
                return false;
            }

        }


        function attendance_leave() {

            var ddl_client_request = document.getElementById('<%=ddl_client_request.ClientID %>');
            var select_ddl_client_request = ddl_client_request.options[ddl_client_request.selectedIndex].text;


            if (select_ddl_client_request == "Select") {
                alert("Please Select Request For");
                ddl_client_request.focus();
                return false;
            }

            var txt_comment = document.getElementById('<%=txt_comment.ClientID %>');
            if (txt_comment.value == "") {
                alert("Please Add Comment");
                txt_comment.focus();
                return false;
            }
        
            if (select_ddl_client_request == "Attendance") {


            var txt_date_request = document.getElementById('<%=txt_date_request.ClientID %>');
                if (txt_date_request.value == "") {
                alert("Please Select Attendance Date");
                txt_date_request.focus();
                return false;
            }
        }

            if (select_ddl_client_request == "Leave") {

                

                var txt_from_leave = document.getElementById('<%=txt_from_leave.ClientID %>');
                if (txt_from_leave.value == "") {
                    alert("Please Select Leave From Date");
                    txt_from_leave.focus();
                    return false;
                }

                var txt_to_leave = document.getElementById('<%=txt_to_leave.ClientID %>');
                if (txt_to_leave.value == "") {
                    alert("Please Select Leave To Date");
                    txt_to_leave.focus();
                    return false;
                }
            }

            var r = confirm("Are you Sure You Want to Add This Record");
            if (r == true) {

                ($.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } }))
                return true;
            }
            else {
                return false;
            }


        }


        function attendance_leave_update() {

            var ddl_client_request = document.getElementById('<%=ddl_client_request.ClientID %>');
            var select_ddl_client_request = ddl_client_request.options[ddl_client_request.selectedIndex].text;


            if (select_ddl_client_request == "Select") {
                alert("Please Select Request For");
                ddl_client_request.focus();
                return false;
            }

            var txt_comment = document.getElementById('<%=txt_comment.ClientID %>');
            if (txt_comment.value == "") {
                alert("Please Add Comment");
                txt_comment.focus();
                return false;
            }

            if (select_ddl_client_request == "Attendance") {


                var txt_date_request = document.getElementById('<%=txt_date_request.ClientID %>');
                if (txt_date_request.value == "") {
                    alert("Please Select Attendance Date");
                    txt_date_request.focus();
                    return false;
                }
            }

            if (select_ddl_client_request == "Leave") {



                var txt_from_leave = document.getElementById('<%=txt_from_leave.ClientID %>');
                if (txt_from_leave.value == "") {
                    alert("Please Select Leave From Date");
                    txt_from_leave.focus();
                    return false;
                }

                var txt_to_leave = document.getElementById('<%=txt_to_leave.ClientID %>');
                if (txt_to_leave.value == "") {
                    alert("Please Select Leave To Date");
                    txt_to_leave.focus();
                    return false;
                }
            }


            var r = confirm("Are you Sure You Want to Update This Record");
            if (r == true) {
                ($.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } }))
                return true;
            }
            else {
                return false;
            }

        }
        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
            
            $('[id$=Div1]').tabs({ selected: st });

        });

    </script>


    <style>
        .container {
            max-width: 99%;
        }

        .label_text {
            font-size: 14px;
            font-weight: bold;
            margin-bottom: 10px;
        }

        .text_box {
            margin-top: 7px;
        }

        .auto-style1 {
            color: #FFFFFF;
        }

        h2 {
            border-radius: 5px;
        }

        .grid-view {
            height: auto;
            max-height: 400px;
            overflow-x: hidden;
            overflow-y: auto;
        }

        h5 {
            font-weight: bold;
            font-size: 15px;
        }

        .row {
            margin: 0px;
        }



        .modal {
            display: none;
            position: absolute;
            top: 0px;
            left: 0px;
            background-color: black;
            z-index: 100;
            opacity: 0.8;
            filter: alpha(opacity=60);
            -moz-opacity: 0.8;
            min-height: 100%;
        }

        #divImage {
            display: none;
            z-index: 1000;
            position: fixed;
            top: 0;
            left: 0;
            background-color: White;
            height: 550px;
            width: 600px;
            padding: 3px;
            border: solid 1px black;
        }

        .Hide {
            display: none;
        }
    </style>

    <script type="text/javascript">
        function openWindow() {
            window.open("html/Android.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }

    </script>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="cph_righrbody" runat="Server">

    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel3" runat="server" CssClass="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Request For</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
          
               </asp:Panel>
             <br />
             <br />
         <div id="tabs" style="background: #f3f1fe; padding:20px 20px 20px 20px; border: 1px solid #e2e2dd; margin:15px 15px 15px 15px; border-radius:10px">
                <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                <ul>
                    <li><a id="A2" href="#menu0" runat="server"><b>Request</b></a></li>

                    <li><a href="#menu1" id="A1" runat="server" >Dispatch</a></li>
                </ul>
                <div id="menu0">
                    <div class="container-fluid">
                               <div class="row">

                 
                 <div class="col-sm-2 col-xs-12">
                                     <b> Request For:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_client_request" runat="server" OnSelectedIndexChanged="ddl_client_request_SelectedIndexChanged" class="form-control" AutoPostBack="true">
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                          <asp:ListItem Value="1">Attendance</asp:ListItem>
                                           <asp:ListItem Value="2">Leave</asp:ListItem>
                                      </asp:DropDownList>
                                  </div>

                  <div class="col-sm-2 col-xs-12">
                                    <b>Comment:</b>    <span class="text-red">*</span>

                                      <asp:TextBox ID="txt_comment" runat="server" class="form-control"
                                          meta:resourceKey="txt_commentResource1"></asp:TextBox>
                                  </div>

                    <asp:Panel ID="Panel_attendance" runat="server" CssClass="grid-view">
                  <div class="col-sm-2 col-xs-12 ">
                                    <b> Attendance Date:</b> <span class="text-red">*</span>

                                      <asp:TextBox ID="txt_date_request" runat="server" class="form-control date-picker"
                                          meta:resourceKey="txt_date_requestResource1"></asp:TextBox>
                                  </div>

                        </asp:Panel>


                    <asp:Panel ID="Panel_leave" runat="server" CssClass="grid-view">

                 <div class="col-sm-2 col-xs-12 ">
                                    <b> From Date:</b>    <span class="text-red">*</span>

                                      <asp:TextBox ID="txt_from_leave" runat="server" class="form-control date-picker"
                                          meta:resourceKey="txt_from_leave_requestResource1"></asp:TextBox>
                                  </div>

                 <div class="col-sm-2 col-xs-12 ">
                                    <b> To Date:</b>    <span class="text-red">*</span>

                                      <asp:TextBox ID="txt_to_leave" runat="server" class="form-control date-picker"
                                          meta:resourceKey="txt_to_leave_requestResource1"></asp:TextBox>
                                  </div>

                 


                        </asp:Panel>

                     <%--   style="visibility:hidden"--%>
                        <div class="col-sm-2 col-xs-12" style="visibility:hidden" >
                           <b> id :</b>
                                <asp:TextBox ID="txt_id" runat="server"  class="form-control "></asp:TextBox>
                        </div>
                 


                 </div>

             <br />
             <br />

             <div class="row text-center">
                          <asp:Button ID="btn_add_request" runat="server" Text="Save" OnClientClick="return attendance_leave(); " class="btn btn-primary"
                              OnClick="btn_add_request_Click" />

                 <asp:Button ID="btn_update" runat="server" Text="Update" OnClientClick="return attendance_leave_update();" class="btn btn-primary"
                            OnClick="btn_update_Click" />
           
                 <asp:Button ID="btncloseloewe" runat="server" class="btn btn-danger"
                       OnClick="btncloseloewe_Click" Text="Close" />
           </div>


            <br />
             <br />
             <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; border: 1px solid white; padding:20px 20px 20px 20px; margin-left:-10px; margin-right:-10px">
            <asp:Panel ID="Panel26" runat="server" CssClass="grid-view">
                                    <asp:GridView ID="gv_attendance" runat="server" AutoGenerateColumns="false" BackColor="White" BorderColor="#CCCCCC"  OnRowDataBound="gv_attendance_RowDataBound" OnPreRender="gv_attendance_PreRender"  BorderStyle="None" BorderWidth="1px" CellPadding="3" class="table"  Width="100%" >
                                        <FooterStyle BackColor="White" ForeColor="#004C99" />
                                        <SelectedRowStyle BackColor="#d1ddf1" Font-Bold="True" ForeColor="#333333" />
                                        <AlternatingRowStyle BackColor="White" />
                                        <HeaderStyle BackColor="#224173" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#224173" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <EditRowStyle BackColor="#2461BF" />
                                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        <Columns>
                                          
                                            

                                            <asp:TemplateField HeaderText="Sr No.">
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>" Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:BoundField DataField="id" HeaderText="id" SortExpression="id" />
                                            <asp:BoundField DataField="emp_code" HeaderText="emp_code" SortExpression="emp_code" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="client_request_for" HeaderText="Request For" SortExpression="client_request_for" />
                                            <asp:BoundField DataField="attendance_date" HeaderText="Attendance Date" SortExpression="attendance_date" />
                                             <asp:BoundField DataField="leave_from_date" HeaderText="Leave From Date" SortExpression="leave_from_date" />
                                             <asp:BoundField DataField="leave_to_date" HeaderText="Leave To Date" SortExpression="leave_to_date" />
                                            <asp:BoundField DataField="comment_box" HeaderText="Comment" SortExpression="comment_box" />
                                               <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                                            <asp:BoundField DataField="status1" HeaderText="Status" SortExpression="status1" />
                                            <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="link_edit" Text="Edit" runat="server" CssClass="btn btn-primary" Style="color: white" OnClick="link_edit_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        <asp:BoundField DataField="request_date_on" HeaderText="Request Date On" SortExpression="request_date_on" />
                                            
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                 </div>
              
         <asp:Panel ID="Panel4" runat="server">
               <asp:Panel ID="Panel1" runat="server" CssClass="grid-view" >
                                    <asp:GridView ID="gv_Leave" runat="server" AutoGenerateColumns="false" BackColor="White" OnRowDataBound="gv_Leave_RowDataBound" OnPreRender="gv_Leave_PreRender" BorderColor="#CCCCCC"  BorderStyle="None" BorderWidth="1px" CellPadding="3" class="table"  Width="100%">
                                        <FooterStyle BackColor="White" ForeColor="#004C99" />
                                        <SelectedRowStyle BackColor="#d1ddf1" Font-Bold="True" ForeColor="#333333" />
                                        <AlternatingRowStyle BackColor="White" />
                                        <HeaderStyle BackColor="#224173" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#224173" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <EditRowStyle BackColor="#2461BF" />
                                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        <Columns>
                                          
                                            

                                            <asp:TemplateField HeaderText="Sr No.">
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>" Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:BoundField DataField="id" HeaderText="id" SortExpression="id" />
                                            <asp:BoundField DataField="client_request_for" HeaderText="Client Request For" SortExpression="client_request_for" />
                                             <asp:BoundField DataField="leave_from_date" HeaderText="From Date" SortExpression="leave_from_date" />
                                             <asp:BoundField DataField="leave_to_date" HeaderText="To Date" SortExpression="leave_to_date" />
                                            <asp:BoundField DataField="comment_box" HeaderText="Comment" SortExpression="comment_box" />
                                               <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />

                                             <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="link_edit_leave" Text="Edit" runat="server" CssClass="btn btn-primary" Style="color: white"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        
                                        
                                            
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
     </asp:Panel>
                    </div>
                    </div>
              <div id="menu1">
                   <div class="container-fluid">
                       <br />
                               <div class="row">
                 <div class="col-sm-2 col-xs-12">
                                     <b> Material Type:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_type" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_type_SelectedIndexChanged">
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                          <asp:ListItem Value="1">Material</asp:ListItem>
                                           <asp:ListItem Value="2">Invoice</asp:ListItem>
                                          <asp:ListItem Value="3">Duplicate ID-Card</asp:ListItem>
                                      </asp:DropDownList>
                                  </div>
                                    <div class="col-sm-2 col-xs-12">
                                     <b> Dispatch Through:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_dispatch_through" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_dispatch_through_SelectedIndexChanged">
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                          <asp:ListItem Value="1">By Courier</asp:ListItem>
                                           <asp:ListItem Value="2">By Hand</asp:ListItem>
                                          <asp:ListItem Value="3">By Postal</asp:ListItem>
                                      </asp:DropDownList>
                                  </div>

                                   </div>
                      
                        <asp:Panel ID="For_material_type" runat="server" CssClass="panel panel-primary" style="border:none;">
                            <div class="container-fluid" style="border:none;">
                               
                      
                                <br />
                   
                                 
                                <div class="row">
                                <div class="col-sm-2 col-xs-12">
                                        <b>Request On Date :</b><span style="color: red">*</span>
                                        <asp:TextBox ID="txt_material_dispatch_date" runat="server" MaxLength="10" class="form-control date-pickerk"></asp:TextBox>
                                    </div>

                                 <div class="col-sm-2 col-xs-12">
                                     <b> client Name:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_client" runat="server" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" class="form-control" AutoPostBack="true">
                                          <%--<asp:ListItem Value="Select">Select</asp:ListItem>--%>
                                      </asp:DropDownList>
                                  </div>
                                <div class="col-sm-2 col-xs-12">
                                     <b> State Name:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_state" runat="server" class="form-control" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true">
                                        <%-- <asp:ListItem Value="Select">Select</asp:ListItem>--%>
                                      </asp:DropDownList>
                                  </div>
                                <div class="col-sm-2 col-xs-12">
                                     <b> Location Name:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_branch" runat="server" OnSelectedIndexChanged="ddl_branch_SelectedIndexChanged" class="form-control" AutoPostBack="true">
                                         <%-- <asp:ListItem Value="Select">Select</asp:ListItem>--%>
                                      </asp:DropDownList>
                                  </div>
                                <div class="col-sm-2 col-xs-12">
                                     <b> Employee Name:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_employee" runat="server" OnSelectedIndexChanged="ddl_employee_SelectedIndexChanged" class="form-control" AutoPostBack="true">
                                         <%-- <asp:ListItem Value="Select">Select</asp:ListItem>--%>
                                      </asp:DropDownList>
                                  </div>


                                 <div class="col-sm-2 col-xs-12" id="uni_size" runat="server">
                                   <b> Uniform Size:</b>  
                        <asp:TextBox ID="txt_uanno" MaxLength="100" runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>
                                    </div>

                                 <br />
                                <div class="row">

                                 <div class="col-sm-2 col-xs-12" id="uni_set" runat="server">
                                     <b> Uniform Set:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_unitform_set" runat="server" class="form-control" >
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                          <asp:ListItem Value="1">1</asp:ListItem>
                                          <asp:ListItem Value="2">2</asp:ListItem>
                                      </asp:DropDownList>
                                  </div>
                                 <div class="col-sm-2 col-xs-12" id="shoe_size" runat="server">
                                     <b> Shoes size:</b><span class="text-red" > *</span>
                                      <asp:DropDownList ID="ddl_shoes_size" runat="server" class="form-control" >
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                           <asp:ListItem Value="5">5</asp:ListItem>
                                           <asp:ListItem Value="6">6</asp:ListItem>
                                           <asp:ListItem Value="7">7</asp:ListItem>
                                           <asp:ListItem Value="8">8</asp:ListItem>
                                           <asp:ListItem Value="9">9</asp:ListItem>
                                           <asp:ListItem Value="10">10</asp:ListItem>

                                      </asp:DropDownList>
                                  </div>
                                  <div class="col-sm-2 col-xs-12" id="shoe_set" runat="server">
                                     <b> Shoes Set:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_shoes_set" runat="server" class="form-control" >
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                           <asp:ListItem Value="1">1</asp:ListItem>
                                      </asp:DropDownList>
                                  </div>
                                  <div class="col-sm-2 col-xs-12" id="new_id_card" runat="server">
                                     <b> New ID Card:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_new_id_card" runat="server" class="form-control">
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                           <asp:ListItem Value="0">0</asp:ListItem>
                                           <asp:ListItem Value="1">1</asp:ListItem>
                                      </asp:DropDownList>
                                  </div>
                                  <div class="col-sm-2 col-xs-12" id="duplicate_id_card" runat="server">
                                     <b> Duplicate ID Card:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_duplicate_id_card" runat="server" class="form-control" >
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                      </asp:DropDownList>
                                  </div>

                                    <div class="col-sm-2 col-xs-12" id="person_name" runat="server">
                                   <b> Person Name:</b>  
                        <asp:TextBox ID="txt_person_name_material"  runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>

                                   <div class="col-sm-2 col-xs-12">
                                   <b>Receiver Name:</b>  
                        <asp:TextBox ID="txt_receiver_name"  runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>

                                
                              </div>
                                <br />
                                <div class ="row">

                                     <div class="col-sm-2 col-xs-12">
                                   <b> Shipping address:</b>  
                        <asp:TextBox ID="txt_shipping_address" TextMode="MultiLine" Rows="6"  MaxLength="200" onkeypress="return AllowAlphabet_address(event)" runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>
                              
                                      <%--   style="visibility:hidden"--%>
                                 <div class="col-sm-2 col-xs-12" style="visibility:hidden">
                                   <b>Id:</b>  
                        <asp:TextBox ID="txt_id_material"  runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>

                                </div>

                                <br />
                                <br />

                                <br />
                                <br />
                           </div>
                            </asp:Panel>
                        <asp:Panel ID="For_invoice" runat="server" CssClass="panel panel-primary" style="border:none;">
                            <div class="container-fluid" style="border:none;">
                            <div class="row">
                                   <br />
                                <div class="col-sm-2 col-xs-12">
                                     <b> Billing Type:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_billing_type" runat="server" class="form-control" >
                                          <asp:ListItem Value="Select">Select</asp:ListItem>
                                          <asp:ListItem Value="ALL">ALL</asp:ListItem>
                                        <asp:ListItem Value="1">Manpower</asp:ListItem>
                                            <asp:ListItem Value="2">Material</asp:ListItem>
                                            <asp:ListItem Value="3">Conveyance</asp:ListItem> 
                                            <asp:ListItem Value="4">DeepClean</asp:ListItem>
                                          <asp:ListItem Value="5">Pest Control Billing</asp:ListItem>
                                          <asp:ListItem Value="6">Machine Rent Bill</asp:ListItem>
                                          <asp:ListItem Value="7">Arrears Billing</asp:ListItem>

                                      </asp:DropDownList>
                                  </div>
                             
                                  <div class="col-sm-2 col-xs-12">
                                     <b> client Name:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_client_invoice" runat="server" OnSelectedIndexChanged="ddl_client_invoice_SelectedIndexChanged" class="form-control" AutoPostBack="true">
                                        <%--  <asp:ListItem Value="Select">Select</asp:ListItem>--%>
                                      </asp:DropDownList>
                                  </div>
                              
                                <div class="col-sm-2 col-xs-12">
                                     <b> State Name:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_state_invoice" runat="server" OnSelectedIndexChanged="ddl_state_invoice_SelectedIndexChanged" class="form-control" AutoPostBack="true">
                                         <%-- <asp:ListItem Value="Select">Select</asp:ListItem>--%>
                                      </asp:DropDownList>
                                  </div>
                               
                                <div class="col-sm-2 col-xs-12">
                                     <b> Location Name:</b><span class="text-red"> *</span>
                                      <asp:DropDownList ID="ddl_branch_invoice"  runat="server" class="form-control"  >
                                          <%--<asp:ListItem Value="Select">Select</asp:ListItem>--%>
                                      </asp:DropDownList>
                                  </div>
                               

                                 <div class="col-sm-2 col-xs-12">
                                        <b>Month/Year:</b><span style="color: red">*</span>
                                        <asp:TextBox ID="txt_invoice_month_year" runat="server" class="form-control date-picker2"></asp:TextBox>
                                    </div>
                             


                                 <div class="col-sm-2 col-xs-12">
                                        <b>Request On Date :</b><span style="color: red">*</span>
                                        <asp:TextBox ID="txt_dispatch_date_invoice" runat="server" MaxLength="10" class="form-control date-pickerk"></asp:TextBox>
                                    </div>
                             
                                 </div>
                                   <br />


                                <div class="row">

                                <div class="col-sm-2 col-xs-12" id="for_invoice_shipping_add" runat="server">
                                   <b>Invoice Shipping address:</b>  
                        <asp:TextBox ID="txt_shipping_add_invoice" TextMode="MultiLine" Rows="6"  MaxLength="200" runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>
                                <div class="col-sm-2 col-xs-12" id="person_name_invoice" runat="server">
                                   <b> Person Name:</b>  
                        <asp:TextBox ID="txt_person_name"  runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>
                                         <%--   style="visibility:hidden"--%>
                                   <div class="col-sm-2 col-xs-12"  style="visibility:hidden">
                                   <b>Id:</b>  
                        <asp:TextBox ID="txt_invoice_id"  runat="server" Width="100%" class="form-control"></asp:TextBox>
                                </div>

                               </div>
                                <br />
                              
                                <br />
                                </div>
                            </asp:Panel>

                        <div class="row text-center" style="width: 100%;" id="btn_visibility" runat="server">
                            <asp:Button ID="btn_submit_material" CssClass="btn btn-primary" OnClick="btn_submit_material_Click" runat="server" OnClientClick="return material_validation();" Text="Submit" />
                             <asp:Button ID="btn_update_material" CssClass="btn btn-primary" OnClick="btn_update_material_Click" OnClientClick="return material_validation();" runat="server" Text="Update" />
                             <asp:Button ID="btn_approve_material" CssClass="btn btn-primary" OnClick="btn_approve_material_Click" OnClientClick="return material_validation();" runat="server" Text="Approve" width="06%"/>
                             <asp:Button ID="btn_close_material" CssClass="btn btn-danger"  runat="server" Text="Close" />
                        </div>

                        
                         <div class="row text-center" style="width: 100%;" id="btn_invoice_visibility" runat="server">
                            <asp:Button ID="btn_submit_invoice" CssClass="btn btn-primary"  OnClick="btn_submit_invoice_Click" OnClientClick="return Invoice_validation();" runat="server" Text="Submit" />
                             <asp:Button ID="btn_update_invoice" CssClass="btn btn-primary" OnClick="btn_update_invoice_Click" OnClientClick="return Invoice_validation();" runat="server" Text="Update" />
                             <asp:Button ID="btn_approve_invoice" CssClass="btn btn-primary" OnClick="btn_approve_invoice_Click" OnClientClick="return Invoice_validation();" runat="server" Text="Approve" />
                             <asp:Button ID="btn_close_invoice" CssClass="btn btn-danger"  runat="server" Text="Close" />
                        </div>

                            <div class="row"  id ="">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12" id="for_material_gv_search" runat="server">
                                   <b> Search :</b>

                        <asp:TextBox runat="server" ID="txt_search_material" CssClass=" form-control" onkeyup="Search_Gridview_material(this)" />
                                </div>
                            </div>
                       <asp:Panel ID="for_material_gv" runat="server" CssClass="panel panel-primary" Style="overflow-x:auto;border:none;" >
                           <%--  <div class="container-fluid">--%>

                                     <asp:GridView ID="gv_material_dispatch" runat="server" AutoGenerateColumns="false" BackColor="White" OnRowDataBound="gv_material_dispatch_RowDataBound" OnPreRender="gv_material_dispatch_PreRender" BorderColor="#CCCCCC"  BorderStyle="None" BorderWidth="1px" CellPadding="3" class="table"  Width="100%">
                                        <FooterStyle BackColor="White" ForeColor="#004C99" />
                                        <SelectedRowStyle BackColor="#d1ddf1" Font-Bold="True" ForeColor="#333333" />
                                        <AlternatingRowStyle BackColor="White" />
                                        <HeaderStyle BackColor="#224173" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#224173" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <EditRowStyle BackColor="#2461BF" />
                                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        <Columns>
                                          
                                            

                                            <asp:TemplateField HeaderText="Sr No.">
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>" Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:BoundField DataField="id" HeaderText="id" SortExpression="id" />
                                            <asp:BoundField DataField="material_type" HeaderText="Material Type" SortExpression="material_type" />
                                            <asp:BoundField DataField="dispatch_through" HeaderText="Dispatch Through" SortExpression="dispatch_through" />
                                            <asp:BoundField DataField="client_code" HeaderText="Client Code" SortExpression="client_code" />
                                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                            <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                             <asp:BoundField DataField="unit_code" HeaderText="Unit Code" SortExpression="unit_code" />
                                             <asp:BoundField DataField="unit_name" HeaderText="Location Name" SortExpression="unit_name" />
                                             <asp:BoundField DataField="emp_code" HeaderText="Emp Code" SortExpression="emp_code" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="material_dispatch_date" HeaderText="Request on Date" SortExpression="material_dispatch_date" />
                                               <asp:BoundField DataField="material_uniform_size" HeaderText="Uniform Size" SortExpression="material_uniform_size" />
                                             <asp:BoundField DataField="material_uniform_set" HeaderText="Uniform Set" SortExpression="material_uniform_set" />
                                              <asp:BoundField DataField="material_shoes_size" HeaderText=" Shoes Size" SortExpression="material_shoes_size" />
                                              <asp:BoundField DataField="material_shoes_set" HeaderText="Shoes Set" SortExpression="material_shoes_set" />
                                             <asp:BoundField DataField="material_Receiver_name" HeaderText=" Receiver Name" SortExpression="material_Receiver_name" />
                                              <asp:BoundField DataField="material_shipping_address" HeaderText=" Shipping Address" SortExpression="material_shipping_address" />
                                            <asp:BoundField DataField="approve_record" HeaderText="Approve Record" SortExpression="approve_record" />
                                            <asp:BoundField DataField="material_hold_reason" HeaderText="Reason" SortExpression="material_hold_reason" />
                                            <asp:BoundField DataField="approve_record" HeaderText="Status" SortExpression="approve_record" />

                                             <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="link_edit_material" Text="Edit" runat="server" OnClick="link_edit_material_Click" CssClass="btn btn-primary" Style="color: white"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        
                                        
                                            
                                        </Columns>
                                    </asp:GridView>

                                 <%-- </div>--%>
                              </asp:Panel>


                          <div class="row">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12" id="for_invoice_gv_search" runat="server">
                                   <b> Search :</b>
                        <asp:TextBox runat="server" ID="txt_search_invoice" CssClass=" form-control" onkeyup="Search_Gridview_invoice(this)" />
                                </div>
                            </div>

                         <asp:Panel ID="for_invoice_gv" runat="server" CssClass="panel panel-primary" Style="overflow-x:auto; border:none;">
                           <%--  <div class="container-fluid">--%>

                                     <asp:GridView ID="gv_invoice_dispatch" runat="server" OnRowDataBound="gv_invoice_dispatch_RowDataBound" AutoGenerateColumns="false" BackColor="White"  BorderColor="#CCCCCC"  BorderStyle="None" BorderWidth="1px" CellPadding="3" class="table"  Width="100%">
                                        <FooterStyle BackColor="White" ForeColor="#004C99" />
                                        <SelectedRowStyle BackColor="#d1ddf1" Font-Bold="True" ForeColor="#333333" />
                                        <AlternatingRowStyle BackColor="White" />
                                        <HeaderStyle BackColor="#224173" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#224173" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <EditRowStyle BackColor="#2461BF" />
                                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        <Columns>
                                          
                                            

                                            <asp:TemplateField HeaderText="Sr No.">
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>" Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:BoundField DataField="id" HeaderText="id" SortExpression="id" />
                                            <asp:BoundField DataField="material_type" HeaderText="Material Type" SortExpression="material_type" />
                                            <asp:BoundField DataField="dispatch_through" HeaderText="Dispatch Through" SortExpression="dispatch_through" />
                                            <asp:BoundField DataField="client_code" HeaderText="Client Code" SortExpression="client_code" />
                                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                            <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                             <asp:BoundField DataField="unit_code" HeaderText="Unit Code" SortExpression="unit_code" />
                                             <asp:BoundField DataField="invoice_branch_name" HeaderText="Location Name" SortExpression="invoice_branch_name" />
                                           
                                            <asp:BoundField DataField="material_dispatch_date" HeaderText="Requested On Date" SortExpression="material_dispatch_date" />
                                              <asp:BoundField DataField="month_year" HeaderText="Month/Year" SortExpression="month_year" />
                                              <asp:BoundField DataField="billing_type" HeaderText="Billing Type" SortExpression="billing_type" />
                                             <asp:BoundField DataField="material_person_name" HeaderText="Person Name" SortExpression="material_person_name" />
                                              <asp:BoundField DataField="material_shipping_address" HeaderText="Material Shipping Address" SortExpression="material_shipping_address" />
                                             <asp:BoundField DataField="approve_record" HeaderText="approve_record" SortExpression="approve_record" />
                                              <asp:BoundField DataField="material_hold_reason" HeaderText="Reason" SortExpression="material_hold_reason" />
                                               <asp:BoundField DataField="approve_record" HeaderText="Status" SortExpression="approve_record" />
                                             <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="link_edit_invoice" Text="Edit" runat="server" OnClick="link_edit_invoice_Click"  CssClass="btn btn-primary" Style="color: white"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        
                                        
                                            
                                        </Columns>
                                    </asp:GridView>

                                 <%-- </div>--%>
                              </asp:Panel>

                          <div class="row">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12" id="for_dublicate_gv_search" runat="server">
                                   <b> Search :</b>
                        <asp:TextBox runat="server" ID="txt_search_dublicate_id" CssClass=" form-control" onkeyup="Search_Gridview_dublicate(this)" />
                                </div>
                            </div>

                        <asp:Panel ID="for_dublicate_id" runat="server" CssClass="panel panel-primary" Style="overflow-x:auto;border:none;">
                           <%--  <div class="container-fluid">--%>

                                     <asp:GridView ID="gv_dublicate_id_card" runat="server" AutoGenerateColumns="false" BackColor="White" OnPreRender="gv_dublicate_id_card_PreRender" OnRowDataBound="gv_dublicate_id_card_RowDataBound"  BorderColor="#CCCCCC"  BorderStyle="None" BorderWidth="1px" CellPadding="3" class="table"  Width="100%">
                                        <FooterStyle BackColor="White" ForeColor="#004C99" />
                                        <SelectedRowStyle BackColor="#d1ddf1" Font-Bold="True" ForeColor="#333333" />
                                        <AlternatingRowStyle BackColor="White" />
                                        <HeaderStyle BackColor="#224173" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#224173" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#EFF3FB" />
                                        <EditRowStyle BackColor="#2461BF" />
                                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        <Columns>
                                          
                                            

                                            <asp:TemplateField HeaderText="Sr No.">
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>" Width="20px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:BoundField DataField="id" HeaderText="id" SortExpression="id" />
                                            <asp:BoundField DataField="material_type" HeaderText="Material Type" SortExpression="material_type" />
                                            <asp:BoundField DataField="dispatch_through" HeaderText="Dispatch Through" SortExpression="dispatch_through" />
                                            <asp:BoundField DataField="client_code" HeaderText="Client Code" SortExpression="client_code" />
                                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                            <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                             <asp:BoundField DataField="unit_code" HeaderText="Unit Code" SortExpression="unit_code" />
                                             <asp:BoundField DataField="unit_name" HeaderText="Location Name" SortExpression="unit_name" />
                                             <asp:BoundField DataField="emp_code" HeaderText="Emp Code" SortExpression="emp_code" />
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="material_dispatch_date" HeaderText="Requested On Date" SortExpression="material_dispatch_date" />
                                             <asp:BoundField DataField="material_Receiver_name" HeaderText=" Receiver Name" SortExpression="material_Receiver_name" />
                                            <asp:BoundField DataField="material_person_name" HeaderText="Person Name" SortExpression="material_person_name" />
                                              <asp:BoundField DataField="material_shipping_address" HeaderText=" Shipping Address" SortExpression="material_shipping_address" />
                                            <asp:BoundField DataField="approve_record" HeaderText="Approve Record" SortExpression="approve_record" />
                                              <asp:BoundField DataField="material_hold_reason" HeaderText="Reason" SortExpression="material_hold_reason" />
                                            
                                            <asp:BoundField DataField="approve_record" HeaderText="Status" SortExpression="approve_record" />
                                            
                                             <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="link_edit_dublicate_id" Text="Edit" runat="server" OnClick="link_edit_dublicate_id_Click" CssClass="btn btn-primary" Style="color: white"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        
                                        
                                            
                                        </Columns>
                                    </asp:GridView>

                                 <%-- </div>--%>
                              </asp:Panel>

                       </div>
                    </div>
             
             </div>

      
    </div>
</asp:Content>