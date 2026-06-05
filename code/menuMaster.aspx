<%@ Page Language="C#" AutoEventWireup="true" CodeFile="menuMaster.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="menuMaster" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Menu Master</title>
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
    <script type="text/javascript" src="js/jquery-3.1.1.js"></script>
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


        //document.ready(function () {
        //    $('search_select_box').selectpicker();


        //})
        $(document).ready(function () {
            // prospect meet report


            var table = $('#<%=gv_menus.ClientID%>').DataTable({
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
               .appendTo('#<%=gv_menus.ClientID%>_wrapper .col-sm-6:eq(0)');

            $.fn.dataTable.ext.errMode = 'none';

            // prospect meet report
        });


       function alphabet(e) {

           if (null != e) {
               isIE = document.all ? 1 : 0
               keyEntry = !isIE ? e.which : e.keyCode;
               if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || (keyEntry < '31') ||
                   (keyEntry == '32') || (keyEntry == '38') || ((keyEntry == '39') && (keyEntry == '34')))

                   return true;
               else {
                   // alert('Please Enter Only Character values.');
                   return false;
               }
           }
       }

       function alpha(e) {

       //  if (null != e) {
       //      isIE = document.all ? 1 : 0
       //      keyEntry = !isIE ? e.which : e.keyCode;
       //      if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '94') && (keyEntry <= '122')) || (keyEntry < '31') ||
       //       (keyEntry == '32') || (keyEntry == '38') || ((keyEntry == '39') && (keyEntry == '34')))

       //        return true;
       //  else {
       //         alert('Please Enter File name in .aspx .');
           //          return false;

           pagename.Text = pagename.Text.Replace(" ", "")

          }
       //  }
       //}




       function menus_val() {

           var menuname = document.getElementById('<%=menuname.ClientID %>');
            if (menuname.value == "") {
                alert("Please Type Menu Name");
                menuname.focus();
                return false;
            }

            var ddl_ParentName = document.getElementById('<%=ddl_ParentName.ClientID %>');
            var Selected_ddl_ParentName = ddl_ParentName.options[ddl_ParentName.selectedIndex].text;
            if (Selected_ddl_ParentName == "Select") {

                alert("Please Select Parent From List");
                ddl_ParentName.focus();
                return false;
            }

           var pagename = document.getElementById('<%=pagename.ClientID %>');
           //var filter = ([a-zA-Z_.aspx])([a-zA-Z]);
           //if (!filter.test(pagename.value) && (pagename.value == ""))
           //{
           //    alert('Please Enter page name in .aspx');
           //    pagename.focus;
           //    return false;
           //}
           if (pagename.value == "")
           {
             alert("Please Enter Page Name in .aspx");
              pagename.focus();
             return false;
           }

              //var pagename = document.getElementById("<%=pagename.ClientID%>");
              
                
    
                return true;


            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;

        }

    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#ddl_ParentName").select2({
                placeholder: "Select an option",
                allowClear: true
            });
        });


 </script>
    <script type="text/javascript">

        function filterFunction() {
            var input, filter, ul, li, a, i;
            input = document.getElementById("myInput");
            filter = input.value.toUpperCase();
            div = document.getElementById("ddl_ParentName");
            a = div.getElementsByTagName("a");
            for (i = 0; i < a.length; i++) {
                txtValue = a[i].textContent || a[i].innerText;
                if (txtValue.toUpperCase().indexOf(filter) > -1) {
                    a[i].style.display = "";
                } else {
                    a[i].style.display = "none";
                }
            }
        }
    </script>
    <style type="text/css">
   /*.custom 
   {
       height:80%;
       width:auto;
   }*/
</style> 
  <style>
    #myInput {
  box-sizing: border-box;
  background-image: url('searchicon.png');
  background-position: 14px 12px;
  background-repeat: no-repeat;
  font-size: 16px;
  padding: 14px 20px 12px 45px;
  border: none;
  border-bottom: 1px solid #ddd;
}

