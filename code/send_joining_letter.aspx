<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="send_joining_letter.aspx.cs" Inherits="Employee_salary_details" Title="Employee salary details" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Client Emails</title>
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
    <script type="text/javascript">
        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=txt_search_offer.ClientID%>', '<%=gv_offer_letter.ClientID%>');
            });


               $('[id*=chk_gv_header]').click(function () {
                   $("[id*='chk_record']").attr('checked', this.checked);
               });


           });


        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=txt_search1.ClientID%>', '<%=download_gv.ClientID%>');
                });


             $('[id*=chk_gv_header]').click(function () {
                 $("[id*='chk_record']").attr('checked', this.checked);
             });

             
         });
        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=txt_search2.ClientID%>', '<%=download_reliving.ClientID%>');
            });


            $('[id*=chk_gv_header]').click(function () {
                $("[id*='chk_record_reliving']").attr('checked', this.checked);
            });

            
        });

        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
        });
        function pageLoad() {

            $('.date-picker3').datepicker({
                changeMonth: true,
                changeYear: true,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',
                maxDate: 0,
                yearRange: '1950',
                onClose: function (dateText, inst) {
                    var month = $("#ui-datepicker-div .ui-datepicker-date .ui-datepicker-month .ui-datepicker-year :selected").val();

                }
            });

            $(".date-picker3").attr("readonly", "true");



            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=grd_feedback.ClientID%>').DataTable({
                scrollY: "310px",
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
               .appendTo('#<%=grd_feedback.ClientID%>_wrapper .col-sm-6:eq(0)');

            // gv termination letter 02-10-2020 komal

      


            // end


              $.fn.dataTable.ext.errMode = 'none';
              var table = $('#<%=gv_itemslist.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_itemslist.ClientID%>_wrapper .col-sm-6:eq(0)');
           
            


            $('#<%=ddl_client.ClientID%>').change(function () {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            });
            $('#<%=ddl_state.ClientID%>').change(function () {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            });
            $('#<%=btn_termi_rpt.ClientID%>').change(function () {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            });
        
     
            

        }
        function unblock()
        { $.unblockUI(); }

        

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
        });
        $('.date-picker').focus(function () {
            $(".ui-datepicker-calendar").hide();

        });
        $(".date-picker").attr("readonly", "true");


        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=txt_search.ClientID%>', '<%=gv_termination_letter.ClientID%>');
                });


             $('[id*=chk_gv_header]').click(function () {
                 $("[id*='chk_client']").attr('checked', this.checked);
             });


         });



        function Req_validation() {
            var t_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selectedclient = t_client.options[t_client.selectedIndex].text;

            if (Selectedclient == "Select") {
                alert("Please Select Client.");
                t_client.focus();
                return false;
            }
            if (R_validation1() == false) { return false; }
            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
        function R_validation1() {

            var r = confirm("Are you sure you want send email?");
            if (r == true) {
                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
                return true;
            }
            return false;
        }
        function Req_validation1() {
            var t_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selectedclient = t_client.options[t_client.selectedIndex].text;

            if (Selectedclient == "Select") {
                alert("Please Select Client.");
                t_client.focus();
                return false;
            }
            var txt_monthyear = document.getElementById('<%=txt_monthyear.ClientID %>');
            if (txt_monthyear.value == "") {
                alert("Please Select Month/Year.");
                txt_monthyear.focus();
                return false;
            }
            if (R_validation1() == false) { return false; }
            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
        function valid_email() {
            var t_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selectedclient = t_client.options[t_client.selectedIndex].text;

            if (Selectedclient == "Select") {
                alert("Please Select Client.");
                t_client.focus();
                return false;
            }
            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }


        function termi_validation()
        {
            var t_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selectedclient = t_client.options[t_client.selectedIndex].text;

            if (Selectedclient == "Select") {
                alert("Please Select Client.");
                t_client.focus();
                return false;
            }


            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            if (Selected_ddl_state == "Select") {
                alert("Please Select State.");
                ddl_state.focus();
                return false;
            }

            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var Selected_ddl_unitcode = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;

            if (Selected_ddl_unitcode == "Select") {
                alert("Please Select Branch.");
                ddl_unitcode.focus();
                return false;
            }



            var isValid_re = false; {

                var gridView3 = document.getElementById('<%= gv_termination_letter.ClientID %>');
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

            return true;



        }



        function termi_validation1() {
            var t_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selectedclient = t_client.options[t_client.selectedIndex].text;

            if (Selectedclient == "Select") {
                alert("Please Select Client.");
                t_client.focus();
                return false;
            }


            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            if (Selected_ddl_state == "Select") {
                alert("Please Select State.");
                ddl_state.focus();
                return false;
            }

            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var Selected_ddl_unitcode = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;

            if (Selected_ddl_unitcode == "Select") {
                alert("Please Select Branch.");
                ddl_unitcode.focus();
                return false;
            }




            return true;



        }

        function Search_Gridview1(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=gv_offer_letter.ClientID %>");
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


        function Search_Gridview(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=download_gv.ClientID %>");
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


        function Search_Gridview2(strKey) {
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById("<%=download_reliving.ClientID %>");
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


        function openWindow() {
            window.open("html/send_joining_letter.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }

    </script>
    <style>
        .grid-view {
            max-height: 300px;
            overflow-x: hidden;
            overflow-y: auto;
        }
    </style>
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
                  <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Empolyee Joining Letter / Client Feedback Email</b></div>
               </div>
               <div class="col-sm-2 text-right">
                  <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                     <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                  </asp:LinkButton>
               </div>
            </div>
         </div>
         <br />
         <div class="panel-heading">
            <div class="row">
               <div class="col-sm-4"></div>
               <div class="col-sm-9">
                  <div style="text-align: left; color:white; font-size: small;"><b>Empolyee Joining Letter / Client Feedback Email Details</b></div>
               </div>
               <div class="col-sm-2 text-left">
               </div>
            </div>
         </div>
         <div class="panel-body">
            <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding:25px 25px 25px 25px; margin-bottom:20px; margin-top:20px">
               <div class="row">
                  <div class="col-sm-2 col-xs-12 text-left">
                     <b>Client Name :</b><span style="color: red ;" >*</span>
                     <asp:DropDownList ID="ddl_client" class="form-control pr_state js-example-basic-single" runat="server" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true">
                     </asp:DropDownList>
                  </div>
                  <div class="col-sm-2 col-xs-12 text-left">
                     <b> State Name : </b>  
                     <asp:DropDownList ID="ddl_state" runat="server" DataTextField="STATE" DataValueField="STATE" class="form-control text_box" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true">
                     </asp:DropDownList>
                  </div>
                  <div class="col-sm-2 col-xs-12 text-left">
                     <b> Branch Name :   </b>
                     <asp:DropDownList ID="ddl_unitcode" class="form-control pr_state js-example-basic-single" runat="server" OnSelectedIndexChanged="ddl_unitcode_SelectedIndexChanged" AutoPostBack="true" />
                  </div>
               </div>
            </div>
            <br />
            <div class="container-fluid">
               <div id="tabs" style="background: #f3f1fe; padding:25px 25px 25px 25px; margin-left:-10px;margin-right:-10px; border-radius:10px;border: 1px solid #e2e2dd ">
                  <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                  <ul>
                     <li class="Joining_Letter"><a href="#menu1"><b>Joining Letter</b></a></li>
                     <li class="Feedback_Letter"><a href="#menu2"><b>Feedback Letter</b></a></li>
                     <li class="Relieving_Letter"><a href="#menu3"><b>Relieving Letter</b></a></li>
                     <li class="Termination_Letter"><a href="#menu4"><b>Termination Letter</b></a></li>
                       <li class="Termination_Letter"><a href="#menu5"><b>Offer Letter</b></a></li>
                  </ul>
                  <div id="menu1" class="Joining_Letter">
                     <br />
                    <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>--%>
                           <div class="row">
                              <div class="col-sm-4 col-xs-12">
                                 <br />
                                 <asp:Button ID="btn_send_email" runat="server" class="btn btn-primary" OnClick="btn_send_email_Click" Text="Send Joining Letter" OnClientClick="return Req_validation();" width="45%"/>
                                 <asp:Button ID="btn_emails_not_sent" runat="server" CssClass="btn btn-primary" Text="Report" OnClick="btn_emails_not_sent_Click" OnClientClick="return valid_email();" />
                              </div>
                           </div>
                           <br />
                           <div class="container-fluid">
                              <asp:Panel ID="Panel5" runat="server">
                                 <asp:GridView ID="gv_itemslist" class="table" runat="server" BackColor="White"
                                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                                    OnRowDataBound="gv_itemslist_RowDataBound" AutoGenerateColumns="False" Width="100%" OnPreRender="gv_itemslist_PreRender">
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <AlternatingRowStyle BackColor="White" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <Columns>
                                       <asp:TemplateField HeaderText="Sr No.">
                                          <ItemTemplate>
                                             <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                          </ItemTemplate>
                                       </asp:TemplateField>
                                       <asp:BoundField DataField="client_code" HeaderText="CLIENT" SortExpression="client_code" />
                                       <asp:BoundField DataField="state_name" HeaderText="STATE" SortExpression="ESIC_ADDRESS" />
                                       <asp:BoundField DataField="unit_name" HeaderText="BRANCH" SortExpression="unit_name" />
                                       <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE" SortExpression="emp_name" />
                                       <asp:BoundField DataField="joining_letter_email" HeaderText="LETTER SENT" SortExpression="joining_letter_email" />
                                       <asp:BoundField DataField="joining_letter_sent_date" HeaderText="SENT DATE" SortExpression="joining_letter_sent_date" />
                                    </Columns>
                                 </asp:GridView>
                              </asp:Panel>
                           </div>
                            <div class="container-fluid" id="send_joining_letter_panel" runat="server">
                            <div class="row">
                              <div class="row" id="chk_record" runat="server">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12">
                                    Search :
                        <asp:TextBox runat="server" ID="txt_search1" CssClass=" form-control" onkeyup="Search_Gridview(this)" />
                                </div>
                            </div>
                              <asp:Panel ID="Panel2" runat="server" Style="overflow-y: auto; max-height: 250px; overflow-x: hidden">
                                 <asp:GridView ID="download_gv" class="table" runat="server" BackColor="White" Style="overflow-y:scroll;"
                                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" DataKeyNames="emp_code"
                                    OnRowDataBound="download_gv_RowDataBound" AutoGenerateColumns="False" Width="100%" OnPreRender="download_gv_PreRender">
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <AlternatingRowStyle BackColor="White" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <Columns>
                                       <asp:TemplateField HeaderText="Sr No.">
                                          <ItemTemplate>
                                             <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                          </ItemTemplate>
                                       </asp:TemplateField>
                                            <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chk_gv_header" runat="server" Text="SELECT RECORD"  />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_record" runat="server" CssClass="center-block" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <asp:BoundField DataField="state_name" HeaderText="STATE" SortExpression="ESIC_ADDRESS" />
                                       <asp:BoundField DataField="unit_name" HeaderText="BRANCH" SortExpression="unit_name" />
                                       <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME" SortExpression="emp_name" />
                                         <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE" SortExpression="emp_code" />
                                       <asp:BoundField DataField="joining_letter_email" HeaderText="Status" SortExpression="joining_letter_email" />
                                         <asp:BoundField DataField="unit_code" HeaderText="unit_code" SortExpression="unit_code" />
                                    </Columns>
                                 </asp:GridView>
                              </asp:Panel>
                           </div>
                                <div class="row text-center">
                                     <div class="col-sm-12 col-xs-12">
                        <asp:Button ID="btn_download_sendmail" runat="server" CssClass="btn btn-primary" Text="Download" OnClick="btn_download_sendmail_Click" Style="width:120px;"  />
                               </div>
                                          </div>
                                </div>
                            
                        <%--</ContentTemplate>
                     </asp:UpdatePanel>--%>
                  </div>
                  <div id="menu2" class="Feedback_Letter">
                     <br />
                     <div class="row">
                        <div class="col-sm-2 col-xs-12 text-left">
                           <b>Feedback Month :   </b>
                           <asp:TextBox ID="txt_monthyear" runat="server" CssClass="form-control date-picker" />
                        </div>
                        <div class="col-sm-2 col-xs-12" style="margin-top: 1.5em">
                           <asp:Button ID="btn_send_feedback_link" runat="server" class="btn btn-primary" OnClick="btn_send_feedback_link_Click" Text="Send Feedback Link" OnClientClick="return Req_validation1();" width="90%"/>
                        </div>
                        <div class="col-sm-2 col-xs-12" style="margin-top: 1.5em">
                           <asp:Button ID="btn_get_report" runat="server" class="btn btn-primary" OnClick="btn_get_report_Click" Text="Report" OnClientClick="return valid_email();" />
                        </div>
                        <br />
                     </div>
                     <br />
                     <asp:Panel ID="Panel1" runat="server">
                        <asp:GridView ID="grd_feedback" class="table" runat="server" BackColor="White"
                           BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                           OnRowDataBound="grd_feedback_RowDataBound" AutoGenerateColumns="False" Width="100%" OnPreRender="grd_feedback_PreRender">
                           <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                           <AlternatingRowStyle BackColor="White" />
                           <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                           <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                           <RowStyle BackColor="#EFF3FB" />
                           <EditRowStyle BackColor="#2461BF" />
                           <FooterStyle BackColor="White" ForeColor="#000066" />
                           <Columns>
                              <asp:TemplateField HeaderText="Sr No.">
                                 <ItemTemplate>
                                    <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                 </ItemTemplate>
                              </asp:TemplateField>
                              <asp:BoundField DataField="state_name" HeaderText="STATE" SortExpression="state_name" />
                              <asp:BoundField DataField="month" HeaderText="MONTH" SortExpression="month" />
                              <asp:BoundField DataField="year" HeaderText="YEAR" SortExpression="year" />
                              <asp:BoundField DataField="unit_name" HeaderText="BRANCH" SortExpression="unit_name" />
                              <asp:BoundField DataField="email_sent" HeaderText="EMAIL SENT" SortExpression="email_sent" />
                              <asp:BoundField DataField="percent" HeaderText="FEEDBACK PERCENT" SortExpression="percent" />
                           </Columns>
                        </asp:GridView>
                        <div class="row text-center">
                           <asp:Button ID="btn_download" runat="server" class="btn btn-primary" OnClick="btn_download_Click" Text="Download" />
                        </div>
                     </asp:Panel>
                  </div>
                  <div id="menu3" class="Relieving_Letter">
                     <br />
                     <div class="row">
                        <div class="col-sm-2 col-xs-12 text-left" id="hide_dropdown" runat="server">
                           <b> Left Employee:</b>  <span style="color: red">*</span>
                           <asp:DropDownList ID="ddl_left_employee" class="form-control pr_state js-example-basic-single" runat="server" OnSelectedIndexChanged="ddl_left_employee_SelectedIndexChanged" AutoPostBack="true">
                           </asp:DropDownList>
                        </div>
                        <div class="col-sm-2 col-xs-12" style="margin-top: 16px;">
                           <asp:Button ID="btn_releiving_letter"
                              runat="server" class="btn btn-primary"
                              Text="Send Relieving Letter" OnClick="btn_releiving_letter_Click" width="100%"/>
                        </div>
                     </div>
                      <br />
                      <br />
                       <div class="container-fluid" id="send_relieving_letter_panel" runat="server">
                            <div class="row">
                             <div class="row" id="Div1" runat="server">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12">
                                    Search :
                        <asp:TextBox runat="server" ID="txt_search2" CssClass=" form-control" onkeyup="Search_Gridview2(this)" />
                                </div>
                            </div>
                              <asp:Panel ID="Panel4" runat="server" Style="overflow-y: auto; max-height: 250px; overflow-x: hidden">
                                 <asp:GridView ID="download_reliving" class="table" runat="server" BackColor="White"
                                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" DataKeyNames="emp_code"
                                    OnRowDataBound="download_reliving_RowDataBound" AutoGenerateColumns="False" Width="100%" OnPreRender="download_reliving_PreRender">
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <AlternatingRowStyle BackColor="White" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <Columns>
                                       <asp:TemplateField HeaderText="Sr No.">
                                          <ItemTemplate>
                                             <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                          </ItemTemplate>
                                       </asp:TemplateField>
                                            <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chk_gv_header" runat="server" Text="SELECT RECORD"  />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_record_reliving" runat="server" CssClass="center-block"  />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <asp:BoundField DataField="state_name" HeaderText="STATE" SortExpression="ESIC_ADDRESS" />
                                       <asp:BoundField DataField="unit_name" HeaderText="BRANCH" SortExpression="unit_name" />
                                       <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME" SortExpression="emp_name" />
                                        <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE" SortExpression="emp_code" />
                                       <asp:BoundField DataField="reliving_letter_mail_flag" HeaderText="Status" SortExpression="reliving_letter_mail_flag" />
                                    </Columns>
                                 </asp:GridView>
                              </asp:Panel>
                           </div>
                                <div class="row text-center" >
                                     <div class="col-sm-12 col-xs-12">
                        <asp:Button ID="btn_download_reliving" runat="server" CssClass="btn btn-primary" Text="Download" OnClick="btn_download_reliving_Click" Style="width:120px;"  />
                               </div>
                                          </div>
                                </div>
                            

                  </div>
                  <div id="menu4" class="Termination_Letter">
                     <br />
                     <div class="row">
                     
                        
                        
                        
                        <div class="col-sm-2 col-xs-12">
                           <br />
                           <%--Style="display: none--%>
                           <asp:TextBox ID="txt_id_term" runat="server" Style="display: none" CssClass="form-control"  ></asp:TextBox>
                        </div>
                     </div>
                     <br />
                     <br />
                     
                     <div class="container-fluid">

                          <div class="row">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12">
                                    <b>Search :</b>
                        <asp:TextBox runat="server" ID="txt_search" CssClass=" form-control" onkeyup="Search_Gridview(this)" />
                                </div>
                            </div>

                         <br />

                        <asp:Panel ID="Panel26" runat="server" CssClass="grid-view">
                           <asp:GridView ID="gv_termination_letter" runat="server" AutoGenerateColumns="false" OnRowDataBound="gv_termination_letter_RowDataBound" OnPreRender="gv_termination_letter_PreRender" BackColor="White" BorderColor="#CCCCCC"  BorderStyle="None" BorderWidth="1px" CellPadding="3" class="table"  Width="100%">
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

                                    <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chk_gv_header" runat="server" Text="SELECT"  />

                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_client" runat="server" CssClass="center-block" />
                                            </ItemTemplate>
                                        </asp:TemplateField> 

                                 <asp:TemplateField HeaderText="Sr No.">
                                    <ItemStyle Width="20px" />
                                    <ItemTemplate>
                                       <asp:Label ID="lbl_srnumber" runat="server" Text="<%# Container.DataItemIndex+1 %>" Width="20px"></asp:Label>
                                    </ItemTemplate>
                                 </asp:TemplateField>
                                 
                                 <asp:BoundField DataField="client_name" HeaderText="client name" SortExpression="client_name" />
                                  <asp:BoundField DataField="client_code" HeaderText="client name" SortExpression="client_code" />
                                 <%-- <asp:BoundField DataField="renewal_date" HeaderText="Renewal Date" SortExpression="renewal_date" />--%>
                                 <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                   <asp:BoundField DataField="unit_code" HeaderText="unit Code" SortExpression="unit_code" />
                                 <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                   <asp:BoundField DataField="emp_code" HeaderText="Employee Name" SortExpression="emp_code" />
                                
                               
                                  <asp:TemplateField HeaderText="Termination Date">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="terminate_date" Width="100px" CssClass="form-control date-picker3" Text='<%# Eval("terminate_date") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Termination Reason">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txt_termi_reason" Width="100px" CssClass="form-control" Text='<%# Eval("reason") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                                  <asp:BoundField DataField="terminate_flag" HeaderText="Status" SortExpression="terminate_flag" />

                              </Columns>
                           </asp:GridView>
                        </asp:Panel>
                     </div>


                         <div class="row">
                     <div class="row text-center">
                        <br />
                        <%--<asp:Button ID="btn_save_termination" runat="server" OnClientClick="return termi_validation();" CssClass="btn btn-primary" Text="Save" OnClick="btn_save_termination_Click"  />--%>
                    
                        <asp:Button ID="btn_termi_rpt" runat="server" OnClientClick="return termi_validation1();" CssClass="btn btn-primary" Text="Report" OnClick="btn_termi_rpt_Click"  />
                   
                           <asp:Button ID="btn_send_term_letter"
                              runat="server" class="btn btn-primary"  OnClientClick="return termi_validation();" OnClick="btn_send_term_letter_Click"
                              Text="Send Termination Letter" width="20%" />
                        </div>

                            </div>
                  </div>

                      <div id="menu5" class="Offer_letter">

                           <%--  offer letter code komal 14-01-2021--%>

                       <div class="container-fluid" id="send_offer_letter_panel" runat="server">

                             <div class="row">
                              <div class="col-sm-4 col-xs-12">
                                 <br />
                                 <asp:Button ID="btn_offer_letter_send" runat="server" class="btn btn-primary" OnClick="btn_offer_letter_send_Click" Text="Send Offer Letter" OnClientClick="return Req_validation();" width="38%"/>
                                 <asp:Button ID="btn_offer_report" runat="server" CssClass="btn btn-primary" Text="Report"  OnClick="btn_offer_report_Click" Visible="false" OnClientClick="return valid_email();" />
                              </div>
                           </div>
                           <br />


                             <br />
                           <div class="container-fluid">
                              <asp:Panel ID="Panel7" runat="server">
                                 <asp:GridView ID="gv_offer_letter_report" class="table" runat="server" BackColor="White"
                                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                                     AutoGenerateColumns="False" Width="100%" OnPreRender="gv_offer_letter_report_PreRender" OnRowDataBound="gv_offer_letter_report_RowDataBound">
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <AlternatingRowStyle BackColor="White" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <Columns>
                                       <asp:TemplateField HeaderText="Sr No.">
                                          <ItemTemplate>
                                             <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                          </ItemTemplate>
                                       </asp:TemplateField>
                                       <asp:BoundField DataField="client_code" HeaderText="CLIENT" SortExpression="client_code" />
                                       <asp:BoundField DataField="state_name" HeaderText="STATE" SortExpression="ESIC_ADDRESS" />
                                       <asp:BoundField DataField="unit_name" HeaderText="BRANCH" SortExpression="unit_name" />
                                       <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE" SortExpression="emp_name" />
                                       <asp:BoundField DataField="offer_letter_email" HeaderText="LETTER SENT" SortExpression="offer_letter_email" />
                                       <%--<asp:BoundField DataField="offer_letter_sent_date" HeaderText="SENT DATE" SortExpression="offer_letter_sent_date" />--%>
                                    </Columns>
                                 </asp:GridView>
                              </asp:Panel>
                           </div>


                            <div class="row">
                             <div class="container-fluid" > <%--style="height:300px;overflow-y:auto;"--%>
                               
                              <div class="row">
                                <div class="col-sm-10 col-xs-12"></div>
                                <div class="col-sm-2 col-xs-12">
                                    Search :
                        <asp:TextBox runat="server" ID="txt_search_offer" CssClass=" form-control" onkeyup="Search_Gridview1(this)" />
                                </div>
                            </div>
                              <asp:Panel ID="Panel6" runat="server" Style="overflow-y: auto; max-height: 250px; overflow-x: hidden">
                                 <asp:GridView ID="gv_offer_letter" class="table" runat="server" BackColor="White" Style="overflow-y:scroll;"
                                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" DataKeyNames="emp_code"
                                     AutoGenerateColumns="False" Width="100%" OnRowDataBound="gv_offer_letter_RowDataBound" OnPreRender="gv_offer_letter_PreRender">
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                    <AlternatingRowStyle BackColor="White" />
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#EFF3FB" />
                                    <EditRowStyle BackColor="#2461BF" />
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <Columns>
                                       <asp:TemplateField HeaderText="Sr No.">
                                          <ItemTemplate>
                                             <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                          </ItemTemplate>
                                       </asp:TemplateField>
                                            <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chk_gv_header" runat="server" Text="SELECT RECORD"  />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_record_offer" runat="server" CssClass="center-block" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <asp:BoundField DataField="state_name" HeaderText="STATE" SortExpression="ESIC_ADDRESS" />
                                       <asp:BoundField DataField="unit_name" HeaderText="BRANCH" SortExpression="unit_name" />
                                       <asp:BoundField DataField="emp_name" HeaderText="EMPLOYEE NAME" SortExpression="emp_name" />
                                         <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE" SortExpression="emp_code" />
                                       <asp:BoundField DataField="offer_letter_email" HeaderText="Status" SortExpression="offer_letter_email" />
                                         <asp:BoundField DataField="unit_code" HeaderText="unit_code" SortExpression="unit_code" />

                                        <asp:TemplateField HeaderText="Amount">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txt_offer_amount" Width="100px" CssClass="form-control" Text='<%# Eval("offer_letter_amount") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                                    </Columns>
                                 </asp:GridView>
                              </asp:Panel>
                           </div>

                                 </div>
                            <br />

                                <div class="row text-center">
                                     <div class="col-sm-12 col-xs-12">
                        <asp:Button ID="btn_download_offer" runat="server" CssClass="btn btn-primary" Text="Download" OnClick="btn_download_offer_Click" Style="width:120px;"  />
                               </div>
                                          </div>
                                </div>

                         
                      
                      <%--  offer letter code komal 14-01-2021 end --%>  

                          </div>

               </div>
               <br />
               <br />
            </div>
         </div>
      </asp:Panel>
   </div>
</asp:Content>