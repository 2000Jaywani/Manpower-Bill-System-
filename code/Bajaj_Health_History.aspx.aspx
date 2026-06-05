<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="Bajaj_Health_History.aspx.cs" Inherits="Bajaj_Health_History" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Bajaj Health History</title>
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
    <%--    //<select></select>--%>
  
    <link href="assets/bower_components/select2/dist/css/select2.min.css" rel="stylesheet" type="text/css" />
    <link href="assets/bower_components/select2/dist/css/select2.css" rel="stylesheet" type="text/css"/>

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
    <script type="text/javascript" src="../assets/bower_components/select2/dist/js/select2.full.min.js" type="text/javascript"></script>
    
    <link href="css/select2.min.css" rel="stylesheet" />
    <script src="js/select2.min.js"></script>

    <script type="text/javascript">
        function pageLoad(sender, args) {
            $(".ddl").select2();
        }
        $(document).ready(function () {
            $('.ddl').select2()
        });
</script>
    <script type="text/javascript">
        function unblock() {
            $.unblockUI();
        }
        $(document).ready(function () {
            // prospect meet report
           

            var table = $('#<%=gv_Health_History.ClientID%>').DataTable({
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
                .appendTo('#<%=gv_Health_History.ClientID%>_wrapper .col-sm-6:eq(0)');

            $.fn.dataTable.ext.errMode = 'none';

            // prospect meet report
        });

           


        function health_history() {

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;

        }

        function openWindow() {
            window.open("html/Bajaj_Health_history.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }





    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#ddl_branch").select2({
                placeholder: "Select an option",
                allowClear: true
            });
        });


 </script>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Panel1" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>ZM-CM-RM Hierarchy</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                       <div class="col-sm-2 text-right" style="text-align:right">
                        <asp:LinkButton ID="link_rejoin" runat="server"  OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image13" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                 </div>
            </div>
        </asp:Panel>
        
        <div class="container-fluid" style="background: #f3f1fe; border-radius: 10px; border: 1px solid white">
            <br />
            
             <div class="row">
            <div class="col-sm-2 col-xs-12 text-left col-md-offset-2">
                  <asp:UpdatePanel ID="updatePanel1" runat="server">
          <ContentTemplate>
                <b>Select Zonal Manager</b>
                <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="*"></asp:Label>
                <asp:DropDownList ID="ddl_zmlist" runat="server" CssClass="form-control ddl "  AutoPostBack="true" OnSelectedIndexChanged="ddl_zmlist_SelectedIndexChanged"  Width="80%">
                </asp:DropDownList>
                </ContentTemplate>
                <Triggers>
             <asp:AsyncPostBackTrigger ControlID="ddl_zmlist"  EventName="SelectedIndexChanged" />
                </Triggers>

</asp:UpdatePanel>

 </div>
            <div class="col-sm-2 col-xs-12 text-left">
                  <asp:UpdatePanel ID="updatePanell" runat="server">
          <ContentTemplate>
                <b>Select Branch</b>
                <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="*"></asp:Label>
                <asp:DropDownList ID="ddl_branch" runat="server" CssClass="form-control ddl" AutoPostBack="true" OnSelectedIndexChanged="ddl_branch_SelectedIndexChanged" Width="80%">
                </asp:DropDownList>
              </ContentTemplate>
                <Triggers>
             <asp:AsyncPostBackTrigger ControlID="ddl_branch"  EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
            </div>
            <div class="col-sm-2 col-xs-12 text-left">
                 <asp:UpdatePanel ID="updatePanel2" runat="server">
          <ContentTemplate>
                <b>Select Cluster</b>
                <asp:Label ID="Label2" runat="server" ForeColor="Red" Text="*"></asp:Label>
                <asp:DropDownList ID="ddl_clust" runat="server" CssClass="form-control ddl" AutoPostBack="true" OnSelectedIndexChanged="ddl_clust_SelectedIndexChanged" Width="80%">
                    <%-- <asp:ListItem Value="0">ALL</asp:ListItem>--%>
                </asp:DropDownList>
              </ContentTemplate>
                <Triggers>
             <asp:AsyncPostBackTrigger ControlID="ddl_clust" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
            </div>
            <div class="col-sm-2 col-xs-12 text-left">
                 <asp:UpdatePanel ID="updatePanell3" runat="server">
          <ContentTemplate>
                <b>Select RM</b>
                <asp:Label ID="Label4" runat="server" ForeColor="Red" Text="*"></asp:Label>
                <asp:DropDownList ID="ddl_Rm" runat="server" CssClass="form-control ddl" AutoPostBack="true" OnSelectedIndexChanged="ddl_Rm_SelectedIndexChanged"   Width="80%">
                </asp:DropDownList>
              </ContentTemplate>
                <Triggers>
