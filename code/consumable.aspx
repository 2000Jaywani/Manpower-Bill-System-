<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="consumable.aspx.cs" Inherits="consumable" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Consumable Material Details</title>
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
    <script src="Scripts/sweetalert.min.js"></script>
    <link href="css/sweetalert.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">

        function material_approve_validation() {

            var isValid_re = false; {

                var gridView3 = document.getElementById('<%= gv_consumable.ClientID %>');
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

        function unblock() {
            $.unblockUI();
        }

        $(document).ready(function () {
            $(document).on("Keyup", function () {
                SearchGrid('<%=gv_consumable.ClientID%>');
            });

            $('[id*=chk_header_material]').click(function () {
                $("[id*='chk_record_material']").attr('checked', this.checked);
            });


        });

        function pageLoad() {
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

            region_validation();
        }

        $(document).ready(function () {
            $('.date-picker1').datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: "1950",
                maxDate: 0,
                showButtonPanel: true,
                dateFormat: 'dd/mm/yy',

            });
            $(".date-picker1").attr("readonly", "true");
        });


        function isNumber_dot(evt) {
            if (null != evt) {
                evt = (evt) ? evt : window.event;
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode < 46 || charCode > 46)) {
                    return false;
                }
            }
        }

        function region_validation() {
            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].value;
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;
            if (Selected_ddl_client == "Piramal Capital & Housing Finance Limited" || Selected_ddl_client == "BAJAJ ALLIANZ GENERAL INSURANCE COMPANY LTD.") {
                $(".region").show();
            }
            else { $(".region").hide(); }
        }

        function C_validation() {

            var txt_month = document.getElementById('<%=txt_month.ClientID %>');

            if (txt_month.value == "") {
                alert("Please Select Month And Year");
                txt_month.focus();
                return false;
            }

            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;

            if (Selected_ddl_state == "Select") {
                alert("Please Select State Name");
                ddl_state.focus();
                return false;
            }

            var ddl_unit_name = document.getElementById('<%=ddl_unit_name.ClientID %>');
            var Selected_ddl_unit_name = ddl_unit_name.options[ddl_unit_name.selectedIndex].text;

            if (Selected_ddl_unit_name == "Select") {
                alert("Please Select Branch Name");
                ddl_unit_name.focus();
                return false;
            }
        }

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_consumable.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_consumable.ClientID%>_wrapper .col-sm-6:eq(0)');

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
<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="server">
    <div class="container-fluid">
        <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
        <asp:Panel ID="Panel1" runat="server" CssClass="panel panel-primary" Style="background-color: #f6f3ff;">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="text-align: center; color: #fff; font-size: small;"><b>Consumable Material Delivery Status</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
            <div class="panel-body">
                <asp:Panel ID="panel2" runat="server" CssClass="panel panel-primary" Style="background: beige; border-color: #c4c0c0">
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-sm-2 col-xs-12 text-left">
                                <b>Month :</b><span class="text-red"> *</span>
                                <asp:TextBox ID="txt_month" runat="server" class="form-control date-picker" Width="100%"></asp:TextBox>
                            </div>

                            <div class="col-sm-2 col-xs-12">
                                <b>Client Name :</b><span class="text-red"> *</span>
                                <asp:DropDownList ID="ddl_client" runat="server" class="form-control" Width="100%" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" onchange="region_validation()" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-2 col-xs-12 region">
                                <b>Region :</b><span class="text-red"> *</span>
                                <asp:DropDownList ID="ddl_region" runat="server" CssClass="form-control" Width="100%" OnSelectedIndexChanged="ddl_region_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-2 col-xs-12">
                                <b>State Name :</b><span class="text-red"> *</span>
                                <asp:DropDownList ID="ddl_state" runat="server" CssClass="form-control" Width="100%" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-2 col-xs-12">
                                <b>Branch Name :</b><span class="text-red"> *</span>
                                <asp:DropDownList ID="ddl_unit_name" runat="server" CssClass="form-control" Width="100%" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <br />
                            <div class="col-sm-2 col-xs-10">
                                <asp:Button ID="btn_process" runat="server" Text="Process" OnClick="btn_process_Click" class="btn btn-primary" OnClientClick="return C_validation();" />
                            </div>

                        </div>
                        <br />
                    </div>
                </asp:Panel>
            </div>
            <div class="container-fluid">
                <asp:Panel ID="panel_gv" runat="server">
                    <asp:GridView ID="gv_consumable" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnPreRender="gv_consumable_PreRender" OnRowDataBound="gv_consumable_RowDataBound1">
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
                                    <asp:LinkButton ID="btn_delete1" runat="server" CausesValidation="false" AutoPostBack="true" CommandArgument='<%# Eval("id") %>' OnCommand="btn_delete_Command1" OnClientClick="return confirm('Are you sure you want to delete this Record?');">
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
                            <asp:BoundField DataField="month_year" HeaderText="Month" SortExpression="month_year" />
                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                            <asp:BoundField DataField="region" HeaderText="Region" SortExpression="region" />
                            <asp:BoundField DataField="state" HeaderText="State" SortExpression="state" />
                            <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                            <asp:TemplateField HeaderText="Material Type">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddl_material_name" runat="server" CssClass="form-control droplist" Width="100" AutoPostBack="true">
                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                        <asp:ListItem Value="1">Chemicals</asp:ListItem>
                                        <asp:ListItem Value="2">Housekeeping Materials</asp:ListItem>
                                        <asp:ListItem Value="3">Uniform</asp:ListItem>
                                        <asp:ListItem Value="4">Pantry Jacket</asp:ListItem>
                                        <asp:ListItem Value="5">Apron</asp:ListItem>
                                        <asp:ListItem Value="6">Shoes</asp:ListItem>
                                        <asp:ListItem Value="7">ID Card</asp:ListItem>
                                        <asp:ListItem Value="8">Machine</asp:ListItem>
                                        <asp:ListItem Value="9">Other</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Dispatch Date">
                                <ItemTemplate>
                                    <asp:TextBox ID="txt_bill_date" CssClass="form-control date-picker1" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FILE (Only JPG, PNG,JPEG and PDF files will be uploaded.)">
                                <ItemTemplate>
                                    <asp:FileUpload ID="document_file" runat="server" meta:resourcekey="photo_uploadResource1" CssClass="text_box" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="file" HeaderText="Uploaded File (Yes/No)" SortExpression="file" />
                            <asp:TemplateField HeaderText="DOWNLOAD">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnk_material_challan_download" runat="server" Width="100%" CausesValidation="false" Text="DOWNLOAD" Style="color: white" OnCommand="lnk_material_challan_download_Command" CommandArgument='<%# Eval("consumable_file")%>' CssClass="btn btn-primary"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remark">
                                <ItemTemplate>
                                    <asp:TextBox ID="txt_remark" runat="server" MaxLength="50" class="form-control text_box" Text='<%# Eval("remark") %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
                <div class="row text-center">
                    <asp:Button ID="btn_save" runat="server" Text="Save" class="btn btn-primary" OnClick="btn_save_Click" OnClientClick="return material_approve_validation();" />
                    <asp:Button ID="btn_upload" runat="server" Text="Upload" class="btn btn-primary" OnClick="btn_upload_Click" OnClientClick="return material_approve_validation();" />
                </div>
            </div>
            <div class="container-fluid" style="overflow: auto; height: 150px; width: auto;">
                <asp:Panel ID="panel_load" runat="server">
                    <%-- ON Load Grid --%>
                    <asp:GridView ID="gv_load" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" AutoGenerateColumns="False" OnPreRender="gv_load_PreRender" OnRowDataBound="gv_load_RowDataBound">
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
                                    <asp:LinkButton ID="btn_delete" runat="server" CausesValidation="false" AutoPostBack="true" CommandArgument='<%# Eval("id") %>' OnCommand="btn_delete_Command" OnClientClick="return confirm('Are you sure you want to delete this Record?');">
                                        <img alt="" height="15"  src="Images/delete_icon.png" width="15" /></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="month_year" HeaderText="Month" SortExpression="month_year" />
                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                            <asp:BoundField DataField="region" HeaderText="Region" SortExpression="region" />
                            <asp:BoundField DataField="state" HeaderText="State" SortExpression="state" />
                            <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                            <asp:BoundField DataField="material_type" HeaderText="Material Type" SortExpression="material_type" />
                            <asp:BoundField DataField="dispatch_date" HeaderText="Dispatch Date" SortExpression="dispatch_date" />
                            <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                            <asp:BoundField DataField="consumable_file" HeaderText="File Name" SortExpression="consumable_file" />
                            <asp:BoundField DataField="remark" HeaderText="Remark" SortExpression="remark" />
                        </Columns>
                    </asp:GridView>
                    <%-- END --%>
                </asp:Panel>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
