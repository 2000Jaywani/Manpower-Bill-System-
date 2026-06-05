<%@ Page Language="C#" AutoEventWireup="true" CodeFile="offer_letter_details.aspx.cs" Inherits="offer_letter_details" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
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
    <link href="css/select2.min.css" rel="stylesheet" />
    <script src="js/select2.min.js"></script>


</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <br />
        <%--<div class="row">--%>
        <div class="panel-body">
            <asp:Panel ID="Panel2" runat="server" ScrollBars="auto" class="grid-view">

                <asp:GridView ID="GridView" class="table" runat="server" Font-Size="X-Small"
                    AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" OnPreRender="GridView_PreRender"
                    BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView_RowDataBound">
                    <RowStyle ForeColor="#000066" />
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No.">
                            <ItemStyle Width="20px" />
                            <ItemTemplate>
                                <%# Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="link send datetime" DataField="link_send_datetime" SortExpression="link_send_datetime" />
                        <asp:BoundField HeaderText="emp data datetime" DataField="emp_data_datetime" SortExpression="emp_data_datetime" />
                        <asp:BoundField HeaderText="appointment letter sent datetime" DataField="appo_letter_sent_datetime" SortExpression="appo_letter_sent_datetime" />
                        <asp:BoundField HeaderText="IHMS Approved datetime" DataField="IHMS_Approved_datetime" SortExpression="IHMS_Approved_datetime" />
                        <asp:BoundField HeaderText="Offer Letter Sent datetime" DataField="Offer_Letter_Sent_datetime" SortExpression="Offer_Letter_Sent_datetime" />
                        <asp:BoundField HeaderText="Offer Letter Accepted datetime" DataField="Offer_Letter_Accepted_datetime" SortExpression="Offer_Letter_Accepted_datetime" />
                        <asp:BoundField HeaderText="Offer Letter Rejected datetime" DataField="Offer_Letter_Rejected_datetime" SortExpression="Offer_Letter_Rejected_datetime" />
                        <asp:BoundField HeaderText="BM Approved datetime" DataField="BM_Approved_datetime" SortExpression="BM_Approved_datetime" />
                        <asp:BoundField HeaderText="ZM Rejected datetime" DataField="ZM_Rejected_datetime" SortExpression="ZM_Rejected_datetime" />
                        <asp:BoundField HeaderText="IHMS Rejected datetime" DataField="IHMS_Rejected_datetime" SortExpression="IHMS_Rejected_datetime" />
                        <asp:BoundField HeaderText="Joining Letter Sent datetime" DataField="Joining_Letter_Sent_datetime" SortExpression="Joining_Letter_Sent_datetime" />
                        <asp:BoundField HeaderText="Employee Joined datetime" DataField="Employee_Joined_datetime" SortExpression="Employee_Joined_datetime" />
                        <asp:BoundField HeaderText="appointment letter accepted datetime" DataField="appo_letter_accepted_datetime" SortExpression="appo_letter_accepted_datetime" />
                        <asp:BoundField HeaderText="appointment letter rejected datetime" DataField="appo_letter_rejected_datetime" SortExpression="appo_letter_rejected_datetime" />
                        <asp:BoundField HeaderText="Approved by Licensing Team datetime" DataField="Approved_by_Licensing_Team_datetime" SortExpression="Approved_by_Licensing_Team_datetime" />
                        <asp:BoundField HeaderText="Rejected by Licensing Team datetime" DataField="Rejected_by_Licensing_Team_datetime" SortExpression="Rejected_by_Licensing_Team_datetime" />


                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                </asp:GridView>
            </asp:Panel>
            <asp:Panel ID="pnl1" runat="server" ScrollBars="auto" class="grid-view">
               <%-- <asp:GridView ID="grd_current_location" class="table" runat="server" Font-Size="X-Small" OnPreRender="grd_location_PreRender"
                    OnSelectedIndexChanged="Location_SelectedIndexChanged"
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
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                </asp:GridView>--%>

            </asp:Panel>
        </div>
        <%--</div>--%>
    </form>
</body>
</html>