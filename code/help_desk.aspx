<%@ Page Title="Help Desk" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="help_desk.aspx.cs" Inherits="help_desk" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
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
    <script src="datatable/jszip.min.js"></script>
    <script src="datatable/vfs_fonts.js"></script>
    <script src="datatable/buttons.html5.min.js"></script>
    <script src="datatable/buttons.print.min.js"></script>
    <script src="datatable/buttons.colVis.min.js"></script>
    <style>
        .auto-style1 {
            color: #FFFFFF;
        }

        .text-red {
            color: #f00;
        }

        h2 {
            border-radius: 5px;
        }

        .grid-view {
            height: auto;
            max-height: 300px;
            overflow-y: auto;
            overflow-x: hidden;
        }

        h5 {
            font-weight: bold;
            font-size: 15px;
        }


        .table {
            max-width: none;
        }
    </style>
    <script type="text/javascript">

        function help_desk() {

            var ddl_client_name_hdesk = document.getElementById('<%=ddl_client_name_hdesk.ClientID %>');
            var client_name = ddl_client_name_hdesk.options[ddl_client_name_hdesk.selectedIndex].text;

            if (client_name == "Select") {
                alert("Please Select Client Name...");
                ddl_client_name_hdesk.focus();
                return false;
            }

            var ddl_billing_state = document.getElementById('<%=ddl_billing_state.ClientID %>');
            var client_name = ddl_billing_state.options[ddl_billing_state.selectedIndex].text;

            if (client_name == "Select") {
                alert("Please Select State...");
                ddl_billing_state.focus();
                return false;
            }



            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var branch_name = ddl_unitcode.options[ddl_unitcode.selectedIndex].text;

            if (branch_name == "ALL") {
                alert("Please Select Branch Name");
                ddl_unitcode.focus();
                return false;
            }

            var ddl_query_head = document.getElementById('<%=ddl_query_head.ClientID %>');
            var queryh_name = ddl_query_head.options[ddl_query_head.selectedIndex].text;

            if (queryh_name == "Select") {
                alert("Please Select Query head...");
                ddl_query_head.focus();
                return false;
            }


            var txt_hdesk_date = document.getElementById('<%=txt_hdesk_date.ClientID %>');
            if (txt_hdesk_date.value == "") {
                alert("Please Select Query date...");
                txt_hdesk_date.focus();
                return false;
            }


            var txt_description_hdesk = document.getElementById('<%=txt_description_hdesk.ClientID %>');
            if (txt_description_hdesk.value == "") {
                alert("Please Enter Description.....");
                txt_description_hdesk.focus();
                return false;
            }

            var fileupload_hdesk = document.getElementById('<%=fileupload_hdesk.ClientID %>');
            if (fileupload_hdesk.value == "") {
                alert("Please Upload File....");
                fileupload_hdesk.focus();
                return false;
            }


        }

        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
        });

    </script>

    <script type="text/javascript">

        function help_desk_report()
        {
            var ddl_clinetname_report = document.getElementById('<%=ddl_clinetname_report.ClientID %>');
            var client_name = ddl_clinetname_report.options[ddl_clinetname_report.selectedIndex].text;

            if (client_name == "Select") {
                alert("Please Select Client Name...");
                ddl_clinetname_report.focus();
                return false;
            }


            var ddl_state_report = document.getElementById('<%=ddl_state_report.ClientID %>');
            var client_name = ddl_state_report.options[ddl_state_report.selectedIndex].text;

            if (client_name == "Select") {
                alert("Please Select State Name...");
                ddl_state_report.focus();
                return false;
            }


            var ddl_branchname_report = document.getElementById('<%=ddl_branchname_report.ClientID %>');
            var client_name = ddl_branchname_report.options[ddl_branchname_report.selectedIndex].text;

            if (client_name == "Select") {
                alert("Please Select Branch Name...");
                ddl_branchname_report.focus();
                return false;
            }


            var ddl_querytype_report = document.getElementById('<%=ddl_querytype_report.ClientID %>');
            var client_name = ddl_querytype_report.options[ddl_querytype_report.selectedIndex].text;

            if (client_name == "") {
                alert("Please Select Query Type...");
                ddl_querytype_report.focus();
                return false;
            }

        }


    </script>

    <script type="text/javascript">
        function pageLoad() {

            $(".datepicker").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                yearRange: "1970",
                onSelect: function (value, ui) {
                }
            }).click(function ()
            {
                $('.ui-datepicker-calendar').show();
            });
            $(".datepicker").attr("readonly", "true");
        }

    </script>

    <script type="text/javascript">

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=grid_help_desk.ClientID%>').DataTable({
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
               .appendTo('#<%=grid_help_desk.ClientID%>_wrapper .col-sm-6:eq(0)');

        });

    </script>

    <script type="text/javascript">

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gvd_hdesk_actn2.ClientID%>').DataTable({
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
               .appendTo('#<%=gvd_hdesk_actn2.ClientID%>_wrapper .col-sm-6:eq(0)');

        });

    </script>

   

    <style>
        .grid-view {
            height: auto;
            max-height: 450px;
            width: auto;
            overflow-y: auto;
            overflow-x: auto;
        }

        .text-red {
            color: #f00;
        }

        * {
            box-sizing: border-box;
        }

        .form-control {
            display: inline;
        }
    </style>