#myInput:focus {outline: 3px solid #ddd;}

.dropdown {
  position: relative;
  display: inline-block;
}

.dropdown-content {
  display: none;
  position: absolute;
  background-color: #f6f6f6;
  min-width: 230px;
  overflow: auto;
  border: 1px solid #ddd;
  z-index: 1;
}

.dropdown-content a {
  color: black;
  padding: 12px 16px;
  text-decoration: none;
  display: block;
}
      .search_select_box {
          max-width:400px;
          margin:80px auto;
          
      }
          .search_select_box select {

              width:100%;

          }

.dropdown a:hover {background-color: #ddd;}

.show {display: block;}
</style>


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
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Menus</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <div class="col-sm-2 text-right" style="text-align: right">
                            <asp:LinkButton ID="link_rejoin" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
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
            
                    <b>Enter Menu Name</b>
                    <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="*"></asp:Label>
                    <asp:TextBox ID="menuname" runat="server" CssClass="form-control text_box " onkeypress=" return alphabet(event)" AutoPostBack="true" Width="80%"></asp:TextBox>
                </div>
   <%-- <div class ="search_select_box">

                    <select data-live-search="true">--%>
<%--                </div>--%>
                <div class="col-sm-2 col-xs-12 text-left ">
                     <b>Select Parent Name</b>
                    <asp:Label ID="Label2" runat="server" ForeColor="Red" Text="*"></asp:Label>
<%--                      <div id="myDropdown" class="dropdown-content">--%>
                     <asp:DropDownList ID="ddl_ParentName" runat="server" CssClass="form-control ddl"   Width="80%">
                     </asp:DropDownList>
<%--                    <input type="text" placeholder="Search.." id="myInput" onkeyup="filterFunction()">--%>
<%--                        </select>--%>
                  </div>
                <div class="col-sm-2 col-xs-12 text-left">
                    <b>Enter Page Name</b>
                    <asp:Label ID="Label4" runat="server" ForeColor="Red" Text="*"></asp:Label>
                    <asp:TextBox ID="pagename" runat="server" CssClass="form-control text_box"  OnTextChanged="pagename_TextChanged"  Width="80%"></asp:TextBox>
                    <b style="color: #f00; text-align: left">Note :</b> Enter file name in .aspx
                   <asp:RequiredFieldValidator ID="reqword" ControlToValidate="pagename" ValidationGroup="pagename" runat="server" ErrorMessage="Please Enter .aspx File"></asp:RequiredFieldValidator>
                  <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator7"  
                     runat="server" ControlToValidate="pagename"  
                     ErrorMessage="Only .aspx are allowed" ForeColor="Red"  
                     ValidationExpression="(.aspx)"  
                     ValidationGroup="PartnerProfileUpdate" SetFocusOnError="true"></asp:RegularExpressionValidator>--%> 
                </div>
                <div class="row">
                        <asp:Button ID="btn_Save" runat="server" CssClass="btn btn-primary"
                            Text="Save" OnClientClick="return menus_val();"   OnClick="btn_Save_Click" />
                    </div>
                    <br />
                </div>
             <asp:Panel ID="Panel20" class="table" runat="server" Style="overflow-x: auto; height: 500PX">
                    <asp:GridView ID="gv_menus" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="1"
                        DataKeyNames="Menu_name"
                        OnPreRender="gv_menus_PreRender"
                        OnRowDataBound="gv_menus_RowDataBound"
                        AutoGenerateColumns="False" Width="100%">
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
                            <asp:TemplateField HeaderText="Sr No.">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>' Width="20px"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="Menu_name" HeaderText="Menu Name" />
                            <asp:BoundField DataField="parent" HeaderText="Parent" />
                            <asp:BoundField DataField="click_evt" HeaderText="Page Name" />
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                            <asp:BoundField DataField="sequence" HeaderText="sequence" />


                        </Columns>

                    </asp:GridView>
                </asp:Panel>
            </div>
        </div>
</asp:Content>




