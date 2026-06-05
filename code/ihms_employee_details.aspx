<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ihms_employee_details.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="ihms_employee_details" Title="Relationship Manager" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<html><head>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>IH&MS ADMIN</title>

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

        $(function () {
            $("#dialog").dialog({

                autoOpen: false,
                modal: true,
                height: 500,
                width: 500,
                title: "Zoomed Image",
                ForeColor: "#004C99",

                buttons: [{ text: "Close", click: function () { $(this).dialog("close") } }],
            });

            $("[id*=original_photo]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });
            $("[id*=original_adhar_card]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });
            $("[id*=bank_passbook]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });
            $("[id*=EMP_ADHAR_PAN]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });


            $("[id*=other1]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });


            $("[id*=other2]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });


            $("[id*=other3]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });


            $("[id*=other4]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });

            $("[id*=admin_upload_pan]").click(function () {
                $('#dialog').html('');
                $('#dialog').append($(this).clone().width(470).height(400));
                $('#dialog').dialog('open');
                //height:200;
                //width: 200;
            });

        });


        $(document).ready(function () {
            var st = $(this).find("input[id*='hidtab']").val();
            if (st == null)
                st = 0;
            $('[id$=tabs]').tabs({ selected: st });
            var st = $(this).find("input[id*='HiddenField1']").val();
            if (st == null)
                st = 0;
        });

        $(document).ready(function () {
            $.fn.dataTable.ext.errMode = 'none';
            var table = $('#<%=process_gv.ClientID%>').DataTable({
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
               .appendTo('#<%=process_gv.ClientID%>_wrapper .col-sm-6:eq(0)');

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
    </style>

    <script>

        function send_link() {


            var ddl_client = document.getElementById('<%=ddl_client.ClientID %>');
            var select_ddl_client = ddl_client.options[ddl_client.selectedIndex].text;


            if (select_ddl_client == "Select") {
                alert("Please Select Client Name");
                ddl_client.focus();
                return false;
            }

            var ddl_state = document.getElementById('<%=ddl_state.ClientID %>');
            var select_ddl_state = ddl_state.options[ddl_state.selectedIndex].text;


            if (select_ddl_state == "Select") {
                alert("Please Select State Name");
                ddl_state.focus();
                return false;
            }


            var ddl_branch = document.getElementById('<%=ddl_unitcode.ClientID %>');
            var select_ddl_branch = ddl_branch.options[ddl_branch.selectedIndex].text;


            if (select_ddl_branch == "Select") {
                alert("Please Select Branch Name");
                ddl_branch.focus();
                return false;
            }


        }


        function download_validation() {
            var r = confirm("Are you Sure You Want to Download This Record");

            if (r == true) {
                var isValid_re = false; {

                    var gridView3 = document.getElementById('<%= process_gv.ClientID %>');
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
                    alert("Please select Record ");
                    return false;


                }
                ($.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } }))
                return true;


            }

            else {
                return false;
            }


        }

        function openWindow() {
            window.open("html/reliance_image_upload.html", 'popUpWindow', 'height=500,width=600,left=100,top=100,toolbar=no,menubar=no,location=no,directories=no,scrollbars=yes, status=No');
        }

    </script>
    <style type="text/css">
        .Background {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .Popup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
        }

        .lbl {
            font-size: 16px;
            font-style: italic;
            font-weight: bold;
        }
    </style>

    <script>
        function ShowPopup() {
            $("#btnShowPopup").click();
        }
        function callfnc() {
            document.getElementById('<%= Button5.ClientID %>').click();
        }

        $(function () {


            $('.details').click(function () {

                $.blockUI({ overlayCSS: { backgroundColor: '#CCCCCC' } });

            });

        });
    </script>
</asp:Content>
<%--</head><body>--%>

<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">

        <asp:ScriptManager ID="ScriptManager" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel1" runat="server" class="panel panel-primary">
            <div class="panel-heading">
                <div class="row">
                    <div class="col-lg-11 col-md-11 col-sm-11 col-xs-12">
                        <div style="color: #fff; font-size: small;" class="text-center text-uppercase"><b>IH&MS ADMIN</b> </div>
                    </div>
                    <div class="col-lg-1 col-md-1 col-sm-1 col-xs-12 text-right">
                        <asp:LinkButton ID="panImgLnkBtn" runat="server" OnClientClick="openWindow();return false;">
                            <asp:Image runat="server" ID="Image1" Width="20" Height="20" ImageUrl="Images/help_ico.png" />
                        </asp:LinkButton>
                    </div>
                </div>
            </div>

            <div class="panel-body" runat="server" id="header">
                <div class="container-fluid" style="background: #f3f1fe; border: 1px solid #e2e2dd; border-radius: 10px; padding: 15px 15px 15px 15px; margin-bottom: 20px; margin-top: 20px">
                    <div class="row">
                        <div class="col-sm-3 col-xs-12" style="margin-top: 9px;">
                            File :<span class="text-red">*</span>
                            <asp:FileUpload ID="FileUpload1" runat="server" />
                        </div>

                        <asp:Button ID="btn_export_excel" runat="server" class="btn btn-primary" OnClick="btn_export_Click" Text=" Upload Excel Sheet" Width="280px" />
                        <asp:Button ID="btnclose" runat="server" class="btn btn-danger" Text="Close" OnClick="btnclose_Click" />
                    </div>
                </div>
            </div>

            <%--  add tab 08-04-2021 komal--%>

            <div id="tabs" style="background: beige;">

                <asp:HiddenField ID="hidtab" Value="0" runat="server" />
                <ul>
                    <li><a id="A2" href="#menu0" runat="server">Employee KYC Details</a></li>
                    <li><a id="A9" href="#menu1" runat="server">Summer Report</a></li>

                </ul>

                <div id="menu0">


                    <div class="row">
                        <div class="col-sm-2 col-xs-12 ">
                            <b>KYC Type :</b><span class="text-red"> *</span>
                            <asp:DropDownList ID="ddl_kyc_type" OnSelectedIndexChanged="ddl_kyc_type_SelectedIndexChanged" runat="server" AutoPostBack="true" class="form-control">
                                <asp:ListItem Value="Select">Select</asp:ListItem>
                                <asp:ListItem Value="ALL">ALL</asp:ListItem>
                                <asp:ListItem Value="0">Link Not Sent</asp:ListItem>
                                <asp:ListItem Value="1">Link Sent</asp:ListItem>
                                <asp:ListItem Value="2">Emp Data Updated</asp:ListItem>
                                <asp:ListItem Value="3">IHMS Approved</asp:ListItem>
                                <asp:ListItem Value="4">Offer Letter Sent</asp:ListItem>
                                <asp:ListItem Value="5">Offer Letter Accepted</asp:ListItem>
                                <asp:ListItem Value="6">Offer Letter Rejected</asp:ListItem>
                                <asp:ListItem Value="7">ZM Approved</asp:ListItem>
                                <asp:ListItem Value="8">ZM Rejected</asp:ListItem>
                                <asp:ListItem Value="9">IH&MS Rejected</asp:ListItem>
                                <asp:ListItem Value="10">Joining Letter Sent</asp:ListItem>
                                <asp:ListItem Value="11">Employee Joined</asp:ListItem>
                                <asp:ListItem Value="12">Appointment Letter Accepted</asp:ListItem>
                                <asp:ListItem Value="13">Appointment Letter Rejected</asp:ListItem>
                                <asp:ListItem Value="14">Appointment Letter Sent</asp:ListItem>
                                <asp:ListItem Value="15">Approved by Licensing Team</asp:ListItem>
                                <asp:ListItem Value="16">Rejected by Licensing Team</asp:ListItem>

                            </asp:DropDownList>
                        </div>
                        <br />
                        <div>
                            <asp:Button ID="btn_daily_report" runat="server" class="btn btn-primary" Text="Daily Report" OnClick="btn_daily_report_Click" Width="20%" />
                            <asp:Button ID="btn_full_daily_report" runat="server" class="btn btn-primary" Text="Daily Full Report" OnClick="btn_full_daily_report_Click" Width="20%" />
                        </div>
                    </div>

                    <div id="dialog"></div>
                    <div class="panel-body">
                        <div class="container-fluid" style="background: white; border-radius: 10px; margin-top: 20px; border: 1px solid white; padding: 20px 20px 20px 20px">
                            <asp:Panel ID="process_gv_visisbility" runat="server" ScrollBars="Auto" CssClass="grid-view">
                                <%-- Style="overflow-x: auto;overflow-y:auto;"--%>

                                <asp:GridView ID="process_gv" runat="server" ForeColor="#333333" AutoGenerateColumns="false"
                                    class="table" OnPreRender="gv_process_gv_PreRender" DataKeyNames="id" OnRowDataBound="process_gv_RowDataBound" OnRowCommand="process_gv_RowCommand">
                                    <%--OnPreRender="process_gv_PreRender"--%>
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
                                        <asp:BoundField DataField="id" HeaderText="Employee Code"
                                            SortExpression="id" />
                                        <asp:BoundField DataField="zonal_code" HeaderText="Zone"
                                            SortExpression="zonal_code" />
                                        <asp:BoundField DataField="cluster_name" HeaderText="Cluster Name"
                                            SortExpression="cluster_name" />
                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name"
                                            SortExpression="rm_name" />
                                        <asp:BoundField DataField="so_name" HeaderText="SO/JSO Name"
                                            SortExpression="so_name" />
                                        <asp:BoundField DataField="state_name" HeaderText="State Name"
                                            SortExpression="state_name" />
                                        <asp:BoundField DataField="unit_name" HeaderText="Branch Name"
                                            SortExpression="unit_name" />
                                        <asp:BoundField DataField="designation1" HeaderText="Designation"
                                            SortExpression="designation1" />

                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name "
                                            SortExpression="emp_name" />

                                        <asp:BoundField DataField="father_name" HeaderText="Father / Husband Name"
                                            SortExpression="father_name" />

                                        <asp:BoundField DataField="relation" HeaderText="Relation"
                                            SortExpression="relation" />

                                        <asp:BoundField DataField="date_of_birth" HeaderText="Date Of Birth"
                                            SortExpression="date_of_birth" />


                                        <asp:BoundField DataField="gender" HeaderText="Gender"
                                            SortExpression="gender" />

                                        <asp:BoundField DataField="working_hrs" HeaderText="Working Hrs"
                                            SortExpression="working_hrs" />

                                        <asp:BoundField DataField="email_id" HeaderText="Email Id"
                                            SortExpression="email_id" />

                                        <asp:BoundField DataField="present_address" HeaderText="Present Address"
                                            SortExpression="present_address" />

                                        <asp:BoundField DataField="city" HeaderText="City"
                                            SortExpression="city" />
                                        <asp:BoundField DataField="pin_code" HeaderText="Pin Code"
                                            SortExpression="pin_code" />
                                        <asp:BoundField DataField="mob_no1" HeaderText="Mobile No"
                                            SortExpression="mob_no1" />
                                        <asp:BoundField DataField="joining_date" HeaderText="Joining Date"
                                            SortExpression="joining_date" />
                                        <asp:BoundField DataField="adhar_no" HeaderText="Adhar No"
                                            SortExpression="adhar_no" />
                                        <asp:BoundField DataField="pan_number" HeaderText="Pan Number"
                                            SortExpression="pan_number" />
                                        <asp:BoundField DataField="nationality" HeaderText="Nationality"
                                            SortExpression="nationality" />

                                        <asp:BoundField DataField="bank_holder_name" HeaderText="BANK HOLDER NAME"
                                            SortExpression="bank_holder_name" />

                                        <asp:BoundField DataField="bank_name" HeaderText="BANK NAME"
                                            SortExpression="bank_name" />

                                        <asp:BoundField DataField="bank_ac_no" HeaderText="BANK ACC NUMBER "
                                            SortExpression="bank_ac_no" />

                                        <asp:BoundField DataField="ifsc_code" HeaderText="IFSC CODE "
                                            SortExpression="ifsc_code" />

                                        <asp:TemplateField HeaderText="Original Photo">
                                            <ItemTemplate>
                                                <asp:Image ID="original_photo" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="link_original_photo_uploaded" Text="Download" runat="server" OnClick="link_original_photo_uploaded_Click"></asp:LinkButton>

                                            </ItemTemplate>

                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Original Adhar Card">
                                            <ItemTemplate>
                                                <asp:Image ID="original_adhar_card" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="link_adhar_card" Text="Download" runat="server" OnClick="link_adhar_card_Click"></asp:LinkButton>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Bank Passbook">
                                            <ItemTemplate>
                                                <asp:Image ID="bank_passbook" runat="server" Height="50" Width="50" />
                                                <asp:LinkButton ID="bank_passbook1" Text="Download" runat="server" OnClick="bank_passbook1_Click"></asp:LinkButton>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EMP PAN">
                                            <ItemTemplate>
                                                <asp:Image ID="EMP_ADHAR_PAN" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="pan_card" Text="Download" runat="server" OnClick="pan_card_Click"></asp:LinkButton>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Education Proof">
                                            <ItemTemplate>
                                                <asp:Image ID="other1" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="emp_other1" Text="Download" runat="server" OnClick="emp_other1_Click"></asp:LinkButton>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="OTHER2">
                                            <ItemTemplate>
                                                <asp:Image ID="other2" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="emp_other2" Text="Download" runat="server" OnClick="emp_other2_Click"></asp:LinkButton>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="OTHER3">
                                            <ItemTemplate>
                                                <asp:Image ID="other3" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="emp_other3" Text="Download" runat="server" OnClick="emp_other3_Click"></asp:LinkButton>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="OTHER4">
                                            <ItemTemplate>
                                                <asp:Image ID="other4" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="emp_other4" Text="Download" runat="server" OnClick="emp_other4_Click"></asp:LinkButton>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ADMIN UPLOADED PAN">
                                            <ItemTemplate>
                                                <asp:Image ID="admin_upload_pan" runat="server" Height="50" Width="50" />

                                                <asp:LinkButton ID="dwn_admin_uploaded_pan" Text="Download" runat="server" OnClick="dwn_admin_uploaded_pan_Click"></asp:LinkButton>
                                                <br />


                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status"
                                            SortExpression="send_email_flag" />


                                        <asp:TemplateField HeaderText="APPROVE ">
                                            <ItemStyle Width="20px" />
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_approve" runat="server" Style="color: white" CausesValidation="false" Text="Approve" CommandArgument='<%# Eval("id")%>' OnCommand="lnk_approve_Command" CssClass="btn btn-primary" OnClientClick="return approve_validation();"></asp:LinkButton>
                                                <asp:LinkButton ID="lnk_edit" runat="server" Style="color: white; width: 120px;" CausesValidation="false" Text="Edit Emp" CommandArgument='<%#Eval("id")%>' CommandName="reject" OnCommand="lnk_edit_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="REJECT ">
                                            <ItemStyle Width="20px" />
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_reject" runat="server" Style="color: white" CausesValidation="false" Text="Reject" CommandArgument='<%#Eval("id") %>' CommandName="reject" OnCommand="lnk_reject_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText=" Employee Move To  Master ">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_movte_emp" runat="server" Style="color: white" CausesValidation="false" Text="Join Employee" Width="100%" OnClick="lnk_movte_emp_Click" CssClass="btn btn-primary"></asp:LinkButton>&nbsp;
                                                <asp:LinkButton ID="lnk_apt_letter" runat="server" Style="color: white" CausesValidation="false" Text="View Letter" Width="100%" OnClick="lnk_apt_letter_Click" CssClass="btn btn-primary"></asp:LinkButton>
                                                &nbsp;
                                                <asp:LinkButton ID="lnk_appointment" runat="server" Style="color: white" CausesValidation="false" Text="Send Appointment" Width="100%" OnClick="lnk_appointment_Click" CssClass="btn btn-primary"></asp:LinkButton>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="REJECT REASON">
                                            <ItemStyle Width="50px" />
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="rejected_reason" Text='<%# Eval("rejected_reason") %>' Width="180px" CssClass="form-control"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="client_code" HeaderText="Client Code"
                                            SortExpression="client_code" />

                                        <asp:BoundField DataField="unit_code" HeaderText="unit Code"
                                            SortExpression="unit_code" />

                                        <asp:BoundField DataField="designation" HeaderText="Designation"
                                            SortExpression="designation" />
                                        <asp:BoundField DataField="rm_code" HeaderText="rm_code"
                                            SortExpression="rm_code" />
                                        <asp:BoundField DataField="level" HeaderText="level"
                                            SortExpression="level" />
                                        <asp:BoundField DataField="cluster_code" HeaderText="cluster_code"
                                            SortExpression="cluster_code" />
                                        <asp:TemplateField HeaderText="FILE">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="admin_upload" runat="server" />
                                                <%--<div class="col-sm-2 col-xs-12"><b style="color: #f00;">Note :</b> Only JPG, PNG,JPEG and PDF files will be uploaded.</div>--%>
                                                <b>Only JPG, PNG,JPEG and PDF files will be uploaded.</b>

                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="UPLOAD">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="saveBtn" runat="server" CommandArgument="<%# Container.DataItemIndex%>" CommandName="save" Width="100%" Height="200%" Style="background-color: green; color: white" Text="Upload" OnClientClick="return material_upload_validation(); " CssClass="btn btn-primary"></asp:LinkButton>
                                                <%-- <asp:Button ID="btn_delete" runat="server" OnClientClick="return confirm('Are you sure you want to delete?');" CommandArgument="<%# Container.DataItemIndex%>" CommandName="delete_record" Text="Delete" />--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="last_updated" HeaderText="Last Updated"
                                            SortExpression="last_updated" />
                                        <asp:BoundField DataField="In_Bucket" HeaderText="In Bucket"
                                            SortExpression="In_Bucket" />
                                        <asp:TemplateField HeaderText="View History">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnkView" CssClass="details" OnClick="lnkView_Click"><h5>View History</h5></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="DELETE ">
                                            <ItemStyle Width="20px" />
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnk_delete" runat="server" Style="color: white" CausesValidation="false" Text="Delete" CommandArgument='<%#Eval("id") %>' OnCommand="lnk_delete_Command" CssClass="btn btn-primary"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </asp:Panel>
                        </div>
                    </div>
                    <div class="row text-center">
                        <%--Please dont delete this 3 Buttons...Vinod --%>
                        <asp:Button ID="Button1" runat="server" CssClass="hidden" Text="Claim Expense" />
                        <asp:Button ID="Button3" runat="server" CssClass="hidden" Text="Add New Travelling Plan" />
                        <asp:Button ID="Button5" runat="server" CssClass="hidden" OnClick="Button4_Click" />


                        <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel4" TargetControlID="Button3"
                            CancelControlID="Button4" BackgroundCssClass="Background">
                        </cc1:ModalPopupExtender>
                        <asp:Panel ID="Panel4" runat="server" CssClass="Popup" Style="display: none; border-radius: 10px; padding: 10px 10px 10px 10px">
                            <iframe style="width: 800px; height: 500px; background-color: #fff;" id="Iframe1" src="offer_letter_details.aspx" runat="server"></iframe>
                            <div class="row text-center">
                                <asp:Button ID="Button4" CssClass="btn btn-danger" OnClick="Button4_Click1" OnClientClick="callfnc()" runat="server" Text="Close" />
                            </div>

                            <br />

                        </asp:Panel>
                    </div>
                </div>

                <div id="menu1">

                    <div class="row">

                        <div class="col-sm-2 col-xs-12 text-left">
                            <b>Client Name :</b><span class="text-red"> *</span>
                            <asp:DropDownList ID="ddl_client" class="form-control" OnSelectedIndexChanged="ddl_client_SelectedIndexChanged" Width="100%" runat="server" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-2 col-xs-12">
                            <b>State :</b><span class="text-red"> *</span>
                            <asp:DropDownList ID="ddl_state" runat="server" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" class="form-control" Width="100%" AutoPostBack="true">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                            </asp:DropDownList>

                        </div>

                        <div class="col-sm-2 col-xs-12 text-left">
                            <b>Branch Name :</b> <span class="text-red">*</span>
                            <asp:DropDownList ID="ddl_unitcode" class="form-control" Width="100%" runat="server">
                            </asp:DropDownList>
                        </div>
                        <br />

                        <div class="col-sm-3 col-xs-12 ">
                            <asp:Button ID="btn_submit" runat="server" class="btn btn-primary" OnClick="btn_submit_Click" OnClientClick="return send_link();" Text=" Send Link" Style="width: 100px;" />

                        </div>


                    </div>

                    <br />

                    <div class="row">

                        <div style="max-height: 500px; overflow-y: auto; width: 100%; margin-left: 30em">

                            <asp:Panel ID="panel_link" runat="server">



                                <div class="col-sm-3 col-sm-12">
                                    <table class="table table-striped" border="1" style="border-color: #c7c5c5">


                                        <tr style="background-color: #bfbcbc; font-size: 12px; font-weight: bold;">

                                            <th style="text-align: center">Count</th>
                                            <th style="text-align: center">Notification</th>

                                        </tr>

                                        <tr>
                                            <asp:Panel ID="panel_deployment" runat="server">
                                                <td class="nt_style"><%=link_send %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#link_send_offer"><b>Total Link Send</b></a></td>

                                            </asp:Panel>

                                            <%-- <th><a data-toggle="modal" href="#link_send_offer"><font color="red"><b><%= link_send %></b></font>Total Link Send </a></th>--%>
                                        </tr>



                                        <tr>

                                            <asp:Panel ID="panel_3" runat="server">
                                                <td class="nt_style"><%=offer_letter_send %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_send_id"><b>Offer Letter Send </b></a></td>

                                            </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_send_id"><font color="red"><b><%= offer_letter_send %></b></font>Offer Letter Send  </a></th>--%>
                                        </tr>


                                        <tr>

                                            <asp:Panel ID="panel_4" runat="server">
                                                <td class="nt_style"><%=offer_letter_pending %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#offer_letter_pending_id"><b>Offer Letter Pending </b></a></td>

                                            </asp:Panel>



                                            <%--  <th><a data-toggle="modal" href="#offer_letter_accepted_id"><font color="red"><b><%= offer_letter_accepted %></b></font>Offer Letter Accepted  </a></th>--%>
                                        </tr>


                                        <tr>

                                            <asp:Panel ID="panel_5" runat="server">
                                                <td class="nt_style"><%=not_movte_emp %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#not_movte_emp_id"><b>Not Movte To Employee Master </b></a></td>

                                            </asp:Panel>


                                            <%--<th><a data-toggle="modal" href="#offer_letter_rejected_id"><font color="red"><b><%= offer_letter_rejected %></b></font>Offer Letter Rejected  </a></th>--%>
                                        </tr>

                                        <tr>

                                            <asp:Panel ID="panel_6" runat="server">
                                                <td class="nt_style"><%=total_Joining %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#total_Joining_id"><b>Joining Letter Send  </b></a></td>

                                            </asp:Panel>



                                            <%-- <th><a data-toggle="modal" href="#total_Joining_id"><font color="red"><b><%= total_Joining %></b></font>Joining Completed </a></th>--%>
                                        </tr>


                                        <tr>
                                            <asp:Panel ID="panel_7" runat="server">
                                                <td class="nt_style"><%=remaining %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#remaining_id"><b>Joining Pending  </b></a></td>

                                            </asp:Panel>


                                            <%-- <th><a data-toggle="modal" href="#remaining_id"><font color="red"><b><%= remaining %></b></font>Joining Pending </a></th>--%>
                                        </tr>


                                        <tr>
                                            <asp:Panel ID="panel_2" runat="server">
                                                <td class="nt_style"><%=movte_emp_master %></td>
                                                <td style="font: bold;"><a data-toggle="modal" href="#movet_emp_master_link"><b>Employee Movte To  Master</b></a></td>

                                            </asp:Panel>



                                            <%--<th><a data-toggle="modal" href="#emp_details_uploaded_offer"><font color="red"><b><%= emp_details_uploaded %></b></font>Employee Data Uploaded </a></th>--%>
                                        </tr>





                                    </table>
                                </div>



                            </asp:Panel>
                        </div>



                        <div class="modal fade" id="link_send_offer" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Link Send</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_link_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>

                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                            </div>
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                            <div class="col-sm-4">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>


                        <div class="modal fade" id="movet_emp_master_link" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Movte To Employee Master</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_movte_emp" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                            </div>
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                            <div class="col-sm-4">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>



                        <div class="modal fade" id="offer_letter_send_id" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Offer Letter Send</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_offer_letter_send" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                            </div>
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                            <div class="col-sm-4">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>



                        <div class="modal fade" id="offer_letter_pending_id" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Offer Letter Pendig</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_offer_letter_pending" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                            </div>
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                            <div class="col-sm-4">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>



                        <div class="modal fade" id="remaining_id" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Joining Pending</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_remaining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                            </div>
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                            <div class="col-sm-4">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>


                        <div class="modal fade" id="not_movte_emp_id" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Offer Letter Rejected</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_not_movte_emp" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                            </div>
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                            <div class="col-sm-4">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>

                        <div class="modal fade" id="total_Joining_id" role="dialog" data-dismiss="modal" href="#lost">

                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 style="text-align: center">Joining Completed</h4>
                                    </div>

                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-12" style="padding-left: 1%;">
                                                <asp:GridView ID="gv_total_Joining" class="table" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                    <Columns>
                                                        <asp:BoundField DataField="branch_manager" HeaderText="Branch Manager" SortExpression="branch_manager" />
                                                        <asp:BoundField DataField="rm_name" HeaderText="RM Name" SortExpression="rm_name" />
                                                        <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                        <asp:BoundField DataField="mob_no2" HeaderText="Mobile Number" SortExpression="mob_no2" />
                                                        <asp:BoundField DataField="send_email_flag" HeaderText="Status" SortExpression="send_email_flag" />
                                                        <asp:BoundField DataField="send_link_by" HeaderText="Send By" SortExpression="send_link_by" />

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                            </div>
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                            <div class="col-sm-4">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>

                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>