</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">

    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel4" runat="server" CssClass="panel panel-primary" Style="border-color: gray;">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>HELP DESK IHMS.</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
            <br />
            <div class="container-fluid">
                <div id="tabs" style="background: beige; border-color: gray">
                    <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                    <ul>
                        <li><a id="A1" href="#menu1" runat="server"><b>HELP DESK</b></a></li>
                        <li><a id="A2" href="#menu2" runat="server"><b>HELP DESK ACTION</b></a></li>
                         <li><a id="A3" href="#menu3" runat="server"><b>REPORT</b></a></li>
                    </ul>
                    <div id="menu1">
                        <div class="panel-body">
                            <asp:Panel ID="panel1" runat="server" CssClass="panel panel-primary" Style="background: #f3f1fe; border-color: #c4c0c0">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-2 col-xs-12 ">
                                            <b>Client Name:</b>
                                            <asp:DropDownList ID="ddl_client_name_hdesk" OnSelectedIndexChanged="ddl_client_name_hdesk_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-2 col-xs-12 ">
                                            <b>State:</b>
                                            <asp:DropDownList ID="ddl_billing_state" OnSelectedIndexChanged="ddl_billing_state_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-2 col-xs-12 ">
                                            <b>Branch Name:</b>
                                            <asp:DropDownList ID="ddl_unitcode" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-2 col-xs-12 ">
                                            <b>Query Head</b>
                                            <asp:DropDownList ID="ddl_query_head" runat="server" class="form-control">
                                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                                <asp:ListItem Value="Finance">Finance </asp:ListItem>
                                                <asp:ListItem Value="Operation">Operation</asp:ListItem>
                                                <asp:ListItem Value="Admin">Admin</asp:ListItem>
                                                <asp:ListItem Value="Upload">Upload</asp:ListItem>
                                                <asp:ListItem Value="Pf IESC">Pf IESC</asp:ListItem>
                                                <asp:ListItem Value="Tracing">Traking</asp:ListItem>
                                                <asp:ListItem Value="FO">FO</asp:ListItem>
                                                <asp:ListItem Value="Supervisior Visi">Supervisior Visit</asp:ListItem>

                                            </asp:DropDownList>

                                        </div>
                                        <div class="col-sm-2 col-xs-12">
                                            <b>Query Date :</b><span class="text-red">*</span>
                                            <asp:TextBox ID="txt_hdesk_date" CssClass="form-control datepicker" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-2 col-xs-12">
                                            <b>Description :</b>
                                            <asp:TextBox ID="txt_description_hdesk" runat="server" TextMode="MultiLine" Columns="50" Width="80%" Rows="4" class="form-control date_join " onkeypress="return AllowAlphabet_address(event)"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-2 col-xs-12">
                                            <asp:Label ID="label_file_hdesk1" runat="server" ForeColor="Red" Text=""></asp:Label>
                                            <span class="text-margin"><b>File to Upload : </b></span>
                                            <asp:FileUpload ID="fileupload_hdesk" runat="server" meta:ressorcekey="photo_uploadResource1" CssClass="text_box" />
                                            <b style="color: #f00; text-align: left">Note :</b>
                                            <b><small style="color: #f00;">Only JPG, PNG,JPEG and PDF files will be uploaded. </small></b>
                                        </div>
                                        <div class="row text-center" style="margin-right: 250px;">
                                            <asp:Button ID="btn_save_hdesk" runat="server" class="btn btn-primary" OnClick="btn_save_hdesk_Click" Text="Submit" OnClientClick="return help_desk();" />
                                        </div>
                                    </div>
                                
                   <br />
                   <div class="col-sm-9 col-xs-11"></div>
                    <asp:Panel ID="panel_link_help_desk1" runat="server">
                        <div class="col-sm-3 col-sm-12">
                            <table class="table table-striped" border="1" style="border-color: #c7c5c5">
                                <tr>
                                  <%--  <asp:Literal ID="Literal1" runat="server"></asp:Literal>--%>
                                    <th><a data-toggle="modal" href="#Pending_Employee"><font color="red"> <b style="color: red"> <asp:Literal ID="lit_pendng_men1" runat="server"></asp:Literal></b></font>Pending Employees </a></th>
                                </tr>               <%--<b><%= Pending_Employee %></b>--%>
                                <tr>
                                    <%--<asp:Literal ID="Literal2" runat="server"></asp:Literal>--%>
                                    <th><a data-toggle="modal" href="#Inprocess_Employee"><font color="red"><b style="color: red"> <asp:Literal ID="lit_inpros_men2" runat="server"></asp:Literal></b></font>Inprocess Employees </a></th>
                                </tr> <%-- <b><%= Inprocess_Employee %></b>--%>
                              </table>
                        </div>
                    </asp:Panel>
                 
            <div class="modal fade" id="Pending_Employee" role="dialog" data-dismiss="modal" href="#lost">

                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 style="text-align: center">Pending Query </h4>
                            </div>

                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12" style="padding-left: 1%;">
                                        <asp:GridView ID="gv_pending_employ_hdesk" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  OnRowDataBound="gv_pending_employ_hdesk_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                            <Columns>
                                                <asp:BoundField DataField="id" HeaderText="SR.NO" SortExpression="id" />
                                                <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                                 <asp:BoundField DataField="query_date" HeaderText="Query Date" SortExpression="query_date" />
                                                  <asp:BoundField DataField="query_head" HeaderText="Query Type" SortExpression="query_head" />
                                                 <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                                <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />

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

                <div class="modal fade" id="Inprocess_Employee" role="dialog" data-dismiss="modal" href="#lost">

                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 style="text-align: center">Inprocess Query</h4>
                            </div>

                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12" style="padding-left: 1%;">
                                        <asp:GridView ID="gv_inprocess_employ_hdesk" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  OnRowDataBound="gv_inprocess_employ_hdesk_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                            <Columns>
                                                <asp:BoundField DataField="id" HeaderText="SR.NO" SortExpression="id" />
                                                <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                                <asp:BoundField DataField="query_date" HeaderText="Query Date" SortExpression="query_date" />
                                                <asp:BoundField DataField="query_head" HeaderText="Query Type" SortExpression="query_head" />
                                                 <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                                <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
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

                    <br /><br /><br /><br />
                             <div class="container" id="div_gdv_desk_1" runat="server" visible="false" style="width:1000px;">
                                        <asp:Panel ID="panel_hdesk" runat="server" class="panel panel-primary" Style="background: white; padding: 25px 25px 25px 25px; border: 1px solid #e2e2dd; margin-bottom: 20px; margin-top: 20px;">
                                            <asp:GridView ID="grid_help_desk" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small" 
                                                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnPreRender="grid_help_desk_PreRender" OnDataBound="grid_help_desk_DataBound">
                                
                                                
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
                                                    <asp:BoundField DataField="id" HeaderText="ID" SortExpression="id" />
                                                    <asp:BoundField DataField="comp_code" HeaderText="COMP CODE" SortExpression="comp_code" Visible="false" />
                                                    <asp:BoundField DataField="client_code" HeaderText="CLIENT CODE" SortExpression="client_code" Visible="false" />
                                                    <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME " SortExpression="client_name" />
                                                    <asp:BoundField DataField="state" HeaderText="STATE" SortExpression="state" />
                                                    <asp:BoundField DataField="unit_code" HeaderText="UNIT CODE" SortExpression="unit_code" Visible="false" />

                                                    <asp:BoundField DataField="unit_name" HeaderText="UNIT NAME" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="query_date" HeaderText="QUERY DATE" SortExpression="query_date" />

                                                    <asp:BoundField DataField="query_head" HeaderText="QUERY HEAD" SortExpression="query_head" />

                                                    <asp:BoundField DataField="description" HeaderText="DESCRIPTION" SortExpression="description" />

                                                    <asp:TemplateField HeaderText="Uploaded_Files">
                                                        <ItemTemplate>
                                                            <asp:Image ID="hdesk_download" runat="server" ImageUrl='<%# "help_desk_file\\"+Eval("query_attachment") %>' Height="70px" Width="70px" />
                                                            <asp:LinkButton ID="LinkButton2" CommandArgument='<%# "help_desk_file\\"+Eval("query_attachment") %>' Font-Bold="true" runat="server" OnClick="btn_fname_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            
                                                            <asp:LinkButton ID="lnk_hdesk_download" runat="server" CausesValidation="false"  CommandArgument='<%# Eval("query_attachment")%>'   OnClick="btn_download_Click" > <%-- OnCommand="lnk_hdesk_download_Command"--%>
                                                            <img alt="" height="20"  src="Images/download_doc.png" width="20" />
                                                            </asp:LinkButton>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="status" HeaderText="STATUS " SortExpression="status" />
                                                    <asp:BoundField DataField="remark" HeaderText="ACTION REMARK" SortExpression="remark"  />
                                          
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
<%--*************************************************************************Menu-2 start here*************************************************************--%>
                    <div id="menu2">
                        <div class="panel-body">
                            <asp:Panel ID="panel2" runat="server" CssClass="panel panel-primary" Style="background: #f3f1fe; border-color: #c4c0c0">

                                <div class="panel-body">

                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>Client Name:</b>
                                        <asp:DropDownList ID="ddl_hdesk_actn" OnSelectedIndexChanged="ddl_hdesk_actn_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                        </asp:DropDownList>

                                    </div>

                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>State :</b>
                                        <asp:DropDownList ID="ddl_state_hdesk_actn1" OnSelectedIndexChanged="ddl_state_hdesk_actn1_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                        </asp:DropDownList>

                                    </div>

                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>Branch Name:</b>
                                        <asp:DropDownList ID="ddl_hdesk_unitname_actn1" OnSelectedIndexChanged="ddl_hdesk_unitname_actn1_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>Query Head</b>
                                        <asp:DropDownList ID="ddl_qhead_actn" runat="server" class="form-control" OnSelectedIndexChanged="ddl_qhead_actn_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>

                                    </div>

                                    <div class="col-sm-2 col-xs-12">
                                        <b>Query Date :</b><span class="text-red">*</span>
                                        <asp:TextBox ID="txt_date_actn" CssClass="form-control datepicker" runat="server"></asp:TextBox>
                                    </div>

                                    <%--<div class="col-sm-2 col-xs-12">
                                        <b>Query Description :</b>
                                        <asp:TextBox ID="txt_desc_actn" runat="server" TextMode="MultiLine" Columns="50" Width="80%" Rows="4" class="form-control date_join " onkeypress="return AllowAlphabet_address(event)"></asp:TextBox>
                                    </div>--%>
                                    <%--<div class="col-sm-2 col-xs-12">
                                        <b>Action Remark :</b>
                                        <asp:TextBox ID="txt_remark_actn" runat="server" TextMode="MultiLine" Columns="50" Width="80%" Rows="4" class="form-control date_join " onkeypress="return AllowAlphabet_address(event)"></asp:TextBox>
                                    </div>--%>

                                    <div class="container">
                                        <div class="row" style="margin-left: -110px;">
                                            <%--<div class="col-sm-2 col-xs-12">
                                                <b>Date :</b><span class="text-red">*</span>
                                                <asp:TextBox ID="txt_date_actn1" CssClass="form-control datepicker" runat="server"></asp:TextBox>
                                            </div>--%>


                                            <%--<div class="col-sm-2 col-xs-12 ">
                                                <b>Status</b>
                                                <asp:DropDownList ID="dddl_querytype_reportdl_status_actn" runat="server" class="form-control">
                                                    <asp:ListItem Value="Select">Select</asp:ListItem>
                                                    <asp:ListItem Value="Inprocess">Inprocess </asp:ListItem>
                                                    <asp:ListItem Value="Close">Close</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>--%>

                                            <%--<div class="col-sm-2 col-xs-12">
                                                <asp:Label ID="label1" runat="server" ForeColor="Red" Text=""></asp:Label>
                                                <span class="text-margin"><b>File to Upload : </b></span>
                                                <asp:FileUpload ID="file_load_actn2" runat="server" meta:ressorcekey="photo_uploadResource1" CssClass="text_box" />
                                                <b style="color: #f00; text-align: left">Note :</b>
                                                <b><small style="color: #f00;">Only JPG, PNG,JPEG and PDF files will be uploaded. </small></b>
                                            </div>--%>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <br />
                                    <br />
 <%-- ---------------------------------Module for menu-2 ------------------------------%>
                                
               <div class="col-sm-9 col-xs-11"></div>
                    <asp:Panel ID="panel_link_hdesk_actn2" runat="server">
                        <div class="col-sm-3 col-sm-12">
                            <table class="table table-striped" border="1" style="border-color: #c7c5c5">
                                <tr>
                                    <th><a data-toggle="modal" href="#Pending_Employee_1"><font color="red"><b style="color: red"> <asp:Literal ID="lit_pendng_quer1" runat="server"></asp:Literal></b></font>Pending Employees </a></th>
                                </tr>
                                <tr>
                                    <th><a data-toggle="modal" href="#Inprocess_Employee_1"><font color="red"><b style="color: red"> <asp:Literal ID="lit_inpros_query2" runat="server"></asp:Literal></b></font>Inprocess Employees </a></th>
                                </tr>
                              </table>
                        </div>
                    </asp:Panel>
                 
            <div class="modal fade" id="Pending_Employee_1" role="dialog" data-dismiss="modal" href="#lost">

                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 style="text-align: center">Pending Query </h4>
                            </div>

                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12" style="padding-left: 1%;">
                                        <asp:GridView ID="gv_pending_hdesk_actn" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  OnRowDataBound="gv_pending_hdesk_actn_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                            <Columns>
                                                <asp:BoundField DataField="id" HeaderText="SR.NO" SortExpression="id" />
                                                <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                                 <asp:BoundField DataField="query_date" HeaderText="Query Date" SortExpression="query_date" />
                                                  <asp:BoundField DataField="query_head" HeaderText="Query Type" SortExpression="query_head" />
                                                 <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                                <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />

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

                <div class="modal fade" id="Inprocess_Employee_1" role="dialog" data-dismiss="modal" href="#lost">

                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 style="text-align: center">Inprocess Query</h4>
                            </div>

                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12" style="padding-left: 1%;">
                                        <asp:GridView ID="gv_inprocess_hdesk_actn" class="table" HeaderStyle-CssClass="FixedHeader" runat="server"  OnRowDataBound="gv_inprocess_hdesk_actn_RowDataBound" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                            <Columns>
                                                <asp:BoundField DataField="id" HeaderText="SR.NO" SortExpression="id" />
                                                <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                                <asp:BoundField DataField="query_date" HeaderText="Query Date" SortExpression="query_date" />
                                                <asp:BoundField DataField="query_head" HeaderText="Query Type" SortExpression="query_head" />
                                                 <asp:BoundField DataField="description" HeaderText="Description" SortExpression="description" />
                                                <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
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


                    <br /><br /><br /><br />
  <%-------------------------------------------------------------------------------------------%>
                                    <div class="container" id="div_gdv_hdesk_Actn_2" runat="server" visible="false" style="width:1000px;">
                                        <asp:Panel ID="pnl_gvd_actn2" runat="server" class="panel panel-primary" Style="background: white; padding: 25px 25px 25px 25px; border: 1px solid #e2e2dd; margin-bottom: 20px; margin-top: 20px;">
                                            <asp:GridView ID="gvd_hdesk_actn2" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                                                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnPreRender="gvd_hdesk_actn2_PreRender" OnSelectedIndexChanged="gvd_hdesk_actn2_SelectedIndexChanged" OnRowDataBound="gvd_hdesk_actn2_RowDataBound">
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

                                                    <asp:TemplateField HeaderText="SELECT INVOICE" ItemStyle-Width="05%">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chk_hdesk_actn_1" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Sr. No.">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="id" HeaderText="ID" SortExpression="id" />
                                                    <asp:BoundField DataField="state" HeaderText="STATE" SortExpression="state" />
                                                    <asp:BoundField DataField="client_name" HeaderText="CLIENT NAME " SortExpression="client_name" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="BRANCH NAME" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="query_head" HeaderText="QUERY HEAD" SortExpression="query_head" />
                                                    <asp:BoundField DataField="query_date" HeaderText="QUERY DATE" SortExpression="query_date" />
                                                    <asp:BoundField DataField="description" HeaderText="DESCRIPTION" SortExpression="description" />
                                                    <%--<asp:BoundField DataField="remark" HeaderText="Action Remark" SortExpression="remark" />
                                                    <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />--%>
                                                    <%--  <asp:BoundField DataField="query_attachment" HeaderText="QUERY ATTACHMENT" SortExpression="query_attachment" />--%>

                                                      
                                                    <asp:TemplateField HeaderText="Uploaded_Files">
                                                    <ItemTemplate>
                                                    <asp:Image ID="hdesk_download" runat="server" ImageUrl='<%# "help_desk_file\\"+Eval("query_attachment") %>' Height="70px" Width="70px" />
                                                    <asp:LinkButton ID="lnk_hdesk_actn" runat="server" CausesValidation="false" OnCommand="lnk_hdesk_actn_Command" CommandArgument='<%# Eval("query_attachment")%>'>
                                                         <img alt="" height="20"  src="Images/download_doc.png" width="20" />
                                                    </asp:LinkButton>
                                                    </ItemTemplate>
                                                    </asp:TemplateField>    



                                               <asp:TemplateField HeaderText="STATUS" ControlStyle-Width="110px" HeaderStyle-Width="110px" ItemStyle-Width="110px" >
                                                    <ItemTemplate>
                                                          <asp:DropDownList ID="ddl_hdesk_actn_status1" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddl_hdesk_actn_status1_SelectedIndexChanged"  AutoPostBack="true" >
                                                                                   
                                                               <asp:ListItem Value="Select">Select</asp:ListItem>
                                                                <asp:ListItem Value="Inprocess">Inprocess</asp:ListItem>
                                                                <asp:ListItem Value="Close">Close</asp:ListItem>
       
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="ACTION REMARK">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_remark_hdesk_actn1" runat="server" CssClass="form-control"  Style="width: auto" Text='<%# Eval("remark") %>' ></asp:TextBox>
                                                       
                                                             <asp:RequiredFieldValidator ID="rfv_remark" ControlToValidate="txt_remark_hdesk_actn1" runat="server" ErrorMessage="Please Enter Remark........" ForeColor="Red"></asp:RequiredFieldValidator>

                                                             </ItemTemplate>
                                                    </asp:TemplateField>

                                                     <%--<asp:TemplateField HeaderText="CLOSE FILE UPLOAD">
                                                        <ItemTemplate>
                                                            <asp:FileUpload ID="close_by_file1"  runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" Text='<%# Eval("close_attachment")%>'   />
                                                        </ItemTemplate>
                                                     <asp:Button ID="btn_Upload_close_by" runat="server"  CssClass="btn btn-primary" Text="UPLOAD" OnClick="btn_Upload_Click"  />
                                                     </asp:TemplateField>--%>


                                                  <asp:TemplateField HeaderText="CLOSE FILE UPLOAD">
                                                      <ItemTemplate>
                                                       <asp:FileUpload ID="close_by_file1" runat="server" /><br />
                                                       </ItemTemplate>
                                                  </asp:TemplateField>

                                                  </Columns>
                                            </asp:GridView>

                                            <script type="text/javascript">
                                                function user_menuValid() {

                                                    var isValid_re = false; {
                                                        var gridView3 = document.getElementById('<%= gvd_hdesk_actn2.ClientID %>');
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
                                                    }
                                                    alert("Please select atleast one Record ");
                                                    return false;
                                                }
                                            </script>
                                        </asp:Panel>
                                    </div>

                                    <div class="row text-center" runat="server" id="btn_update_hdesk_actn">
                                        <asp:Button ID="btn_update_antn" runat="server" CssClass="btn btn-primary" Text="Update" OnClick="btn_update_antn_Click" OnClientClick="return user_menuValid();" />
                                    </div>




                                </div>
                            </asp:Panel>
                        </div>
                    </div>
