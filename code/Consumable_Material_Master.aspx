<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Consumable_Material_Master.aspx.cs" Inherits="Consumable_Material_Master" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Consumable Material Master</title>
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

        function unblock() {
            $.unblockUI();
        }

        function C_validation() {

            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;

            if (Selected_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            var ddl_material = document.getElementById('<%=ddl_material.ClientID %>');
            var Selected_ddl_material = ddl_material.options[ddl_material.selectedIndex].text;

            if (Selected_ddl_material == "Select") {
                alert("Please Select Material Type");
                ddl_material.focus();
                return false;
            }

            var txt_material_name = document.getElementById('<%=txt_material_name.ClientID %>');
            if (txt_material_name.value == "") {
                alert("Please Add MMaterial Name");
                txt_material_name.focus();
                return false;
            }

            var ddl_unit = document.getElementById('<%=ddl_unit.ClientID %>');
            var Selected_ddl_unit = ddl_unit.options[ddl_unit.selectedIndex].text;

            if (Selected_ddl_unit == "Select") {
                alert("Please Select Unit");
                ddl_unit.focus();
                return false;
            }

            return true;
        }

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=gv_consumable_master.ClientID%>').DataTable({
                "responsive": true,
                "sPaginationType": "full_numbers",
                scrollY: "210px",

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
               .appendTo('#<%=gv_consumable_master.ClientID%>_wrapper .col-sm-6:eq(0)');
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
                        <div style="text-align: center; color: #fff; font-size: small;"><b>Consumable Material Master</b></div>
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

                            <div class="col-sm-2 col-xs-12">
                                <b>Client Name :</b><span class="text-red"> *</span>

                                <asp:DropDownList ID="ddl_client" runat="server" class="form-control" Width="100%" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Material Type :</b><span class="text-red"> *</span>

                                <asp:DropDownList ID="ddl_material" runat="server" CssClass="form-control pr_state js-example-basic-single text_box" Width="100%" AutoPostBack="true">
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
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Material Name :</b><span class="text-red"> *</span>

                                <asp:TextBox ID="txt_material_name" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="col-sm-2 col-xs-12">
                                <b>Unit :</b>

                                <asp:DropDownList ID="ddl_unit" runat="server" CssClass="form-control pr_state js-example-basic-single text_box" Width="100%" AutoPostBack="true">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Bottle</asp:ListItem>
                                    <asp:ListItem Value="2">Box</asp:ListItem>
                                    <asp:ListItem Value="3">BUCKET</asp:ListItem>
                                    <asp:ListItem Value="4">Can</asp:ListItem>
                                    <asp:ListItem Value="5">EA</asp:ListItem>
                                    <asp:ListItem Value="6">KG</asp:ListItem>
                                    <asp:ListItem Value="7">KM</asp:ListItem>
                                    <asp:ListItem Value="8">Liter</asp:ListItem>
                                    <asp:ListItem Value="9">Millilitre</asp:ListItem>
                                    <asp:ListItem Value="10">NA</asp:ListItem>
                                    <asp:ListItem Value="11">NO.</asp:ListItem>
                                    <asp:ListItem Value="12">PACKET</asp:ListItem>
                                    <asp:ListItem Value="13">Pair</asp:ListItem>
                                    <asp:ListItem Value="14">PCS</asp:ListItem>
                                    <asp:ListItem Value="15">PKT</asp:ListItem>
                                    <asp:ListItem Value="16">QTY</asp:ListItem>
                                    <asp:ListItem Value="17">RFT</asp:ListItem>
                                    <asp:ListItem Value="18">SQFT</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 col-xs-12" style="visibility: hidden">
                                <b>id :</b>

                                <asp:TextBox ID="txt_id" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                    </div>
                </asp:Panel>
                <div class="row text-center">
                    <asp:Button ID="btn_save" runat="server" Text=" Save " class="btn btn-primary" OnClientClick="return C_validation();" OnClick="btn_save_Click" />
                    <asp:Button ID="btn_update" runat="server" class="btn btn-primary" Text=" Update " OnClientClick="return C_validation();" OnClick="btn_update_Click" />
                    <asp:Button ID="btn_delete" runat="server" class="btn btn-primary" Text=" Delete " OnClientClick="return C_validation();" OnClick="btn_delete_Click" />
                    <asp:Button ID="btn_close" runat="server" Text="Clear" OnClick="btn_close_click" class="btn btn-primary" />
                </div>
            </div>
            <div class="container-fluid">
                <asp:Panel ID="Panel3" runat="server" CssClass="grid-view">
                    <div style="height: 400px; overflow: auto">
                        <asp:GridView ID="gv_consumable_master" class="table" runat="server" BackColor="White" ForeColor="#333333" CellPadding="1" Font-Size="X-Small"
                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" DataKeyNames="id" OnPreRender="gv_consumable_master_PreRender"
                            OnSelectedIndexChanged="gv_consumable_master_SelectedIndexChanged"
                            OnRowDataBound="gv_consumable_master_RowDataBound" AutoGenerateColumns="False">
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
                                <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />
                                <asp:TemplateField HeaderText="Sr No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                <asp:BoundField DataField="material_type" HeaderText="Material Type" SortExpression="material_type" />
                                <asp:BoundField DataField="MATERIAL_NAME" HeaderText="Material_Name" SortExpression="MATERIAL_NAME" />
                                <asp:BoundField DataField="unit" HeaderText="Unit" SortExpression="unit" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>
            </div>

        </asp:Panel>
    </div>
</asp:Content>
