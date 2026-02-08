<%@ Page Language="C#" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    EnableViewState="true" CodeBehind="Default.aspx.cs" Inherits="ZirNetExelLoader._Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Excel loader</title>

    <script type="text/javascript" src="JScriptFunctionsStore.js">
    </script>
    <script type="text/javascript" src="jQuery.js"></script>
    <script type="text/javascript">
        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }
        $(function () {
            $('#<%=Button2.ClientID%>').live("click", function () {
                ShowProgress();
            });
        });
    </script>
    <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
            z-index: 99;
            opacity: 0.2;
            filter: alpha(opacity=20);
            -moz-opacity: 0.2;
            min-height: 100%;
            width: 100%;
        }

        .loading {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #67CFF5;
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
        }
        .auto-style4 {
            width: 632px;
            height: 46px;
        }
        .auto-style5 {
            width: 659px;
            height: 46px;
        }
        .auto-style6 {
            width: 188px;
            height: 46px;
        }
        .auto-style7 {
            width: 632px;
            height: 47px;
        }
        .auto-style8 {
            width: 659px;
            height: 47px;
        }
        .auto-style9 {
            width: 188px;
            height: 47px;
        }
        .auto-style10 {
            width: 632px;
            height: 34px;
        }
        .auto-style11 {
            width: 659px;
            height: 34px;
        }
        .auto-style12 {
            width: 188px;
            height: 34px;
        }
        .auto-style13 {
            width: 632px;
            height: 45px;
        }
        .auto-style14 {
            width: 659px;
            height: 45px;
        }
        .auto-style15 {
            width: 188px;
            height: 45px;
        }
    </style>
