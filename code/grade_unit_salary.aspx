<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="grade_unit_salary.aspx.cs" Inherits="Billing_rates" Title="Client / Branch Wise Salary" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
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


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_header" runat="Server">
    <script type="text/javascript" src="js/jquery-1.12.3.min.js"></script>
    <link href="css/GridViewFreezeStyle.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="css/bootstrap.min.css" />
    <!-- Latest compiled JavaScript -->
    <script type="text/javascript" src="js/bootstrap.min.js"></script>

    <link href="css/new_stylesheet.css" rel="stylesheet" />

    <script type="text/javascript" src="Scripts/bootstrap-multiselect.js"></script>
    <link href="Content/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Content/bootstrap.css" rel="stylesheet" />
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
    <link href="css/GridViewFreezeStyle.css" rel="stylesheet" type="text/css" />
    <link href="css/new_stylesheet.css" rel="stylesheet" />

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
        function pageLoad() {
            $('#<%=ddl_billing_state.ClientID%>').change(function () {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            });
            $('#<%=ddl_client.ClientID%>').change(function () {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            });

        }

    </script>

    <script type="text/javascript">
        function CheckFirstChar(key, txt) {
            if (key == 32 && txt.value.length <= 0) {
                return false;
            }
            else if (txt.value.length > 0) {
                if (txt.value.charCodeAt(0) == 32) {
                    txt.value = txt.value.substring(1, txt.value.length);
                    return true;
                }
            }
            return true;
        }
    </script>
    <script type="text/javascript">

        function pageLoad() {

            $(".date-picker11").datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                yearRange: '1951',
                onSelect: function (selected) {
                    $(".date-picker22").datepicker("option", "minDate", selected)
                }
            });

            $(".date-picker22").datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                minDate: 0,
                onSelect: function (selected) {
                    $(".date-picker11").datepicker("option", "maxDate", selected)
                }
            });
            $(".date-picker11").attr("readonly", "true");
            $(".date-picker22").attr("readonly", "true");
            // end arrears

            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: 0,
                yearRange: "1990:+100",
                showButtonPanel: true,
                dateFormat: 'mm/yy',
                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-month :selected").val();
                    var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                    $(this).datepicker('setDate', new Date(year, month, 1));
                   
                }
            }).click(function () {
                $('.ui-datepicker-calendar').hide();
            });

            $(".date-picker").attr("readonly", "true");
            arrear_type();

            $(document).ready(function () {
                $('[id*=chk_selectall_header]').click(function () {
                    $("[id*='chk_client']").attr('checked', this.checked);
                });
            });


            var table = $('#<%=gv_lessEmployeeAttendances.ClientID%>').DataTable({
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
                 , "lengthMenu": [[10, 25, 50, -1], [10, 25, 50, "All"]]

            });

            table.buttons().container()
            .appendTo('#<%=gv_lessEmployeeAttendances.ClientID%>_wrapper .col-sm-6:eq(0)');
            $.fn.dataTable.ext.errMode = 'none';
          


        }
      
        function openWindow() {
            window.open("html/grade_unit_salary.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }
        function arrear_type() {
            var ddl_arrears_type = document.getElementById('<%=ddl_arrears_type.ClientID %>');
             var ddl_arrears_type = ddl_arrears_type.options[ddl_arrears_type.selectedIndex].text;
             if (ddl_arrears_type == "Policy Wise") {
                 $(".arrear").show();
             }

             else { $(".arrear").hide(); }
         }

        function Req_arrears() {


            var txt_month = document.getElementById('<%=txt_arrear_month_year.ClientID %>');
            var txt_month1 = document.getElementById('<%=txt_arrear_monthend.ClientID %>');


            var ddl_arrears_type = document.getElementById('<%=ddl_arrears_type.ClientID %>');
            var Selected_arrears_type = ddl_arrears_type.options[ddl_arrears_type.selectedIndex].text;

            if (Selected_arrears_type == "Select") {
                alert("Please Select Arrear Type");
                ddl_arrears_type.focus();
                return false;

            }


            if (Selected_arrears_type == "Policy Wise") {

                if (txt_month.value == "") {
                    alert("Please Select From Month ");

                    return false;
                }

                if (txt_month1.value == "") {
                    alert("Please Select To Month ");

                    return false;
                }
            }

            return true;
        }
        function Req_validation() {

            var txt_client_code = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_client = txt_client_code.options[txt_client_code.selectedIndex].text;

            var txt_month = document.getElementById('<%=txt_month_year.ClientID %>');

            if (Selected_client == "Select") {
                alert("Please Select Client Name ");
                txt_client_code.focus();
                return false;
            }
            if (Selected_client == "ALL") {
                alert("Please Select Client Name ");
                txt_client_code.focus();
                return false;
            }
            if (txt_month.value == "") {
                alert("Please Select month & year ");
                txt_month.focus();
                return false;
            }
            return true;
        }

        function Req_validation_r_m() {

            var txt_client_code = document.getElementById('<%=ddl_client.ClientID %>');
             var Selected_client = txt_client_code.options[txt_client_code.selectedIndex].text;

             var txt_month = document.getElementById('<%=txt_month_year.ClientID %>');

            if (Selected_client == "Select") {
                alert("Please Select Client Name ");
                txt_client_code.focus();
                return false;
            }
            if (Selected_client == "ALL") {
                alert("Please Select Client Name ");
                txt_client_code.focus();
                return false;
            }
            if (txt_month.value == "") {
                alert("Please Select month & year ");
                txt_month.focus();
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
        function yearly_validations() {

            var txt_client_code = document.getElementById('<%=ddl_client.ClientID %>');
             var Selected_client = txt_client_code.options[txt_client_code.selectedIndex].text;

             var txt_month = document.getElementById('<%=txt_month_year.ClientID %>');

             if (Selected_client == "Select") {
                 alert("Please Select Client Name ");
                 txt_client_code.focus();
                 return false;
             }

             //if (txt_month.value == "") {
             //    alert("Please Select month & year ");
             //    txt_month.focus();
             //    return false;
             //}
             var ddl_yearly_type = document.getElementById('<%=ddl_yearly_type.ClientID %>');
            var Selected_ddl_yearly_type = ddl_yearly_type.options[ddl_yearly_type.selectedIndex].text;

            if (Selected_ddl_yearly_type == "Select") {
                alert("Please Select Yearly Salary Type");
                ddl_yearly_type.focus();
                return false;
            }

            var txt_yearly_from_date = document.getElementById('<%=txt_yearly_from_date.ClientID %>');

            if (txt_yearly_from_date.value == "") {
                alert("Please From Date ");
                txt_yearly_from_date.focus();
                return false;
            }

            var txt_yearly_to_date = document.getElementById('<%=txt_yearly_to_date.ClientID %>');
            if (txt_yearly_to_date.value == "") {
                alert("Please Select To Date ");
                txt_yearly_to_date.focus();
                return false;
            }
           
            return true;
        }
        function Req_validations() {

            var txt_client_code = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_client = txt_client_code.options[txt_client_code.selectedIndex].text;

            var txt_month = document.getElementById('<%=txt_month_year.ClientID %>');

              if (Selected_client == "Select") {
                  alert("Please Select Client Name ");
                  txt_client_code.focus();
                  return false;
              }

              if (txt_month.value == "") {
                  alert("Please Select month & year ");
                  txt_month.focus();
                  return false;
              }
              var ddl_con_type = document.getElementById('<%=ddl_con_type.ClientID %>');
            var Selected_ddl_con_type = ddl_con_type.options[ddl_con_type.selectedIndex].text;

            if (Selected_ddl_con_type == "Select") {
                alert("Please Select Conveyance Type");
                ddl_con_type.focus();
                return false;
            }

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
        function Req_validation2() {

            var txt_client_code = document.getElementById('<%=ddl_client.ClientID %>');
               var Selected_client = txt_client_code.options[txt_client_code.selectedIndex].text;

               var txt_month = document.getElementById('<%=txt_month_year.ClientID %>');

            if (Selected_client == "Select") {
                alert("Please Select Client Name ");
                txt_client_code.focus();
                return false;
            }

            if (txt_month.value == "") {
                alert("Please Select month & year ");
                txt_month.focus();
                return false;
            }

        }
        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
        });

        function vendor_textbox() {
            var ddl_modeofpayment = document.getElementById('<%=ddl_modeofpayment.ClientID %>');
           var Selected_ddl_modeofpayment = ddl_modeofpayment.options[ddl_modeofpayment.selectedIndex].text;

           if (Selected_ddl_modeofpayment == "CHECK") {
               $(".hide_textbox").show();
               $(".hide_text").show();
           }
           else {
               $(".hide_textbox").hide();
               $(".hide_text").hide();
           }
       }
        function vendor_validation() {
            var txt_vendor_month = document.getElementById('<%=txt_vendor_month.ClientID %>');
            if (txt_vendor_month.value == "") {
                alert("Please Enter Month");
                txt_vendor_month.focus();
                return false;
            }
           var ddl_vendorname = document.getElementById('<%=ddl_vendorname.ClientID %>');
            var Selected_ddl_vendorname = ddl_vendorname.options[ddl_vendorname.selectedIndex].text;

            if (Selected_ddl_vendorname == "Select") {
                alert("Please Select Vendor Name");
                ddl_vendorname.focus();
                return false;
            }


           
            var ddl_purchase_onum = document.getElementById('<%=ddl_purchase_onum.ClientID %>');
            var Selected_ddl_purchase_onum = ddl_purchase_onum.options[ddl_purchase_onum.selectedIndex].text;
            if (Selected_ddl_purchase_onum == "Select") {
                alert("Please Select  Purchase Orader Number");
                ddl_purchase_onum.focus();
                return false;
            }
            var ddl_modeofpayment = document.getElementById('<%=ddl_modeofpayment.ClientID %>');
            var Selected_ddl_modeofpayment = ddl_modeofpayment.options[ddl_modeofpayment.selectedIndex].text;
            if (Selected_ddl_modeofpayment == "Select") {
                alert("Please Select Mode of Payment");
                ddl_modeofpayment.focus();
                return false;
            }
            if (Selected_ddl_modeofpayment == "CHECK") {
                var txt_check_number = document.getElementById('<%=txt_check_number.ClientID %>');
                if (txt_check_number.value == "") {
                    alert("Please Enter Check Number");
                    txt_check_number.focus();
                    return false;
                }
                var txt_check_date = document.getElementById('<%=txt_check_date.ClientID %>');
                if (txt_check_date.value == "") {
                    alert("Please Select Check Date");
                    txt_check_date.focus();
                    return false;
                }
            }
        }
        function Req_validation_advanced_payment() {

            var txt_month = document.getElementById('<%=txt_year_month.ClientID %>');

            var ddl_type = document.getElementById('<%=ddl_type.ClientID %>');
            var Selected_client = ddl_type.options[ddl_type.selectedIndex].text;

            var ddl_type_client = document.getElementById('<%=ddl_type_client.ClientID %>');
            var Selected_ddl_type_client = ddl_type_client.options[ddl_type_client.selectedIndex].text;

            if (txt_month.value == "") {
                alert("Please Select month & year ");
                txt_month.focus();
                return false;
            }
            if (Selected_client == "Select") {
                alert("Please Select Party Type Name ");
                ddl_type.focus();
                return false;
            }

            if (Selected_ddl_type_client == "Select") {
                alert("Please Select Party Name ");
                ddl_type_client.focus();
                return false;
            }
            var ddl_type = document.getElementById('<%=ddl_type.ClientID %>');
            var Selected_ddl_type = ddl_type.options[ddl_type.selectedIndex].text;


            if (Selected_ddl_type == "Vendor") {
                var ddl_po = document.getElementById('<%=ddl_po.ClientID %>');
                var Selected_ddl_po = ddl_po.options[ddl_po.selectedIndex].text;

                var ddl_purchase_invoice = document.getElementById('<%=ddl_purchase_invoice.ClientID %>');
                var Selected_ddl_purchase_invoice = ddl_purchase_invoice.options[ddl_purchase_invoice.selectedIndex].text;

                if (Selected_ddl_po == "Select") {
                    alert("Please Select Purchase Order No. ");
                    ddl_po.focus();
                    return false;
                }
                if (Selected_ddl_purchase_invoice == "Select") {
                    alert("Please Select Purchase Invoice No ");
                    ddl_purchase_invoice.focus();
                    return false;
                }

            }

            if (Selected_ddl_type == "Client") {
                
                var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
                var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

               
                if (Selected_ddl_state == "Select") {
                    alert("Please Select State Name. ");
                    ddl_state.focus();
                    return false;
                }
                var ddl_branch = document.getElementById('<%=ddl_branch.ClientID %>');
                var Selected_ddl_branch = ddl_branch.options[ddl_branch.selectedIndex].text;


                if (Selected_ddl_branch == "Select") {
                    alert("Please Select Branch Name. ");
                    ddl_branch.focus();
                    return false;
                }
            }
            return true;
            
        }

        function Req_validation_manual_payment() {

            var txt_month1 = document.getElementById('<%=txt_month_year1.ClientID %>');

            var txt_party = document.getElementById('<%=txt_party_name.ClientID %>');

            var txt_bank = document.getElementById('<%=txt_bank_name.ClientID %>');

            var txt_ac_holder = document.getElementById('<%=txt_ac_holder_name.ClientID %>');

            var txt_ac_no = document.getElementById('<%=txt_ac_no.ClientID %>');

            var ddl_mot = document.getElementById('<%=ddl_mot.ClientID %>');
            var Selected_ddl_mot = ddl_mot.options[ddl_mot.selectedIndex].text;


            var txt_amount = document.getElementById('<%=txt_amount.ClientID %>');

            var txt_ifsc = document.getElementById('<%=txt_ifsc_no.ClientID %>');

            var txt_description = document.getElementById('<%=txt_description.ClientID %>');

            if (txt_month1.value == "") {
                alert("Please Select month & year ");
                txt_month1.focus();
                return false;
            }

            if (txt_party.value == "" || txt_party.value == " " || txt_party.value == "&nbsp;") {
                alert("Please Enter party name");
                txt_party.focus();
                return false;
            }


            if (txt_bank.value == "" || txt_bank.value == " " || txt_bank.value == "&nbsp;") {
                alert("Please Enter Bank name ");
                txt_bank.focus();
                return false;
            }


            if (txt_ac_holder.value == "" || txt_ac_holder.value == " " || txt_ac_holder.value == "&nbsp;") {
                alert("Please Enter Account holder name");
                txt_ac_holder.focus();
                return false;
            }

            if (txt_ac_no.value == "" || txt_ac_no.value == " " || txt_ac_no.value == "&nbsp;") {
                alert("Please Enter account number ");
                txt_ac_no.focus();
                return false;
            }

            if (Selected_ddl_mot == "Select") {
                alert("Please Select Mode of Transfer. ");
                ddl_mot.focus();
                return false;
            }


            if (txt_amount.value == "" || txt_amount.value == " " || txt_amount.value == "&nbsp;") {
                alert("Please Enter Amount");
                txt_amount.focus();
                return false;
            }

            if (txt_amount.value == "0" || txt_amount.value == " " || txt_amount.value == "&nbsp;") {
                alert("Please Enter Amount greater than 0 ");
                txt_amount.focus();
                return false;
            }

            if (txt_ifsc.value == "" || txt_ifsc.value == " " || txt_ifsc.value == "&nbsp;") {
                alert("Please Enter IFSC Code ");
                txt_ifsc.focus();
                return false;
            }


            if (txt_description.value == "" || txt_description.value == " " || txt_description.value == "&nbsp;") {
                alert("Please Enter Description");
                txt_description.focus();
                return false;
            }
        }

        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }

        function lettersOnly() {
            var charCode = event.keyCode;

            if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123) || charCode == 8 || charCode == 32)

                return true;
            else
                return false;
        }

        function Req_validation_bank_to_bank() {
            var txt_month_bank = document.getElementById('<%=txt_bank_month.ClientID %>');

            var from_bank = document.getElementById('<%=ddl_from_bank.ClientID %>');
            var Selected_ddl_from_bank = from_bank.options[from_bank.selectedIndex].text;

            if (Selected_ddl_from_bank != "Select") {
                var to_bank = document.getElementById('<%=ddl_to_bank.ClientID %>');
                var Selected_ddl_to_bank = to_bank.options[to_bank.selectedIndex].text;
            }
            var txt_amount = document.getElementById('<%=txt_from_bank_amount.ClientID %>');

            var mot = document.getElementById('<%=ddl_bank_mot.ClientID %>');
            var Selected_mot = mot.options[mot.selectedIndex].text;

            var bank_desc = document.getElementById('<%=txt_bank_desc.ClientID %>');

            if (txt_month_bank.value == "") {
                alert("Please Select month & year ");
                txt_month_bank.focus();
                return false;
            }

            if (Selected_ddl_from_bank == "Select") {
                alert("Please Select From Bank Name. ");
                from_bank.focus();
                return false;
            }
            if (Selected_ddl_from_bank != "Select") {
                if (Selected_ddl_to_bank == "Select") {
                    alert("Please Select To Bank Name. ");
                    to_bank.focus();
                    return false;
                }
            }

            if (txt_amount.value == "") {
                alert("Please Enter Amount");
                txt_amount.focus();
                return false;
            }

            if (txt_amount.value == "0") {
                alert("Please Enter Amount greater than 0");
                txt_amount.focus();
                return false;
            }

            if (Selected_mot == "Select") {
                alert("Please Select Mode OF Transfer. ");
                mot.focus();
                return false;
            }

            if (bank_desc.value == "" || bank_desc.value == " " || bank_desc.value == "&nbsp;") {
                alert("Please Enter Description");
                bank_desc.focus();
                return false;
            }

            var ok = confirm('Are you sure You want Submit Record?');
            if (ok) {
                return true;
            }
            else {
                return false;
            }

        }

        function Req_validation_manual_payment_process() {

            var txt_pro_date = document.getElementById('<%=txt_pro_date.ClientID %>');

            if (txt_pro_date.value == "") {
                alert("Please Select month & year ");
                txt_pro_date.focus();
                return false;
            }
        }

        function Req_validation_manual_payment_process_p() {

            var listItemArray = document.getElementById('<%=RadioButton_M.ClientID %>');

            if (listItemArray.checked == true) {

                var isValid_re = false;
                {

                    var gridView3 = document.getElementById('<%= gv_manual_payment_process.ClientID %>');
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
                var select_record = false;
                {

                    var gv_bank = document.getElementById('<%= gv_bank_process.ClientID %>');
                    for (var i = 1; i < gv_bank.rows.length; i++) {
                        var input = gv_bank.rows[i].getElementsByTagName('input');
                        if (input != null) {
                            if (input[0].type == "checkbox") {
                                if (input[0].checked) {
                                    gv_bank = true;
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

        }


        function unblock() {
            $.unblockUI();
        }

        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=gv_manual_payment_process.ClientID%>');
            });

            $('[id*=chk_header_material]').click(function () {
                $("[id*='chk_record_material']").attr('checked', this.checked);
            });


        });




        function unblock() {
            $.unblockUI();
        }

        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=gv_bank_process.ClientID%>');
            });

            $('[id*=chk_header_material1]').click(function () {
                $("[id*='chk_record_material1']").attr('checked', this.checked);
            });


        });



            $(document).ready(function () {
                $.fn.dataTable.ext.errMode = 'none';
                var table = $('#<%=gv_bank_process.ClientID%>').DataTable({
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
                   .appendTo('#<%=gv_bank_process.ClientID%>_wrapper .col-sm-6:eq(0)');

            });

    </script>
    <script type="text/javascript">

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_manual_payment_process.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_manual_payment_process.ClientID%>_wrapper .col-sm-6:eq(0)');

        });

    </script>
    <script type="text/javascript">

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_bank_submit_show.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_bank_submit_show.ClientID%>_wrapper .col-sm-6:eq(0)');

        });

    </script>
    
    <script type="text/javascript">
         
        function bulk_payment_val()
        {

            var txt_bulk_month = document.getElementById('<%=txt_bulk_month.ClientID %>');
            var pic_upload_attmnt = document.getElementById('<%=pic_upload_attmnt.ClientID %>');
            var att_bulk_upload = document.getElementById('<%=att_bulk_upload.ClientID %>');


            if (txt_bulk_month.value == "") {
                alert("Please Select month and date......!!! ");
                txt_bulk_month.focus();
                return false;
            }

            if (pic_upload_attmnt.value == "") {
                alert("Please upload attachment......!!! ");
                pic_upload_attmnt.focus();
                return false;
            }

            if (att_bulk_upload.value == "") {

                alert("Please upload file Xls or Xlxs......!!! ");
                att_bulk_upload.focus();
                return false;

                //if (att_bulk_upload.Value.Length >= 8) {
                //    alert("Invalid file type. Please insert a valid Excel file.");
                //    e.preventDefault();
                //    return false;
                //}


            if(!col_sr_no.Contains("SR. NO.") && !col_sr_no.Contains("PARTY NAME") && !col_sr_no.Contains("BANK NAME"))
                {
                    alert("Invalid file type. Please insert a valid Excel file.");
                    e.preventDefault();
                    return false;
                }
            }
            else
            {
                
            }

            var ok = confirm('Are you sure this excel file is in "Excel 97-2003 workbook" format?');
            if (!ok)
            {
                return false;
            }
            else 
            {
                return true;
            }
        
        }
