<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="VIN_Zone_Login.aspx.cs" Inherits="VIN_Zone_Login" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>VIN ZONE Login</title>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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



  
    <style>
        .circle {
            width: 40px;
            height: 40px;
            border-radius: 50px;
            background-color: #45619D;
            margin-top: 5px;
            cursor: pointer;
        }

        .img_circle {
            width: 40px;
            height: 40px;
            border-radius: 50px;
            cursor: pointer;
        }

        #notification_li {
            position: relative;
        }

        #notificationContainer {
            background-color: #fff;
            border: 1px solid rgba(100, 100, 100, .4);
            -webkit-box-shadow: 0 3px 8px rgba(0, 0, 0, .25);
            overflow: visible;
            position: absolute;
            top: 30px;
            z-index: 1100;
            margin-left: -170px;
            width: 400px;
            display: none;
        }


        #notificationTitle {
            font-weight: bold;
            padding: 8px;
            font-size: 13px;
            background-color: #ffffff;
            position: fixed;
            z-index: 1000;
            width: 384px;
            border-bottom: 1px solid #dddddd;
        }

        #notificationsBody {
            padding: 33px 0px 0px 0px !important;
            min-height: 300px;
        }

        #notificationFooter {
            background-color: #e9eaed;
            text-align: center;
            font-weight: bold;
            padding: 8px;
            font-size: 12px;
            border-top: 1px solid #dddddd;
        }
        /*notification count*/
        #notification_count {
            padding: 3px 7px 3px 7px;
            background: #cc0000;
            color: #ffffff;
            font-weight: bold;
            border-radius: 9px;
            -moz-border-radius: 9px;
            -webkit-border-radius: 9px;
            position: absolute;
            margin-top: -4px;
            font-size: 11px;
        }

        body {
            font-family: Verdana;
            font-size: 10px;
        }

        .row {
            margin-right: -15px;
            margin-left: 15px;
        }

        .grid-view {
            height: auto;
            max-height: 450px;
            width: auto;
            overflow-y: auto;
            overflow-x: hidden;
        }

        .nav > li > a:focus, .nav > li > a:hover {
            text-decoration: none;
            background-color: #3c74a4;
            color: white;
        }

        .blinking{
            
    animation:blinkingText 2.5s infinite;
}
@keyframes blinkingText{
    0%{     color: /*#000;*/ #1a75ff;   }
    49%{    color: /*#000;*/ #1a75ff; }
    60%{    color: transparent; }
    99%{    color:transparent;  }
    100%{   color: /*#000;*/ #1a75ff;   }
}

    </style>
     <script type="text/javascript">


         $(function () {
             $("#dialog").dialog({

                 autoOpen: false,
                 modal: true,
                 height: 500,
                 width: 500,
                 title: "Zoomed Image",
                 buttons: [{ text: "Close", click: function () { $(this).dialog("close") } }],
             });
             $("[id*=Camera_Image1]").click(function () {
                 $('#dialog').html('');
                 $('#dialog').append($(this).clone().width(470).height(400));
                 $('#dialog').dialog('open');
                 //height:200;
                 //width: 200;
             });
             $("[id*=Camera_Image3]").click(function () {
                 $('#dialog').html('');
                 $('#dialog').append($(this).clone().width(470).height(400));
                 $('#dialog').dialog('open');
                 //height:200;
                 //width: 200;
             });
             $("[id*=Camera_Image2]").click(function () {
                 $('#dialog').html('');
                 $('#dialog').append($(this).clone().width(470).height(400));
                 $('#dialog').dialog('open');
                 //height:200;
                 //width: 200;
             });


             $("[id*=image_path_prospect]").click(function () {
                 $('#dialog').html('');
                 $('#dialog').append($(this).clone().width(470).height(400));
                 $('#dialog').dialog('open');
                 //height:200;
                 //width: 200;
             });
         });



         $(document).ready(function () {


             $(".date-picker1").datepicker({
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'dd/mm/yy',
                 onSelect: function (selected) {
                     $(".date-picker2").datepicker("option", "minDate", selected)
                 }
             });

             $(".date-picker2").datepicker({
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'dd/mm/yy',
                 minDate: 0,
                 onSelect: function (selected) {
                     $(".date-picker1").datepicker("option", "maxDate", selected)
                 }
             });

             $(".date-picker1").attr("readonly", "true");
             $(".date-picker2").attr("readonly", "true");

             $('.date-picker').datepicker({
                 beforeShow: function (input, inst) {
                     setTimeout(function () {
                         inst.dpDiv.css({
                             top: $(".date-picker").offset().top + 30,
                             left: $(".date-picker").offset().left,
                         });
                     }, 0);
                 },
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'mm/yy',
                 onClose: function (dateText, inst) {
                     $(this).datepicker('setDate', new Date(inst.selectedYear, inst.selectedMonth, 1));
                 }
             }).focus(function () {
                 $(".ui-datepicker-calendar").hide();

             });
             $(".date-picker").attr("readonly", "true");


             var table = $('#<%=gv_attendance.ClientID%>').DataTable({
                 "responsive": true,
                 "sPaginationType": "full_numbers",
                 scrollY: "310px",
                 scrollX: true,
                 scrollCollapse: true,
                 paging: false,
                 fixedColumns: {
                     leftColumns: 2,

                 }


             });

             table.buttons().container()
               .appendTo('#<%=gv_attendance.ClientID%>_wrapper .col-sm-6:eq(0)');


             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=grd_current_location.ClientID%>').DataTable({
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

                    ]

                });

                table.buttons().container()
                   .appendTo('#<%=grd_current_location.ClientID%>_wrapper .col-sm-6:eq(0)');
         });




         function pageLoad() {





             // chaitali 

             // android attendance 
          


             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=GradeGridView.ClientID%>').DataTable({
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

                  ]

              });

              table.buttons().container()
                 .appendTo('#<%=GradeGridView.ClientID%>_wrapper .col-sm-6:eq(0)');


             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=gv_attendances_excel.ClientID%>').DataTable({
                   "responsive": true,
                   "sPaginationType": "full_numbers",
                   lengthMenu: [
                         [10, 25, 50, 100, -1],
                         ['10', '25', '50', '100', 'Show all']
                   ],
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

                   ]

               });

               table.buttons().container()
                  .appendTo('#<%=gv_attendances_excel.ClientID%>_wrapper .col-sm-6:eq(0)');


             //// vin tracking

             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=gv_visit_report.ClientID%>').DataTable({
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

                 ]

             });

             table.buttons().container()
                .appendTo('#<%=gv_visit_report.ClientID%>_wrapper .col-sm-6:eq(0)');



       



             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=gv_bussiness_report.ClientID%>').DataTable({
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

                  ]

              });

              table.buttons().container()
                 .appendTo('#<%=gv_bussiness_report.ClientID%>_wrapper .col-sm-6:eq(0)');


             // document collection report
             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=gv_document_collection.ClientID%>').DataTable({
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

                 ]

             });

             table.buttons().container()
                .appendTo('#<%=gv_document_collection.ClientID%>_wrapper .col-sm-6:eq(0)');


             // prospect meet report
             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=gv_prospect_meet.ClientID%>').DataTable({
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

                 ]

             });

             table.buttons().container()
                .appendTo('#<%=gv_prospect_meet.ClientID%>_wrapper .col-sm-6:eq(0)');

             // prospect meet report
             $.fn.dataTable.ext.errMode = 'none';

             var table = $('#<%=gv_license_creation.ClientID%>').DataTable({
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

                 ]

             });

             table.buttons().container()
                .appendTo('#<%=gv_license_creation.ClientID%>_wrapper .col-sm-6:eq(0)');


          


             ///// end vin code
           
             

             //$("#dialog").dialog({

             //    autoOpen: false,
             //    modal: true,
             //    height: 500,
             //    width: 500,
             //    title: "Zoomed Image",
             //    buttons: [{ text: "Close", click: function () { $(this).dialog("close") } }],
             //});

             //$("[id*=image_path_prospect]").click(function () {
             //    $('#dialog').html('');
             //    $('#dialog').append($(this).clone().width(470).height(400));
             //    $('#dialog').dialog('open');
             //    //height:200;
             //    //width: 200;
             //});

             //$("[id*=intime_imgpath]").click(function () {
             //    $('#dialog').html('');
             //    $('#dialog').append($(this).clone().width(470).height(397));
             //    $('#dialog').dialog('open');
             //    //height:200;
             //    //width: 200;
             //});
             //$("[id*=outtime_imgpath]").click(function () {
             //    $('#dialog').html('');
             //    $('#dialog').append($(this).clone().width(470).height(397));
             //    $('#dialog').dialog('open');
             //    //height:200;
             //    //width: 200;
             //});
             //$("[id*=Camera_Image1]").click(function () {
             //    $('#dialog').html('');
             //    $('#dialog').append($(this).clone().width(470).height(397));
             //    $('#dialog').dialog('open');
             //    //height:200;
             //    //width: 200;
             //});
             //$("[id*=Camera_Image2]").click(function () {
             //    $('#dialog').html('');
             //    $('#dialog').append($(this).clone().width(470).height(397));
             //    $('#dialog').dialog('open');
             //    //height:200;
             //    //width: 200;
             //});
             //$("[id*=image_name]").click(function () {
             //    $('#dialog').html('');
             //    $('#dialog').append($(this).clone().width(470).height(397));
             //    $('#dialog').dialog('open');
             //    //height:200;
             //    //width: 200;
             //});

            

             function create() {
                 var s = "";

                 s += '<input type="text" name="Fname">'; //Create one textbox as HTML

                 document.getElementById("screens").innerHTML = s;
             }


             window.onfocus = function () {
                 $.unblockUI();

             }

             // VIN Trackin Vlidations 19-05-2021
             function vin_validations() {
                 var ddl_vin_type = document.getElementById('<%=ddl_vin_type.ClientID %>');
                 var Selected_ddl_vin_type = ddl_vin_type.options[ddl_vin_type.selectedIndex].text;


                 if (Selected_ddl_vin_type == "Select") {
                     alert("Please Select VIN Type");
                     ddl_vin_type.focus();
                     return false;
                 }

                 return true;

             }


             // VIN Trackin Vlidations 19-05-2021 end 


             // android log validation 19-05-2021 

            

             // android log validation 19-05-2021 end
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
        
       
        window.onfocus = function () {
            $.unblockUI();
        }

    }
      </script>
     <script>
         function show_val() {
             var ddl_state_attendance = document.getElementById('<%=ddl_state_attendance.ClientID %>');
             var Selected_ddl_state_attendance = ddl_state_attendance.options[ddl_state_attendance.selectedIndex].text;


             if (Selected_ddl_state_attendance == "Select") {
                 alert("Please Select State");
                 ddl_state_attendance.focus();
                 return false;
             }

             var ddlunitselect = document.getElementById('<%= ddl_branch_attendance.ClientID %>');
                 var select_ddlunitselect = ddlunitselect.options[ddlunitselect.selectedIndex].text;


                 if (select_ddlunitselect == "Select") {
                     alert("Please Select Branch Name");
                     ddl_branch_attendance.focus();
                     return false;
                 }

                 var txt_satrtdate = document.getElementById('<%=txt_satrtdate.ClientID %>');
             if (txt_satrtdate.value == "") {
                 alert("Please Select From Date");
                 txt_satrtdate.focus();
                 return false;
             }


             var txt_enddate = document.getElementById('<%=txt_enddate.ClientID %>');
            if (txt_enddate.value == "") {
                alert("Please Select End Date");
                txt_enddate.focus();
                return false;
            }

            return true;

         }


         function Req_validation() {
             var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
             var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;


             if (Selected_ddl_client == "Select") {
                  alert("Please Select Client");
                  ddl_client.focus();
                  return false;
             }

             var ddl_state_approval = document.getElementById('<%=ddl_state_approval.ClientID %>');
             var Selected_ddl_state_approval = ddl_state_approval.options[ddl_state_approval.selectedIndex].text;


             if (Selected_ddl_state_approval == "Select") {
                 alert("Please Select State");
                 ddl_state_approval.focus();
                 return false;
             }



             var ddl_unitcode = document.getElementById('<%= ddl_unitcode.ClientID %>');
             var select_ddl_unitcode = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;


             if (select_ddl_unitcode == "Select") {
                 alert("Please Select Branch Name");
                 ddl_unitcode.focus();
                 return false;
             }

           

             return true;

         }


         // VIN Trackin Vlidations 19-05-2021
         function vin_validations() {

             var ddlunitselect = document.getElementById('<%=ddlunitselect.ClientID %>');
             var Selected_ddlunitselect = ddlunitselect.options[ddlunitselect.selectedIndex].text;


             if (Selected_ddlunitselect == "Select") {
                 alert("Please Select Branch Name");
                 ddlunitselect.focus();
                 return false;
             }


             var ddl_vin_type = document.getElementById('<%=ddl_vin_type.ClientID %>');
                 var Selected_ddl_vin_type = ddl_vin_type.options[ddl_vin_type.selectedIndex].text;


                 if (Selected_ddl_vin_type == "Select") {
                     alert("Please Select VIN Type");
                     ddl_vin_type.focus();
                     return false;
                 }


                 

                 return true;

             }


         function joining_validations() {

             var ddlunitselect = document.getElementById('<%=ddlunitselect.ClientID %>');
             var Selected_ddlunitselect = ddlunitselect.options[ddlunitselect.selectedIndex].text;


             if (Selected_ddlunitselect == "Select") {
                 alert("Please Select Branch Name");
                 ddlunitselect.focus();
                 return false;
             }


             return true;

         }



             // VIN Trackin Vlidations 19-05-2021 end 





         $(function () {
             $('body').on('keyup', '.maskedExt', function () {
                 var num = $(this).attr("maskedFormat").toString().split(',');
                 var regex = new RegExp("^\\d{0," + num[0] + "}(\\.\\d{0," + num[1] + "})?$");
                 if (!regex.test(this.value)) {
                     this.value = this.value.substring(0, this.value.length - 1);
                 }
             });
         });
         $(document).ready(function () {
             var st = $(this).find("input[id*='hidtab']").val();
             if (st == null)
                 st = 0;
             $('[id$=tabs]').tabs({ selected: st });
         });
         

    </script>
    

      <script type="text/javascript">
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
             filter: alpha(opacity=90);
             opacity: 0.8;
         }

         /*.Popup
        {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 5px;
            padding-left: 5px;
            padding-right: 5px;
            z-index: 101;
        }*/

         .text-red {
             color: #f00;
         }

         li {
             font-size: 11px;
         }

         .table {
             font-size: 11px;
         }

         .grid {
             overflow-x: hidden;
             overflow-y: auto;
             height: auto;
             max-height: 300px;
         }

         .nav > li > a:focus, .nav > li > a:hover {
             text-decoration: none;
             background-color: #3c74a4;
         }

         .firma-ara {
             padding-bottom: 100px;
             padding-top: 100px;
         }

         .form-arka-plan {
             background-image: url("https://cdn.filepicker.io/api/file/1WxRtkAQG5h70aoPQdGA/convert?format=jpeg&quality=50");
             background-position: center;
             background-repeat: no-repeat;
             background-size: cover;
         }

         .acik-renk-form {
             background: rgba(255, 255, 255, 0.58);
         }

         .siyah-cerceve {
             -webkit-text-fill-color: white;
             -webkit-text-stroke-width: 1px;
             -webkit-text-stroke-color: black;
         }
         /* Pen Title */
         .pen-title {
             padding: 20px 0;
             text-align: center;
             letter-spacing: 2px;
         }

             .pen-title h1 {
                 margin: 0 0 20px;
                 font-size: 40px;
                 font-weight: 300;
             }

             .pen-title span {
                 font-size: 12px;
             }

                 .pen-title span .fa {
                     color: #ed2553;
                 }

                 .pen-title span a {
                     color: #ed2553;
                     font-weight: 600;
                     text-decoration: none;
                 }

         /* Rerun */
         .rerun {
             margin: 0 0 30px;
             text-align: center;
         }

             .rerun a {
                 cursor: pointer;
                 display: inline-block;
                 background: #ed2553;
                 border-radius: 3px;
                 box-shadow: 0 1px 3px rgba(0, 0, 0, 0.12), 0 1px 2px rgba(0, 0, 0, 0.24);
                 padding: 10px 20px;
                 color: #ffffff;
                 text-decoration: none;
                 -webkit-transition: 0.3s ease;
                 transition: 0.3s ease;
             }

                 .rerun a:hover {
                     box-shadow: 0 3px 6px rgba(0, 0, 0, 0.16), 0 3px 6px rgba(0, 0, 0, 0.23);
                 }

         /* Scroll To Bottom */
         #codepen, #portfolio {
             position: fixed;
             bottom: 30px;
             right: 30px;
             background: #ec2652;
             width: 56px;
             height: 56px;
             border-radius: 100%;
             box-shadow: 0 1px 3px rgba(0, 0, 0, 0.12), 0 1px 2px rgba(0, 0, 0, 0.24);
             -webkit-transition: 0.3s ease;
             transition: 0.3s ease;
             color: #ffffff;
             text-align: center;
         }

             #codepen i, #portfolio i {
                 line-height: 56px;
             }

             #codepen:hover, #portfolio:hover {
                 box-shadow: 0 10px 20px rgba(0, 0, 0, 0.19), 0 6px 6px rgba(0, 0, 0, 0.23);
             }

         /* CodePen */
         #portfolio {
             bottom: 96px;
             right: 36px;
             background: #ec2652;
             width: 44px;
             height: 44px;
             -webkit-animation: buttonFadeInUp 1s ease;
             animation: buttonFadeInUp 1s ease;
         }

             #portfolio i {
                 line-height: 44px;
             }

         /* Container */
         /*.container {
  position: relative;
  max-width: 460px;
  width: 100%;
  margin: 0 auto 100px;
}*/
         .container.active .card:first-child {
             background: #f2f2f2;
             margin: 0 15px;
         }

         .container.active .card:nth-child(2) {
             background: #fafafa;
             margin: 0 10px;
         }

         .container.active .card.alt {
             top: 20px;
             right: 0;
             width: 100%;
             min-width: 100%;
             height: auto;
             border-radius: 5px;
             padding: 60px 0 40px;
             overflow: hidden;
         }

             .container.active .card.alt .toggle {
                 position: absolute;
                 top: 40px;
                 right: -70px;
                 box-shadow: none;
                 -webkit-transform: scale(14);
                 transform: scale(15);
                 -webkit-transition: -webkit-transform .5s ease;
                 transition: -webkit-transform .5s ease;
                 transition: transform .5s ease;
                 transition: transform .5s ease, -webkit-transform .5s ease;
             }

                 .container.active .card.alt .toggle:before {
                     content: '';
                 }

             .container.active .card.alt .title,
             .container.active .card.alt .input-container,
             .container.active .card.alt .button-container {
                 left: 0;
                 opacity: 1;
                 visibility: visible;
                 -webkit-transition: .3s ease;
                 transition: .3s ease;
             }

             .container.active .card.alt .title {
                 -webkit-transition-delay: .3s;
                 transition-delay: .3s;
             }

             .container.active .card.alt .input-container {
                 -webkit-transition-delay: .4s;
                 transition-delay: .4s;
             }

                 .container.active .card.alt .input-container:nth-child(2) {
                     -webkit-transition-delay: .5s;
                     transition-delay: .5s;
                 }

                 .container.active .card.alt .input-container:nth-child(3) {
                     -webkit-transition-delay: .6s;
                     transition-delay: .6s;
                 }

             .container.active .card.alt .button-container {
                 -webkit-transition-delay: .7s;
                 transition-delay: .7s;
             }

         /* Card */
         .card {
             /*position: fixed;*/
             background: #ffffff;
             /*border-radius: 5px;*/
             padding: 45px 0px 20px 0px;
             /*box-sizing: border-box;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.12), 0 1px 2px rgba(0, 0, 0, 0.24);*/
             /*-webkit-transition: .3s ease;
  transition: .3s ease;*/
             /*margin-top:-140px;*/
             /* Title */
             /* Inputs */
             /* Button */
             /* Footer */
             /* Alt Card */
         }

             .card:first-child {
                 background: #fff;
                 border-radius: 5px 5px 0 0;
                 padding: 0;
             }

             .card .title {
                 position: relative;
                 z-index: 1;
                 border-left: 5px solid #ec2652;
                 margin: 0 0 35px;
                 padding: 10px 0 10px 50px;
                 color: #ec2652;
                 font-size: 32px;
                 font-weight: 600;
                 text-transform: uppercase;
             }

             .card .input-container {
                 position: relative;
                 margin: 0 0px 40px;
             }

                 .card .input-container input {
                     outline: none;
                     z-index: 0;
                     position: relative;
                     background: none;
                     height: 54px;
                     border: 0;
                     /*color: #0e0d0d;*/
                     font-size: 11px;
                     font-weight: 400;
                     margin-bottom: -25px;
                 }

                     .card .input-container input:focus ~ label {
                         color: #9d9d9d;
                         -webkit-transform: translate(-12%, -50%) scale(0.75);
                         transform: translate(-12%, -50%) scale(0.75);
                     }

                     .card .input-container input:focus ~ .bar:before, .card .input-container input:focus ~ .bar:after {
                         width: 50%;
                     }

                 .card .input-container label {
                     position: absolute;
                     top: -8px;
                     left: 0;
                     color: black;
                     font-size: 11px;
                     /*font-weight: normal;*/
                     line-height: 25px;
                     -webkit-transition: 0.2s ease;
                     transition: 0.2s ease;
                 }

                 .card .input-container .bar {
                     position: absolute;
                     left: 0;
                     bottom: 0;
                     background: #757575;
                     width: 100%;
                     height: 1px;
                 }

                     .card .input-container .bar:before, .card .input-container .bar:after {
                         content: '';
                         position: absolute;
                         background: #ec2652;
                         width: 0;
                         height: 2px;
                         -webkit-transition: .2s ease;
                         transition: .2s ease;
                     }

                     .card .input-container .bar:before {
                         left: 50%;
                     }

                     .card .input-container .bar:after {
                         right: 50%;
                     }

             .card .button-container {
                 margin: 0 60px;
                 text-align: center;
             }
         /*.card .button-container button {
  outline: 0;
  cursor: pointer;
  position: relative;
  display: inline-block;
  background: 0;
  width: 240px;
  border: 2px solid #e3e3e3;
  padding: 20px 0;
  font-size: 24px;
  font-weight: 600;
  line-height: 1;
  text-transform: uppercase;
  overflow: hidden;
  -webkit-transition: .3s ease;
  transition: .3s ease;
}
.card .button-container button span {
  position: relative;
  z-index: 1;
  color: #ddd;
  -webkit-transition: .3s ease;
  transition: .3s ease;
}*/
         /*.card .button-container button:before {
  content: '';
  position: absolute;
  top: 50%;
  left: 50%;
  display: block;
  background: #ec2652;
  width: 30px;
  height: 30px;
  border-radius: 100%;
  margin: -15px 0 0 -15px;
  opacity: 0;
  -webkit-transition: .3s ease;
  transition: .3s ease;
}*/
         /*.card .button-container button:hover, .card .button-container button:active, .card .button-container button:focus {
  border-color: #ec2652;
}
.card .button-container button:hover span, .card .button-container button:active span, .card .button-container button:focus span {
  color: #ec2652;
}
.card .button-container button:active span, .card .button-container button:focus span {
  color: #ffffff;
}
.card .button-container button:active:before, .card .button-container button:focus:before {
  opacity: 1;
  -webkit-transform: scale(10);
  transform: scale(10);
}*/
         /*.card .footer {
  margin: 40px 0 0;
  color: #d3d3d3;
  font-size: 24px;
  font-weight: 300;
  text-align: center;
}
.card .footer a {
  color: inherit;
  text-decoration: none;
  -webkit-transition: .3s ease;
  transition: .3s ease;
}
.card .footer a:hover {
  color: #bababa;
}*/
         /* Keyframes */
         @-webkit-keyframes buttonFadeInUp {
             0% {
                 bottom: 30px;
                 opacity: 0;
             }
         }

         @keyframes buttonFadeInUp {
             0% {
                 bottom: 30px;
                 opacity: 0;
             }
         }
     </style>
    </asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
      <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="container-fluid">
           <br />
                <asp:Panel ID="Panel_heading" runat="server" class="panel panel-primary">
          
               <div class="panel-heading">
                <div class="row">



                    <div class="col-lg-11 col-md-11 col-sm-11 col-xs-12">
                        <div style="color: #fff; font-size: large;" class="text-center text-uppercase"><b>VIN ZONE DESK</b> </div>
                    </div>
                    <div class="col-lg-1 col-md-1 col-sm-1 col-xs-12 text-right">
                        <asp:LinkButton ID="panImgLnkBtn" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                  
                    
                        
                            <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">
                           <asp:Button ID="Button10" runat="server" OnClick="LinkButton1_Click" class="btn btn-primary" Text="LogOut" style="font-weight:bold;margin-right: 30px;" />
                            </asp:LinkButton>
                          </div>
                    </div>
                </div>
               
                 <div class="panel-body" style="padding:10px;">
                     <div class="container-fluid">
                       <asp:Panel ID="Panel15" runat="server" CssClass="panel panel-primary" Style="border-color: gray; background: #fff">
                       <div class="card" style=" border-radius: 10px;">
                           <br />
                                      <div class="row">
                        <br />
                         <div class="col-md-2 col-xs-12"></div>
                            <div class="col-md-2 col-xs-12">
                             <span style="font-weight:bold">Zone Name :</span><br /><br />
                            <asp:DropDownList ID="ddl_zone" runat="server" class="form-control" OnSelectedIndexChanged="ddl_zone_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                            </div>
                        <div class="col-sm-2 col-xs-12">
                             <span style="font-weight:bold">Region Name :</span><br /><br />
                            <asp:DropDownList ID="ddl_region" runat="server" class="form-control" OnSelectedIndexChanged="ddl_region_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-2 col-xs-12"margin-top: 7px;">
                            <span style="font-weight:bold"> Branch Name :</span><br /><br />
                            <asp:DropDownList ID="ddlunitselect" runat="server" class="form-control" OnSelectedIndexChanged="ddlunitselect_SelectedIndexChanged"  AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                       <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>

                               
                            </ContentTemplate>
                        </asp:UpdatePanel>--%>
                          </div>
                   
                            <br />
                            <br />
                           <br />
                    <div class="row" style="display:none" > 
                      <%--  <asp:UpdatePanel ID="UpdatePanel2" runat="server" style="display:none" >--%>
                            <%--<ContentTemplate>--%>
                                  <div class="col-sm-2 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12" visible ="true">
                                     <label for="state">State :</label><br />
                                     <asp:Label ID="ddl_state" runat="server" CssClass="form-control"></asp:Label>
                                      </div>
                                    <%-- <span style="font-weight:bold">City :</span>--%><%--<span class="text-red"> *</span>--%>
                                    <%--<asp:DropDownList ID="txtunitcity" runat="server" class="form-control text_box" Width="100%"></asp:DropDownList>--%>
                                      <%--<asp:Label ID="txtunitcity" runat="server" ></asp:Label>--%>
                                 <%--<asp:TextBox ID="txtunitcity" runat="server"  Width="100%" class="form-control text_box" ></asp:TextBox>--%>
                                
                                   <%-- <div class="input-container">
                <asp:TextBox ID="ddl_state" runat="server" type="text" required="required"  ></asp:TextBox>
                <label for="State">State :</label>
                <%--   <div class="bar"></div>--%>
                          
                                     <%--span style="font-weight:bold">State :</span>
                                    <%--<span class="text-red"> *</span>--%>
                                   <%-- <asp:DropDownList ID="ddl_state" runat="server" Width="100%"
                                         class="form-control text_box">
                                    </asp:DropDownList>--%>
                                   <%-- <br />
                                    <br />
                                    <asp:Label ID="ddl_state" runat="server" ></asp:Label>--%>
                                   <%-- <asp:TextBox ID="ddl_state" runat="server"  Width="100%" class="form-control text_box" ></asp:TextBox>--%>
                                 <div class="col-sm-2 col-xs-12" visible ="false">
                                      <label for="City:">City :</label>
                                    <asp:Label ID="txtunitcity" runat="server" CssClass="form-control"></asp:Label>
                                      </div>
                                  <div class="col-sm-1 col-xs-12" style="width:auto;" visible ="false">
                                        <label >Location(Place/City) :</label>
                                      <asp:Label ID="txtunitaddress1" runat="server" CssClass="form-control"></asp:Label>
                                      </div>
                                     <%-- <div class="input-container">
                <asp:TextBox ID="txtunitcity" runat="server" type="text" required="required"  ></asp:TextBox>
               </div>--%>
                  <%-- <div class="bar"></div>--%>
                
                                        
                                  <%-- <div class="col-sm-1 col-xs-12" style="width:auto;">
                                       <div class="input-container">
                <asp:TextBox ID="txtunitaddress1" runat="server" type="text" required="required" ></asp:TextBox>
                <label >Location(Place/City):</label>--%>
                   <%--<div class="bar"></div>--%>
              <%--  </div>
                                  </div>--%>
                                  <%-- <span style="font-weight:bold">  Location(Place/City) :</span>--%><%--<span class="text-red"> *</span>--%>
                                      <%-- <asp:TextBox ID="txtunitaddress1" runat="server" class="form-control text_box "></asp:TextBox>--%>
                                <div class="col-sm-2 col-xs-12" visible ="false">
                                    <label >Address(Street/Road/Lane):</label>
                                      <asp:Label ID="txtunitaddress2" runat="server" style="height:65px;width: 250px;" CssClass="form-control" TextMode="MultiLine"  ></asp:Label>
                                    </div>

                              
                                <div class="col-sm-2 col-xs-12" style="display:none">
                                     <span style="font-weight:bold">Zone :</span>
                        <asp:DropDownList ID="txt_zone1" runat="server" Width="100%"
                            DataValueField="ZONE" class="form-control text_box">
                            <asp:ListItem Value="0" Text="Select">Select</asp:ListItem>
                            <asp:ListItem Value="1" Text="East">East</asp:ListItem>
                            <asp:ListItem Value="2" Text="West">West</asp:ListItem>
                            <asp:ListItem Value="3" Text="North">North</asp:ListItem>
                            <asp:ListItem Value="4" Text="South">South</asp:ListItem>
                        </asp:DropDownList>

                                </div>
                                <div class="col-sm-2 col-xs-12" style="display:none">
                                     <span style="font-weight:bold">Region Name :</span>
                        <asp:DropDownList ID="txt_zone" runat="server" Width="100%" class="form-control text_box">
                            <asp:ListItem>Select</asp:ListItem>
                        </asp:DropDownList>
                                </div>
                           <%-- </ContentTemplate>
                        </asp:UpdatePanel>--%>

                    </div>
                        <br />
                           <br />
                                  </div>
                           </asp:Panel>
                <%--</asp:Panel>--%>
                  </div>
                    <br />
                    <br />
                

                
                     
                      <div class="container-fluid"> 
                     <div id="tabs" style="background: white;" runat="server">
                      
                    <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                  
                      <ul class="nav nav-tabs" style="border: none; background-color: white">
                            <li id="Li9"><a href="#menu14"><b>Android Attendance</b></a></li>
                          <li id="Li15"><a data-toggle="tab" href="#menu9"><b>Attendance Approval</b></a></li>
                           <li id="Li2" runat="server"><a href="#menu15"><b>VIN Tracking</b></a></li>
                            <li id="tab_documents" style="display:none;"><a  href="#menu5"><b>Employee KYC</b></a></li>
                          <li id="Li1"><a  href="#menu6"><b>Joining Summary</b></a></li>
                        </ul>



                         
                           <%-- // joining summary 25-05-2021 start--%>

                         <div id="menu6"  style="color:black">

                               <div class="row">
                                    
                                <div class="col-sm-2 col-xs-12">
                                    <b>Click On Show Open Link :</b>
                                        <asp:Button ID="btn_joining_summary" runat="server" Text="Show"  CssClass="btn btn-primary" OnClick="btn_joining_summary_Click" OnClientClick="return joining_validations(); "  /> 
                                     
                                    </div>
                                   </div>

                             <asp:Panel ID="Panel_joining" runat="server" > <%--Style="overflow-x: auto;"--%>

                              <div class="row" >

                                         <div style="max-height: 500px; overflow-y: auto; width: 100%; margin-left: 30em">

                            <asp:Panel ID="panel_link" runat="server">



                                <div class="col-sm-3 col-sm-12">
                                    <table class="table table-striped" border="1" style="border-color: #c7c5c5">


                                        <tr style="background-color: #bfbcbc; font-size: 12px; font-weight: bold;">

                                            <th style="text-align: center">Count</th>
                                            <th style="text-align: center">Notification</th>

                                        </tr>

                                         <tr>

                                            <asp:Panel ID="panel_4" runat="server">
                                                <td class="nt_style"><%=joinined_emp %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#joining_emp_summary"><b>Joinined Employee </b></a></td>

                                            </asp:Panel>



                                            <%--  <th><a data-toggle="modal" href="#offer_letter_accepted_id"><font color="red"><b><%= offer_letter_accepted %></b></font>Offer Letter Accepted  </a></th>--%>
                                        </tr>

                                          <tr>
                                            <asp:Panel ID="panel_deployment" runat="server">
                                                <td class="nt_style"><%=id_dispatch %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#id_dispatch_summary"><b>ID Card Dispatch</b></a></td>

                                            </asp:Panel>

                                            <%-- <th><a data-toggle="modal" href="#link_send_offer"><font color="red"><b><%= link_send %></b></font>Total Link Send </a></th>--%>
                                        </tr>


                                        <tr>

                                            <asp:Panel ID="panel_3" runat="server">
                                                <td class="nt_style"><%=kyc_pending %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#kyc_pending_summary"><b>KYC Pending </b></a></td>

                                            </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_send_id"><font color="red"><b><%= offer_letter_send %></b></font>Offer Letter Send  </a></th>--%>
                                        </tr>


                                       

                                        
                                    </table>
                                </div>



                            </asp:Panel>
                        </div>

                                     <%-- // joining employee start--%>
                                   <div class="modal fade" id="joining_emp_summary" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Joining Employee</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_joining_emp" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="client_wise_state" HeaderText="State Name" SortExpression="client_wise_state" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--// Joining employee code end--%>
                                  



                                 <%-- // id card dispatch code start--%>
                                   <div class="modal fade" id="id_dispatch_summary" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Id Card Dispatch</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_id_dispatch" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="state_dispatch" HeaderText="State Name" SortExpression="state_dispatch" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--// id card dispatch code end--%>


                                    <%-- // kyc pending code start--%>
                                   <div class="modal fade" id="kyc_pending_summary" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">KYC Pending</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_kyc_pending" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="client_wise_state" HeaderText="State Name" SortExpression="client_wise_state" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--// kyc pending code end--%>

                                  
                              </div>
                           
                                 </asp:Panel>
                         </div>

                        <%-- // joining summary 25-05-2021 end--%>






                            <div id="menu5"  style="color:black">
                              <%--  <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                    <ContentTemplate>--%>
                                        <br />
                                        <div class="row">
                                            <div class="col-sm-4 col-xs-12">
                                            </div>
                                            <div class="col-sm-2 col-xs-12">
                                                <br />
                                              <b>  Select Employee :</b><span style="color:red;">*</span>
                                  <asp:DropDownList ID="ddl_employee" runat="server" class="form-control text_box"></asp:DropDownList>
                                            </div>
                                            <div class="col-sm-2 col-xs-12">
                                                <br />
                                                <br />
                                                <asp:Button ID="btn_document_show" runat="server" class="btn btn-primary"
                                                   Text="SHOW DOCUMENTS" OnClientClick="return require_validation();" Style="margin-top: 5px;" OnClick="btn_document_show_Click"/>
                                            </div>
                                        </div>
                                        <br />
                                        <br />
                                        <br />
                                        <div class="row">
                                            <div class="col-sm-1 col-xs-12"></div>
                                            <div class="col-sm-2 col-xs-12" style="margin-top: 35px;">
                                              <b>  Photo(Passport Size) :</b>
                                                <br />
                                                <asp:Label ID="photo" runat="server" Text="Employee Photo Uploaded" ForeColor="#00ff00" Visible="false"></asp:Label>
                                            </div>

                                            <div class="col-sm-3 col-xs-12">
                                                <asp:ImageButton ID="Image4" runat="server" Width="100px" Height="100px" meta:resourcekey="Image13Resource1" ImageUrl="~/Images/placeholder.png" />
                                            </div>
                                             <div class="col-sm-1 col-xs-12"></div>
                                               <div class="col-sm-2 col-xs-12" style="margin-top: 35px;">
                                            <b>    Aadhar Card :</b>
                                                <br />
                                                <asp:Label ID="l_bank_upload" runat="server" Text="Employee AADHAR Card Uploaded" ForeColor="#00ff00" Visible="false"></asp:Label>
                                            </div>
                                            <div class="col-sm-3 col-xs-12">
                                                <asp:ImageButton ID="Image2" runat="server" Width="100px" Height="100px" meta:resourcekey="Image13Resource1"  ImageUrl="~/Images/passbook.jpg" />
                                            </div>
                                        </div>
                                      <br />
                                        <br />
                                    
                                       
                                   
                                        <div class="row">
                                            <div class="col-sm-1 col-xs-12"></div>
                                            <div class="col-sm-2 col-xs-12" style="margin-top: 35px;">
                                             <b>   Police Verification Document :</b>
                                                <br />
                                                <asp:Label ID="l_Police_document" runat="server" Text="Employee Police Verification Document  Uploaded" ForeColor="#00ff00" Visible="false"></asp:Label>
                                            </div>

                                            <div class="col-sm-3 col-xs-12">
                                                <asp:ImageButton ID="Image14" runat="server" Width="100px" Height="100px" meta:resourcekey="Image13Resource1"  ImageUrl="~/Images/certificate.jpg"  />
                                            </div>
                                              <div class="col-sm-1 col-xs-12"></div>
                                             <div class="col-sm-2 col-xs-12" style="margin-top: 35px;">
                                                <b>Address Proof :</b>
                                                <br />
                                                <asp:Label ID="address_proof" runat="server" Text="Employee Address Proof Document  Uploaded" ForeColor="#00ff00" Visible="false"></asp:Label>
                                            </div>

                                            <div class="col-sm-3 col-xs-12">
                                                <asp:ImageButton ID="image15" runat="server" Width="100px" Height="100px" meta:resourcekey="Image13Resource1"  ImageUrl="~/Images/Biodata.png"  />
                                            </div>
                                        </div>
                                        <br />
                                         <div class="row">
                                            <div class="col-sm-4 col-xs-12"></div>
                                           
                                        </div>
                                        <br />
                                       
                                 <%--   </ContentTemplate>
                                </asp:UpdatePanel>--%>
                                <div id="dialog"></div>
                            </div>
                      <%--   // vin tracking code 19-05-2021--%>
                       <%--  VIN Tracking 19-05-2021--%>
                            <div id="menu15" >
                 
                                   <asp:Panel ID="vin_panal" runat="server"  class="grid-view"  > <%--Style="overflow-x: auto;"--%>
                  <div class="row">

                        <div class="col-sm-2 col-xs-12">
                            <b>VIN TYPE :<span class="text-red">*</span></b>
                            <asp:DropDownList ID="ddl_vin_type" runat="server"  CssClass="form-control">
                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                  <asp:ListItem Value="0">Prospect Meet</asp:ListItem>
                                <asp:ListItem Value="3">Document Collection</asp:ListItem>
                                 <asp:ListItem Value="4">License Creation</asp:ListItem>
                                <asp:ListItem Value="1">Bussiness Report</asp:ListItem>
                                
                            </asp:DropDownList>
                        </div>

                      <br />
                        <div class="col-sm-2 col-xs-12">
                                        <asp:Button ID="btn_show_vin" runat="server" Text="Show" class="btn btn-primary" OnClick="btn_show_vin_Click" OnClientClick="return vin_validations(); "  /> 
                                     
                                    </div>

                        </div>
                                         </asp:Panel>


                                  <%-- // gv for agent requirnment--%>
                                 <asp:Panel ID="gv_vin" runat="server" > <%--Style="overflow-x: auto;"--%>

                    <br />

                       <%-- // gv for Prospect meet--%>
                                 <asp:Panel ID="Panel1" runat="server" > <%--Style="overflow-x: auto;"--%>

                    <br />

                    <asp:GridView ID="gv_prospect_meet" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                        OnRowDataBound="gv_prospect_meet_RowDataBound" OnPreRender="gv_prospect_meet_PreRender"
                        AutoGenerateColumns="False" Width="100%">
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#424D7A" Font-Bold="True" ForeColor="White" Width="50" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                       <%-- <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />--%>
                        <SortedAscendingCellStyle BackColor="#E9E7E2" CssClass="a" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" CssClass="b" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" CssClass="c" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" CssClass="d" />

                        <Columns>
                            <asp:TemplateField HeaderText="Policy_code" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CODE" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sr No.">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                             <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />
                            <asp:BoundField DataField="client_code" HeaderText="Client Name" SortExpression="client_code" />
                            <asp:BoundField DataField="unit_code" HeaderText="Unit Name" SortExpression="unit_code" />
                             

                            <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_ame" />
                            <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                            <asp:BoundField DataField="emp_code" HeaderText="emp code" SortExpression="emp_code" />
                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />

                             <asp:BoundField DataField="type_visitor" HeaderText="Type Of Visitor" SortExpression="type_visitor" />
                            <asp:BoundField DataField="visitor_name" HeaderText="Visitor Name" SortExpression="visitor_name" />
                            
                            <asp:BoundField DataField="mobile_no" HeaderText="Mobile NO" SortExpression="mobile_no" />
                            <asp:BoundField DataField="district" HeaderText="District" SortExpression="district" />
                            <asp:BoundField DataField="taluka" HeaderText="Taluka Name" SortExpression="taluka" />
                            <asp:BoundField DataField="village_name" HeaderText="Village Name" SortExpression="village_name" />
                            <asp:BoundField DataField="comment" HeaderText="Comment" SortExpression="comment" />
                             <asp:BoundField DataField="prospect_date" HeaderText="Date" SortExpression="prospect_date" />
                              <asp:BoundField DataField="current_address" HeaderText="Submission Address" SortExpression="current_address" />

                             <asp:TemplateField HeaderText="Image">
                                            <ItemTemplate>
                                                <asp:Image ID="image_path_prospect" runat="server" Height="50" Width="50" />

                                              <%--  <asp:LinkButton ID="lnk_vin" Text="Download" runat="server" ></asp:LinkButton>--%>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>

                            <%-- <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton Text="Edit" ID="lnkView" CssClass="display" runat="server" OnClick="lnkView_Click1"  OnSelectedIndexChanged="gv_emp_requirement_SelectedIndexChanged1"   />

                                </ItemTemplate>
                            </asp:TemplateField>--%>
                        </Columns>

                    </asp:GridView>
                    <%--<hr />--%>


                                </asp:Panel>

                    <%--<hr />--%>


                                </asp:Panel>
                    

                                 <%-- // gv for document collection--%>
                                 <asp:Panel ID="Panel9" runat="server" > <%--Style="overflow-x: auto;"--%>

                    <br />

                    <asp:GridView ID="gv_document_collection" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                        OnRowDataBound="gv_document_collection_RowDataBound" OnPreRender="gv_document_collection_PreRender"
                        AutoGenerateColumns="False" Width="100%">
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#424D7A" Font-Bold="True" ForeColor="White" Width="50" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                       <%-- <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />--%>
                        <SortedAscendingCellStyle BackColor="#E9E7E2" CssClass="a" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" CssClass="b" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" CssClass="c" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" CssClass="d" />

                        <Columns>
                            <asp:TemplateField HeaderText="Policy_code" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CODE" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sr No.">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                             <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />
                            <asp:BoundField DataField="client_code" HeaderText="Client Name" SortExpression="client_code" />
                            <asp:BoundField DataField="unit_code" HeaderText="Unit Name" SortExpression="unit_code" />
                             

                              <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_ame" />
                            <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                            <asp:BoundField DataField="emp_code" HeaderText="emp code" SortExpression="emp_code" />
                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                             <asp:BoundField DataField="type_visitor" HeaderText="Type Of Visitor" SortExpression="type_visitor" />
                            <asp:BoundField DataField="agent_name" HeaderText="Agent Name" SortExpression="agent_name" />
                            
                            <asp:BoundField DataField="mobile_no" HeaderText="Mobile NO" SortExpression="mobile_no" />
                            <asp:BoundField DataField="district" HeaderText="District" SortExpression="district" />
                            <asp:BoundField DataField="taluka" HeaderText="Taluka Name" SortExpression="taluka" />
                            <asp:BoundField DataField="village_name" HeaderText="Village Name" SortExpression="village_name" />
                            <asp:BoundField DataField="comment" HeaderText="Comment" SortExpression="comment" />
                             <asp:BoundField DataField="document_date" HeaderText="Date" SortExpression="document_date" />
                            <asp:BoundField DataField="application_no" HeaderText="Application No" SortExpression="application_no" />

                        

                        </Columns>

                    </asp:GridView>
                    <%--<hr />--%>


                                </asp:Panel>
                    

                                 <%-- // gv for license creation 25-05-2021 --%>
                                 <asp:Panel ID="Panel10" runat="server" Style="overflow-x: auto;" > <%--Style="overflow-x: auto;"--%>

                    <br />

                    <asp:GridView ID="gv_license_creation" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                        OnRowDataBound="gv_license_creation_RowDataBound" OnPreRender="gv_license_creation_PreRender"
                        AutoGenerateColumns="False" Width="100%">
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#424D7A" Font-Bold="True" ForeColor="White" Width="50" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                       <%-- <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />--%>
                        <SortedAscendingCellStyle BackColor="#E9E7E2" CssClass="a" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" CssClass="b" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" CssClass="c" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" CssClass="d" />

                        <Columns>
                            <asp:TemplateField HeaderText="Policy_code" Visible="False">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CODE" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sr No.">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                             <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />
                            <asp:BoundField DataField="client_code" HeaderText="Client Name" SortExpression="client_code" />
                            <asp:BoundField DataField="unit_code" HeaderText="Unit Name" SortExpression="unit_code" />
                            

                              <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_ame" />
                            <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                             <asp:BoundField DataField="emp_code" HeaderText="emp code" SortExpression="emp_code" />
                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                             <asp:BoundField DataField="type_visitor" HeaderText="Type Of Visitor" SortExpression="type_visitor" />
                            <asp:BoundField DataField="agent_name" HeaderText="Agent Name" SortExpression="agent_name" />
                            
                            <asp:BoundField DataField="mobile_no" HeaderText="Mobile Number" SortExpression="mobile_no" />
                             
                            <asp:BoundField DataField="district" HeaderText="District" SortExpression="district" />
                            <asp:BoundField DataField="taluka" HeaderText="Taluka Name" SortExpression="taluka" />
                            <asp:BoundField DataField="village_name" HeaderText="Village Name" SortExpression="village_name" />
                            <asp:BoundField DataField="comment_license" HeaderText="Comment" SortExpression="comment_license" />
                             <asp:BoundField DataField="license_date" HeaderText="Date" SortExpression="license_date" />
                            <asp:BoundField DataField="application_no" HeaderText="Application No" SortExpression="application_no" />

                            <asp:BoundField DataField="license_applicable" HeaderText="License Applicable" SortExpression="license_applicable" />
                             <asp:BoundField DataField="license_number" HeaderText="License Number" SortExpression="license_number" />
                             <asp:BoundField DataField="license_reason" HeaderText="License Reason " SortExpression="license_reason" />

                      <%--   <asp:TemplateField HeaderText="License Applicable ">
                                        <ItemStyle Width="90px"  />
                                        <ItemTemplate>

                                             <asp:DropDownList ID="ddl_license_app" runat="server" Style="width:90px"  CssClass="form-control" >
                                           <asp:ListItem Value="NO">NO</asp:ListItem>
                                           <asp:ListItem Value="YES">YES</asp:ListItem>
                                           
                                          
                                       </asp:DropDownList>
                                         </ItemTemplate>
                                    </asp:TemplateField>--%>

