<%@ Page Language="C#" MaintainScrollPositionOnPostback="true" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="client_dashboard.aspx.cs" Inherits="client_dashboard" Title="Dashboard" EnableEventValidation="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cph_title" runat="Server">
    <title>Home</title>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_header" runat="Server">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />
    <meta charset="utf-8" />

    <%-- new Dashboard --%>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=0, minimal-ui" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="Gradient Able Bootstrap admin template made using Bootstrap 4. The starter version of Gradient Able is completely free for personal project." />
    <meta name="keywords" content="free dashboard template, free admin, free bootstrap template, bootstrap admin template, admin theme, admin dashboard, dashboard template, admin template, responsive" />
    <meta name="author" content="codedthemes" />


    <%-- New background css --%>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/normalize/5.0.0/normalize.min.css" />
    <link rel='stylesheet' href='https://codepen.io/P1N2O/pen/xxbjYqx.css' />
    <link rel="stylesheet" href="./style.css" />
    <%-- New background css --%>


    <!-- Required Jquery -->
    <script type="text/javascript" src="assets/js/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="assets/js/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript" src="assets/js/popper.js/popper.min.js"></script>
    <script type="text/javascript" src="assets/js/bootstrap/js/bootstrap.min.js"></script>
    <!-- jquery slimscroll js -->
    <script type="text/javascript" src="assets/js/jquery-slimscroll/jquery.slimscroll.js"></script>
    <!-- modernizr js -->
    <script type="text/javascript" src="assets/js/modernizr/modernizr.js"></script>
    <!-- am chart -->
    <script src="assets/pages/widget/amchart/amcharts.min.js"></script>
    <script src="assets/pages/widget/amchart/serial.min.js"></script>
    <!-- Chart js -->
    <script type="text/javascript" src="assets/js/chart.js/Chart.js"></script>
    <!-- Todo js -->
    <script type="text/javascript " src="assets/pages/todo/todo.js"></script>
    <!-- Custom js -->
    <script type="text/javascript" src="assets/pages/dashboard/custom-dashboard.min.js"></script>
    <script type="text/javascript" src="assets/js/script.js"></script>
    <script type="text/javascript " src="assets/js/SmoothScroll.js"></script>
    <script src="assets/js/pcoded.min.js"></script>
    <script src="assets/js/vartical-demo.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/2.9.4/Chart.js"></script>
    <script src='https://kit.fontawesome.com/a076d05399.js' crossorigin='anonymous'></script>
    <script src="assets/js/jquery.mCustomScrollbar.concat.min.js"></script>
    <%--   <%--    //<select></select>--%>

    <%--    <link href="assets/bower_components/select2/dist/css/select2.min.css" rel="stylesheet" type="text/css" />--%>
    <%--    <link href="assets/bower_components/select2/dist/css/select2.css" rel="stylesheet" type="text/css"/>--%>--%>

    <link href="https://fonts.googleapis.com/css?family=Open+Sans:400,600" rel="stylesheet" />
    <!-- Required Fremwork -->
    <link rel="stylesheet" type="text/css" href="assets/css/bootstrap/css/bootstrap.min.css" />
    <!-- themify-icons line icon -->
    <link rel="stylesheet" type="text/css" href="assets/icon/themify-icons/themify-icons.css" />
    <link rel="stylesheet" type="text/css" href="assets/icon/font-awesome/css/font-awesome.min.css" />
    <!-- ico font -->
    <link rel="stylesheet" type="text/css" href="assets/icon/icofont/css/icofont.css" />
    <!-- Style.css -->
    <link rel="stylesheet" type="text/css" href="assets/css/style.css" />
    <link rel="stylesheet" type="text/css" href="assets/css/jquery.mCustomScrollbar.css" />
    <%--new Dashboard--%>


    <script src="js/Chart.js"></script>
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
    <link href="dashboard/css/style_grid.css" rel="stylesheet" />
    <link href="dashboard/css/font-awesome.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />
    <script type="text/javascript" src="js/jquery-2.1.4.min.js"></script>
    <script type="text/javascript" src="../assets/bower_components/select2/dist/js/select2.full.min.js"></script>
    <style>
        .modal-ku {
            width: 750px;
            margin: auto;
        }
    </style>
    <link href="css/select2.min.css" rel="stylesheet" />

     <script type="text/javascript">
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


             $(".date-picker1").datepicker({
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'dd/mm/yy',
                 yearRange: '1950',
                 onSelect: function (selected) {
                     $(".date-picker2").datepicker("option", "minDate", selected)
                 }
             });


             $(".date-picker2").datepicker({
                 changeMonth: true,
                 changeYear: true,
                 showButtonPanel: true,
                 dateFormat: 'dd/mm/yy',
                 yearRange: '1950',
                 onSelect: function (selected) {
                     $(".date-picker1").datepicker("option", "maxDate", selected)
                 }
             });
             $(".date-picker1").attr("readonly", "true");
             $(".date-picker2").attr("readonly", "true");

             $('.date-picker12').datepicker({
                 changeMonth: true,
                 changeYear: true,
                 maxDate: 0,
                 yearRange: "1990:+100",
                 showButtonPanel: true,
                 dateFormat: 'mm/yy',
                 onClose: function (dateText, inst) {
                     var month = $("#ui-datepicker-div .ui-datepicker-month :selected").val();
                     var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                     $(this).datepicker('setDate', new Date(year, month, 1));
                 }
             });
             $('.date-picker12').focus(function () {
                 $(".ui-datepicker-calendar").hide();

             });
             $(".date-picker12").attr("readonly", "true");
         }
        </script>

    <script>
        var myWindow;

        function openWin() {
            myWindow = window.open("", "myWindow", "width=200,height=100");
            myWindow.document.write("<p>This is 'myWindow'</p>");
        }

        //function closeWin() {
        //    myWindow.close();
        //}

    </script>
    <%--   modalonmodal--%>
    <script>


        var modal = document.getElementById('myModal');


        var btn = document.getElementById("lnkView");


        $('#add-event-modal').on('click', function (evt) {
            evt.stopPropagation();
        });
        btn.onclick = function () {
            modal.style.display = "block";
        }


        span.onclick = function () {
            modal.style.display = "none";
        }



    </script>
    <script type='text/javascript'>
        function openModal() {
            $('[id*=myModal]').modal('show');
        }
    </script>
    <script type="text/javascript">
        function req_client() {

            var txt_client_code = document.getElementById('<%=ddl_client_name.ClientID %>');
            var Selected_client = txt_client_code.options[txt_client_code.selectedIndex].text;

            if (Selected_client == "Select") {
                alert("Please Select Client Name ");
                txt_client_code.focus();
                return false;
            }
        }
    </script>

    <style>
        body {
            overflow: auto; /* Hide scrollbars */
            /*background: linear-gradient(-45deg, #ee7752, #e73c7e, #23a6d5, #23d5ab);
        background-size: 400% 400%;
        animation: gradient 15s ease infinite;
        height: 100vh;*/
        }

        .box1 {
            border: 1px solid #337AB7;
            border-radius: 3px;
        }

            .box1:hover {
                transform: scale(1.1);
            }

        .top_box1 {
            padding: 10px;
            background-color: #337AB7;
        }

        .end_box1 {
            padding: 10px;
            color: #337AB7;
            background-color: #ebebeb;
        }

        .box2 {
            border: 1px solid #5CB85C;
            border-radius: 3px;
        }

            .box2:hover {
                transform: scale(1.1);
            }

        .top_box2 {
            padding: 10px;
            background-color: #5CB85C;
        }

        .end_box2 {
            padding: 10px;
            color: #5CB85C;
            background-color: #ebebeb;
        }

        .box3 {
            border: 1px solid #F0AD4E;
            border-radius: 3px;
        }

            .box3:hover {
                transform: scale(1.1);
            }

        .top_box3 {
            padding: 10px;
            background-color: #F0AD4E;
        }

        .end_box3 {
            padding: 10px;
            color: #F0AD4E;
            background-color: #ebebeb;
        }

        .box4 {
            border: 1px solid #D8514D;
            border-radius: 3px;
        }

            .box4:hover {
                transform: scale(1.1);
            }

        .top_box4 {
            padding: 10px;
            background-color: #D8514D;
        }

        .end_box4 {
            padding: 10px;
            color: #D8514D;
            background-color: #ebebeb;
        }

        .box5 {
            border: 1px solid #52B5D2;
            border-radius: 3px;
        }

            .box5:hover {
                transform: scale(1.1);
            }

        .top_box5 {
            padding: 10px;
            background-color: #52B5D2;
        }

        .end_box5 {
            padding: 10px;
            color: #52B5D2;
            background-color: #ebebeb;
        }

        .box6 {
            border: 1px solid #6a3579;
            border-radius: 3px;
        }

            .box6:hover {
                transform: scale(1.1);
            }

        .top_box6 {
            padding: 10px;
            background-color: #6a3579;
        }

        .end_box6 {
            padding: 10px;
            color: #6a3579;
            background-color: #ebebeb;
        }

        .box7 {
            border: 1px solid #F0AD4E;
            border-radius: 3px;
        }

            .box7:hover {
                transform: scale(1.1);
            }

        .top_box7 {
            padding: 10px;
            background-color: #F0AD4E;
        }

        .end_box7 {
            padding: 10px;
            color: #F0AD4E;
            background-color: #ebebeb;
        }

        .box8 {
            border: 1px solid #D8514D;
            border-radius: 3px;
        }

            .box8:hover {
                transform: scale(1.1);
            }

        .top_box8 {
            padding: 10px;
            background-color: #D8514D;
        }

        .end_box8 {
            padding: 10px;
            color: #D8514D;
            background-color: #ebebeb;
        }

        .box9 {
            border: 1px solid #52B5D2;
            border-radius: 3px;
        }

            .box9:hover {
                transform: scale(1.1);
            }

        .top_box9 {
            padding: 10px;
            background-color: #52B5D2;
        }

        .end_box9 {
            padding: 10px;
            color: #52B5D2;
            background-color: #ebebeb;
        }

        .text1 {
            color: #fff;
            font-size: 14px;
        }

        .text2 {
            color: #fff;
            font-size: 18px;
        }

        .glyap1 {
            color: #fff;
            font-size: 60px;
        }

        .glyap2 {
            font-size: 15px;
        }

        .blinking {
            animation: blinkingText 2.5s infinite;
        }


        @keyframes blinkingText {

            0% {
                color: /*#000;*/ #1a75ff; /*#FFFFFF*/ /*;*/
            }

            49% {
                color: /*#000;*/ #1a75ff; /*#FFFFFF;*/
            }

            60% {
                color: transparent;
            }

            99% {
                color: transparent;
            }

            100% {
                color: /*#000;*/ /*#1a75ff;*/ #FFFFFF;
            }
        }
    </style>
    <script type="text/javascript">
        $(window).on('load', function () {

        });
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_righrbody" runat="Server">
    <div class="container-fluid">
        <!-- komal script code -->
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div class="text-center"">
        <h1><b>
           <span class="blinking">Welcome To IHMS</span>
        </b></h1>
        </div>
        <div class="row" id="ddl_id" runat="server" style="padding-left: 200px">
            <div class="col-sm-2 col-xs-12">
                <asp:TextBox ID="txttodate" runat="server" Visible="false" class="form-control date-pickers" onclientclick="validate_date()"></asp:TextBox>
            </div>
            <div class="col-sm-2 col-xs-12">
                <br />
                <b>Client Name :</b>
                <asp:DropDownList ID="ddl_client_name" class="form-control ddl" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_client_name_SelectedIndexChanged" Style="height: auto" OnClientClick="validate_date">
                    <asp:ListItem Value="Select">Select</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-sm-2 col-xs-12">
                <br />
                <b>State Name :</b>
                <asp:DropDownList ID="ddl_state" class="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_state_SelectedIndexChanged" Style="height: auto">
                    <asp:ListItem Value="Select">Select</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-sm-2 col-xs-12">
                <br />
                <b>Branch Name :</b>
                <asp:DropDownList ID="ddl_unit" class="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_unit_SelectedIndexChanged" Style="height: auto">
                    <asp:ListItem Value="Select">Select</asp:ListItem>
                </asp:DropDownList>


            </div>
        </div>
        <br /><br />
        <div class="wthree_agile_admin_info" id="temp_hide" runat="server" style="background-color: azure;">
            <div class="clearfix"></div>
            <div class="inner_content">
                    <div class="inner_content_w3_agile_info">
                        <div class="agile_top_w3_grids">
                            <!-- order-card start -->
                            <div class="row">
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-blue order-card">
                                        <a data-toggle="modal" href="#total_employee">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label12" Style="color: black" runat="server" Text="Total Employee"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="lit_t_emp_cnt" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-user f-left" style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-yellow order-card">
                                        <a data-toggle="modal" href="#andriod_login">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label11" Style="color: black" runat="server" Text="Andriod Attendance"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="and_attend" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-android f-left" style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-pink order-card">
                                        <a data-toggle="modal" href="#cleaning_images">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label10" Style="color: black" runat="server" Text="Cleaning Images"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="wrk_img" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-image f-left" style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-green order-card">
                                        <a data-toggle="modal" href="#ID_Card">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label4" runat="server" Style="color: black" Text="ID Card Status"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="idcrd" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-id-card f-left" style="font-size: 48px"></i>
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <asp:Label ID="Label1" runat="server" Text="Dispatch ">
                                                            <asp:Literal ID="dispatch_id_card" runat="server"></asp:Literal>
                                                        </asp:Label>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <asp:Label ID="Label2" runat="server" Text="Pending ">
                                                            <asp:Literal ID="Id_card_Not_dispatch" runat="server"></asp:Literal>
                                                        </asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-blue order-card">
                                        <a data-toggle="modal" href="#emp_track">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label9" Style="color: black" runat="server" Text="Employee Tracking"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="Empl_track" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-map-marker f-left" style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-yellow order-card">
                                        <a data-toggle="modal" href="#pend_doc_Count">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label8" Style="color: black" runat="server" Text="KYC Details"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="doc_cnt" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class='fa fa-file f-left' style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-pink order-card">
                                        <a data-toggle="modal" href="#Tot_branch">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label7" Style="color: black" runat="server" Text="Total Branch"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="totl_branch" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-bar-chart f-left" style="font-size: 48px"></i>
                                                <%--<i class='fa fa-code-branch f-left' style="font-size: 48px"></i>--%>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-green order-card">
                                        <a data-toggle="modal" href="#uni_count">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label3" Style="color: black" runat="server" Text="Uniform Status"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="unifm_cnt" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-user-md f-left" style="font-size: 48px"></i>
                                                <%-- <i class="fa fa-user-tie f-left" style="font-size: 30px"></i>--%>
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <asp:Label ID="Label5" runat="server" Text="Dispatch   ">
                                                            <asp:Literal ID="un_dispatch" runat="server"></asp:Literal>
                                                        </asp:Label>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <asp:Label ID="Label6" runat="server" Text="Pending    ">
                                                            <asp:Literal ID="un_not_dispatch" runat="server"></asp:Literal>
                                                        </asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-blue order-card">
                                        <a data-toggle="modal" href="#comsume_pend_material">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label13" Style="color: black" runat="server" Text="Consumable Material"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="Lit_consumable_material" runat="server"></asp:Literal></b>
                                                    </div>

                                                </div>
                                                <i class="fa fa-shopping-cart f-left" style="font-size: 48px"></i>
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <asp:Label ID="Label14" runat="server" Text="Dispatch ">
                                                            <asp:Literal ID="Lit_Mdis" runat="server"></asp:Literal>
                                                        </asp:Label>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <asp:Label ID="Label15" runat="server" Text="Pending ">
                                                            <asp:Literal ID="Lit_Mndis" runat="server"></asp:Literal>
                                                        </asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-yellow order-card">
                                        <a data-toggle="modal" href="#deep_cleaning_images">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label16" Style="color: black" runat="server" Text="Deep Clean Images"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="lit_dimg" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-image f-left" style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-pink order-card">
                                        <a data-toggle="modal" href="#pest_control">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label17" Style="color: black" runat="server" Text="Pest Control Images"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="lit_pestcontrol" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-image f-left" style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                                <div class="col-md-6 col-xl-3">
                                    <div class="card bg-c-green order-card">
                                        <a data-toggle="modal" href="#fire_extingusher">
                                            <div class="card-block">
                                                <div class="row">
                                                    <div class="col-md-8 m-b-10">
                                                        <b>
                                                            <asp:Label ID="Label18" Style="color: black" runat="server" Text="Fire Extinguisher"></asp:Label></b>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <b style="color: black">
                                                            <asp:Literal ID="lit_fireex" runat="server"></asp:Literal></b>
                                                    </div>
                                                </div>
                                                <i class="fa fa-fire-extinguisher f-left" style="font-size: 48px"></i>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            <div class="row">
                <%-- total_employee--%>
                <div class="modal fade" id="total_employee" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Total Employee </h4>
                            </div>
                             <div class="col-md-6">
                                 <asp:Label ID="Label19" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_1" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel123" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gv_total_emp" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemStyle Width="20px" />
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="STATE_NAME" HeaderText="State Name" SortExpression="STATE_NAME" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="emp_code" HeaderText="Employee ID" SortExpression="emp_code" />
                                                    <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                    <asp:BoundField DataField="EMP_MOBILE_NO" HeaderText="EMP MOBILE NO" SortExpression="EMP_MOBILE_NO" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <%--END total_employee--%>

                <%--andriod_login--%>
                <div class="modal fade" id="andriod_login" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Todays Present Employee </h4>
                            </div>
                            <div class="col-md-6">
                                 <asp:Label ID="Label20" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_2" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel5" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gv_andriod" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                <Columns>
                                                     <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemStyle Width="20px" />
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="STATE_NAME" HeaderText="State Name" SortExpression="STATE_NAME" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="emp_name" HeaderText="Employee Name" SortExpression="emp_name" />
                                                    <asp:BoundField DataField="EMP_MOBILE_NO" HeaderText="EMP MOBILE NO" SortExpression="EMP_MOBILE_NO" />
                                                    <asp:BoundField DataField="Camera_intime" HeaderText="IN Time" SortExpression="Camera_intime" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <%--END andriod_login--%>

                <%-- cleaning_images --%>
                <div class="modal fade" id="cleaning_images" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Cleaning Images</h4>
                            </div>
                            <div class="col-md-6">
                                  <asp:Label ID="Label21" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_3" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                            <div class="modal-body">
                                <div class="row">
                               <div class="row text-center">
                                <div class="col-sm-3  col-md-offset-1 col-xs-12">
                                    <b>From Date :</b>
                                    <asp:TextBox ID="txt_cln_from_date" CssClass="form-control date-picker1" runat="server" ></asp:TextBox>
                                </div>
                                <div class="col-sm-3 col-xs-12">
                                    <b>To Date :</b>
                                    <asp:TextBox ID="txt_cln_to_date" CssClass="form-control date-picker2" runat="server" ></asp:TextBox>
                                </div>
                                <div class="col-sm-3 col-xs-12">
                                        <asp:Button ID="btn_cln_img" runat="server" CssClass="btn btn-primary" Text="SHOW" OnClick="btn_cln_img_Click" style="margin-top:10px" OnClientClick="return req_client();"/>
                                 </div>
                               </div><br />
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel1" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gv_clean" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1" OnRowDataBound="gv_clean_RowDataBound">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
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
                                                    <asp:BoundField DataField="Id" HeaderText="ID" SortExpression="Id" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="datecurrent" HeaderText="Date" SortExpression="datecurrent" />
                                                    <asp:TemplateField HeaderText="Image">
                                                    <ItemTemplate>
                                                    <asp:Image ID="image_name" runat="server" Height="50" Width="50" />
                                                    <br />
                                                    <asp:LinkButton ID="btnviewclean" CommandArgument='<%# "working_images\\"+Eval("image_name") %>' Font-Bold="true" runat="server" OnClick="btnview_Click">
                                                    <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                    </asp:LinkButton>
                                                    <%--<asp:LinkButton ID="image_name1" runat="server" OnClick="wrk_file1_Click" ForeColor="Red">
                                                    <img alt="" height="20"  src="Images/download_doc.png" width="20" />
                                                    </asp:LinkButton>--%>
                                                    </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <%--END cleaning_images --%>

                <%-- Tot_branch --%>
                <div class="modal fade" id="Tot_branch" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Total Branch</h4>
                            </div>
                            <div class="col-md-6">
                                  <asp:Label ID="Label25" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_7" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel2" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gv_branch" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemStyle Width="20px" />
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                                    <asp:BoundField DataField="STATE_NAME" HeaderText="State Name" SortExpression="STATE_NAME" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="Emp_Count" HeaderText="Employee Count" SortExpression="Emp_Count" />
                                                    <asp:BoundField DataField="branch_status" HeaderText="Branch Status" SortExpression="branch_status" />

                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>

                            <div class="modal-footer">
                                <div class="row text-center">
                                    <div class="col-sm-4">
                                        <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <%-- Tot_branch --%>

                <%-- Uniform Tracking --%>
                <div class="modal fade" id="uni_count" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Uniform Details</h4>
                            </div>
                            <div class="col-md-6">
                                  <asp:Label ID="Label26" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_8" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-3 col-xs-12 text-right">
                                                Uniform Status :
                                            </div>
                                            <div class="col-sm-3 col-xs-12 text-right">
                                                <asp:DropDownList ID="ddl_uniform" runat="server" Style="width: auto; height: auto" class="form-control" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true">
                                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                                    <asp:ListItem Value="1">Uniform Dispatch</asp:ListItem>
                                                    <asp:ListItem Value="2">Uniform Not Dispatch</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-sm-12">
                                                <asp:Panel ID="Panel7" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                                    <asp:GridView ID="gv_uniform" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                        <EditRowStyle BackColor="#999999" />
                                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                        <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                        <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr No.">
                                                                <ItemStyle Width="20px" />
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex+1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="client_Name" HeaderText="Client Name" SortExpression="client_Name" />
                                                            <asp:BoundField DataField="LOCATION" HeaderText="State Name" SortExpression="LOCATION" />
                                                            <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                            <asp:BoundField DataField="EMP_NAME" HeaderText="Employee Name" SortExpression="EMP_NAME" />
                                                            <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />

                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <%-- END Uniform Tracking --%>

                <%-- ID Card--%>
                <div class="modal fade" id="ID_Card" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">ID CARD</h4>
                            </div>
                               <div class="col-md-6">
                                  <asp:Label ID="Label22" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_4" runat="server"></asp:Literal>
                                  </asp:Label>
                               </div>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-3 col-xs-12 text-right">
                                                ID Status :
                                            </div>
                                            <div class="col-sm-3 col-xs-12 text-right">
                                                <asp:DropDownList ID="ddl_id_crd" runat="server" class="form-control" Style="width: auto; height: auto" OnSelectedIndexChanged="ddl_id_crd_SelectedIndexChanged" AutoPostBack="true">
                                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                                    <asp:ListItem Value="1">Pending ID Card</asp:ListItem>
                                                    <asp:ListItem Value="2">Dispatch ID Card</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-sm-12">
                                                <asp:Panel ID="Panel3" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                                    <asp:GridView ID="gv_id_card" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                        <EditRowStyle BackColor="#999999" />
                                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                        <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                        <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="Sr No.">
                                                                <ItemStyle Width="20px" />
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex+1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                                            <asp:BoundField DataField="LOCATION" HeaderText="Location" SortExpression="LOCATION" />
                                                            <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                            <asp:BoundField DataField="EMP_NAME" HeaderText="Employe Name" SortExpression="EMP_NAME" />
                                                            <asp:BoundField DataField="emp_code" HeaderText="Employee Code" SortExpression="emp_code" />
                                                            <asp:BoundField DataField="id_card_dispatch_date" HeaderText="Dispatch Date" SortExpression="id_card_dispatch_date" />
                                                            <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="modal-footer">
                                        <div class="row text-center">
                                            <div class="col-sm-4">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <%--END ID Card--%>


                <%--Employee Tracking  --%>
                <div class="modal fade" id="emp_track" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Employe Tracking</h4>
                            </div>
                            <div class="col-md-6">
                                  <asp:Label ID="Label23" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_5" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel4" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gv_location_track" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                <Columns>
                                                     <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemStyle Width="20px" />
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="STATE_NAME" HeaderText="State Name" SortExpression="STATE_NAME" />
                                                    <asp:BoundField DataField="UNIT_NAME" HeaderText="Unit Name" SortExpression="UNIT_NAME" />
                                                    <asp:BoundField DataField="emp_code" HeaderText="EMPLOYEE CODE" SortExpression="emp_code" />
                                                    <asp:BoundField DataField="cur_latitude" HeaderText="Current Latitude" SortExpression="cur_latitude" />
                                                    <asp:BoundField DataField="cur_longtitude" HeaderText="Current Longitude" SortExpression="cur_longtitude" />
                                                    <asp:BoundField DataField="cur_address" HeaderText="Current Address" SortExpression="cur_address" />
                                                    <asp:BoundField DataField="cur_date" HeaderText="Current Date" SortExpression="cur_date" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <div class="row text-center">
                                    <div class="col-sm-4">
                                        <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <%--END Employee Tracking  --%>

                <%--KYC--%>
                <div class="modal fade" id="pend_doc_Count" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">KYC Document</h4>
                            </div>
                             <div class="col-md-6">
                                  <asp:Label ID="Label24" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_6" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
							<div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel6" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="GV_KYC" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1" OnRowDataBound="GV_KYC_RowDataBound">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemStyle Width="20px" />
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--                                         <asp:BoundField DataField="id" HeaderText="Id" SortExpression="id" />--%>

                                                    <%--                                        <asp:BoundField DataField="client_code" HeaderText="Client Code" SortExpression="client_code" />--%>
                                                     <asp:BoundField DataField="client_wise_state" HeaderText="STATE NAME" SortExpression="client_wise_state" />
                                                     <asp:BoundField DataField="UNIT_NAME" HeaderText="UNIT NAME" SortExpression="UNIT_NAME" />
                                                     <asp:BoundField DataField="EMP_CODE" HeaderText=" EMPLOYEE CODE" SortExpression="EMP_CODE" />
                                                    <asp:BoundField DataField="EMP_NAME" HeaderText=" EMPLOYEE NAME" SortExpression="EMP_NAME" />
                                                    <asp:TemplateField HeaderText="Employee PAN CARD Card">
                                                        <ItemTemplate>
                                                            <asp:Image ID="EMP_ADHAR_PAN" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("EMP_ADHAR_PAN") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen" CommandArgument='<%# "EMP_Images\\"+Eval("EMP_ADHAR_PAN") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="EMP_ADHAR_PAN1" Text="Download" runat="server" OnClick="EMP_ADHAR_PAN1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <%--                                        <asp:BoundField DataField="EMP_ADHAR_PAN" HeaderText="Employee Adhar Card" SortExpression="EMP_ADHAR_PAN" />--%>
                                                    <%--<asp:TemplateField HeaderText="Image" >
                                            <%--<ItemTemplate>
                                             <asp:Image ID="Img1" runat="server"  />
                                                </ItemTemplate>
                                              </asp:TemplateField>--%>
                                                    <%--                         <asp:BoundField DataField="EMP_10TH_MARKSHEET" HeaderText="EMP 10th Marksheet" SortExpression="EMP_10TH_MARKSHEET" />--%>

                                                    <asp:TemplateField HeaderText="EMP 10th Marksheet">
                                                        <ItemTemplate>
                                                            <asp:Image ID="EMP_10TH_MARKSHEET" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("EMP_10TH_MARKSHEET") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen1" CommandArgument='<%# "EMP_Images\\"+Eval("EMP_10TH_MARKSHEET") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="EMP_10TH_MARKSHEET1" Text="Download" runat="server" OnClick="EMP_10TH_MARKSHEET1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <%--                                          <asp:BoundField DataField="EMP_12TH_MARKSHEET" HeaderText=" EMP_12TH_MARKSHEET " SortExpression="EMP_12TH_MARKSHEET" />--%>

                                                    <asp:TemplateField HeaderText="EMP 12th Marksheet">
                                                        <ItemTemplate>
                                                            <asp:Image ID="EMP_12TH_MARKSHEET" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("EMP_12TH_MARKSHEET") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen2" CommandArgument='<%# "EMP_Images\\"+Eval("EMP_12TH_MARKSHEET") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="EMP_12TH_MARKSHEET1" Text="Download" runat="server" OnClick="EMP_12TH_MARKSHEET1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <%--                                        <asp:BoundField DataField="FormNo_2" HeaderText="FormNo_2 " SortExpression="FormNo_2" />--%>

                                                    <asp:TemplateField HeaderText="FormNo_2">
                                                        <ItemTemplate>
                                                            <asp:Image ID="FormNo_2" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("FormNo_2") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen3" CommandArgument='<%# "EMP_Images\\"+Eval("FormNo_2") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="FormNo_21" Text="Download" runat="server" ForeColor="Red" OnClick="FormNo_21_Click"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--                                        <asp:BoundField DataField="FormNo_11" HeaderText="FormNo_11" SortExpression="FormNo_11" />--%>
                                                    <asp:TemplateField HeaderText="FormNo_11">
                                                        <ItemTemplate>
                                                            <asp:Image ID="FormNo_11" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("FormNo_11") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen4" CommandArgument='<%# "EMP_Images\\"+Eval("FormNo_11") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                           <%-- <asp:LinkButton ID="FormNo_111" Text="Download" runat="server" OnClick="FormNo_111_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--   <asp:BoundField DataField="emp_signature" HeaderText="emp_signature" SortExpression="emp_signature" />--%>
                                                    <asp:TemplateField HeaderText="Employee Signature">
                                                        <ItemTemplate>
                                                            <asp:Image ID="emp_signature" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("emp_signature") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen5" CommandArgument='<%# "EMP_Images\\"+Eval("emp_signature") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                           <%-- <asp:LinkButton ID="emp_signature1" Text="Download" runat="server" OnClick="emp_signature1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--                                        <asp:BoundField DataField="original_photo" HeaderText="Photo Of Employee" SortExpression="original_photo" />--%>
                                                    <asp:TemplateField HeaderText="Employee Photograph">
                                                        <ItemTemplate>
                                                            <asp:Image ID="original_photo" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("original_photo") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen6" CommandArgument='<%# "EMP_Images\\"+Eval("original_photo") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="original_photo1" Text="Download" runat="server" OnClick="original_photo1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--                                        <asp:BoundField DataField="original_adhar_card" HeaderText="Adhar Card" SortExpression="original_adhar_card" />--%>
                                                    <asp:TemplateField HeaderText="Employee original adhar card">
                                                        <ItemTemplate>
                                                            <asp:Image ID="original_adhar_card" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("original_adhar_card") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen7" CommandArgument='<%# "EMP_Images\\"+Eval("original_adhar_card") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="original_adhar_card1" Text="Download" runat="server" OnClick="original_adhar_card1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--                                        <asp:BoundField DataField="original_address_proof" HeaderText="Adress Proof" SortExpression="original_address_proof" />--%>
                                                    <asp:TemplateField HeaderText="Employee Address proof">
                                                        <ItemTemplate>
                                                            <asp:Image ID="original_address_proof" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("original_address_proof") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen8" CommandArgument='<%# "EMP_Images\\"+Eval("original_address_proof") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="original_address_proof1" Text="Download" runat="server" OnClick="original_address_proof1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--                                        <asp:BoundField DataField="bank_passbook" HeaderText="Bank Passbook" SortExpression="bank_passbook" />--%>

                                                    <asp:TemplateField HeaderText="Employee Bank Passbook">
                                                        <ItemTemplate>
                                                            <asp:Image ID="bank_passbook" runat="server" ImageUrl='<%# "EMP_Images\\"+Eval("bank_passbook") %>' Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnOpen9" CommandArgument='<%# "EMP_Images\\"+Eval("bank_passbook") %>' Font-Bold="true" runat="server" OnClick="btnOpen_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="bank_passbook1" Text="Download" runat="server" OnClick="bank_passbook1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <%--END kyc count--%>

                <%--consumable material--%>
                <div class="modal fade" id="comsume_pend_material" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Consumable Material Details</h4>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-sm-3 col-xs-12 text-right">
                                                Material Status :
                                            </div>
                                            <div class="col-sm-3 col-xs-12 text-right">
                                                <asp:DropDownList ID="ddl_mateial" runat="server" Style="width: auto; height: auto" class="form-control" OnSelectedIndexChanged="ddl_mateial_SelectedIndexChanged" AutoPostBack="true">
                                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                                    <asp:ListItem Value="dispatch">Dispatch Material</asp:ListItem>
                                                    <asp:ListItem Value="pending">Pending Material</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-sm-12">
                                                <asp:Panel ID="Panel8" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                                    <asp:GridView ID="Gv_consmaterial" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1">
                                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                        <EditRowStyle BackColor="#999999" />
                                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                        <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                        <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr No.">
                                                                <ItemStyle Width="20px" />
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex+1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="state" HeaderText="state" SortExpression="state" />
                                                            <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                            <asp:BoundField DataField="dispatch_date" HeaderText="Dispatch Date" SortExpression="dispatch_date" />
                                                            <asp:BoundField DataField="material_type" HeaderText="Material Type" SortExpression="material_type" />
                                                            <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <div class="row text-center">
                                                <div class="col-sm-4">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <%--END consumable material--%>

                <%--deep_cleaning_images--%>
                <div class="modal fade" id="deep_cleaning_images" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Deep Cleaning Images</h4>
                            </div>
                              <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                            <div class="modal-body">
                             <div class="row">
                                  <div class=" col-md-4 col-xs-12">
                                 <asp:TextBox ID="txt_month_year" Class="form-control date-picker" runat="server"></asp:TextBox>
                                 </div>
                                   <div class=" col-md-4 col-xs-12">
                                        <asp:Button ID="btn_show_dc_img" runat="server" CssClass="btn btn-primary" Text="SHOW" OnClick="btn_show_dc_img_Click" OnClientClick="return req_client();"/>
                                 </div>
                                  <div class="col-md-6">
                                     <asp:Label ID="Label28" runat="server" class="row text-center">
                                       <asp:Literal ID="lit_msg_10" runat="server"></asp:Literal>
                                      </asp:Label>
                                  </div>
							
                                 <div class="col-sm-12">
                                        <asp:Panel ID="Panel10" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gv_deep_cleaning" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1" OnRowDataBound="gv_deep_cleaning_RowDataBound">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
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
                                                    <asp:BoundField DataField="Id" HeaderText="ID" SortExpression="Id" />
                                                    <asp:BoundField DataField="client_name" HeaderText="Client Name" SortExpression="client_name" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="datecurrent" HeaderText="Date" SortExpression="datecurrent" />
                                                    <asp:TemplateField HeaderText="Image">
                                                        <ItemTemplate>
                                                            <asp:Image ID="image_name" runat="server" Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnview" CommandArgument='<%# "working_images\\"+Eval("image_name") %>' Font-Bold="true" runat="server" OnClick="btnview_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                           <%-- <asp:LinkButton ID="deepimage_name1" Text="Download" runat="server" OnClick="deepimage_name1_Click" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                             <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                               </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <%--END deep_cleaning_images--%>

                <%-- pest control--%>
                <div class="modal fade" id="pest_control" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Pest Control Images</h4>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                            <div class="modal-body">
                                 <div class="row">
                                  <div class=" col-md-4 col-xs-12">
                                  <asp:TextBox ID="txt_pc_date" Class="form-control date-picker" runat="server"></asp:TextBox>
                                  </div>
                                  <div class=" col-md-4 col-xs-12">
                                        <asp:Button ID="btn_show_pc_img" runat="server" CssClass="btn btn-primary" Text="SHOW" OnClick="btn_show_pc_img_Click" OnClientClick="return req_client();"/>
                                  </div>
                                  <div class="col-md-6">
                                  <asp:Label ID="Label29" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_11" runat="server"></asp:Literal>
                                   </asp:Label>
                                   </div>
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel11" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gv_pest_control" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1" OnRowDataBound="gv_pest_control_RowDataBound">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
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
                                                    <asp:BoundField DataField="Id" HeaderText="ID" SortExpression="Id" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="datecurrent" HeaderText="Date" SortExpression="datecurrent" />
                                                    <asp:TemplateField HeaderText="Image">
                                                        <ItemTemplate>
                                                            <asp:Image ID="image_name" runat="server" Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btnview" CommandArgument='<%# "working_images\\"+Eval("image_name") %>' Font-Bold="true" runat="server" OnClick="btnview_Click">
                                                            <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="pest_control_img" runat="server" OnClick="pest_control_img_Click" ForeColor="Red">
                                                            <img alt="" height="20"  src="Images/download_doc.png" width="20" />
                                                            </asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <%--END pest control--%>

                <%-- fire extinguisher--%>
                <div class="modal fade" id="fire_extingusher" role="dialog" data-dismiss="modal">
                    <div class="modal-dialog" style="position: initial;">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Fire Extinguisher</h4>
                            </div>
                               <div class="col-md-6">
                                  <asp:Label ID="Label30" runat="server" class="row text-center">
                                    <asp:Literal ID="lit_msg_12" runat="server"></asp:Literal>
                                 </asp:Label>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Panel ID="Panel12" runat="server" CssClass="grid-view" Style="max-height: 300px; overflow-y: auto">
                                            <asp:GridView ID="gridview_fire_extinguisher" class="table" Width="100%" HeaderStyle-CssClass="FixedHeader" runat="server" AutoGenerateColumns="false" ShowFooter="false" data-toggle="modal" href="#Div1" OnRowDataBound="gridview_fire_extinguisher_RowDataBound">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                                <EditRowStyle BackColor="#999999" />
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#ab0dc8" Font-Bold="True" ForeColor="White" Width="50" />
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#ffffff" ForeColor="#333333" />
                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                                <Columns>

                                                    <asp:TemplateField HeaderText="Sr No.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="id" HeaderText="id" SortExpression="id" />
                                                    <asp:BoundField DataField="state_name" HeaderText="State Name" SortExpression="state_name" />
                                                    <asp:BoundField DataField="unit_name" HeaderText="Branch Name" SortExpression="unit_name" />
                                                    <asp:BoundField DataField="fire_ex_type" HeaderText="Types Of Extiguisher" SortExpression="fire_ex_type" />
                                                    <%-- <asp:BoundField DataField="renewal_date" HeaderText="Renewal Date" SortExpression="renewal_date" />--%>
                                                    <asp:BoundField DataField="expiry_date" HeaderText=" Expiry date" SortExpression="expiry_date" />
                                                    <asp:BoundField DataField="weight_in_kg" HeaderText="Weight In KG " SortExpression="weight_in_kg" />
                                                    <asp:BoundField DataField="vender_name" HeaderText="Vendor Name" SortExpression="vender_name" />
                                                    <asp:BoundField DataField="vender_no" HeaderText="Vendor Contact Number" SortExpression="vender_no" />


                                                    <asp:TemplateField HeaderText="Fire Equipment Report">
                                                        <ItemTemplate>
                                                            <asp:Image ID="fire_upload" runat="server" Height="50" Width="50" />
                                                            <br />
                                                            <asp:LinkButton ID="btn_viewfireextinguisher" CommandArgument='<%# "fire_extinguisher\\"+Eval("fire_upload") %>' Font-Bold="true" runat="server" OnClick="btn_viewfireextinguisher_Click">
                                                                <img alt="" height="20"  src="Images/view_icon.png" width="20" />
                                                            </asp:LinkButton>
                                                            <%--<asp:LinkButton ID="fireex_img" Text="Download" OnClick="fireex_img_Click" runat="server" ForeColor="Red"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row text-center">
                                        <div class="col-sm-4">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">CLOSE</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <%--END fire extinguisher--%>
            </div>
        </div>
    </div>
</asp:Content>




