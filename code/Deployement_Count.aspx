<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Deployement_Count.aspx.cs" Inherits="Deployement_Count" %>--%>

<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Deployement_Count.aspx.cs" EnableEventValidation="false"  Inherits="Deployement_Count" %>
<%--<%@ Register Assembly="AjaxControlToolkit" MasterPageFile="~/MasterPage.master" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Deployement Count Details</title>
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
    <script type="text/javascript">
        </script>
    <style>
        .text_box {
            margin-top: 7px;
        }
    </style>
      <script type="text/javascript">

          $(document).ready(function () {
              $(".date-pickers").datepicker({
                  changeMonth: true,
                  changeYear: true,
                  showButtonPanel: true,
                  dateFormat: 'dd/mm/yy',
                  yearRange: '1950',
                  minDate: 0
                  //onSelect: function (selected) {
                  //    $(".date_join").datepicker("option", "minDate", selected)
                  //}

              });


              $(".date-pickers").attr("readonly", "true");

    var table = $('#<%=Gv_pending.ClientID%>').DataTable({
                scrollY: "310px", buttons: [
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
               .appendTo('#<%=Gv_pending.ClientID%>_wrapper .col-sm-6:eq(0)');

           
         $.fn.dataTable.ext.errMode = 'none';
         
         });

</script>
   
                  
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">
        <asp:Panel ID="Panel3" runat="server" CssClass="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Deployement Count Details </b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
                </div>
            </asp:Panel>
            </div>
    <div class="panel-body">
<%--                <div class="container-fluid">--%>
                    <div class="container-fluid"  style="border: 1px solid #ddd9d9; background: #f3f1fe;  margin-left:-10px; margin-right:-10px; padding:20px 20px 20px 20px; margin-bottom:15px; border-radius: 10px;margin-bottom:20px;">
                <div class="row">
                          <div class="col-sm-2 col-xs-12">
                            <b>Client Name:</b>
                              <asp:DropDownList runat="server" ID="ddl_client" CssClass="form-control" Width="100%"   OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                         </div>

                         <div class="col-sm-2 col-xs-12">
                       <b> State :</b>
                        <asp:DropDownList ID="ddl_state" runat="server" class="form-control" Width="100%"  OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                    </div>  

                        <div class="col-sm-2 col-xs-12">
                           <b> Unit Name:</b>
                            <asp:DropDownList ID="ddl_unit" runat="server" CssClass="form-control" Width="100%"  >
                         </asp:DropDownList>
                        </div>
                    <br />
                <div >
                        <asp:Button ID="Button_show" runat="server" Text="Show" class="btn btn-primary" OnClick="btn_show_click"/>

             &nbsp;&nbsp;&nbsp;<asp:Button ID="btnclose" runat="server" class="btn btn-danger"   OnClick="btnclose_Click" Text="Close" CausesValidation="False" />
                   
                        </div>
                        </div>
                        </div>
                    </div>
    <%--//gridview--%>
                 <div class="container-fluid" style="background: white; border-radius: 10px;  border: 1px solid white">
       
                   <asp:Panel ID="Panel20" runat="server" Style="overflow-x: auto;">
                    <asp:GridView ID="Gv_pending" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None"  BorderWidth="1px" CellPadding="1"
                        OnRowDataBound="Gv_pending_RowDataBound" OnPreRender="Gv_pending_PreRender"  AutoGenerateColumns="False" Width="100%"  >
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
                        <asp:BoundField DataField="client_Name" HeaderText="Client Name" SortExpression="client_Name" />
                        <asp:BoundField DataField="STATE_NAME" HeaderText="State Name"
                            SortExpression="STATE_NAME" />
                        <asp:BoundField DataField="UNIT_NAME" HeaderText="Branch Name"
                            SortExpression="UNIT_NAME" />
                         <%--<asp:BoundField DataField="employee_assign" HeaderText="employee_assign"
                            SortExpression="employee_assign" />
                        --%>
                       
                        <asp:BoundField DataField="Emp_count" HeaderText="Total Employee Count" SortExpression="Emp_count" />
                        <asp:BoundField DataField="File_No" HeaderText="Remaining Employee Count" SortExpression="File_No" />
                        <asp:BoundField DataField="branch_status" HeaderText="Branch Status" SortExpression="branch_status" />

                           </Columns>
                        </asp:GridView>
                     </asp:Panel>
                  </div>
               </div>
</asp:Content>


    