</script>

    <style>
        
        .grid-view {
            max-height: 300px;
            height: auto;
            overflow-x: hidden;
            overflow-y: auto;
        }
    </style>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="container-fluid">
        <div class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="text-align: center; color: #fff; font-size: 16px;" class="text-center text-uppercase"><b>Client / Branch wise Salary</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
           <%-- <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-4"></div>
                    <div class="col-sm-9">
                        <div style="text-align: left; color:white; font-size: small;"><b>Client / Branch wise Salary Details</b></div>
                    </div>
                    <div class="col-sm-2 text-left">
                        
                    </div>
                </div>
            </div>--%>
            <div class="panel-body">
                <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding:25px 25px 25px 25px; margin-bottom:20px; margin-top:20px">
                <asp:UpdatePanel runat="server">
                    <ContentTemplate>
                        <div class="row">
                            <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                               <b> Select Month :</b>
                            <asp:TextBox ID="txt_month_year" CssClass="form-control date-picker" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                <b> Client :</b>
                        <asp:DropDownList ID="ddl_client" DataValueField="client_code" DataTextField="client_name" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                            </div>
                            <asp:Panel ID="unit_panel" runat="server">
                                <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                    <b> State :</b>
                            <asp:DropDownList ID="ddl_billing_state" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_billing_state_SelectedIndexChanged" AutoPostBack="true" />
                                </div>
                                <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                    <b> Branch :</b>
                            <asp:DropDownList ID="ddl_unitcode" DataValueField="unit_code" DataTextField="unit_name" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                                </div>

                                <div class="col-lg-1 col-md-1 col-sm-1 col-xs-12" style="width: 157px;">
                                    <b> Process Data :</b>
                                    <asp:DropDownList ID="ddl_process_data" runat="server" CssClass="form-control">
                                        <asp:ListItem Value="0">Current Policy</asp:ListItem>
                                        <asp:ListItem Value="1">Old Policy</asp:ListItem>
                                    </asp:DropDownList>


                                </div>
                            </asp:Panel>
                        </div>
                        <br />
                        <div class="row">
                            <asp:Panel ID="unit_panel1" runat="server">
                                <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                  <b>  Bank :</b>
                            <asp:DropDownList ID="ddl_bank" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                                </div>

                                <div class="col-sm-2 col-xs-12" id="abc111">
                                  <b>  Billing Start Day: </b>
                                        <asp:DropDownList ID="ddl_start_date_common" runat="server" CssClass="form-control text_box" Width="100%">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem Value="5">5</asp:ListItem>
                                            <asp:ListItem Value="6">6</asp:ListItem>
                                            <asp:ListItem Value="7">7</asp:ListItem>
                                            <asp:ListItem Value="8">8</asp:ListItem>
                                            <asp:ListItem Value="9">9</asp:ListItem>
                                            <asp:ListItem Value="10">10</asp:ListItem>
                                            <asp:ListItem Value="11">11</asp:ListItem>
                                            <asp:ListItem Value="12">12</asp:ListItem>
                                            <asp:ListItem Value="13">13</asp:ListItem>
                                            <asp:ListItem Value="14">14</asp:ListItem>
                                            <asp:ListItem Value="15">15</asp:ListItem>
                                            <asp:ListItem Value="16">16</asp:ListItem>
                                            <asp:ListItem Value="17">17</asp:ListItem>
                                            <asp:ListItem Value="18">18</asp:ListItem>
                                            <asp:ListItem Value="19">19</asp:ListItem>
                                            <asp:ListItem Value="20">20</asp:ListItem>
                                            <asp:ListItem Value="21">21</asp:ListItem>
                                            <asp:ListItem Value="22">22</asp:ListItem>
                                            <asp:ListItem Value="23">23</asp:ListItem>
                                            <asp:ListItem Value="24">24</asp:ListItem>
                                            <asp:ListItem Value="25">25</asp:ListItem>
                                            <asp:ListItem Value="26">26</asp:ListItem>
                                            <asp:ListItem Value="27">27</asp:ListItem>
                                            <asp:ListItem Value="28">28</asp:ListItem>
                                            <asp:ListItem Value="29">29</asp:ListItem>
                                            <asp:ListItem Value="30">30</asp:ListItem>
                                            <asp:ListItem Value="31">31</asp:ListItem>
                                        </asp:DropDownList>
                                </div>
                                <div class="col-sm-2 col-xs-12" id="abc11">
                                   <b> Billing End Day:</b> 
                                        <asp:DropDownList ID="ddl_end_date_common" runat="server" CssClass="form-control text_box" Width="100%">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem Value="5">5</asp:ListItem>
                                            <asp:ListItem Value="6">6</asp:ListItem>
                                            <asp:ListItem Value="7">7</asp:ListItem>
                                            <asp:ListItem Value="8">8</asp:ListItem>
                                            <asp:ListItem Value="9">9</asp:ListItem>
                                            <asp:ListItem Value="10">10</asp:ListItem>
                                            <asp:ListItem Value="11">11</asp:ListItem>
                                            <asp:ListItem Value="12">12</asp:ListItem>
                                            <asp:ListItem Value="13">13</asp:ListItem>
                                            <asp:ListItem Value="14">14</asp:ListItem>
                                            <asp:ListItem Value="15">15</asp:ListItem>
                                            <asp:ListItem Value="16">16</asp:ListItem>
                                            <asp:ListItem Value="17">17</asp:ListItem>
                                            <asp:ListItem Value="18">18</asp:ListItem>
                                            <asp:ListItem Value="19">19</asp:ListItem>
                                            <asp:ListItem Value="20">20</asp:ListItem>
                                            <asp:ListItem Value="21">21</asp:ListItem>
                                            <asp:ListItem Value="22">22</asp:ListItem>
                                            <asp:ListItem Value="23">23</asp:ListItem>
                                            <asp:ListItem Value="24">24</asp:ListItem>
                                            <asp:ListItem Value="25">25</asp:ListItem>
                                            <asp:ListItem Value="26">26</asp:ListItem>
                                            <asp:ListItem Value="27">27</asp:ListItem>
                                            <asp:ListItem Value="28">28</asp:ListItem>
                                            <asp:ListItem Value="29">29</asp:ListItem>
                                            <asp:ListItem Value="30">30</asp:ListItem>
                                            <asp:ListItem Value="31">31</asp:ListItem>
                                        </asp:DropDownList>
                                </div>

                                <div class="col-lg-1 col-md-2 col-sm-3 col-xs-12" style="width: 136px;">
                                   <b> Payment Type :</b>
                                    <asp:DropDownList ID="ddl_invoice_type" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_invoice_type_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Value="1">CLUB</asp:ListItem>
                                        <asp:ListItem Value="2">UNCLUB</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-2 col-sm-3 col-xs-12" style="margin-left: 6px;">
                                    <asp:Panel ID="desigpanel" runat="server">
                                       <b> Designation :</b>
                                        <asp:DropDownList ID="ddl_designation" runat="server" CssClass="form-control" Style="width: 128px;" />
                                    </asp:Panel>
                                </div>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <br />
                    </div>
                <div id="tabs" style="background: #f3f1fe; padding:20px 20px 20px 20px; border-radius:10px">
                    <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                    <ul>
                        <li><a href="#menu1"><b>Payment</b></a></li>
                        <li><a href="#menu9"><b>OT Payment</b></a></li>
                        <li><a href="#menu2"><b>Arrears Payment</b></a></li>
                        <li><a href="#menu3"><b>Conveyance Payment</b></a></li>
                        <li><a href="#menu5"><b>Material Payment</b></a></li>
                        <li><a href="#menu4"><b>Vendor Payment</b></a></li>
                        <li><a href="#menu6"><b>R&M Service Payment</b></a></li>
                        <li><a href="#menu7"><b>Administrative Expense Payment</b></a></li>
                        <li><a href="#menu8"><b>Advanced Payment</b></a></li>
                        <li><a href="#menu10"><b>Shiftwise Payment</b></a></li>
                        <li><a href="#menu11"><b>Incentive Payment</b></a></li>
                        <li><a href="#menu12"><b>Office Rent Payment</b></a></li>
                        <li><a href="#menu13"><b>Yearly Payment</b></a></li>
                        <li><a href="#menu14"><b>Manual Payment</b></a></li>
                        <li><a href="#menu15"><b>Manual Payment Process</b></a></li>
                    </ul>


                    <div id="menu1">
                        <br />
                        <br />
                        <div class="row">
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_save" runat="server" CssClass="btn btn-primary"  Text="Process" OnClick="btn_save_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;

                             
                                
                            </div>
                            <div class="col-sm-2 col-xs-12">

                                <asp:DropDownList ID="ddl_emp_xl_type" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Employee XL</asp:ListItem>
                                    <asp:ListItem Value="1">Without Ac/No XL</asp:ListItem>
                                    <asp:ListItem Value="2">Left Employee XL</asp:ListItem>
                                     <asp:ListItem Value="3">Reliever Employee XL</asp:ListItem>
                                    <asp:ListItem Value="5">Bank Approval Pending</asp:ListItem>
                                       <asp:ListItem Value="4">ALL</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-9 col-xs-12">
							                                <asp:Button ID="btn_breakup" runat="server" CssClass="btn btn-large" Text="Get Employee XL" OnClick="btnExport_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;   
															                                <asp:Button ID="btn_provisional_payment" runat="server" CssClass="btn btn-large" Width="20%" Text="Provisional Payment" OnClick="btn_provisional_payment_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                            <%--<asp:Button ID="btn_bankupload" runat="server" CssClass="btn btn-primary"Text="Bank Upload"   OnClick="btn_bank_Export_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;--%>
                                <asp:Button ID="btn_paid_salary" runat="server" CssClass="btn btn-large" Text="Paid Salary" OnClick="btn_paid_salary_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                                <asp:Button ID="btn_approve" runat="server" CssClass="btn btn-large" Width="20%" Text="Get Annuxure Upload" OnClick="btn_approve_Click" OnClientClick="return   confirm('Are you sure you want to Approve?');" />&nbsp;&nbsp;
                                <asp:Button ID="btn_report" runat="server" CssClass="btn btn-primary" Text="Report" OnClick="btn_report_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                                <asp:HiddenField ID="hidden_month" runat="server" />
                                <asp:HiddenField ID="hidden_year" runat="server" />
                            </div>
                        </div>
                        <br />
                        <div class="row text-center">
                            <asp:Button ID="btn_bank_approve_pending" runat="server" CssClass="btn btn-large" Width="20%" Visible="false"
                                Text="Bank Approval Pending" OnClick="btn_bank_approve_pending_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                       
                            <asp:Button ID="btn_query_salary" runat="server" CssClass="btn btn-large"
                                Text="Query Payment" OnClick="btn_query_salary_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                            <asp:Button ID="btn_attend_report" runat="server" CssClass="btn btn-large" Width="20%"
                                Text="Android Attendance Report" OnClick="btn_attend_report_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                            <asp:Button ID="btn_salary_hold" runat="server" CssClass="btn btn-large" Width="20%" Text="Get Hold Employee" OnClick="btn_salary_hold_Click" />&nbsp;&nbsp;
                         <asp:Button ID="bntclose" runat="server" CssClass="btn btn-danger" Width="10%"
                             Text="CLOSE" OnClick="bntclose_Click" />
                        </div>
						
						 <asp:Panel ID="lessEmployeeAttendances" runat="server" CssClass="grid-view" ScrollBars="Auto" Visible="false" >
                  <%--    <div class="row">
                    
                    <div class="col-sm-9">
                        <div style="text-align: center; font-size: 16px;" class="text-center text-uppercase"><b>Hold Employee List</b></div>
                    </div>
                   
                    </div>
            --%>
                               <div class="row text-center">
                                    <h3>Hold Employee List</h3>
                                </div>
                       <%-- <div class="row">--%>
                        <br />
                            
                            <asp:GridView ID="gv_lessEmployeeAttendances" runat="server"
							 BorderColor="#CCCCCC" BorderStyle="None" CellPadding="3" Font-Size="X-Small" class="table" 
							  OnPreRender="gv_minibank_menu4" AutoGenerateColumns="false" OnRowDataBound="gv_lessEmployeeAttendances_RowDataBound">
                                <%-- AutoGenerateColumns="false"  OnRowDataBound="gv_fullmonthot_RowDataBound"  GridLines="Both" DataKeyNames="Emp Code"--%>
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                <%--<RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />--%>
                       <%-- <SortedAscendingCellStyle BackColor="#E9E7E2" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />--%>
                                <Columns>
                                    <asp:TemplateField HeaderText="SELECT EMPLOYEE" ItemStyle-Width="15%"  >
                                <HeaderStyle HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                                <asp:CheckBox ID="chk_selectall_header" runat="server" Text="Select All" />
                                            </HeaderTemplate>
                                            <ItemStyle Width="80px" />
                                        <ItemTemplate >
                                    <asp:CheckBox ID="chk_client" runat="server" Style="text-align: center" />
                                        </ItemTemplate>
                                <%-- <ItemStyle HorizontalAlign="Right" /> --%>  
                            </asp:TemplateField>
                                     <asp:BoundField DataField="emp_code" HeaderText="Employee Code" SortExpression="emp_code" />
                                    <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                      <asp:BoundField DataField="client" HeaderText="Client Name" SortExpression="client" />
                                      <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                     <asp:BoundField DataField="UNIT NAME" HeaderText="Unit Name" SortExpression="UNIT NAME" />
                                    
                                     <asp:BoundField DataField="present day" HeaderText="Present Day" SortExpression="present day" />
                                     <asp:BoundField DataField="Absent_days" HeaderText="Absent Days" SortExpression="Absent_days" />
                                    <asp:BoundField DataField="Per Day Deduction Rate" HeaderText="Per Day Deduction Rate" SortExpression="Per Day Deduction Rate" />    
                                     <asp:BoundField DataField="total" HeaderText="Total" SortExpression="total" />
                                    <asp:TemplateField HeaderText="No Of Days">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_no_days" runat="server" CssClass="form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>

                    </asp:GridView>

                

                        <%--</div>--%>
                        <div class="row">
                            <div class="col-xs-12" style="text-align:center;">
                                <asp:Button ID="btn_lessAttendances" runat="server" CssClass="btn btn-primary" Width="10%" 
                                    Text="Approve" OnClick="lessEmployeeAttendancesFalgUpdate"  />

                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                    <div id="menu9">
                        <br />
                        <div class="row text-center">
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_ot_save" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_ot_save_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                            </div>
                            <div class="col-sm-2 col-xs-12">

                                <asp:DropDownList ID="ddl_emp_ot_xl_type" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Employee XL</asp:ListItem>
                                    <asp:ListItem Value="1">Without Ac/No XL</asp:ListItem>
                                    <asp:ListItem Value="2">Left Employee XL</asp:ListItem>
                                    <asp:ListItem Value="3">Reliever Employee XL</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="row text-center">
						       <asp:Button ID="ot_btn_breakup" runat="server" CssClass="btn btn-large" Text="OT Get Employee XL" OnClick="ot_btn_breakup_Click" Width="200px" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
							    <asp:Button ID="ot_btn_paid_salary" runat="server" CssClass="btn btn-large" Text="OT Paid Salary" OnClick="ot_btn_paid_salary_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
							   <asp:Button ID="ot_btn_get_hold_emp" runat="server" CssClass="btn btn-large" Width="20%" Text="Get Hold Employee" OnClick="ot_btn_get_hold_emp_Click" />&nbsp;&nbsp;
                               
                            </div>
                        </div>
                    </div>
                    <div id="menu2">
                        <br />
                        <div class="row">
                            <div class="col-sm-2 col-xs-12">
                                <b>Arrear Type : </b>
                                <asp:DropDownList ID="ddl_arrears_type" runat="server" CssClass="form-control" onchange="return arrear_type();">
                                    <asp:ListItem>Select</asp:ListItem>
                                    <asp:ListItem Value="month">Month Wise</asp:ListItem>
                                    <asp:ListItem Value="policy">Policy Wise</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12 arrear">
                          <b> From Month :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_arrear_month_year" Class="form-control date-picker11" runat="server"></asp:TextBox>
                               </div>
                             <div class="col-sm-2 col-xs-12 arrear">
                           <b> To Month :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_arrear_monthend" Class="form-control date-picker22" runat="server"></asp:TextBox>
                               </div>
                                 
                        </div>
                        <br />
                        <br />

                         <div class="row">
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_save_arrear" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_save_arrear_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                            </div>
                            <div class="col-sm-2 col-xs-12">

                                <asp:DropDownList ID="ddl_emp_xl_type_arrear" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Employee XL</asp:ListItem>
                                    <asp:ListItem Value="1">Without Ac/No XL</asp:ListItem>
                                    <asp:ListItem Value="2">Left Employee XL</asp:ListItem>
                                    <asp:ListItem Value="3">Reliever Employee XL</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-9 col-xs-12">
                                <asp:Button ID="btn_breakup_arrear" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_breakup_arrear_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                                <asp:Button ID="btn_paid_salary_arrear" runat="server" CssClass="btn btn-large"
                                    Text="Paid Salary" OnClick="btn_paid_salary_arrear_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                        <asp:Button ID="btn_approve_arrear" runat="server" CssClass="btn btn-large" Width="20%"
                            Text="Get Annuexure Upload" OnClick="btn_approve_arrear_Click" OnClientClick="return confirm('Are you sure you want to Approve?');" />&nbsp;&nbsp;
                                 <asp:Button ID="btn_qry_arrear" runat="server" CssClass="btn btn-large"
                                     Text="Query Payment" OnClick="btn_qry_arrear_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                                <asp:Button ID="Button6" runat="server" CssClass="btn btn-danger"
                                    Text="CLOSE" OnClick="bntclose_Click" width="11%"/>
                            </div>
                        </div>
                    </div>
                    <div id="menu3">
                        <br />
                        <div class="row">
                            <div class="col-sm-2 col-xs-12">
                               <b> Conveyance Type:</b>
                                <asp:DropDownList ID="ddl_con_type" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Conveyance</asp:ListItem>
                                    <asp:ListItem Value="2">Driver Conveyance</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-2 col-xs-12" style="margin-top: 15px">

                                <asp:DropDownList ID="ddl_con_xl" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Employee XL</asp:ListItem>
                                    <asp:ListItem Value="1">Without Ac/No XL</asp:ListItem>
                                    <asp:ListItem Value="2">Left Employee XL</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-8 col-xs-12" style="margin-top: 18px">
							
				 <asp:Button ID="btn_con_process" runat="server" CssClass="btn btn-primary" Text="Process" OnClick="btn_con_process_Click" OnClientClick="return Req_validations();" />&nbsp;&nbsp;
				 <asp:Button ID="btn_con_xl" runat="server" CssClass="btn btn-large" Text="Get Employee XL" OnClick="btn_con_xl_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
				 
			   <asp:Button ID="btn_conveyance_paid" runat="server" CssClass="btn btn-large" Text="Paid Conveyance" OnClick="btn_conveyance_paid_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
			   
		       <asp:Button ID="btn_con_approve" runat="server" CssClass="btn btn-large" Text="Payment Approve" OnClick="btn_con_approve_Click" OnClientClick="return   confirm('Are you sure you want to Approve?');" />&nbsp;&nbsp;
                            </div>
                            <div class="col-sm-12 col-xs-12" style="margin-top: 20px">
                                <div class="row text-center">
                                    <asp:Button ID="btn_query_con" runat="server" CssClass="btn btn-large" Text="Query Payment" OnClick="btn_query_con_Click" OnClientClick="return  Req_validation2();" />&nbsp;&nbsp;
                                  <asp:Button ID="btn_con_get_hold_emp" runat="server" CssClass="btn btn-large" Text="Get Hold Employee" OnClick="btn_con_get_hold_emp_Click" />&nbsp;&nbsp;
                                </div>
                            </div>
                            <br />
                            <br />

                            <div class="col-sm-12 col-xs-12" style="margin-top: 15px">
                                <div class="row text-center">
                                    <asp:Button ID="btn_close" runat="server" CssClass="btn btn-danger"
                                        Text="CLOSE" OnClick="bntclose_Click" Width="10%" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="menu5">
                        <div class="row">

                            <div class="col-sm-1 col-xs-3" style="margin-top: 18px">
                                <asp:Button ID="btn_material_process" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_material_process_Click" OnClientClick="return Req_validation();" />
                            </div>
                            <div class="col-sm-2 col-xs-12" style="margin-top: 15px">
                                <asp:DropDownList ID="ddl_material_xl" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Employee XL</asp:ListItem>
                                    <asp:ListItem Value="1">Without Ac/No XL</asp:ListItem>
                                    <asp:ListItem Value="2">Left Employee XL</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-8 col-xs-12" style="margin-top: 18px">

                                <asp:Button ID="btn_material_xl" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_material_xl_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                       
                   <asp:Button ID="btn_material_paid" runat="server" CssClass="btn btn-large"
                       Text="Paid Material" OnClick="btn_material_paid_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                       
                        <asp:Button ID="btn_material_approve" runat="server" CssClass="btn btn-large"
                            Text="Payment Approve" OnClick="btn_material_approve_Click" OnClientClick="return   confirm('Are you sure you want to Approve?');" />&nbsp;&nbsp;
                        <asp:Button ID="btn_material_close" runat="server" CssClass="btn btn-danger"
                            Text="CLOSE" OnClick="btn_material_close_Click" Width="11%" />
                            </div>
                        </div>
                    </div>
                    <div id="menu4">
                        <br />
                        <div class="row">
                            <div class="col-sm-2 col-xs-12">
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Month :</b><span style="color: red">*</span>
                                <asp:TextBox runat="server" ID="txt_vendor_month" CssClass="form-control date-picker" />
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Vendor Name:</b><span style="color: red">*</span>
                                <asp:DropDownList ID="ddl_vendorname" runat="server" CssClass="form-control" OnSelectedIndexChanged="vendor_paymentSelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Purchase Order No:</b><span style="color: red">*</span>
                                <asp:DropDownList ID="ddl_purchase_onum" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_purchase_onum_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                               <b> Purchase invoice No:</b>
                            <asp:DropDownList ID="ddl_purchase_inv" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                            </div>

                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-2 col-xs-12">
                            </div>
                            <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                               <b> Bank :</b>
                            <asp:DropDownList ID="ddl_vendor_bank" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                               <b> Mode Of Payment: </b>     
                                <asp:DropDownList ID="ddl_modeofpayment" runat="server" CssClass="form-control" onchange="vendor_textbox();">
                                    <asp:ListItem Value="1">NEFT</asp:ListItem>
                                    <asp:ListItem Value="2">CHEQUE</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12 hide_text" style="display: none">
                               <b> Cheque Number :</b><span style="color: red">*</span>
                                <asp:TextBox runat="server" ID="txt_check_number" MaxLength="6" Text="0" CssClass="form-control" onkeypress="return isNumber(event);" />
                            </div>
                            <div class="col-sm-2 col-xs-12 hide_textbox" style="display: none">
                                <b>Cheque Date :</b><span style="color: red">*</span>
                                <asp:TextBox runat="server" ID="txt_check_date" CssClass="form-control date-picker" />
                            </div>

                        </div>
                        <br />
                        <br />
                        <div class="row text-center">
                            <asp:Button ID="btn_vendor_save" runat="server" CssClass="btn btn-large" Text=" Process" OnClick="btn_vendor_save_Click" OnClientClick="return vendor_validation();" />&nbsp;&nbsp;
                           <asp:Button ID="btn_vendo" runat="server" CssClass="btn btn-large"
                               Text="Get Vendor XL" OnClick="btn_vendor_Click" />&nbsp;&nbsp;
                             <asp:Button ID="btn_paid_vendor" runat="server" CssClass="btn btn-large" Width="14%"
                                 Text="Paid Vendor Payment" OnClick="btn_paid_vendor_Click" OnClientClick="return vendor_validation();" />&nbsp;&nbsp;
                                   <asp:Button ID="btn_ven_annux" runat="server" CssClass="btn btn-large" Width="14%" OnClick="btn_ven_annux_Click"
                                       Text="Get Annuxure Upload" OnClientClick="return vendor_validation();" />&nbsp;&nbsp;
                        </div>
                    </div>
                    <div id="menu6">

                        <br />
                        <div class="row">
                              <div class="col-sm-2 col-xs-12">
                                <b>Invoice Slot :<span class="text-red">*</span></b>
                                <asp:DropDownList ID="ddl_invoice_slot" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="Select">Select</asp:ListItem>
                                    <asp:ListItem Value="1_to_15">1 to 15</asp:ListItem>
                                    <asp:ListItem Value="16_to_30">16 to 30</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <br />
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_rm_process" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_rm_process_Click" OnClientClick="return Req_validation_r_m();" />&nbsp;&nbsp;
                            </div>

                            <div class="col-sm-9 col-xs-12">
                                <asp:Button ID="btn_rm_get" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_rm_get_Click" OnClientClick="return Req_validation_r_m();" />&nbsp;&nbsp;
                              <asp:Button ID="btn_rm_paid" runat="server" CssClass="btn btn-large"
                                  Text="Paid Salary" OnClick="btn_rm_paid_Click" OnClientClick="return Req_validation_r_m();" />&nbsp;&nbsp;
                            </div>


                        </div>
                    </div>
                     <div id="menu7">

                        <br />
                        <div class="row">
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_admini_process" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_admini_process_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                            </div>

                            <div class="col-sm-9 col-xs-12">
                                <asp:Button ID="btn_admini_get" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_admini_get_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                              <asp:Button ID="btn_admini_paid" runat="server" CssClass="btn btn-large"
                                  Text="Paid Salary" OnClick="btn_admini_paid_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                            </div>


                        </div>
                    </div>
                     <div id="menu8">
                         <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                               <b> Select Month :</b>
                            <asp:TextBox ID="txt_year_month" CssClass="form-control date-picker" runat="server"></asp:TextBox>
                            </div>
                       <div class="col-sm-2 col-xs-12">
                                <b>Select Party Type :</b>
                                     <asp:DropDownList ID="ddl_type" runat="server" class="form-control" OnSelectedIndexChanged="ddl_type_SelectedIndexChanged" AutoPostBack="true">
                                         <asp:ListItem Value="Select">Select</asp:ListItem>
                                          <asp:ListItem Value="1">Client</asp:ListItem>
                                           <asp:ListItem Value="2">Vendor</asp:ListItem>
                                     </asp:DropDownList>
                            </div>
                             <div class="col-sm-2 col-xs-12">
                               <b> Select Party :</b>
                                     <asp:DropDownList ID="ddl_type_client" runat="server" class="form-control" OnSelectedIndexChanged="ddl_type_client_SelectedIndexChanged" AutoPostBack="true">
                                         <asp:ListItem Value="Select">Select</asp:ListItem>
                                     </asp:DropDownList>
                            </div>
                             <div class="row" id="client_advanced_panel" runat="server">
                             
                             <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                    <b> State :</b>
                            <asp:DropDownList ID="ddl_state" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" />
                                </div>
                                <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                    <b> Branch :</b>
                            <asp:DropDownList ID="ddl_branch"  runat="server" CssClass="form-control">
                            </asp:DropDownList>
                                </div>
                                  </div>
                             
                            <div class="row" id="vendor_advanced_panel" runat="server">
                                <div class="col-sm-2 col-xs-12">
                                <b>Purchase Order No:</b><span style="color: red">*</span>
                                <asp:DropDownList ID="ddl_po" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_po_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                               <b> Purchase invoice No:</b>
                            <asp:DropDownList ID="ddl_purchase_invoice" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                            <b>Bank :</b>
                            <asp:DropDownList ID="ddl_advance_bank" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>
                        <br />
                        <br />
                        <div class="row text-center">
                            <asp:Button ID="btn_Process_emp_ad" runat="server" CssClass="btn btn-large" Text="Process" OnClick="btn_Process_emp_ad_Click" OnClientClick="return Req_validation_advanced_payment();" />&nbsp;&nbsp;
                            <asp:Button ID="btn_get_xl" runat="server" CssClass="btn btn-large" Text="Get Employee XL" OnClick="btn_get_xl_Click" />&nbsp;&nbsp;
                             <asp:Button ID="btn_paid" runat="server" CssClass="btn btn-large" Width="14%" OnClick="btn_paid_Click"
                                 Text="Paid  Payment" />&nbsp;&nbsp;
                                   <asp:Button ID="btn_get_anne_upload" runat="server" CssClass="btn btn-large" Width="14%"
                                       Text="Get Annuxure Upload" OnClick="btn_get_anne_upload_Click"/>&nbsp;&nbsp;
                        </div>
                        </div>
                    <div id="menu10">
                    <br />
                        <div class="row text">
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_shiftwise_process" runat="server" CssClass="btn btn-primary" Text="Process" OnClick="btn_shiftwise_process_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                            </div>
                            <div class="col-sm-9 col-xs-12">
                                <asp:Button ID="btn_shiftwise_get" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_shiftwise_get_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                              <asp:Button ID="btn_shiftwise_paid" runat="server" CssClass="btn btn-large"
                                  Text="Paid Salary" OnClick="btn_shiftwise_paid_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                             <asp:Button ID="btn_shifwise_hold_emp" runat="server" CssClass="btn btn-large" Text="Get Hold Employee" OnClick="btn_shifwise_hold_emp_Click" />&nbsp;&nbsp;

                            </div>


                        </div>
                    </div>
                     <div id="menu11">
                    <br />
                        <div class="row">
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_incentive_process" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_incentive_process_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                            </div>
                            <div class="col-sm-9 col-xs-12">
                                <asp:Button ID="btn_incentive_get" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_incentive_get_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                              <asp:Button ID="btn_incentive_paid" runat="server" CssClass="btn btn-large"
                                  Text="Paid Salary" OnClick="btn_incentive_paid_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                            </div>


                        </div>
                    </div>
                     <div id="menu12">
                    <br />
                        <div class="row">
                            <div class="col-sm-1 col-xs-12">
                                <asp:Button ID="btn_office_rent_process" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_office_rent_process_Click" OnClientClick="return Req_validation();" />&nbsp;&nbsp;
                            </div>
                            <div class="col-sm-9 col-xs-12">
                                <asp:Button ID="btn_office_rent_get" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_office_rent_get_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                              <asp:Button ID="btn_office_rent_paid" runat="server" CssClass="btn btn-large"
                                  Text="Paid Salary" OnClick="btn_office_rent_paid_Click" OnClientClick="return Req_validation2();" />&nbsp;&nbsp;
                            </div>


                        </div>
                    </div>
					<div id="menu13">
                        <br />
                        <div class="row">
                            <div class="col-sm-2 col-xs-12">
                                <b>Yearly Billing Type:</b> <span class="text-red" style="color: red">*</span>
                                <asp:DropDownList ID="ddl_yearly_type" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="Select">Select</asp:ListItem>
                                    <asp:ListItem Value="0">Bonus Billing</asp:ListItem>
                                    <asp:ListItem Value="1">Leave Billing</asp:ListItem>
                                    <asp:ListItem Value="2">Gratuity Billing</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>From Month :</b><span style="color: red">*</span>
                                <asp:TextBox ID="txt_yearly_from_date" runat="server" class="form-control date-picker"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>To Month :</b><span style="color: red">*</span>
                                <asp:TextBox ID="txt_yearly_to_date" runat="server" class="form-control date-picker"></asp:TextBox>
                            </div>
                            <div class="col-sm-8 col-xs-12" style="margin-top: 18px">
                                <asp:Button ID="btn_yearly_process" runat="server" CssClass="btn btn-primary"
                                    Text="Process" OnClick="btn_yearly_process_Click" OnClientClick="return yearly_validations();" />&nbsp;&nbsp;
                                <asp:Button ID="btn_yearly_xl" runat="server" CssClass="btn btn-large"
                                    Text="Get Employee XL" OnClick="btn_yearly_xl_Click" OnClientClick="return yearly_validations();" />&nbsp;&nbsp;
                                   <asp:Button ID="btn_yearly_paid" runat="server" CssClass="btn btn-large"
                                       Text="Paid Salary" OnClick="btn_yearly_paid_Click" OnClientClick="return yearly_validations();" />&nbsp;&nbsp;
                       
                            </div>
                        </div>
                        <br />

                        <div class="col-sm-12 col-xs-12">
                            <div class="row text-center">
                                <asp:Button ID="Button7" runat="server" CssClass="btn btn-danger"
                                    Text="CLOSE" OnClick="bntclose_Click" Width="10%" />
                            </div>
                        </div>
                    </div>

                    <%--Start Manual Payment TAB  --%>
                    <div id="menu14">
                        <asp:Panel ID="Panel5" runat="server">
                            <div class="row">
                                <br />
                                <div class="col-sm-2 col-xs-12">
                                    <asp:RadioButton ID="RadioButton_manual" runat="server" Checked="true" AutoPostBack="true" OnCheckedChanged="RadioButton_manual_CheckedChanged" Text="   Manual Payment" GroupName="gender" />
                                </div>
                                <div class="col-sm-2 col-xs-12">
                                    <asp:RadioButton ID="RadioButton_bank" runat="server" Text="Bank To Bank" AutoPostBack="true" OnCheckedChanged="RadioButton_bank_CheckedChanged" GroupName="gender" />
                                </div>
                                
                                <div class="col-sm-2 col-xs-13">
                                    <asp:RadioButton ID="RadioButton_bulk" runat="server" Text="Bulk Payment" AutoPostBack="true" OnCheckedChanged="RadioButton_bulk_CheckedChanged" GroupName="gender" />
                                </div>

                            </div>
                            <br />
                            <asp:Panel ID="Panel_bank_to_bank" runat="server">
                                <div class="row">
                                    <div class="row">
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Select Month :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_bank_month" CssClass="form-control date-picker" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>From Bank :</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_from_bank" runat="server" OnSelectedIndexChanged="ddl_from_bank_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>From Bank AC No :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_from_bank_ac_no" CssClass="form-control" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>To Bank :</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_to_bank" runat="server" OnSelectedIndexChanged="ddl_to_bank_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>TO Bank AC No :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_to_bank_ac_no" CssClass="form-control" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>TO Bank IFSC code :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_to_bank_ifsc" CssClass="form-control" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Amount :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_from_bank_amount" CssClass="form-control" runat="server" onkeypress="return isNumber(event)"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Mode of Transfer :</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_bank_mot" runat="server" Style="width: auto" CssClass="form-control">
                                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                                <asp:ListItem Value="N">N</asp:ListItem>
                                                <asp:ListItem Value="I">I</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Descripton :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_bank_desc" TextMode="MultiLine" CssClass="form-control" runat="server" onkeyup = "CheckFirstChar(event.keyCode, this);" onkeydown = "return CheckFirstChar(event.keyCode, this);"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Attachment :</b>
                                            <asp:FileUpload ID="FileUpload_bank" runat="server" meta:resourcekey="photo_uploadResource2" CssClass="text_box" />
                                            <asp:Label ID="Label1" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                        <div class="col-sm-12 col-xs-12">
                                            <br />
                                            <br />
                                            <div class="row text-center">
                                                <asp:Button ID="btn_bank_submit" runat="server" class="btn btn-primary" Text=" Submit" OnClick="btn_bank_submit_Click" OnClientClick="return Req_validation_bank_to_bank();" AutoPostBack="true" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <%--Start gv_bank_process --%>
                                <div class="container-fluid">
                                    <asp:Panel ID="panel_gv_bank_submit_show" runat="server">
                                        <asp:GridView ID="gv_bank_submit_show" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnPreRender="gv_bank_submit_show_PreRender" OnRowDataBound="gv_bank_submit_show_RowDataBound">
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
                                                <asp:BoundField DataField="id" HeaderText="ID" SortExpression="id" />
                                                <asp:TemplateField HeaderText="Delete">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btn_delete3" runat="server" CausesValidation="false" AutoPostBack="true" CommandArgument='<%# Eval("id") %>' OnCommand="btn_delete_Command3" OnClientClick="return confirm('Are you sure you want to delete this Record?');">
                                                        <img alt="" height="15"  src="Images/delete_icon.png" width="15" /></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sr No.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ac_holder_name" HeaderText="Account Holder Name" SortExpression="ac_holder_name" />
                                                <asp:BoundField DataField="from_bank_name" HeaderText="From Bank Name" SortExpression="from_bank_name" />
                                                <asp:BoundField DataField="from_bank_ac" HeaderText="From Bank AC NO" SortExpression="from_bank_ac" />
                                                <asp:BoundField DataField="bank_name" HeaderText="To Bank Name" SortExpression="bank_name" />
                                                <asp:BoundField DataField="account_no" HeaderText="To Bank AC No" SortExpression="account_no" />
                                                <asp:BoundField DataField="ifsc_no" HeaderText="IFSC Code" SortExpression="ifsc_no" />
                                                <asp:BoundField DataField="amount" HeaderText="Amount" SortExpression="amount" />
                                                <asp:BoundField DataField="NI" HeaderText="MOde Of Transfer ( N / I )" SortExpression="NI" />
                                                <asp:BoundField DataField="month" HeaderText="Month" SortExpression="month" />
                                                <asp:BoundField DataField="year" HeaderText="Year" SortExpression="year" />
                                                <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                                <asp:BoundField DataField="uploaded_date" HeaderText="Uploaded Date" SortExpression="uploaded_date" />
                                                <asp:BoundField DataField="uploaded_file" HeaderText="Uploaded File" SortExpression="uploaded_file" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <%--Start gv_bank_process --%>
                            </asp:Panel>
                            <br />
                            <asp:Panel ID="Panel_manual_payment" runat="server">
                                <div class="row">
                                    <div class="row">
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Select Month :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_month_year1" CssClass="form-control date-picker" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Party Name :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_party_name" CssClass="form-control" runat="server" onkeyup = "CheckFirstChar(event.keyCode, this);" onkeydown = "return CheckFirstChar(event.keyCode, this);"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Bank Name :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_bank_name" CssClass="form-control" runat="server" onkeypress="return lettersOnly(event)" onkeyup = "CheckFirstChar(event.keyCode, this);" onkeydown = "return CheckFirstChar(event.keyCode, this);"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Account Holder Name :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_ac_holder_name" CssClass="form-control" runat="server" onkeyup = "CheckFirstChar(event.keyCode, this);" onkeydown = "return CheckFirstChar(event.keyCode, this);"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Account No :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_ac_no" CssClass="form-control" runat="server" onkeypress="return isNumber(event)"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Mode of Transfer :</b><span class="text-red">*</span>
                                            <asp:DropDownList ID="ddl_mot" runat="server" Style="width: auto" CssClass="form-control">
                                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                                <asp:ListItem Value="N">N</asp:ListItem>
                                                <asp:ListItem Value="I">I</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Amount :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_amount" CssClass="form-control" runat="server" onkeypress="return isNumber(event)"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>IFSC No :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_ifsc_no" CssClass="form-control" runat="server" onkeypress="return (event.charCode >= 65 && event.charCode <= 90) || (event.charCode >= 97 && event.charCode <= 122) || (event.charCode >= 48 && event.charCode <= 57)"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Descripton :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_description" TextMode="MultiLine" CssClass="form-control" runat="server" onkeyup = "CheckFirstChar(event.keyCode, this);" onkeydown = "return CheckFirstChar(event.keyCode, this);"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <b>Attachment :</b>
                                            <asp:FileUpload ID="photo_upload" runat="server" meta:resourcekey="photo_uploadResource" CssClass="text_box" />
                                            <asp:Label ID="lbl_note" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                        <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <br />
                                            <asp:LinkButton ID="lnk_add" runat="server" OnClientClick="return Req_validation_manual_payment();" OnClick="lnk_add_Click" AutoPostBack="true">
                                                           <img alt="Add Item" src="Images/add_icon.png"  />
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <%--Start Grid gv_manual_payment--%>
                                <div class="row">
                                    <asp:Panel ID="Panel28" runat="server" CssClass="grid-view" ScrollBars="Auto">
                                        <asp:GridView ID="gv_manual_payment" class="table" runat="server" BackColor="White"
                                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                                            OnRowDataBound="gv_manual_payment_RowDataBound" OnPreRender="gv_manual_payment_PreRender"
                                            AutoGenerateColumns="False">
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
                                                    <ItemStyle Width="20px" />
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnk_remove_manual_payment" runat="server" CausesValidation="false" OnClick="lnk_remove_manual_payment_Click" OnClientClick="return confirm('Are you sure You want to Delete Record?')"><img alt="" height="15"  src="Images/delete_icon.png" width="15" /></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sr No.">
                                                    <ItemStyle Width="20px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ID" HeaderText="ID" SortExpression="ID" />
                                                <asp:BoundField DataField="party_name" HeaderText="Party Name" SortExpression="party_name" />
                                                <asp:BoundField DataField="ac_holder_name" HeaderText="Account Holder Name" SortExpression="ac_holder_name" />
                                                <asp:BoundField DataField="bank_name" HeaderText="Bank Name" SortExpression="bank_name" />
                                                <asp:BoundField DataField="month" HeaderText="Month" SortExpression="month" />
                                                <asp:BoundField DataField="year" HeaderText="Year" SortExpression="year" />
                                                <asp:BoundField DataField="amount" HeaderText="Amount" SortExpression="amount" />
                                                <asp:BoundField DataField="account_no" HeaderText="Account No" SortExpression="account_no" />
                                                <asp:BoundField DataField="ifsc_no" HeaderText="IFSC No" SortExpression="ifsc_no" />
                                                <asp:BoundField DataField="NI" HeaderText="Mode of Transfer" SortExpression="NI" />
                                                <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                                <asp:BoundField DataField="File" HeaderText="File" SortExpression="File" />
                                            </Columns>
                                        </asp:GridView>
                                        <div class="col-sm-12 col-xs-12">
                                            <div class="row text-center">
                                                <asp:Button ID="btn_submit" runat="server" class="btn btn-primary" Text=" Submit " OnClick="btn_submit_click" OnClientClick="return confirm('Are you sure You want Submit Record?')" AutoPostBack="true" />
                                                <asp:Button ID="btn_approve_manual_payment" runat="server" class="btn btn-primary" Text=" Approve" OnClick="btn_approve_manual_payment_click" />
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <%-- END Grid gv_manual_payment--%>
                            </asp:Panel>
                            <br />
                            <asp:Panel ID="Panel_Bulk_Payment"  runat="server" AutoGenerate="false">
                                <div class="row">
                                    <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                        <b>Select Month :</b><span class="text-red"></span>
                                        <asp:TextBox ID="txt_bulk_month" CssClass="form-control date-picker" runat="server"  ></asp:TextBox>
                                    </div> 

                                    <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                        <b>Attachement :</b><span class="text-red"></span>
                                         <asp:FileUpload ID="pic_upload_attmnt" runat="server" CssClass="text_box" />
                                    </div>

                                    
                                    <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                        <b>Upload file</b>
                                        <asp:FileUpload ID="att_bulk_upload" runat="server" CssClass="text_box" />
                                    </div>

                                    <div class="col-lg-2  col-md-2 col-sm-3 col-xs-12">
                                    <asp:Button ID="btn_download_bulk_file" runat="server" Class="btn btn-block btn-primary" Text="Download" OnClick="btn_download_bulk_file_Click" />
                                   </div>

                                    <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                            <asp:Button ID="btn_bulk_submit" runat="server" Class="btn btn-primary" Text="Submit" OnClientClick="return bulk_payment_val();"  OnClick="btn_bulk_submit_Click" AutoPostBack="true"  />
                                        </div> 
                                </div>
                            </asp:Panel>   



                        </asp:Panel>
                    </div>
                    <%--END Manual Payment TAB  --%>


                    <%--Start Manual Payment Process TAB  --%>
                    <div id="menu15">

                        <div class="row">
                            <br />
                            <div class="col-sm-2 col-xs-12">
                                <asp:RadioButton ID="RadioButton_M" runat="server" OnCheckedChanged="RadioButton_M_CheckedChanged" Checked="true" AutoPostBack="true" Text=" Manual Payment" GroupName="final" />
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <asp:RadioButton ID="RadioButton_B" runat="server" OnCheckedChanged="RadioButton_B_CheckedChanged" AutoPostBack="true" Text="Bank To Bank" GroupName="final" />
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-2 col-xs-12">
                                <b>Select Month :</b>
                                <asp:TextBox ID="txt_pro_date" CssClass="form-control date-picker11" runat="server"></asp:TextBox>
                            </div>
                            <br />
                            <div class="col-sm-9 col-xs-12">
                                <asp:Button ID="btn_man_pay_show" runat="server" class="btn btn-primary" Text=" Show " Style="width: auto" OnClick="btn_man_pay_show_Click" OnClientClick="return Req_validation_manual_payment_process();" AutoPostBack="true" />

                                <asp:Button ID="btn_man_pay_process" runat="server" class="btn btn-primary" Text=" Process " Style="width: auto" OnClick="btn_man_pay_process_Click" OnClientClick="return Req_validation_manual_payment_process_p();" AutoPostBack="true" />

                                <asp:Button ID="btn_get_paypro" runat="server" class="btn btn-primary" Text="Get Excle" Style="width: auto" OnClick="btn_get_paypro_Click" OnClientClick="return Req_validation_manual_payment_process();" AutoPostBack="true" />

                                <asp:Button ID="btn_final_paypro" runat="server" class="btn btn-primary" Text=" Final Annexure" Style="width: auto" OnClick="btn_final_paypro_Click" OnClientClick="return Req_validation_manual_payment_process();" AutoPostBack="true" />
                            </div>
                        </div>
                        <br />
                        <br />
                        <%--Start gv_manual_payment_process --%>
                        <div class="container-fluid" runat="server" cssclass="grid-view" style="overflow-x: hidden;">
                            <asp:Panel ID="panel_gv" runat="server">
                                <asp:GridView ID="gv_manual_payment_process" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnRowCommand="gv_manual_payment_process_RowCommand" OnPreRender="gv_manual_payment_process_PreRender" OnRowDataBound="gv_manual_payment_process_RowDataBound">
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
                                        <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btn_delete" runat="server" CausesValidation="false" AutoPostBack="true" CommandArgument='<%# Eval("id") %>' OnCommand="btn_delete_Command1" OnClientClick="return confirm('Are you sure you want to delete this Record?');">
                                        <img alt="" height="15"  src="Images/delete_icon.png" width="15" /></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chk_header_material" runat="server" Text="SELECT RECORD" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_record_material" runat="server" CssClass="center-block" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="id" HeaderText="ID" SortExpression="id" />
                                        <asp:TemplateField HeaderText="Sr No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="party_name" HeaderText="Party Name" SortExpression="party_name" />
                                        <asp:BoundField DataField="bank_name" HeaderText="Bank Name" SortExpression="bank_name" />
                                        <asp:BoundField DataField="ac_holder_name" HeaderText="Account Holder Name" SortExpression="ac_holder_name" />
                                        <asp:BoundField DataField="month" HeaderText="Month" SortExpression="month" />
                                        <asp:BoundField DataField="year" HeaderText="Year" SortExpression="year" />
                                        <asp:BoundField DataField="amount" HeaderText="Amount" SortExpression="amount" />
                                        <asp:BoundField DataField="ifsc_no" HeaderText="IFSC Code" SortExpression="ifsc_no" />
                                        <asp:BoundField DataField="account_no" HeaderText="Account No" SortExpression="account_no" />
                                        <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                        <asp:BoundField DataField="uploaded_date" HeaderText="Uploaded Date" SortExpression="uploaded_date" />
                                        <asp:TemplateField HeaderText="DOWNLOAD">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_material_challan_download" runat="server" Width="100%" CausesValidation="false" Text="DOWNLOAD" Style="color: white" OnCommand="manual_payment_prcoess_download_Command" CommandArgument='<%# Eval("uploaded_file")%>' CssClass="btn btn-primary"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="uploaded_file" HeaderText="file" SortExpression="uploaded_file" />
                                        <asp:BoundField DataField="payment_status" HeaderText="Status" SortExpression="payment_status" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                        <%--END gv_manual_payment_process --%>

                        <%--Start gv_bank_process --%>
                        <div class="container-fluid">
                            <asp:Panel ID="panel_gv_bank" runat="server" cssclass="grid-view" style="overflow-x: auto;">
                                <asp:GridView ID="gv_bank_process" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnPreRender="gv_bank_process_PreRender" OnRowDataBound="gv_bank_process_RowDataBound">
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
                                        <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btn_delete1" runat="server" CausesValidation="false" AutoPostBack="true" CommandArgument='<%# Eval("id") %>' OnCommand="btn_delete1_Command" OnClientClick="return confirm('Are you sure you want to delete this Record?');">
                                        <img alt="" height="15"  src="Images/delete_icon.png" width="15" /></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chk_header_material1" runat="server" Text="SELECT RECORD" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_record_material1" runat="server" CssClass="center-block" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="id" HeaderText="ID" SortExpression="id" />
                                        <asp:TemplateField HeaderText="Sr No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ac_holder_name" HeaderText="Account Holder Name" SortExpression="ac_holder_name" />
                                        <asp:BoundField DataField="from_bank_name" HeaderText="From Bank Name" SortExpression="from_bank_name" />
                                        <asp:BoundField DataField="from_bank_ac" HeaderText="From Bank AC NO" SortExpression="from_bank_ac" />
                                        <asp:BoundField DataField="bank_name" HeaderText="To Bank Name" SortExpression="bank_name" />
                                        <asp:BoundField DataField="account_no" HeaderText="To Bank AC No" SortExpression="account_no" />
                                        <asp:BoundField DataField="ifsc_no" HeaderText="IFSC Code" SortExpression="ifsc_no" />
                                        <asp:BoundField DataField="amount" HeaderText="Amount" SortExpression="amount" />
                                        <asp:BoundField DataField="NI" HeaderText="MOde Of Transfer (N/I)" SortExpression="NI" />
                                        <asp:BoundField DataField="month" HeaderText="Month" SortExpression="month" />
                                        <asp:BoundField DataField="year" HeaderText="Year" SortExpression="year" />
                                        <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                        <asp:BoundField DataField="uploaded_date" HeaderText="Uploaded Date" SortExpression="uploaded_date" />
                                        <asp:TemplateField HeaderText="DOWNLOAD">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_bank_download" runat="server" Width="100%" CausesValidation="false" Text="DOWNLOAD" Style="color: white" OnCommand="lnk_bank_download_Command" CommandArgument='<%# Eval("uploaded_file")%>' CssClass="btn btn-primary"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="payment_status" HeaderText="Status" SortExpression="payment_status" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                        <%--Start gv_bank_process --%>
                    </div>
                    <%--END Manual Payment Process TAB  --%>


                    <div class="row">
                        <div class="col-sm-9 col-xs-12"></div>
                        <div class="col-sm-3 col-xs-12" style="margin-top: -350px;">

                            <br />

                            <asp:Panel ID="pending_finance_panel" runat="server"><a data-toggle="modal" href="#pend_attendance"><font color="red"><b><%=pending_attendance%></b></font>Final Bill Not Approve</a></asp:Panel>
                            <asp:Panel ID="approval_finance_panel" runat="server"><a data-toggle="modal" href="#approve_attendance_finance"><font color="red"><b><%=appro_attendannce_finanace%></b></font>Final Bill Approved</a></asp:Panel>
                             <asp:Panel ID="approval_by_finance_panel" runat="server"><a data-toggle="modal" href="#approve_finace"><font color="red"><b><%=finance_approve%></b></font>Approve By Finance</a></asp:Panel>
                             <asp:Panel ID="not_approval_by_finance_panel" runat="server"><a data-toggle="modal" href="#not_approve_finance"><font color="red"><b><%=finance_not_approve%></b></font>Not Approve By Finance</a></asp:Panel>
                             <asp:Panel ID="payment_approve_panel" runat="server"><a data-toggle="modal" href="#payment_approve"><font color="red"><b><%=payment_approve%></b></font>This Branches Payment Approve</a></asp:Panel>
                          
                        </div>
                    </div>

                </div>
                <br />
                <asp:Panel ID="Panel1" runat="server" CssClass="grid-view" ScrollBars="Auto" Visible="false">

                    <asp:GridView ID="gv_fullmonthot" runat="server" ForeColor="#333333" class="table" GridLines="Both">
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

                    </asp:GridView>

                </asp:Panel>
            </div>
        </div>
        <div class="modal fade" id="approve_attendance_finance" role="dialog" data-dismiss="modal">

            <div class="modal-dialog" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%);">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4>Branches  Approve By Finance</h4>
                    </div>

                    <div class="modal-body">
                        <asp:Panel runat="server" CssClass="grid-view">
                            <asp:GridView ID="gv_appr_att_finance" class="table" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false">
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
        <div class="modal fade" id="payment_approve" role="dialog" data-dismiss="modal">

            <div class="modal-dialog" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%);">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4>This Branch Payment Approve</h4>
                    </div>

                    <div class="modal-body">
                        <asp:Panel ID="Panel2" runat="server" CssClass="grid-view">
                            <asp:GridView ID="gv_payment_approve" class="table" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false">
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

        <div class="modal fade" id="pend_attendance" role="dialog" data-dismiss="modal">

            <div class="modal-dialog" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%);">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4>Branches Final Bill Not Approve</h4>
                    </div>

                    <div class="modal-body">
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView ID="gv_pend_att_finance" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                    <Columns>
                                        <asp:BoundField DataField="CUNIT" HeaderText="Branches" SortExpression="CUNIT" />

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


        <%--// 07-05-2020 komal--%>

         <div class="modal fade" id="approve_finace" role="dialog" data-dismiss="modal">

            <div class="modal-dialog" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%);">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4>This Record Approve By Finance</h4>
                    </div>

                    <div class="modal-body">
                        <asp:Panel ID="Panel3" runat="server" CssClass="grid-view">
                            <asp:GridView ID="gv_approve_finance" class="table" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false">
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


        <%--// 07-05-2020 komal--%>
        <div class="modal fade" id="not_approve_finance" role="dialog" data-dismiss="modal">

            <div class="modal-dialog" style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%);">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4>This Record Not Approve By Finance</h4>
                    </div>

                    <div class="modal-body">
                        <asp:Panel ID="Panel4" runat="server" CssClass="grid-view">
                            <asp:GridView ID="gv_not_approve_finance" class="table" runat="server" OnRowDataBound="gridService_RowDataBound" AutoGenerateColumns="false" ShowFooter="false">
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

        <%--// end 07-05-2020 komal--%>
    </div>
</asp:Content>