<%--                             <asp:TemplateField HeaderText="License NO">
                                        <ItemStyle Width="55px" />
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_license_no" runat="server" Style="width:100px" onkeypress=" return isNumber(event)"  class="form-control dummyClass3" meta:resourceKey="txt_advance_paymentResource1"  MaxLength="8"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>


                           <%--  <asp:TemplateField HeaderText="Reason License NO">
                                        <ItemStyle Width="55px" />
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_license_reason" runat="server"  Style="width:100px" onkeypress=" return"  class="form-control dummyClass3" meta:resourceKey="txt_advance_paymentResource1" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>


                        </Columns>

                    </asp:GridView>
                    <%--<hr />--%>


                                </asp:Panel>
                    


                                 <%-- // gv for Visit Report--%>

                                <asp:Panel ID="Panel_visit_report" runat="server"  > <%--Style="overflow-x: auto;"--%>

                                     
                    <br />
                    <asp:GridView ID="gv_visit_report" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                        
                    OnRowDataBound="gv_visit_report_RowDataBound" OnPreRender="gv_visit_report_PreRender"
                        AutoGenerateColumns="False" Width="100%" >
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#424D7A" Font-Bold="True" ForeColor="White" Width="50" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                       <%-- <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />--%>
                        <SortedAscendingCellStyle BackColor="#E9E7E2" CssClass="a" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" CssClass="b" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" CssClass="c" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" CssClass="d" />

                        <Columns>
                           <asp:TemplateField HeaderText="Sr No.">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                             <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />
                            <asp:BoundField DataField="client_code" HeaderText="Client Code" SortExpression="client_code" />
                            <asp:BoundField DataField="unit_code" HeaderText="Unit Name" SortExpression="unit_code" />
                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                            <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                            <asp:BoundField DataField="vin_emp_code" HeaderText="VIN Emp Code" SortExpression="vin_emp_code" />
                            <asp:BoundField DataField="vin_emp_name" HeaderText="VIN Emp Name" SortExpression="vin_emp_name" />
                            <asp:BoundField DataField="type_visitor" HeaderText=" Type Visitor" SortExpression="type_visitor" />
                             <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                            <asp:BoundField DataField="emp_address" HeaderText="Visiter Address" SortExpression="emp_address" />
                             <asp:BoundField DataField="comment" HeaderText="Comment" SortExpression="comment" />
                            <asp:BoundField DataField="lastupdate" HeaderText="Last Update" SortExpression="lastupdate" />



                             <asp:TemplateField HeaderText="Image">
                                            <ItemTemplate>
                                                <asp:Image ID="image_path" runat="server" Height="50" Width="50" />

                                              <%--  <asp:LinkButton ID="lnk_vin" Text="Download" runat="server" ></asp:LinkButton>--%>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>

                        </Columns>

                    </asp:GridView>
                    <%--<hr />--%>


                                </asp:Panel>

                    
                                <%-- // gv for Bussiness Report--%>

                                 <asp:Panel ID="Panel20" runat="server" Style="overflow-x: auto;" > <%----%>

                    <asp:GridView ID="gv_bussiness_report" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                        
                     OnRowDataBound="gv_bussiness_report_RowDataBound" OnPreRender="gv_bussiness_report_PreRender"
                        AutoGenerateColumns="False" Width="100%" >
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#424D7A" Font-Bold="True" ForeColor="White" Width="50" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                       <%-- <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />--%>
                        <SortedAscendingCellStyle BackColor="#E9E7E2" CssClass="a" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" CssClass="b" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" CssClass="c" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" CssClass="d" />

                        <Columns>
                           <asp:TemplateField HeaderText="Sr No.">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id"  />
                            <asp:BoundField DataField="client_code" HeaderText="State Name" SortExpression="client_code" />
                            <asp:BoundField DataField="unit_code" HeaderText="Unit Code" SortExpression="unit_code" />
                            

                              <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_ame" />
                            <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name" />
                             <asp:BoundField DataField="emp_code" HeaderText="emp code" SortExpression="emp_code" />
                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                             <asp:BoundField DataField="agent_code" HeaderText="Agent Code" SortExpression="agent_code" />
                            <asp:BoundField DataField="agent_name" HeaderText="Agent Name" SortExpression="agent_name" />
                            <asp:BoundField DataField="product_motor" HeaderText="Product(Motor)" SortExpression="product_motor" />
                            <asp:BoundField DataField="no_policy_motor" HeaderText="No Of Policy(Motor)" SortExpression="no_policy_motor" />

                            <asp:BoundField DataField="primium_motor" HeaderText="Premium(Motor)" SortExpression="primium_motor" />
                            <asp:BoundField DataField="product_helth" HeaderText="Product(Health)" SortExpression="product_helth" />
                           
                            <asp:BoundField DataField="no_policy_helth" HeaderText="No Of Policy(Health) " SortExpression="no_policy_helth" />


                            <asp:BoundField DataField="primium_helth" HeaderText="Premium(Health)" SortExpression="primium_helth" />
                            <asp:BoundField DataField="product_other" HeaderText="Product(Other)" SortExpression="product_other" />
                            <asp:BoundField DataField="no_policy_other" HeaderText="No Of Policy (Other)" SortExpression="no_policy_other" />
                            <asp:BoundField DataField="primium_other" HeaderText="Premium (Other)" SortExpression="primium_other" />
                            <asp:BoundField DataField="total_primium" HeaderText="Total Premium" SortExpression="total_primium" />
                            <asp:BoundField DataField="submission_date" HeaderText="Submission Date" SortExpression="submission_date" />
                                

                        </Columns>

                    </asp:GridView>
                    <%--<hr />--%>


                                </asp:Panel>





                               </div> 
                           <%--  Attendance Approval 19-05-2021--%>
                           <div id="menu9" class="tab-pane">
                                      
                               
                                 <div class="container-fluid">

                        <div class="row">
                            <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>--%>
                            <div class="col-sm-2 col-xs-12">
                                <b>Month / Year :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txttodate" runat="server" Visible="true" class="form-control date-picker text_box"></asp:TextBox>

                            </div>

                            <div class="col-sm-2 col-xs-12">
                                                   <b> Client Name :</b>
                                                 <asp:DropDownList ID="ddl_client" DataValueField="client_code" DataTextField="client_name" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged1" AutoPostBack="true" runat="server" CssClass="form-control">
                                                 </asp:DropDownList>
                                                </div>


                          <%--  <div class="col-sm-2 col-xs-12">
                                <b>Client Name :</b> <span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_client" onchange="validate();"  AutoPostBack="true" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>--%>
                            <div class="col-sm-2 col-xs-12">
                                <b>State :</b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_state_approval" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_state_approval_SelectedIndexChanged" AutoPostBack="true" />
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Branch Name :</b> <span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_unitcode" runat="server" class="form-control text_box">
                                </asp:DropDownList>
                            </div>
                            <%--</ContentTemplate>
                </asp:UpdatePanel>--%>

                            <div class="col-sm-4 col-xs-12">
                                <br />
                                <asp:Button ID="emp_btn_process" runat="server" Text="Process" class="btn btn-primary" OnClientClick="return Req_validation();" OnClick="emp_btn_process_Click" />
                                <asp:Button ID="btn_attendance" runat="server" Text="Attendance" class="btn btn-primary" OnClientClick="return req_validation();" OnClick="btn_attendance_Click" Width="22%" />
                                <asp:Button ID="btn_approval_status" runat="server" Text="Attendance Approval Status" class="btn btn-primary" OnClientClick="return Req_validation();" OnClick="btn_approval_status_Click" Width="70%" />
                                 <asp:Button ID="btn_add_emp" runat="server" Text="Add Employee" class="btn btn-primary" Visible="false" />
                               
                               
                               
                            </div>


                            <br />
                              <%-- // attendance approval code 02-06-2021 komal--%>
                                <asp:Panel ID="panel_approval_link" runat="server" > <%--Style="overflow-x: auto;"--%>

                                                                 <div class="row" >

                                         <div style="max-height: 500px; overflow-y: auto; width: 100%; margin-left: 80em">

                            <asp:Panel ID="panel3" runat="server">



                                <div class="col-sm-3 col-sm-12">
                                    <table class="table table-striped" border="1" style="border-color: #c7c5c5">


                                        <tr style="background-color: #bfbcbc; font-size: 12px; font-weight: bold;">

                                            <th style="text-align: center">Count</th>
                                            <th style="text-align: center">Notification</th>

                                        </tr>


                                          <tr>
                                            <asp:Panel ID="panel14" runat="server">
                                                <td class="nt_style"><%=attendace_approve %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#id_attendance_approval"><b>Attendance Approve</b></a></td>

                                            </asp:Panel>

                                            <%-- <th><a data-toggle="modal" href="#link_send_offer"><font color="red"><b><%= link_send %></b></font>Total Link Send </a></th>--%>
                                        </tr>


                                          <tr>

                                            <asp:Panel ID="panel13" runat="server">
                                                <td class="nt_style"><%=attendace_not_approve %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#id_attendance_not_approval"><b>Attendance Not Approve </b></a></td>

                                            </asp:Panel>



                                            <%--  <th><a data-toggle="modal" href="#offer_letter_accepted_id"><font color="red"><b><%= offer_letter_accepted %></b></font>Offer Letter Accepted  </a></th>--%>
                                        </tr>

                                        
                                          <tr>

                                            <asp:Panel ID="panel16" runat="server">
                                                <td class="nt_style"><%=attendace_reject %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#id_attendance_reject"><b>Attendance Rejected</b></a></td>

                                            </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_send_id"><font color="red"><b><%= offer_letter_send %></b></font>Offer Letter Send  </a></th>--%>
                                        </tr>


                                       
                                           <tr>

                                            <asp:Panel ID="panel4" runat="server">
                                                <td class="nt_style"><%=attendance_appro_ho %></td>
                                                  <td style="font: bold;"><a data-toggle="modal" href="#id_attendance_approval_ho"><b>Attendance Approve By HO</b></a></td>

                                            </asp:Panel>

                                        </tr>


                                        <tr>

                                            <asp:Panel ID="panel17" runat="server">
                                                <td class="nt_style"><%=attendance_not_appro %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#id_attendance_not_approval_ho"><b>Attendance Not Approve By HO</b></a></td>

                                            </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_send_id"><font color="red"><b><%= offer_letter_send %></b></font>Offer Letter Send  </a></th>--%>
                                        </tr>

                                        
                                    </table>
                                </div>



                            </asp:Panel>
                        </div>

                                     <%-- // attendance approve--%>
                                   <div class="modal fade" id="id_attendance_approval" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Attendance Approve By Zone</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_attendance_approval" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--//  attendance approve end--%>
                                  



                                 <%-- // attendance not approve--%>
                                   <div class="modal fade" id="id_attendance_not_approval" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Attendance Not Approve</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_attendance_not_approve" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--// attendance not approve end--%>


                                    <%-- // attendance rejected by ho--%>
                                   <div class="modal fade" id="id_attendance_reject" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Attendance Rejected</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_attendance_reject" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--// attendance rejected by hoend--%>

                                  
                                    <%-- // attendance approve by ho--%>
                                   <div class="modal fade" id="id_attendance_approval_ho" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Attendance Approve By Ho</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_approve_ho" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--// attendance approve by ho end--%>


                                    <%-- // attendance not approve by ho--%>
                                   <div class="modal fade" id="id_attendance_not_approval_ho" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Attendance Approve By Ho</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_attendance_not_appro" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                        <asp:BoundField DataField="unit_name" HeaderText="Location" SortExpression="unit_name" />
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
                                    <%--// attendance not approve by ho end--%>


                                  
                              </div>
                           
                                 </asp:Panel>


                              <%-- //approval  links data end 02-06-2021--%>




                            <cc1:ModalPopupExtender ID="ModalPopupExtender3" runat="server" PopupControlID="Panel9" TargetControlID="btn_add_emp"
                                CancelControlID="Button9" BackgroundCssClass="Background">
                            </cc1:ModalPopupExtender>
                            <asp:Panel ID="Panel5" runat="server" CssClass="Popup" Style="display: none">
                                <iframe style="width: 800px; height: 350px; background-color: #fff;" id="Iframe3" src="add_emp.aspx" runat="server"></iframe>
                                <div class="row text-center">
                                    <asp:Button ID="Button11" CssClass="btn btn-danger" OnClientClick="callfnc2()" runat="server" Text="Close" />
                                </div>

                                <br />

                            </asp:Panel>


                        </div>
                    </div>
                                <br />
                               
                                <br />
                                <div class="container" style="width: 80%">
                        <asp:Panel ID="Panel6" runat="server" Style="overflow-y: auto; max-height: 250px; overflow-x: hidden">
                            <asp:GridView ID="gv_fullmonthot" runat="server" AutoGenerateColumns="false" ForeColor="#333333" class="table" GridLines="Both" OnRowDataBound="gv_fullmonthot_RowDataBound" DataKeyNames="emp_code">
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
                                    <asp:TemplateField HeaderText="SELECT EMPLOYEE" ItemStyle-Width="25%">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk_client" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%-- vikas 01/11/2018--%>
                                    <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE" SortExpression="emp_code" />

                                    <%--<asp:TemplateField HeaderText="Emp Code" >
                            <ItemTemplate>
                               <asp:TextBox runat="server" ID="emp_code" Width="100px" ></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                    <asp:BoundField DataField="unit_code" HeaderText="Branch Name" SortExpression="unit_code" Visible="false" />
                                    <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME" SortExpression="emp_name" />
                                    <asp:BoundField DataField="designation" HeaderText="Designation" SortExpression="designation" />
                                    <asp:BoundField DataField="Employee_type" HeaderText="TYPE" SortExpression="Employee_type" />
                                    <asp:TemplateField HeaderText="LEFT DATE">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="left_date_date" Width="100px" CssClass="form-control date-picker1" Text='<%# Eval("LEFT_DATE") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="LEFT REASON">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txt_emp_sample_left_reson" Width="100px" CssClass="form-control" Text='<%# Eval("LEFT_REASON") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="emp_code1" HeaderText="EMPLOYEE CODE1" SortExpression="emp_code1" />




                                </Columns>
                            </asp:GridView>


                        </asp:Panel>
                        <br />
                        <asp:Panel ID="Panel7" runat="server">
                            <div class="row text-center">
                                <asp:Button ID="btn_process" runat="server" Visible="false" class="btn btn-primary" OnClick="btn_process_Click" Text="Submit" />
                            </div>
                        </asp:Panel>
                    </div>
                                <br />
                                   
                                   <div class="container-fluid">
                        <asp:Panel ID="Panel8" runat="server" Width="100%" CssClass="panel panel-primary" Style="border-color: #d0cdcd; background: beige;">

                            <asp:HiddenField ID="hidden_month" runat="server" />
                            <asp:HiddenField ID="hidden_year" runat="server" />
                            <div>
                                <div class="col-sm-3 col-xs-12">

                                    <h5 class="text-left"><a data-toggle="modal" href="#myModal">Color Desc</a></h5>
                                </div>
                                <div class="col-sm-6 col-xs-12">
                                    <h4 class="text-center">
                                        <asp:LinkButton ID="LinkButton2" Text=" < " OnClientClick="validate();" OnClick="LinkButton2_Click" runat="server" />&nbsp;&nbsp;
                                                <asp:Label ID="lbl_month_year" runat="server" Text="" />
                                        &nbsp;&nbsp;
                                                    <asp:LinkButton ID="LinkButton3" Text=" > "
                                                        OnClick="LinkButton3_Click" OnClientClick="validate();" runat="server" />
                                    </h4>
                                </div>
                            </div>
                            <div class="container-fluid">
                                <asp:GridView ID="gv_attendance" runat="server" class="table" AutoGenerateColumns="False" CellPadding="1"
                                    ForeColor="#333333" OnPreRender="gv_attendance_PreRender" OnRowDataBound="gv_attendance_RowDataBound"
                                    DataKeyNames="emp_code" Width="100%" Height="50%" >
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
                                        <asp:TemplateField ControlStyle-Width="45px" HeaderText="Sr. No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ControlStyle-Width="45px" HeaderText="Employee Code">
                                            <ItemTemplate>
                                                <asp:Label ID="lblempcode" runat="server" Text='<%# Eval("EMP_CODE")%>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:BoundField DataField="EMP_NAME" HeaderText="Employee Name" SortExpression="EMP_NAME" ItemStyle-Width="45%" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="TOT_DAYS_PRESENT" HeaderText="Present Days" SortExpression="TOT_DAYS_PRESENT" ItemStyle-Width="45%" />
                                        <asp:BoundField DataField="TOT_DAYS_ABSENT" HeaderText="Absent Days" SortExpression="TOT_DAYS_ABSENT" />
                                        <asp:BoundField DataField="TOT_LEAVES" HeaderText="Leaves" SortExpression="TOT_LEAVES" />
                                        <asp:BoundField DataField="WEEKLY_OFF" HeaderText="Weeks Off" SortExpression="WEEKLY_OFF" />
                                        <asp:BoundField DataField="HOLIDAYS" HeaderText="Holidays" SortExpression="HOLIDAYS" />
                                        <asp:BoundField DataField="TOT_WORKING_DAYS" HeaderText="Month Days" SortExpression="TOT_WORKING_DAYS" />

                                        <asp:TemplateField HeaderStyle-BackColor="#0066FF" HeaderText="OT Hours" ControlStyle-Width="45px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_ot_hours" runat="server" Text='<%# Eval("ot_hours")%>' Width="50" onkeypress="return isNumberKey(event,this.id)"></asp:TextBox>
                                                <br />
                                                <asp:TextBox ID="txt_total_ot_hours" runat="server" Width="49px" Text='<%# Eval("TOTAL_OT") %>' Style="margin-top: 1em; visibility: hidden;"></asp:TextBox>

                                            </ItemTemplate>
                                            <HeaderStyle BackColor="#0066FF" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id1">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid1" runat="server" Text='<%# Eval("DAY01") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id2">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid2" runat="server" Text='<%# Eval("DAY02") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid3" runat="server" Text='<%# Eval("DAY03") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id4">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid4" runat="server" Text='<%# Eval("DAY04") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id5">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid5" runat="server" Text='<%# Eval("DAY05") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id6">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid6" runat="server" Text='<%# Eval("DAY06") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id7">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid7" runat="server" Text='<%# Eval("DAY07") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id8">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid8" runat="server" Text='<%# Eval("DAY08") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id9">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid9" runat="server" Text='<%# Eval("DAY09") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id10">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid10" runat="server" Text='<%# Eval("DAY10") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id11">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid11" runat="server" Text='<%# Eval("DAY11") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id12">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid12" runat="server" Text='<%# Eval("DAY12") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id13">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid13" runat="server" Text='<%# Eval("DAY13") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id14">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid14" runat="server" Text='<%# Eval("DAY14") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id15">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid15" runat="server" Text='<%# Eval("DAY15") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id16">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid16" runat="server" Text='<%# Eval("DAY16") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id17">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid17" runat="server" Text='<%# Eval("DAY17") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id18">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid18" runat="server" Text='<%# Eval("DAY18") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id19">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid19" runat="server" Text='<%# Eval("DAY19") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id20">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid20" runat="server" Text='<%# Eval("DAY20") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id21">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid21" runat="server" Text='<%# Eval("DAY21") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id22">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid22" runat="server" Text='<%# Eval("DAY22") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id23">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid23" runat="server" Text='<%# Eval("DAY23") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id24">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid24" runat="server" Text='<%# Eval("DAY24") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id25">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid25" runat="server" Text='<%# Eval("DAY25") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id26">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid26" runat="server" Text='<%# Eval("DAY26") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id27">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid27" runat="server" Text='<%# Eval("DAY27") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id28">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid28" runat="server" Text='<%# Eval("DAY28") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id29">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid29" runat="server" Text='<%# Eval("DAY29") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id30">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid30" runat="server" Text='<%# Eval("DAY30") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="id31">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid31" runat="server" Text='<%# Eval("DAY31") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="1">
                                            <ItemTemplate>
                                                <asp:DropDownList AppendDataBoundItems="true" ID="DropDownList1" runat="server" SelectedValue='<%# Bind("DAY01") %>'>
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <asp:TextBox ID="txt_ot_1" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY01") %>' Style="margin-top: 1em;"></asp:TextBox>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList1" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY01") %>' Width="100%">
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="2">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList2" runat="server" SelectedValue='<%# Bind("DAY02") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />
                                                <asp:TextBox ID="txt_ot_2" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY02") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList2" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY02") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="3">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList3" runat="server" SelectedValue='<%# Bind("DAY03") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>

                                                <asp:TextBox ID="txt_ot_3" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY03") %>' Style="margin-top: 1em;"></asp:TextBox><%-- --%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList3" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY03") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="4">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList4" runat="server" SelectedValue='<%# Bind("DAY04") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_4" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY04") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList4" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY04") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="5">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList5" runat="server" SelectedValue='<%# Bind("DAY05") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_5" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY05") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList5" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY05") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="6">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList6" runat="server" SelectedValue='<%# Bind("DAY06") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_6" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY06") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList6" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY06") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="7">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList7" runat="server" SelectedValue='<%# Bind("DAY07") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_7" runat="server" Text='<%# Eval("OT_DAILY_DAY07") %>' Style="margin-top: 1em;" Width="49px"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList7" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY07") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="8">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList8" runat="server" SelectedValue='<%# Bind("DAY08") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_8" runat="server" Text='<%# Eval("OT_DAILY_DAY08") %>' Width="49px" Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList8" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY08") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="9">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList9" runat="server" SelectedValue='<%# Bind("DAY09") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_9" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY09") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList9" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY09") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="10">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList10" runat="server" SelectedValue='<%# Bind("DAY10") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_10" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY10") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList10" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY10") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="11">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList11" runat="server" SelectedValue='<%# Bind("DAY11") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_11" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY11") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>
                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList11" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY11") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="12">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList12" runat="server" SelectedValue='<%# Bind("DAY12") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_12" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY12") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList12" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY12") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="13">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList13" runat="server" SelectedValue='<%# Bind("DAY13") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_13" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY13") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList13" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY13") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="14">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList14" runat="server" SelectedValue='<%# Bind("DAY14") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_14" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY14") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList14" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY14") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="15">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList15" runat="server" SelectedValue='<%# Bind("DAY15") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_15" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY15") %>' Style="margin-top: 1em;"></asp:TextBox><%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList15" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY15") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="16">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList16" runat="server" SelectedValue='<%# Bind("DAY16") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_16" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY16") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList16" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY16") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="17">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList17" runat="server" SelectedValue='<%# Bind("DAY17") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_17" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY17") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList17" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY17") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="18">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList18" runat="server" SelectedValue='<%# Bind("DAY18") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_18" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY18") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList18" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY18") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="19">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList19" runat="server" SelectedValue='<%# Bind("DAY19") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_19" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY19") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList19" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY19") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="20">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList20" runat="server" SelectedValue='<%# Bind("DAY20") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_20" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY20") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList20" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY20") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="21">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList21" runat="server" SelectedValue='<%# Bind("DAY21") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_21" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY21") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList21" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY21") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="22">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList22" runat="server" SelectedValue='<%# Bind("DAY22") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_22" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY22") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList22" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY22") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="23">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList23" runat="server" SelectedValue='<%# Bind("DAY23") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_23" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY23") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList23" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY23") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="24">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList24" runat="server" SelectedValue='<%# Bind("DAY24") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_24" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY24") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>
                                                <br />
                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList24" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY24") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="25">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList25" runat="server" SelectedValue='<%# Bind("DAY25") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>

                                                <asp:TextBox ID="txt_ot_25" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY25") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList25" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY25") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="26">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList26" runat="server" SelectedValue='<%# Bind("DAY26") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>

                                                <asp:TextBox ID="txt_ot_26" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY26") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>


                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList26" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY26") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="27">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList27" runat="server" SelectedValue='<%# Bind("DAY27") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_27" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY27") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList27" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY27") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="28">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList28" runat="server" SelectedValue='<%# Bind("DAY28") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_28" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY28") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%--Text='<%# Eval("OT_DAILY_DAY28") %>'--%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList28" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY28") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="29">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList29" runat="server" SelectedValue='<%# Bind("DAY29") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_29" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY29") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%--Text='<%# Eval("OT_DAILY_DAY29") %>'--%>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList29" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY29") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="30">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList30" runat="server" SelectedValue='<%# Bind("DAY30") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                    <%--<asp:ListItem Value="CO" Text="CO" />--%>
                                                </asp:DropDownList>
                                                <br />

                                                <asp:TextBox ID="txt_ot_30" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY30") %>' Style="margin-top: 1em;"></asp:TextBox>
                                                <%----%>
                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList30" Width="100%" Style="margin-top: 1em;" runat="server" SelectedValue='<%# Bind("OT_DAY30") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="31">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DropDownList31" runat="server" SelectedValue='<%# Bind("DAY31") %>' AppendDataBoundItems="true">
                                                    <asp:ListItem Value="0" Text="Set" />
                                                    <asp:ListItem Value="P" Text="P" />
                                                    <asp:ListItem Value="A" Text="A" />
                                                    <asp:ListItem Value="HD" Text="HD" />
                                                    <asp:ListItem Value="CL" Text="CL" />
                                                    <asp:ListItem Value="PH" Text="PH" />
                                                    <asp:ListItem Value="ML" Text="ML" />
                                                    <asp:ListItem Value="PL" Text="PL" />
                                                    <asp:ListItem Value="W" Text="W" />
                                                    <asp:ListItem Value="H" Text="H" />
                                                </asp:DropDownList>
                                                <br />
                                                <br />

                                                <asp:TextBox ID="txt_ot_31" runat="server" Width="49px" Text='<%# Eval("OT_DAILY_DAY31") %>' Style="margin-top: 1em;"></asp:TextBox>

                                                <asp:DropDownList AppendDataBoundItems="true" ID="OT_DropDownList31" Style="margin-top: 1em;" Width="100%" runat="server" SelectedValue='<%# Bind("OT_DAY31") %>'>
                                                    <asp:ListItem Value="0" Text="0" />
                                                    <asp:ListItem Value="2" Text="2" />
                                                    <asp:ListItem Value="8" Text="8" />
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="vin_ho_reject" HeaderText="Reject Reason"  SortExpression="vin_ho_reject" />
                                    </Columns>
                                </asp:GridView>

                            </div>


                            <%--</ContentTemplate></asp:UpdatePanel>--%>
                            <br />
                            <div align="center">
                                <br />
                                <asp:Button ID="btn_save" runat="server" Text="Save" class="btn btn-primary" OnClick="btn_save_Click" OnClientClick="return req_validation();" />
                                <asp:Button ID="btn_approve" runat="server" Text="Approve" class="btn btn-primary" OnClick="btn_approve_Click" OnClientClick="return R_validation();" Width="09%" />
                            </div>

                            <br />
                            <br />

                            <asp:Panel ID="att_upload_panel" Visible="false" runat="server">
                                <div class="row" id="files_upload" runat="server">
                                    <div class="col-sm-2 col-xs-12"></div>
                                    <div class="col-sm-2 col-xs-12"></div>
                                    <div class="col-sm-2 col-xs-12">
                                        <b>Description :</b>
                                        <asp:TextBox ID="txt_document1" runat="server" class="form-control text_box" onkeypress="return  isNumber1(event)" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2 col-xs-12">
                                        <span class="text_margin"><b>File to Upload :</b></span>

                                        <asp:FileUpload ID="document1_file" runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" />
                                        <b style="color: #f00; text-align: center">Note :</b> Only JPG, PNG,JPEG and PDF files will be uploaded.
                                    </div>
                                    <div class="col-sm-3 col-xs-12 text-left" style="padding-top: 1%">
                                        <asp:Button ID="upload" runat="server" class="btn btn-primary" Text=" Upload " OnClientClick="return valid_upload();" OnClick="upload_Click" />
                                    </div>
                                    <%--<div class="col-sm-2 col-xs-12"><b style="color: #f00; text-align: center">Note :</b> Only JPG, PNG,JPEG and PDF files will be uploaded.</div>--%>

                                    <br />

                                </div>
                                <br />
                            </asp:Panel>



                        </asp:Panel>


                        <asp:Panel runat="server" ID="Panel21">


                            <asp:Button ID="btn_attendance_upload" runat="server" Text="Download Report" OnClick="btn_attendance_upload_Click" class="btn btn-primary" Width="15%" />

                            <div class=" col-sm-4 col-xs-12" style="margin-top: 9px;">
                                File :<span class="text-red">*</span>
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                            </div>

                            <asp:Button ID="btn_report_update" runat="server" Text="Update Report" OnClick="btn_report_update_Click" class="btn btn-primary " OnClientClick="return valid_upload1();" Width="15%" />

                        </asp:Panel>
                    </div>
                    <br />
                               <br />
                    <div class="container-fluid">
                        <asp:Panel ID="gv_reject_panel" runat="server" CssClass="grid-view panel panel-primary" Style="overflow-x: hidden; background-color: beige; border-color: #d0cdcd">

                            <div class="row text-center">
                                <h3>Reject Attendance By Finance</h3>
                            </div>
                            <div class="container">
                                <asp:GridView ID="grid_reject_attendace" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnRowDataBound="grid_reject_attendace_RowDataBound" DataKeyNames="" OnPreRender="grid_reject_attendace_PreRender">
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


                                        <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME"
                                            SortExpression="client_name" />
                                        <asp:BoundField DataField="state_name" HeaderText="STATE NAME"
                                            SortExpression="state_name" />
                                        <asp:BoundField DataField="branch_name" HeaderText="BRANCH NAME"
                                            SortExpression="branch_name" />
                                        <asp:BoundField DataField="month_year" HeaderText="MONTH YEAR"
                                            SortExpression="month_year" />
                                        <asp:BoundField DataField="file_name" HeaderText="Attendance_file"
                                            SortExpression="file_name" />
                                        <asp:TemplateField HeaderText="DOWNLOAD">
                                            <ItemStyle Width="20px" />
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_attendance" runat="server" CausesValidation="false" Text="Attendance Sheet" CommandArgument='<%# Eval("file_name") +","+ Eval("branch_name")%>' OnCommand="lnk_attendance_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="rejected_reason" HeaderText="REJECTED REASON"
                                            SortExpression="rejected_reason" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </div>
                    <br />
                       
                               <br />
                    <asp:Panel ID="gv_approve_panel" runat="server" CssClass="grid-view">

                        <div class="row text-center">
                            <h3>Approve Attendance By Finance</h3>
                        </div>
                        <div class="container">
                            <asp:GridView ID="grid_approve_attendace" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table" OnRowDataBound="grid_reject_attendace_RowDataBound" DataKeyNames="" OnPreRender="grid_approve_attendace_PreRender">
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


                                    <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME"
                                        SortExpression="client_name" />
                                    <asp:BoundField DataField="state_name" HeaderText="STATE NAME"
                                        SortExpression="state_name" />
                                    <asp:BoundField DataField="branch_name" HeaderText="BRANCH NAME"
                                        SortExpression="branch_name" />
                                    <asp:BoundField DataField="month_year" HeaderText="MONTH YEAR"
                                        SortExpression="month_year" />
                                    <asp:BoundField DataField="file_name" HeaderText="Attendance_file"
                                        SortExpression="file_name" />
                                    <asp:TemplateField HeaderText="DOWNLOAD">
                                        <ItemStyle Width="20px" />
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_attendance" runat="server" CausesValidation="false" Text="Attendance Sheet" CommandArgument='<%# Eval("file_name") +","+ Eval("branch_name")%>' OnCommand="lnk_attendance_Command1" CssClass="btn btn-primary"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>        
                               
                             
                               
                                  <asp:Panel ID="gv_deployment_panel" runat="server" CssClass="grid-view">

                        <div class="row text-center">
                            <h3>Branch Having No Deployment</h3>
                        </div>
                        <asp:GridView ID="gv_deployment" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table">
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


                                <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME"
                                    SortExpression="client_name" />
                                <asp:BoundField DataField="STATE_NAME" HeaderText="STATE NAME"
                                    SortExpression="STATE_NAME" />
                                <asp:BoundField DataField="UNIT_NAME" HeaderText="BRANCH NAME"
                                    SortExpression="UNIT_NAME" />
                                <asp:TemplateField HeaderText="APPROVE BRANCH">
                                    <ItemStyle Width="20px" />
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnk_approve" runat="server" CausesValidation="false" Text="APPROVE" CommandArgument='<%# Eval("unit_code")%>' OnCommand="lnk_approve_Command" CssClass="btn btn-primary" OnClientClick="return confirm('Are you sure You want to  Approve Branch?')"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HOLD BRANCH">
                                    <ItemStyle Width="20px" />
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnk_reject" runat="server" CausesValidation="false" Text="HOLD" CommandArgument='<%#Eval("unit_code") %>' OnCommand="lnk_reject_Command" CssClass="btn btn-primary" OnClientClick="return confirm('Are you sure You want to  Hold Branch?')"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

                    </asp:Panel>
                               
                                 
                                
                                      </div>
                          <%--// attendance approval 21-05-2021 end  --%>
                         <%--// android attendance log 19-05-2021 --%>
                            <div id="menu14"  style="color:black">
                               <div class="container-fluid">
                                      <div class="row">

                                           <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>

                                                    <div class="col-sm-2 col-xs-12">
                                                     <b>Type :</b>
                                                  <asp:DropDownList ID="ddl_att_work" runat="server" CssClass="form-control">
                                                   <asp:ListItem Text="Attendance"></asp:ListItem>
                                                   <asp:ListItem Text="Attendance Excel"></asp:ListItem> 
                                                   <asp:ListItem Text="Employee Current Location"></asp:ListItem>
                                                  </asp:DropDownList>

                                                   </div>

                                               <%-- <div class="col-sm-2 col-xs-12">
                                                   <b> Client Name :</b>
                                                 <asp:DropDownList ID="ddl_client_attendance" DataValueField="client_code" DataTextField="client_name" OnSelectedIndexChanged="ddl_client_attendance_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control">
                                                 </asp:DropDownList>
                                                </div>--%>

                                                  <div class="col-sm-2 col-xs-12">
                                                 <b>State :</b>
                                                  <span class="text-red" style="color: red">*</span>
                                                <asp:DropDownList ID="ddl_state_attendance" runat="server" class="form-control" Width="100%" OnSelectedIndexChanged="ddl_state_attendance_SelectedIndexChanged" AutoPostBack="true">
                                                </asp:DropDownList>

                                               </div>     

                                                <div class="col-sm-2 col-xs-12 ">
                                                  <b>Branch Name :</b>
                                                  <asp:DropDownList ID="ddl_branch_attendance" runat="server"  class="form-control">
                                                  </asp:DropDownList>
                                                </div>

                                            </ContentTemplate>
                                           </asp:UpdatePanel>

                                          <div class="col-sm-2 col-xs-12">
                        <b>From Date :</b>
                                        <asp:TextBox ID="txt_satrtdate" runat="server" class="form-control date-picker1"></asp:TextBox>
                    </div>

                    <div class="col-sm-2 col-xs-12">
                      <b>  To Date :</b>
                                        <asp:TextBox ID="txt_enddate" runat="server" class="form-control date-picker2"></asp:TextBox>
                    </div>
                     </div>

                    <br />
                    <br />
                    
                                        <div class="row text-center">
                        <asp:Button ID="btn_attendance_show" runat="server" Text="Show" class="btn btn-primary" OnClick="btn_attendance_show_Click" OnClientClick="return show_val();" />
                        &nbsp;&nbsp;&nbsp;<asp:Button ID="btnclose" runat="server" class="btn btn-danger" OnClick="btnclose_Click" Text="Close" CausesValidation="False" />
                   
                        </div>

                                      </div>


                                <div id="Div1"></div>
                           <div class="panel-body">

                                <asp:Panel ID="Panel_grade" runat="server" ScrollBars="auto" class="grid-view">
                                      <asp:GridView ID="GradeGridView" class="table" runat="server" Font-Size="X-Small"
                        AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC"
                                           OnRowDataBound="GradeGridView_RowDataBound" OnPreRender="GradeGridView_PreRender"
                        BorderStyle="None" BorderWidth="1px" CellPadding="3" >
                        <RowStyle ForeColor="#000066" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemStyle Width="20px" />
                                <ItemTemplate>
                                    <%# Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="EMP-NAME" DataField="EMP_NAME" SortExpression="EMP_NAME" />
                            <asp:BoundField HeaderText="CLIENT NAME" DataField="client_name" SortExpression="client_name" />
                            <asp:BoundField HeaderText="STATE NAME" DataField="state_name" SortExpression="state_name" />
                            <asp:BoundField HeaderText="UNIT NAME" DataField="unit_name" SortExpression="unit_name" />
                            <asp:BoundField HeaderText="ADDRESS" DataField="ADDRESS" SortExpression="ADDRESS" />
                            <asp:BoundField HeaderText="BRANCH IN-TIME" DataField="attendances_intime" SortExpression="attendances_intime" />
                            <asp:BoundField HeaderText="BRANCH OUT_TIME" DataField="attendances_outtime" SortExpression="attendances_outtime" />
                            <asp:BoundField HeaderText="OUTSIDE IN-TIME" DataField="camera_intime" SortExpression="camera_intime" />
                            <asp:BoundField HeaderText="OUTSIDE OUT-TIME" DataField="camera_outtime" SortExpression="camera_outtime" />
                            <asp:TemplateField HeaderText="IN">
                                <ItemTemplate>
                                    <asp:Image ID="Camera_Image1" runat="server" Height="50" Width="50" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="OUT">
                                <ItemTemplate>
                                    <asp:Image ID="Camera_Image2" runat="server" Height="50" Width="50" />
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:BoundField HeaderText="Emp Code" DataField="emp_code" SortExpression="emp_code" />
                            <asp:BoundField HeaderText="client Code" DataField="client_code" SortExpression="client_code" />
                            <asp:BoundField HeaderText="unit Code" DataField="unit_code" SortExpression="unit_code" />

                              <asp:TemplateField HeaderText="View History">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkView" CssClass="details" OnClick="lnkView_Click"><h5>View History</h5></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>

                                     <asp:GridView ID="grd_work_image" class="table" runat="server" Font-Size="X-Small"
                        AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" 
                        BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="grd_work_image_RowDataBound" OnPreRender="grd_work_image_PreRender">
                        <RowStyle ForeColor="#000066" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemStyle Width="20px" />
                                <ItemTemplate>
                                    <%# Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="EMP-NAME" DataField="EMP_NAME" SortExpression="EMP_NAME" />
                              <asp:BoundField HeaderText="STATE-NAME" DataField="state_name" SortExpression="state_name" />
                            <asp:BoundField HeaderText="BRANCH" DataField="unit_name" SortExpression="unit_name" />
                            <asp:BoundField HeaderText="DATE-TIME" DataField="datecurrent" SortExpression="datecurrent" />
                            <asp:TemplateField HeaderText="IMAGE">
                                <ItemTemplate>
                                    <asp:Image ID="Camera_Image3" runat="server" Height="50" Width="50" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>

                                    <asp:GridView ID="grd_current_location" class="table" runat="server" Font-Size="X-Small" OnPreRender="grd_current_location_PreRender"
                        
                        AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" OnRowDataBound="grd_current_location_RowDataBound"
                        BorderStyle="None" BorderWidth="1px" CellPadding="3">
                        <RowStyle ForeColor="#000066" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemStyle Width="20px" />
                                <ItemTemplate>
                                    <%# Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="ID" DataField="id" SortExpression="id" ItemStyle-CssClass="Hide" HeaderStyle-CssClass="Hide" />
                            <asp:BoundField HeaderText="Emp-Name" DataField="emp_code" SortExpression="emp_code" />
                             <asp:BoundField HeaderText="State-Name" DataField="state_name" SortExpression="state_name" />
                            <asp:BoundField HeaderText="Current-Latitude" DataField="cur_latitude" SortExpression="cur_latitude" />
                            <asp:BoundField HeaderText="Current-Longitude" DataField="cur_longtitude" SortExpression="cur_longtitude" />
                            <asp:BoundField HeaderText="Current-Date" DataField="cur_date" SortExpression="cur_date" />
                            <asp:BoundField HeaderText="Address" DataField="cur_address" SortExpression="cur_address" />

                             <asp:BoundField HeaderText="state Name" DataField="state_name" SortExpression="state_name" />
                             <asp:BoundField HeaderText="Unit Name" DataField="unit_code" SortExpression="unit_code" />
                            <asp:BoundField HeaderText="client Name" DataField="client_code" SortExpression="client_code" />
                              <asp:TemplateField HeaderText="View History">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkView_loc" CssClass="details" OnClick="lnkView_loc_Click"><h5>View History</h5></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    </asp:GridView>


                                    </asp:Panel>

                                <div class="row text-center">
                    <%--Please dont delete this 3 Buttons...Vinod --%>
                    <asp:Button ID="Button1" runat="server" CssClass="hidden" Text="Claim Expense" />
                    <asp:Button ID="Button3" runat="server" CssClass="hidden" Text="Add New Travelling Plan" />
                    <asp:Button ID="Button5" runat="server" CssClass="hidden" OnClick="Button4_Click" />

                   
                    <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel2" TargetControlID="Button3"
                        CancelControlID="Button4" BackgroundCssClass="Background">
                    </cc1:ModalPopupExtender>
                    <asp:Panel ID="Panel2" runat="server" CssClass="Popup" Style="display: none; border-radius:10px; padding:10px 10px 10px 10px">
                        <iframe style="width: 800px; height: 500px; background-color: #fff;" id="Iframe1" src="android_atten_logs_history.aspx" runat="server"></iframe>
                        <div class="row text-center">
                            <asp:Button ID="Button4" CssClass="btn btn-danger" OnClick="Button4_Click1" OnClientClick="callfnc()" runat="server" Text="Close" />
                        </div>

                        <br />

                    </asp:Panel>
                </div>


                               </div>

                         

                                <div class="container-fluid" runat="server" id="divgv_gstr1_b2b_csv">
                            <br />
                            <asp:Panel ID="panel_gstr1_b2b_csv" runat="server" ScrollBars="Auto" CssClass="grid-view">
                            <asp:GridView ID="gv_attendances_excel" class="table" runat="server"
                             Font-Size="X-Small"
                            ForeColor="#333333" OnPreRender="gv_attendances_excel_PreRender" OnRowDataBound="gv_attendances_excel_RowDataBound"
                            >
                             <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                            <EditRowStyle BackColor="#999999" />
                                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#337AB7" Font-Bold="True" ForeColor="White" Width="50" CssClass="text-uppercase" />
                                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                            <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                            <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />

                        </asp:GridView>
                                </asp:Panel>
                        </div>

                          </div>
                           <%--// android attendance log 19-05-2021 end --%>
                         </div>
                           </div>
                </div>
                <br />
             </asp:Panel>
            <br />
            </div>
          </div>
   
    </asp:Content>