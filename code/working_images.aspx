<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="working_images.aspx.cs" Inherits="working_images" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Working Images</title>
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

            var table = $('#<%=gv_wrk_img.ClientID%>').DataTable({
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
                .appendTo('#<%=gv_wrk_img.ClientID%>_wrapper .col-sm-6:eq(0)');
            $.fn.dataTable.ext.errMode = 'none';



            /////




        });
          
        function wrk_imgg() {
            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var Selected_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;
            if (Selected_ddl_client == "Select") {

                alert("Please Select Client From List");
                ddl_client.focus();
                return false;
            }


            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var Selected_ddl_state = ddl_client.options[ddl_state.selectedIndex].text;
            if (Selected_ddl_state == "Select") {

                alert("Please Select State From List");
                ddl_state.focus();
                return false;
            }

            var ddl_unitcode = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var Selected_ddl_unitcode = ddl_client.options[ddl_unitcode.selectedIndex].text;
            if (Selected_ddl_unitcode == "Select") {

                alert("Please Select Branch From List");
                ddl_unitcode.focus();
                return false;
            }

      
            var ddl_phototype = document.getElementById('<%=ddl_phototype.ClientID %>');
            var Selected_ddl_phototype = ddl_client.options[ddl_phototype.selectedIndex].text;
            if (Selected_ddl_phototype == "Select") {

                alert("Please Select Image Type List");
                ddl_phototype.focus();
                return false;
            }

       
            var txt_wrk_date = document.getElementById('<%=txt_wrk_date.ClientID %>');
            if (txt_wrk_date.value == "") {
                alert("Please Select Date");
                txt_wrk_date.focus();
                return false;
            }

            var wrk_img = document.getElementById('<%=wrk_img.ClientID %>');
            if (wrk_img.value == ' ') {
                alert("Please Select File");
                wrk_img.focus();
                return false;
            }
            

            $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });
            return true;
        }
        
      </script>
            var txt_wrk_date = document.getElementById('<%=txt_wrk_date.ClientID %>');
            if (txt_wrk_date.value == "") {
                alert("Please Select Date");
                txt_wrk_date.focus();
                return false;
            }

            var wrk_img = document.getElementById('<%=wrk_img.ClientID %>');
            if (wrk_img.value == ' ') {
                alert("Please Select File");
                wrk_img.focus();
                return false;
            }


</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">
          <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Panel3" runat="server" CssClass="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-sm-1"></div>
                    <div class="col-sm-9">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>Branchwise Working Images</b></div>
                    </div>
                    <div class="col-sm-2 text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="openWindow();return false;" Style="font-size: 10px;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ToolTip="Help" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
            <br />
        </asp:Panel>
  
    <div class="panel-body">
        <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 25px 25px 25px 25px; margin-bottom: 20px; margin-top: 20px">

            <div class="row">

                <div class="col-sm-2 col-xs-12 text-left">
                    <b>Client Name :   </b>
                    <asp:DropDownList ID="ddl_client" class="form-control pr_state js-example-basic-single" runat="server" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2 col-xs-12 text-left">
                    <b>State Name :</b>
                    <asp:DropDownList ID="ddl_state" runat="server" DataTextField="STATE" DataValueField="STATE" class="form-control text_box" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2 col-xs-12 text-left">
                    <b>Branch Name : </b>
                    <asp:DropDownList ID="ddl_unitcode" class="form-control pr_state js-example-basic-single" runat="server">
                    </asp:DropDownList>
                </div>

                 <div class="col-sm-2 col-xs-12 text-left">
                    <b>Image Type : </b>
                     <asp:DropDownList ID="ddl_phototype" runat="server" CssClass="form-control text_box" Width="100%">
                     <asp:ListItem Value="Select">Select</asp:ListItem>
                     <asp:ListItem Value="Cleaning_Images">Cleaning Images</asp:ListItem>
                     <asp:ListItem Value="Deep_Cleaning_Images">Deep Cleaning Images</asp:ListItem>
                     <asp:ListItem Value="Pest_Control_Images">Pest Control Images</asp:ListItem>
                    </asp:DropDownList>
                </div>


                <div class="col-sm-2 col-xs-12">
                    <b>Date :</b><span style="color: red">*</span>
                    <asp:TextBox ID="txt_wrk_date" runat="server" MaxLength="10" class="form-control date-pickers" ControlToValidate="txt_cash_voucher_date" ErrorMessage="Please select current Date " ValuetoCompare='<%# DateTime.Now.ToString("d") %>' Font-Size="10px" SetFocusOnError="True"></asp:TextBox>
                </div>
                 <div class="col-sm-2 col-xs-12">
                 <asp:Label ID="lbl_img" runat="server" ForeColor="Red" Text=""></asp:Label>
                 <span class="text_margin"><b>File to Upload :</b></span>
                 <asp:FileUpload ID="wrk_img" runat="server" meta:resourcekey="photo_uploadResource1"  CssClass="text_box"/>
                  <b style="color: #f00; text-align: left">Note :</b> Only JPG, PNG,JPEG and PDF files will be uploaded.
         </div>
            </div>
       
          <div class="row">
        <div class="row text-center">
            <asp:Button ID="btn_Save" runat="server" CssClass="btn btn-primary"
                                Text="Save" OnClientClick="return wrk_imgg();" OnClick="btn_Save_Click" />
            </div>
        <br />
    </div>


         <asp:Panel ID="Panel20" runat="server" Style="overflow-x: auto;">
        <asp:GridView ID="gv_wrk_img" class="table" runat="server" BackColor="White"
                        BorderColor="#CCCCCC" BorderStyle="None"  BorderWidth="1px" CellPadding="1"
                        AutoGenerateColumns="False" Width="100%"  OnRowDataBound="gv_wrk_img_RowDataBound" OnPreRender="gv_wrk_img_PreRender">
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
                            <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />
                             <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                            <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                             <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                            <asp:BoundField DataField="image_type" HeaderText="Type Of Image" SortExpression="image_type" />
                            <asp:BoundField DataField="datecurrent" HeaderText="Date" SortExpression="datecurrent" />
                            <asp:TemplateField HeaderText="Image">
                                            <ItemTemplate>
                                                <asp:Image ID="image_name" runat="server" Height="50" Width="50" />
                                                <br />
                                                <asp:LinkButton ID="image_name1" Text="Download" runat="server" OnClick="wrk_file1_Click" ForeColor="Red"></asp:LinkButton>
                                            </ItemTemplate>
                            </asp:TemplateField>
                            </Columns>
                            </asp:GridView>
             </asp:Panel>
             </div> 

    </div>
    
        
         </div>
             
     
</asp:Content>