<%--                <asp:AsyncPostBackTrigger ControlID="ddl_zmlist" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="ddl_clust" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="ddl_branch" EventName="SelectedIndexChanged" />--%>
                <asp:AsyncPostBackTrigger ControlID="ddl_Rm" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
            </div>
   <%--    <asp:Button ID="Button1" runat="server" class="btn btn-large" OnClick="btn_tally_report_Click"  Text="Report" OnClientClick="return Valid_date()" />
               </div>  --%>

           
               </div>
            <br />
             <br />
               
                      <%-- <div class="col-sm-2 col-xs-12 text-left">
             <b>Select Designation</b>
             <asp:Label ID="Label5" runat="server" ForeColor="Red" Text="*"></asp:Label>
             <asp:DropDownList ID="ddl_designation" runat="server" CssClass="form-control text_box" Width="80%"  OnSelectedIndexChanged="ddl_designation_SelectedIndexChanged" AutoPostBack="true">
                                     
                                    </asp:DropDownList>
     
         </div>--%>
            <%-- <div class="col-sm-2 col-xs-12 text-left">
             <b>Select Employee</b>
             <asp:Label ID="Label6" runat="server" ForeColor="Red" Text="*"></asp:Label>
             <asp:DropDownList ID="ddl_empl" runat="server" CssClass="form-control text_box"  OnSelectedIndexChanged="ddl_empl_SelectedIndexChanged" AutoPostBack="true" Width="80%">
             <asp:ListItem Value="0">Select</asp:ListItem>
             </asp:DropDownList>    
         </div>--%>
        
  <div class="row">
        <asp:Panel ID="Panel20" class="table" runat="server" Style="overflow-x: auto; height: 500PX">
               <asp:UpdatePanel ID="updatePanel4" runat="server">
          <ContentTemplate>
            <asp:GridView ID="gv_Health_History" class="table" runat="server" CellPadding="4"
                 DataKeyNames="zm_name"
                         OnPreRender="gv_Health_History_PreRender"
                        OnRowDataBound="gv_Health_History_RowDataBound" 
                        AutoGenerateColumns="False" Width="100%" ForeColor="#333333" GridLines="None" >
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" ForeColor="White" Font-Bold="True" />
                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" CssClass="text-uppercase" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle ForeColor="#333333" BackColor="#F7F6F3" />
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
                            
                    <asp:BoundField DataField="Login_id" HeaderText="ZM Code" />
                    <asp:BoundField DataField="zm_name" HeaderText="ZM Name" />
                    <asp:BoundField DataField="unit_name" HeaderText="Branch" />
                    <asp:BoundField DataField="cluster_code" HeaderText="Cluster_code" />
                    <asp:BoundField DataField="cluster_name" HeaderText="Cluster Name" />
                    <asp:BoundField DataField="emp_code" HeaderText="RM code" />
                    <asp:BoundField DataField="rm_name" HeaderText="RM Name" />
                    

                </Columns>

            </asp:GridView>
                                 

                </ContentTemplate>
                <Triggers>
             <asp:AsyncPostBackTrigger ControlID="gv_Health_History"  EventName="SelectedIndexChanged" />
                                 <asp:AsyncPostBackTrigger ControlID="ddl_zmlist"  EventName="SelectedIndexChanged" />

                                 <asp:AsyncPostBackTrigger ControlID="ddl_branch"  EventName="SelectedIndexChanged" />

                                 <asp:AsyncPostBackTrigger ControlID="ddl_clust"  EventName="SelectedIndexChanged" />
                                 <asp:AsyncPostBackTrigger ControlID="ddl_Rm"  EventName="SelectedIndexChanged" />

                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
        </div> 



        </div> </div>

    
</asp:Content>

