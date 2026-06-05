<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="pay_billing_history.aspx.cs" Inherits="pay_billing_history" Title="Client Billing History" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Client Billing History</title>
    <style type="text/css">
        .text-red {
            color: #f00;
        }


        .nt_style {
            color: red;
            font: bold;
            text-align: center;
        }

        .HeaderFreez {
            position: relative;
            top: expression(this.offsetParent.scrollTop);
            z-index: 10;
        }

        .hideGridColumn {
            display: none;
        }

        .showGridColumn {
            display: inline;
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
            overflow-x: hidden;
            overflow-y: auto;
            max-height: 300px;
            width: 100%;
        }
    </style>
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
    <%-- <script src="datatable/pdfmake.min.js"></script>--%>
    <script type="text/javascript">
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
            $(".flip1").click(function () {
                $(".panel-disp1").toggle("slow");
            });
            $(".flip2").click(function () {
                $(".panel-disp2").toggle("slow");
            });
            $(".flip3").click(function () {
                $(".panel-disp3").toggle("slow");
            });
            $(".flip4").click(function () {
                $(".panel-disp4").toggle("slow");
            });
            $("#btn_show").click(function () {
                $("#panel1").slideUp();
                $("#panel14").slideUp();
                $("#panel15").slideUp();
                $("#panel16").slideUp();
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: 0,
                yearRange: "1990:+100",
                showButtonPanel: true,
                dateFormat: 'mm/yy',
                onClose: function (dateText, inst) {
                    $('.ui-datepicker-calendar').detach();
                    var month = $("#ui-datepicker-div .ui-datepicker-month :selected").val();
                    var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                    $(this).datepicker('setDate', new Date(year, month, 1));

                }
            }).click(function () {
                $('.ui-datepicker-calendar').hide();
            });

            $(".date-picker").attr("readonly", "true");

            $(".datepicker").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                // yearRange: '1950',
                yearRange: "1990:+1",
                //maxDate: 40,
                onSelect: function (value, ui) {
                }
            }).click(function () {
                $('.ui-datepicker-calendar').show();
            });

            // datehis();
        });
        function openWindow() {
            window.open("html/CompanyMaster.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }
    </script>
     <script type="text/javascript">
         $(document).ready(function () {

             var table = $('#<%=gv_billing_status.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_billing_status.ClientID%>_wrapper .col-sm-6:eq(0)');

            $.fn.dataTable.ext.errMode = 'none';

            var table = $('#<%=gv_billing_previous_status.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_billing_previous_status.ClientID%>_wrapper .col-sm-6:eq(0)');

            $.fn.dataTable.ext.errMode = 'none';

        });

    </script>
    <script type="text/javascript">
     function validate_pay() {
             var r = confirm("Are you Sure You Want to Submit This Record");
             if (r == true) {

                 var isValid_re = false;

                 var gridView = document.getElementById('<%= gv_billing_status.ClientID %>');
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
                     alert("Please Select Atleast One Record ");
                     return false;
                     ($.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } }))
                     return true;
                 }
                 else {
                     return false;
                 }
     }
        </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="container-fluid">
        <div class="panel panel-primary" style="background: beige;">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="text-align: center; color: #fff; font-size: 16px;" class="text-center text-uppercase"><b>Client Billing History</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>

            </div>
            <div id="tabs" style="background: #f3f1fe;">
                <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                <ul>
                    <li><a data-toggle="tab" href="#home"><b>Billing Summary</b></a></li>
                    <li><a data-toggle="tab" href="#menu2"><b>Summary For Actual Bills</b></a></li>
                </ul>

                <div id="home" style="color: black">
                    <div class="panel-body">
                        <asp:Panel ID="Panel1" runat="server" CssClass="panel panel-primary" Style="border-color: gray; background: #f6f3ff">
                            <br />
                            <div class="container-fluid">
                                <div class="row">
                                    <div class=" col-md-2 col-xs-12">
                                        <b>Select Month :</b><span class="text-red">*</span>
                                        <asp:TextBox ID="txt_month_year" Class="form-control date-picker" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                        <b>Client Name :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_client" DataValueField="client_code" DataTextField="client_name" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <%--<div class="col-lg-2 col-md-2 col-sm-3 col-xs-12" visible="false">
                                <b>Billing Type :</b>
                                <asp:DropDownList ID="billing_type" runat="server" CssClass="form-control" AutoPostBack="true" >
                                </asp:DropDownList>
                            </div>--%>
                                    <div class="col-sm-2 col-xs-12 text-left">
                                        <b>Billing Cycle</b>
                                        <asp:Label ID="Label1" runat="server" ForeColor="Red" Text=" * "></asp:Label>
                                        <asp:TextBox ID="txt_billing_cycle" ReadOnly="true" runat="server" class="form-control text_box"></asp:TextBox><br />
                                    </div>
                                </div>
                                <br />
                                <br />
                            </div>
                        </asp:Panel>
                    </div>
                    <br />
                    <br />
                    <div class="container-fluid">

                        <asp:Panel ID="Panel2" runat="server" CssClass="grid-view" ScrollBars="Auto">
                            <div class="row text-center">
                                <h3>Agreement Bills Summary</h3>
                            </div>
                            <asp:GridView ID="gv_client_billing" runat="server" ForeColor="#333333"
                                OnPreRender="gv_client_billing_PreRender"
                                OnRowDataBound="gv_client_billing_RowDataBound"
                                class="table" GridLines="Both" AutoGenerateColumns="False" Width="100%">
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
                                    <asp:BoundField DataField="Manpower" HeaderText="Manpower" SortExpression="Manpower" />
                                    <asp:BoundField DataField="Material" HeaderText="Material" SortExpression="Material" />
                                    <asp:BoundField DataField="Conveyance" HeaderText="Conveyance" SortExpression="Conveyance" />
                                    <asp:BoundField DataField="DeepClean" HeaderText="Deep Clean" SortExpression="DeepClean" />
                                    <asp:BoundField DataField="PestControl" HeaderText="Pest Control" SortExpression="PestControl" />
                                    <asp:BoundField DataField="MachineRental" HeaderText="Machine Rental" SortExpression="MachineRental" />
                                    <asp:BoundField DataField="Arrears" HeaderText="Arrears" SortExpression="Arrears" />
                                    <asp:BoundField DataField="RMService" HeaderText="R & M Service" SortExpression="RMService" />
                                    <asp:BoundField DataField="AdministrativeExpense" HeaderText="Administrative Expense" SortExpression="AdministrativeExpense" />
                                    <asp:BoundField DataField="OTBilling" HeaderText="OT Billing" SortExpression="OTBilling" />
                                    <asp:BoundField DataField="ShiftwiseBilling" HeaderText="Shiftwise Billing" SortExpression="ShiftwiseBilling" />

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                    <br />
                    <br />
                    <div class="container-fluid">


                        <div class="container">
                            <%--<div class="row text-center">
                                            <h3><b>Selected Month Client Bills History</b></h3>
                                        </div> --%>
                            <asp:Panel ID="panel_billing_status" runat="server" CssClass="grid-view" ScrollBars="Auto">

                                <div class="row text-center">
                                    <h3>Bill Summary For Selected Month</h3>
                                </div>


                                <asp:GridView ID="gv_billing_status" runat="server" ForeColor="#333333"
                                    OnPreRender="gv_billing_status_PreRender"
                                    OnRowDataBound="gv_billing_status_RowDataBound"
                                    class="table" GridLines="Both" AutoGenerateColumns="False" Width="100%">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#337AB7" Font-Bold="True" ForeColor="White" Width="50" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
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
                                  
                                        <%--<asp:BoundField DataField="ID" HeaderText="ID" SortExpression="ID" />--%>
                                         <asp:BoundField DataField="Id" HeaderText="ID" SortExpression="Id" />
                                        <asp:BoundField DataField="month" HeaderText="Month" SortExpression="month" />
                                        <asp:BoundField DataField="billing_name" HeaderText="Billing Type" SortExpression="billing_name" />
                                        <asp:BoundField DataField="zone" HeaderText="Region" SortExpression="zone" />
                                        <asp:BoundField DataField="billing_wise" HeaderText="Billing Category" SortExpression="billing_wise" />
                                        <asp:BoundField DataField="state" HeaderText="State Name" SortExpression="state" />
                                        <asp:BoundField DataField="invoice_no" HeaderText="Invoice No" SortExpression="invoice_no" />
                                        <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                                       <%-- <asp:BoundField DataField="remark_history" HeaderText="remark" SortExpression="remark_history" />--%>
                                         <asp:TemplateField HeaderText="Remark">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_rkhistory" runat="server"  TextMode="MultiLine"  Text='<%#Eval("remark")%>'></asp:TextBox>
                                        </ItemTemplate>
                            </asp:TemplateField>
                                        <asp:BoundField DataField ="remark_by" HeaderText="Remark By" SortExpression="remark_by" />

                                        <%--<asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btn_close" Text="Close" runat="server" OnCommand="btn_close_Command" OnClientClick="return confirm('Are you sure you want to Reject this Record?');" CssClass="btn btn-primary" Style="color:white"></asp:LinkButton>
                                                </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Remark">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_remark" runat="server" TextMode="MultiLine" ></asp:TextBox>
                                                </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                          <div  class="row text-center" >
                                    <asp:Button ID="btn_submit" runat="server" class="btn btn-large" width="06%" OnClick="btn_submit_Click" OnClientClick="return validate_pay();" Text="Submit"  />
                                </div>

                    </div>
                    <div class="container-fluid">


                        <div class="container">
                            <%--<div class="row text-center">
                                            <h3><b>Previous Month Client Bills History</b></h3>
                                        </div> --%>
                            <asp:Panel ID="Panel_billing_previous_status" runat="server" CssClass="grid-view" ScrollBars="Auto">

                                <div class="row text-center">
                                    <h3>Bill Summary For Previous Month</h3>
                                </div>


                                <asp:GridView ID="gv_billing_previous_status" runat="server" HorizontalAlign="Right" ForeColor="#333333"
                                    OnPreRender="gv_billing_previous_status_PreRender"
                                    OnRowDataBound="gv_billing_previous_status_RowDataBound"
                                    class="table" GridLines="Both" AutoGenerateColumns="False" Width="100%">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#337AB7" Font-Bold="True" ForeColor="White" Width="50" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No.">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <%-- <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" />--%>
                                        <asp:BoundField DataField="month" HeaderText="Month" SortExpression="month" />
                                        <asp:BoundField DataField="billing_name" HeaderText="Billing Type" SortExpression="billing_name" />
                                        <asp:BoundField DataField="zone" HeaderText="Region" SortExpression="zone" />
                                        <asp:BoundField DataField="billing_wise" HeaderText="Billing Category" SortExpression="billing_wise" />
                                        <asp:BoundField DataField="state" HeaderText="State Name" SortExpression="state" />
                                        <asp:BoundField DataField="invoice_no" HeaderText="Invoice No" SortExpression="invoice_no" />
                                        <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                                       <asp:BoundField DataField="remark" HeaderText="Remark" SortExpression="remark" />
                                       <asp:BoundField DataField="remark_by" HeaderText="Remark By" SortExpression="remark_by" />
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>

                    </div>
                </div>

                <br />
                <br />

                <div id="menu2" style="color: black">
                    <div class="panel-body">
                        <asp:Panel ID="Panel3" runat="server" CssClass="panel panel-primary" Style="border-color: gray; background: #f6f3ff">
                            <br />
                            <div class="container-fluid">
                                <div class="row">
                                    <div class=" col-md-2 col-xs-12">
                                        <b>Select Month :</b><span class="text-red">*</span>
                                        <asp:TextBox ID="txt_month_year1" Class="form-control date-picker" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-lg-2 col-md-2 col-sm-3 col-xs-12">
                                        <b>Client Name :</b><span class="text-red">*</span>
                                        <asp:DropDownList ID="ddl_client1" DataValueField="client_code" DataTextField="client_name" OnSelectedIndexChanged="ddl_client1_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <%--<div class="col-lg-2 col-md-2 col-sm-3 col-xs-12" visible="false">
                                <b>Billing Type :</b>
                                <asp:DropDownList ID="billing_type" runat="server" CssClass="form-control" AutoPostBack="true" >
                                </asp:DropDownList>
                            </div>--%>
                                    <div class="col-sm-2 col-xs-12 text-left">
                                        <b>Billing Cycle</b>
                                        <asp:Label ID="label2" runat="server" ForeColor="Red" Text=" * "></asp:Label>
                                        <asp:TextBox ID="txt_billing_cycle1" ReadOnly="true" runat="server" class="form-control text_box"></asp:TextBox><br />
                                    </div>
                                </div>
                                <br />
                                <br />
                            </div>
                        </asp:Panel>
                    </div>
                    <br />
                    <br />
                    <div class="container-fluid">

                        <asp:Panel ID="Panel4" runat="server" CssClass="grid-view" ScrollBars="Auto">

                            <div class="row text-center">
                                <h3>Actual Bills Summary</h3>
                            </div>
                            <asp:GridView ID="gv_client_billing1" runat="server" ForeColor="#333333"
                                OnPreRender="gv_client_billing1_PreRender"
                                OnRowDataBound="gv_client_billing1_RowDataBound" 
                                class="table" GridLines="Both" AutoGenerateColumns="False" Width="100%">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"  />
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                <Columns>
                                    <asp:BoundField DataField="Manpower" HeaderText="Manpower" SortExpression="Manpower"/>
                                    <asp:BoundField DataField="Material" HeaderText="Material" SortExpression="Material"/>
                                    <asp:BoundField DataField="Conveyance" HeaderText="Conveyance" SortExpression="Conveyance"/>
                                    <asp:BoundField DataField="DeepClean" HeaderText="Deep Clean" SortExpression="DeepClean"/>
                                    <asp:BoundField DataField="PestControl" HeaderText="Pest Control" SortExpression="PestControl"/>
                                    <asp:BoundField DataField="MachineRental" HeaderText="Machine Rental" SortExpression="MachineRental"/>
                                    <asp:BoundField DataField="Arrears" HeaderText="Arrears" SortExpression="Arrears"/>
                                    <asp:BoundField DataField="RMService" HeaderText="R & M Service" SortExpression="RMService"/>
                                    <asp:BoundField DataField="AdministrativeExpense" HeaderText="Administrative Expense" SortExpression="AdministrativeExpense"/>
                                    <asp:BoundField DataField="OTBilling" HeaderText="OT Billing" SortExpression="OTBilling"/>
                                    <asp:BoundField DataField="ShiftwiseBilling" HeaderText="Shiftwise Billing" SortExpression="ShiftwiseBilling"/>

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                    <br />
                    <br />
                    <div class="container">
                        <%--<div class="row text-center">
                                            <h3><b>Previous Month Client Bills History</b></h3>
                                        </div> --%>
                        <asp:Panel ID="Panel5" runat="server" CssClass="grid-view" ScrollBars="Auto">

                            <div class="row text-center">
                                <h3>Actual Bills Summary</h3>
                            </div>


                            <asp:GridView ID="gv_actual_bills" runat="server" HorizontalAlign="Right" ForeColor="#333333"
                                OnPreRender="gv_actual_bills_PreRender"
                                OnRowDataBound="gv_actual_bills_RowDataBound"
                                class="table" GridLines="Both" AutoGenerateColumns="False" Width="100%">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#337AB7" Font-Bold="True" ForeColor="White" Width="50" />
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No.">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="month" HeaderText="Month" SortExpression="month" />
                                    <asp:BoundField DataField="billing_name" HeaderText="Billing Type" SortExpression="billing_name" />
                                    <asp:BoundField DataField="zone" HeaderText="Region" SortExpression="zone" />
                                    <asp:BoundField DataField="billing_wise" HeaderText="Billing Category" SortExpression="billing_wise" />
                                    <asp:BoundField DataField="state" HeaderText="State Name" SortExpression="state" />
                                    <asp:BoundField DataField="invoice_no" HeaderText="Invoice No" SortExpression="invoice_no" />
                                    <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
