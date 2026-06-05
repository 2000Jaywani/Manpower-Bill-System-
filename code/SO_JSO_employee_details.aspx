<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SO_JSO_employee_details.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="SO_JSO_employee_details" EnableEventValidation="true"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<html><head>--%>
    <asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>SO/JSO Manager</title>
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
        <script src="js/dataTables.fixedColumns.min.js"></script>
   <link href="css/fixedColumns.dataTables.min.css" rel="stylesheet" type="text/css" />
    <style>
        .grid-view {
            overflow-x: hidden;
            overflow-y: hidden;
            font-family: Verdana;
        }

        .grid-view {
            max-height: 600px;
            height: auto;
            overflow-x: auto;
            overflow-y: auto;
        }

        .grid-view8 {
            max-height: 300px;
            height: auto;
            overflow-x: auto;
            overflow-y: auto;
        }

        .dt-buttons.btn-group {
            display: none;
        }

        .DTFC_LeftBodyWrapper {
            margin-top: -12px;
            overflow: hidden;
        }

        #ctl00_cph_righrbody_gv_attendance_filter {
            display: none;
        }
    </style>
    <script type="text/javascript">
        function unblock() {
            $.unblockUI();
        }


        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';

            var table = $('#<%=gv_RMEmployee_Details.ClientID%>').DataTable({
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
              .appendTo('#<%=gv_RMEmployee_Details.ClientID%>_wrapper .col-sm-6:eq(0)');


            
            function R_validation2() {

                var r = confirm("Are you Sure You Want to Reject Branch");
                if (r == true) {

                    $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

                }
                else {
                    alert("Record not Available");
                }
                return r;
            }

        });
        function AllowAlphabet(e) {
            isIE = document.all ? 1 : 0
            keyEntry = !isIE ? e.which : event.keyCode;
            if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry == '32') || keyEntry == '45' || (keyEntry == '8') || (keyEntry == '9') || (keyEntry == '46'))
                return true;
            else {
                // alert('Please Enter Only Character values.');
                return false;
            }
        }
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
        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
            var st = $(this).find("input[id*='HiddenField1']").val();
            if (st == null)
                st = 0;


        });
        function validate() {

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            return true;


        }


      

     function open_ess_validation() {


         var txt_eename = document.getElementById('<%=txt_eename.ClientID %>');
            if (txt_eename.value == "") {
                alert("Please Enter Employee Name");
                txt_eename.focus();
                return false;
            }
            var txt_mobile = document.getElementById('<%=txt_mobile.ClientID %>');
         if (txt_mobile.value == "") {
             alert("Please Enter Mobile Number");
             txt_mobile.focus();
             return false;
         }
         var txt_email = document.getElementById('<%=txt_email.ClientID %>');
            if (txt_email.value == "") {
                alert("Please Enter Email Id");
                txt_email.focus();
                return false;
            }
            var filter = /^([a-zA-Z0-9_.-])+@(([a-zA-Z0-9-])+.)+([a-zA-Z0-9]{2,4})+$/;
            if (!filter.test(txt_email.value)) {
                alert('Please provide a valid email address');
                txt_email.focus;
                return false;
            }
            var ddl_designation = document.getElementById('<%=ddl_designation.ClientID %>');
            var Selected_ddl_designation = ddl_designation.options[ddl_designation.selectedIndex].text;


            if (Selected_ddl_designation == "Select") {
                alert("Please Select Designtion");
                ddl_designation.focus();
                return false;
            }

            
            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;

     }
        function send_link_validation() {
             var txt_eename = document.getElementById('<%=txt_eename.ClientID %>');
            if (txt_eename.value == "") {
                alert("Please Enter Employee Name");
                txt_eename.focus();
                return false;
            }
            var txt_mobile = document.getElementById('<%=txt_mobile.ClientID %>');
         if (txt_mobile.value == "") {
             alert("Please Enter Mobile Number");
             txt_mobile.focus();
             return false;
         }
         var txt_email = document.getElementById('<%=txt_email.ClientID %>');
            if (txt_email.value == "") {
                alert("Please Enter Email Id");
                txt_email.focus();
                return false;
            }
            var filter = /^([a-zA-Z0-9_.-])+@(([a-zA-Z0-9-])+.)+([a-zA-Z0-9]{2,4})+$/;
            if (!filter.test(txt_email.value)) {
                alert('Please provide a valid email address');
                txt_email.focus;
                return false;
            }
            var ddl_designation = document.getElementById('<%=ddl_designation.ClientID %>');
         var Selected_ddl_designation = ddl_designation.options[ddl_designation.selectedIndex].text;


         if (Selected_ddl_designation == "Select") {
             alert("Please Select Designtion");
             ddl_designation.focus();
             return false;
         }


            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;

        }


    </script>
    <style>
        .row {
            margin: 0px;
        }

        .nt_style {
            color: red;
            font: bold;
            text-align: center;
        }

        .text-red {
            color: red;
        }

        .wid {
            width: 120px;
        }

        .DTFC_LeftBodyLiner {
            overflow-x: hidden;
            top: -13px;
        }
    </style>

    <script>
        function openWindow() {
            window.open("html/reliance_image_upload.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }

    </script>
      </asp:Content>
    <%--</head><body>--%>
<%--<form runat="server">--%>
 <asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel_heading" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-lg-11 col-md-11 col-sm-11 col-xs-12">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>SO/JSO Desk</b> </div>
                    </div>
                    <div class="col-lg-1 col-md-1 col-sm-1 col-xs-12 text-right">
                        <asp:LinkButton ID="panImgLnkBtn" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <div id="tabs" style="background: beige;">
                <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                <ul>
                    <li><a id="A2" href="#menu0" runat="server">Send Link</a></li>
                    <li><a id="A9" href="#menu1" runat="server">Tracking</a></li>
                   
                </ul>
               <div id="menu0">
            <div class="panel-body">
                <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding:15px 15px 15px 15px; margin-bottom:20px; margin-top:20px">
                <div class="row">
                            <div class="col-sm-2 col-xs-12">
                                <b>Employee Name :</b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_eename" runat="server" CausesValidation="True" class="form-control text_box"
                                    MaxLength="50" meta:resourcekey="txt_eenameResource1" onkeypress="return AllowAlphabet(event)"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12 ">
                                <b>Mobile No. : </b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_mobile" runat="server" CausesValidation="True" class="form-control text_box"
                                    meta:resourceKey="txt_eefatharnameResource1" onkeypress="return isNumber(event)" MaxLength="10"></asp:TextBox>
                            </div>
                     <div class="col-sm-2 col-xs-12 ">
                                <b>Email ID : </b><span class="text-red">*</span>
                                <asp:TextBox ID="txt_email" runat="server" CausesValidation="True" class="form-control text_box"
                                    MaxLength="50" meta:resourceKey="txt_eefatharnameResource1"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12 ">
                                <b>Designation :</b><span class="text-red">*</span>
                                <asp:DropDownList ID="ddl_designation" runat="server" class="form-control">
                                    <asp:ListItem Value="select">Select</asp:ListItem>
                                    <asp:ListItem Value="HA">Health Associate</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                     <div class="col-sm-3 col-xs-12 ">
                <asp:Button ID="btn_submit" runat="server" class="btn btn-primary" OnClick="btn_submit_Click" Text=" Send Link" style="width:100px;" OnClientClick="return send_link_validation();"/>
                    <asp:Button ID="btn_open_ess" runat="server" class="btn btn-primary" OnClick="btn_open_ess_Click" Text=" Add Details" style="width:120px;" OnClientClick ="return open_ess_validation();"/>
                <asp:Button ID="btnclose" runat="server" class="btn btn-danger" Text="Clear" OnClick="btnclose_Click" />
                         </div>
            </div>
                </div>
            </div>
            <br />

             <asp:Panel ID="gv_attendance_panel" runat="server" CssClass="grid-view">
                 <div class="container-fluid">
                                <div class="row text-center">
                                    <h3>SO/JSO Employee Details</h3>
                                </div>
                                <asp:GridView ID="gv_RMEmployee_Details" runat="server" ForeColor="#333333" AutoGenerateColumns="false" class="table"
                                     OnRowDataBound="gv_RMEmployeeExcel_RowDataBound" OnPreRender="gv_RMEmployee_Details_PreRender">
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
                                          <asp:BoundField DataField="cluster_name" HeaderText="Cluster Name"
                                            SortExpression="cluster_name" />
                                          <asp:BoundField DataField="rm_name" HeaderText="RM Name"
                                            SortExpression="rm_name" />
                                         <asp:BoundField DataField="so_jso_name" HeaderText="SO/JSO Name"
                                            SortExpression="so_jso_name" />
                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name"
                                            SortExpression="emp_name" />
                                          <asp:BoundField DataField="emp_code" HeaderText="Employee Code"
                                            SortExpression="emp_code" />
                                        <asp:BoundField DataField="joining_date" HeaderText="Joining Date"
                                            SortExpression="joining_date" />
                                        <asp:BoundField DataField="designation" HeaderText="Designation"
                                            SortExpression="designation" />
                                        <asp:BoundField DataField="email_id" HeaderText="Email id"
                                            SortExpression="email_id" />
                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile No"
                                            SortExpression="mob_no2" />
                                         <asp:BoundField DataField="send_email_flag" HeaderText="Status"
                                            SortExpression="send_email_flag" />
                                        <asp:BoundField DataField="last_updated" HeaderText="Last Updated"
                                            SortExpression="last_updated" />
                                        <asp:BoundField DataField="id" HeaderText="ID"
                                            SortExpression="id" />
                                         <asp:BoundField DataField="rejected_reason" HeaderText="Rejected Reason"
                                            SortExpression="rejected_reason" />
                                    </Columns>
                                </asp:GridView>
                     </div> 
                            </asp:Panel>
                          
                </div> 

            <%--    link show in offer letter 02-04-2021 komal--%>
                 <div id="menu1">


                    <div class="row">
                         <div style="max-height: 500px; overflow-y: auto; width: 100%; margin-left: 30em">

                        <asp:Panel ID="panel_link"  runat="server">

                            

                                <div class="col-sm-3 col-sm-12">
                                    <table class="table table-striped" border="1" style="border-color: #c7c5c5">


                                          <tr style="background-color: #bfbcbc; font-size: 12px; font-weight: bold;">

                                                <th style="text-align: center">Count</th>
                                                <th style="text-align: center">Notification</th>
                                                
                                            </tr>

                                        <tr>
                                            <asp:Panel ID="panel_deployment" runat="server">
                                                    <td class="nt_style"><%=link_send %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#link_send_offer"><b>Total Link Send</b></a></td>
                                                   
                                                </asp:Panel>

                                           <%-- <th><a data-toggle="modal" href="#link_send_offer"><font color="red"><b><%= link_send %></b></font>Total Link Send </a></th>--%>
                                        </tr>
                                        
                                        <tr>
                                            <asp:Panel ID="panel_2" runat="server">
                                                    <td class="nt_style"><%=emp_details_uploaded %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#emp_details_uploaded_offer""><b>Employee Data Uploaded</b></a></td>
                                                   
                                                </asp:Panel>



                                            <%--<th><a data-toggle="modal" href="#emp_details_uploaded_offer"><font color="red"><b><%= emp_details_uploaded %></b></font>Employee Data Uploaded </a></th>--%>
                                        </tr>

                                         <tr>

                                              <asp:Panel ID="panel_3" runat="server">
                                                    <td class="nt_style"><%=offer_letter_send %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_send_id""><b>Offer Letter Send </b></a></td>
                                                   
                                                </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_send_id"><font color="red"><b><%= offer_letter_send %></b></font>Offer Letter Send  </a></th>--%>
                                        </tr>


                                         <tr>

                                              <asp:Panel ID="panel_4" runat="server">
                                                    <td class="nt_style"><%=offer_letter_accepted %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_accepted_id""><b>Offer Letter Accepted </b></a></td>
                                                   
                                                </asp:Panel>



                                          <%--  <th><a data-toggle="modal" href="#offer_letter_accepted_id"><font color="red"><b><%= offer_letter_accepted %></b></font>Offer Letter Accepted  </a></th>--%>
                                        </tr>


                                           <tr>

                                               <asp:Panel ID="panel_5" runat="server">
                                                    <td class="nt_style"><%=offer_letter_rejected %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_rejected_id""><b>Offer Letter Rejected </b></a></td>
                                                   
                                                </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_rejected_id"><font color="red"><b><%= offer_letter_rejected %></b></font>Offer Letter Rejected  </a></th>--%>
                                        </tr>

                                          <tr>

                                                <asp:Panel ID="panel_6" runat="server">
                                                    <td class="nt_style"><%=total_Joining %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#total_Joining_id""><b>Joining Completed  </b></a></td>
                                                   
                                                </asp:Panel>



                                           <%-- <th><a data-toggle="modal" href="#total_Joining_id"><font color="red"><b><%= total_Joining %></b></font>Joining Completed </a></th>--%>
                                        </tr>


                                          <tr>
                                                <asp:Panel ID="panel_7" runat="server">
                                                    <td class="nt_style"><%=remaining %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#remaining_id""><b>Joining Pending  </b></a></td>
                                                   
                                                </asp:Panel>


                                           <%-- <th><a data-toggle="modal" href="#remaining_id"><font color="red"><b><%= remaining %></b></font>Joining Pending </a></th>--%>
                                        </tr>

                                          <tr>

                                               <asp:Panel ID="panel_8" runat="server">
                                                    <td class="nt_style"><%=kyc_rejected %></td>
                                                    <td style="font: bold;"><a data-toggle="modal" href="#kyc_rejected_id""><b>KYC Rejected</b></a></td>
                                                   
                                                </asp:Panel>


                                           <%-- <th><a data-toggle="modal" href="#kyc_rejected_id"><font color="red"><b><%= kyc_rejected %></b></font>KYC Rejected  </a></th>--%>
                                        </tr>

                                    </table>
                                </div>

                                 

                            </asp:Panel>
                             </div>



                        <div class="modal fade" id="link_send_offer" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Link Send</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_link_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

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


                        <div class="modal fade" id="emp_details_uploaded_offer" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Total Link Send</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_emp_details_uploaded" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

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



                           <div class="modal fade" id="offer_letter_send_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Offer Letter Send</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_offer_letter_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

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



                                       <div class="modal fade" id="offer_letter_accepted_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Offer Letter Accepted</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_offer_letter_accepted" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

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



                         <div class="modal fade" id="remaining_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Joining Pending</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_remaining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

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


                        <div class="modal fade" id="offer_letter_rejected_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Offer Letter Rejected</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_offer_letter_rejected" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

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

                                    <div class="modal fade" id="total_Joining_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">Joining Completed</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_total_Joining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                           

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


                             <div class="modal fade" id="kyc_rejected_id" role="dialog" data-dismiss="modal" href="#lost">

                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                            <h4 style="text-align: center">KYC Rejected</h4>
                        </div>

                        <div class="modal-body">
                            <div class="row">
                                <div class="col-sm-12" style="padding-left: 1%;">
                                    <asp:GridView ID="gv_kyc_rejected" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                        <Columns>
                                            <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                            <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                            <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                            <asp:BoundField DataField="rejected_by" HeaderText="Rejected By" SortExpression="rejected_by" />
                                           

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

                </div>
               
            </div>
        </asp:Panel>
    </div>
     </asp:Content>
<%--</form></body></html>--%>