</head>
<body dir="rtl" style="background-color: #D6E8FF;">
    <form id="form1" runat="server" enctype="multipart/form-data">
        <div dir="rtl">
            <table style="width: 100%; vertical-align: middle; direction: rtl; text-align: center;">
                <tr>
                    <td colspan="3" scope="row" style="font-size: 14pt; vertical-align: middle; color: #ffffff; direction: rtl; font-family: Tahoma; height: 52px; background-color: #6693cf; text-align: center">ברוכים הבאים לטעינת קבצים!
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: middle; width: 632px; height: 41px; text-align: left"></td>
                    <td style="width: 659px; height: 41px"></td>
                    <td style="width: 188px; height: 41px"></td>
                </tr>
                <tr>
                    <td style="height: 41px; width: 632px; vertical-align: middle; text-align: left;">
                        <asp:Label ID="Label3" runat="server" Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"
                            Text="בחירת משתמש"
                            Width="50%"></asp:Label>
                    </td>
                    <td style="height: 41px; width: 659px;">
                        <asp:DropDownList ID="DropDownList1" runat="server" Width="433px">
                        </asp:DropDownList>
                    </td>
                    <td style="height: 41px; width: 188px;"></td>
                </tr>
                <tr>
                    <td style="height: 42px; text-align: left; width: 632px;">
                        <asp:Label ID="Label12" runat="server" Text="בחירת ספק" Width="50%" Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"></asp:Label>
                    </td>
                    <td style="width: 659px; height: 42px;">
                        <asp:DropDownList ID="DropDownList2" runat="server" Width="436px" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td style="width: 188px; height: 42px"></td>
                </tr>
                <tr>
                    <td style="height: 45px; text-align: left; width: 632px;">
                        <asp:Label ID="Label13" runat="server" Text="בחירת מוצר" Width="50%" Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"></asp:Label>
                    </td>
                    <td style="width: 659px; height: 45px">
                        <asp:DropDownList ID="DropDownList3" runat="server" Width="433px" >
                        </asp:DropDownList>
                    </td>
                    <td style="width: 188px; height: 45px"></td>
                </tr>
                <tr>
                    <td style="text-align: left; " class="auto-style7">
                        <asp:Label ID="Label6" runat="server" Text="תבחר קובץ חשבונית" Width="50%" Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"
                            Height="40px"></asp:Label>
                    </td>
                    <td class="auto-style8">
                        <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Select excel file to download..."
                            Width="293px" BorderStyle="Outset" BorderColor="#C5C5C5" /><br />
                        <asp:Label ID="Label4" runat="server" Style="font-size: 9pt; vertical-align: bottom; color: #0000ff; direction: rtl; font-family: Tahoma; text-align: center"
                            Width="30%"></asp:Label>
                    </td>
                    <td class="auto-style9"></td>
                </tr>
                <tr>
                    <td style="text-align: left; " class="auto-style4">
                        <asp:Label ID="Label11" runat="server" Text="תבחר קובץ מוצרי חשבונית" Width="50%"
                            Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"
                            Height="37px"></asp:Label>
                        <asp:Label ID="LblHasbonitName" runat="server" Text="מספר חשבונית" Width="50%" Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"
                            Height="37px"></asp:Label>
                    </td>
                    <td class="auto-style5">
                        <asp:TextBox runat="server" Width="293px" BorderStyle="Outset" BorderColor="#C5C5C5"
                            ID="TbHasbonitName"></asp:TextBox>
                        <asp:FileUpload ID="FileUpload2" runat="server" Width="293px" BorderStyle="Outset"
                            BorderColor="#C5C5C5" /><br />
                        <asp:Label ID="Label5" runat="server" Style="font-size: 9pt; vertical-align: bottom; color: #0000ff; direction: rtl; font-family: Tahoma; text-align: center"
                            Width="30%"></asp:Label>
                    </td>
                    <td class="auto-style6"></td>
                </tr>
                <tr>
                    <td align="left" class="auto-style13">
                        <asp:Label ID="LblHasbonitName0" runat="server" Text="מספר חשבונית" Width="50%" Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"
                            Height="37px" Visible="False"></asp:Label>
                    </td>
                    <td class="auto-style14">
                        <asp:TextBox runat="server" Width="293px" BorderStyle="Outset" BorderColor="#C5C5C5"
                            ID="TbHasbonitName0" Visible="False"></asp:TextBox>
                    </td>
                    <td class="auto-style15"></td>
                </tr>
                <tr>
                    <td class="auto-style10">
                        <asp:DropDownList ID="DropDownList4" runat="server" Style="font-size: 9pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"
                            Width="80%">
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style11">
                        <asp:Button ID="Button2" runat="server" Text="Create" Width="187px" BorderColor="#C5C5C5"  />
                    </td>
                    <td class="auto-style12"></td>
                </tr>
                <tr>
                    <td style="width: 632px"></td>
                    <td style="width: 659px"></td>
                    <td style="width: 188px"></td>
                </tr>
                <tr>
                    <td style="width: 632px; vertical-align: middle; text-align: left; height: 34px;">
                        <asp:Label ID="Label1" runat="server" Height="40px" Style="font-size: 11pt; vertical-align: middle; color: black; direction: rtl; font-family: Tahoma; text-align: right"
                            Text="תבחר מחיצה לקובץ לוג"
                            Width="60%"></asp:Label>
                    </td>
                    <td style="width: 659px; vertical-align: middle; height: 34px; text-align: center;">
                        <asp:Button ID="Button1" runat="server" Text="Save log" Width="178px" BorderColor="#C5C5C5"
                            Visible="False" OnClick="Button1_Click" />&nbsp;<br />
                    </td>
                    <td style="width: 188px; height: 34px;"></td>
                </tr>
                <tr>
                    <td style="width: 632px; height: 29px"></td>
                    <td style="width: 659px; height: 29px;">
                        <asp:Label ID="Label2" runat="server" Visible="False" Width="187px"></asp:Label>
                    </td>
                    <td style="width: 188px; height: 29px;"></td>
                </tr>
                <tr>
                    <td style="width: 632px"></td>
                    <td style="width: 659px"></td>
                    <td style="width: 188px"></td>
                </tr>
            </table>
        </div>
        <div class="loading" align="center">
            <img src="loader.gif" width="70" alt="" />
            <br />
            אנא המתן...<br />
        </div>
    </form>
</body>
</html>
