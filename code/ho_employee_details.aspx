<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ho_employee_details.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="zm_employee_details" EnableEventValidation="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>HO Desk</title>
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
    <script type="text/javascript">
        function unblock() {
            $.unblockUI();
        }
        function openWindow() {
            window.open("html/reliance_image_upload.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';

            var table = $('#<%=gv_emp_details.ClientID%>').DataTable({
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
              .appendTo('#<%=gv_emp_details.ClientID%>_wrapper .col-sm-6:eq(0)');

            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: "1990:+0",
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
        });

        function kyc_date_val() {

            var txt_date = document.getElementById('<%=txt_date.ClientID %>');

            if (txt_date.value == "") {
                alert("Please Select Month/Year");
                txt_date.focus();
                return false;
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel_heading" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-lg-11 col-md-11 col-sm-11 col-xs-12">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>HO Desk</b> </div>
                    </div>
                    <div class="col-lg-1 col-md-1 col-sm-1 col-xs-12 text-right">
                        <asp:LinkButton ID="panImgLnkBtn" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div class="panel-body">
            <div class="row">

                <div id="Div1" class="col-sm-1 col-xs-12 " runat="server">
                    <b>Zone Name:</b>
                    <asp:DropDownList ID="ddl_zone" runat="server" class="form-control" OnSelectedIndexChanged="ddl_zone_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </div>
                <div id="Div2" class="col-sm-2 col-xs-12 " runat="server">
                    <b>Cluster Name:</b>
                    <asp:DropDownList ID="ddl_cluster" runat="server" class="form-control" OnSelectedIndexChanged="ddl_cluster_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </div>
                <div id="Div3" class="col-sm-2 col-xs-12 " runat="server">
                    <b>Regional Manager :</b>
                    <asp:DropDownList ID="ddl_rm" runat="server" class="form-control" OnSelectedIndexChanged="ddl_rm_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </div>
                <div id="Div4" class="col-sm-2 col-xs-12 " runat="server">
                    <b>SO / JSO:</b>
                    <asp:DropDownList ID="ddl_so_jso" runat="server" class="form-control">
                    </asp:DropDownList>
                </div>
                <div id="Div6" class="col-sm-2 col-xs-12 " runat="server">
                    <b>Status:</b>
                    <asp:DropDownList ID="ddl_status" runat="server" class="form-control">
                        <asp:ListItem Text="All" Value="ALL" />
                        <asp:ListItem Text="Link Sent" Value="1" />
                        <asp:ListItem Text="Emp Data Updated" Value="2" />
                        <asp:ListItem Text="IHMS Approved" Value="3" />
                        <asp:ListItem Text="Offer Letter Sent" Value="4" />
                        <asp:ListItem Text="Offer Letter Accepted" Value="5" />
                        <asp:ListItem Text="Offer Letter Rejected" Value="6" />
                        <asp:ListItem Text="ZM Approved" Value="7" />
                        <asp:ListItem Text="ZM Rejected" Value="8" />
                        <asp:ListItem Text="IH&MS Rejected" Value="9" />
                        <asp:ListItem Text="Joining Letter Sent" Value="10" />
                        <asp:ListItem Text="Employee Joined" Value="11" />
                        <asp:ListItem Text="Appointment Letter Accepted" Value="12" />
                        <asp:ListItem Text="Appointment Letter Rejected" Value="13" />
                        <asp:ListItem Text="Appointment Letter Sent" Value="14" />
                        <asp:ListItem Text="Approved by Licensing Team" Value="15" />
                        <asp:ListItem Text="Rejected by Licensing Team" Value="16" />
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2 col-xs-12" id="date_picker" runat="server">
                    <b>Month / Year :</b>
                    <asp:TextBox ID="txt_date" runat="server" Visible="true" class="form-control date-picker text_box" ></asp:TextBox>
                </div>
            </div>
            <br />
            <div class="row text-center">

                <asp:Button ID="btn_show" runat="server" class="btn btn-primary" OnClick="btn_show_Click" Text="Show" />
                <asp:Button ID="btn_daily_report" runat="server" class="btn btn-primary" Text="Daily Report" OnClick="btn_daily_report_Click" Style="width: 10%;" />
                <asp:Button ID="btn_full_daily_report" runat="server" class="btn btn-primary" Text="Daily Full Report" OnClick="btn_full_daily_report_Click" Style="width: 11%;" />
                <asp:Button ID="btn_monthwise_kyc" runat="server" class="btn btn-primary" Text="Mothwise KYC Download" OnClick="btn_monthwise_kyc_Click" OnClientClick="return kyc_date_val();" Style="width: 18%;" />

            </div>
            <p></p>

            <asp:Panel ID="gv_attendance_panel" runat="server" CssClass="grid-view">
                <div class="container-fluid">

                    <asp:GridView ID="gv_emp_details" runat="server" ForeColor="#333333" class="table"
                        OnRowDataBound="gv_emp_details_RowDataBound" OnPreRender="gv_emp_details_PreRender">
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
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_srnumber" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="DOWNLOAD">
                                <ItemStyle Width="20px" />
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnk_download" runat="server" Style="color: white; width: 120px;" CausesValidation="false" Text="Download" CommandArgument='<%#Eval("id")%>' CommandName="approve" OnCommand="lnk_download_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>

                    <div class="row text-center">
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>