<%--------------------------------------------------------------**********menu3************--------------------------------------------------------------------%>
                
                 <div id="menu3">
                        <div class="panel-body">
                            <asp:Panel ID="panel_3" runat="server" CssClass="panel panel-primary" Style="background: #f3f1fe; border-color: #c4c0c0">
                             
                                <div class="panel-body">

                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>Client Name:</b>
                                        <asp:DropDownList ID="ddl_clinetname_report" OnSelectedIndexChanged="ddl_clinetname_report_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                        </asp:DropDownList>

                                    </div>


                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>State :</b>
                                        <asp:DropDownList ID="ddl_state_report" OnSelectedIndexChanged="ddl_state_report_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                        </asp:DropDownList>

                                    </div>


                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>Branch Name:</b>
                                        <asp:DropDownList ID="ddl_branchname_report" OnSelectedIndexChanged="ddl_branchname_report_SelectedIndexChanged"  AutoPostBack="true" runat="server" class="form-control">
                                        </asp:DropDownList>

                                    </div>


                                    <div class="col-sm-2 col-xs-12 ">
                                        <b>Query Type</b>
                                    <asp:DropDownList ID="ddl_querytype_report" runat="server" class="form-control">
                                     
                                        </asp:DropDownList>

                                    </div>

                                   <div class="col-sm-2 col-xs-12">
                                    <asp:Button ID="btn_report_help_desk" runat="server" Class="btn btn-block btn-primary" Text="REPORT" OnClick="btn_report_help_desk_Click"  OnClientClick="return help_desk_report();"   />
                                   </div>

                                </div>
                                
                            </asp:Panel>
                            </div>
                     </div>
<%--********************************************************************** complete menu 3 :))) **********************************************************--%>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>





