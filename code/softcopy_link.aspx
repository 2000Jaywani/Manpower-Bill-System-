<%@ Page Language="C#" AutoEventWireup="true" CodeFile="softcopy_link.aspx.cs" Inherits="softcopy_link" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<html>
<head>
    <title>Download Link</title>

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
</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:Panel ID="Panel1" runat="server" CssClass="panel panel-primary" Style="background-color: white;">
                <div class="panel-heading">
                    <div class="row">
                        <div class="col-sm-1"></div>
                        <div class="col-sm-9">
                            <div style="text-align: center; color: #fff; font-size: small;"><b>Download Attendance Copy</b></div>
                        </div>
                        <div class="col-sm-2 text-right">
                            <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                                <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
                <br />
                <div class="row text-center">
                    <div id="div_accept" style="text-align: center; font-size: x-large;" runat="server" visible="false" class="col-sm-12 col-xs-12 alert alert-success">
                        <asp:Label ID="Accept" runat="server" Text="" Visible="false"></asp:Label>
                    </div>
                    <div id="div_leave" style="text-align: center" runat="server" visible="false" class="col-sm-12 col-xs-12 alert alert-danger">
                        <asp:Label ID="Leave" runat="server" Text="" Visible="false"></asp:Label>

                    </div>
                </div>
                <br />
                <asp:Panel ID="panel8" runat="server" CssClass="panel panel-primary" Style="background-color: beige;">
                    <br />
                    <div class="row text-center">
                        <%-- <asp:Button ID="btn_download_link" runat="server" class="btn btn-success" Font-Size="X-Large" Font-Bold="true"  CssClass="r"
                            OnClick="btn_download_link_Click" ><img alt="Add Item" src="Images/download_btn.png"  /></asp:Button >--%>
                        <asp:ImageButton ID="btn_download_link" runat="server" ImageUrl="Images/download_btn.png" OnClick="btn_download_link_Click" Height="200px" Width="250px" />
                    </div>
                    <br />
                </asp:Panel>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
