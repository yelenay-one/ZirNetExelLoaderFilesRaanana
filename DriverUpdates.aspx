<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DriverUpdates.aspx.cs"
    Inherits="ZirNetExelLoader.DriverUpdates" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>תוכניות שירות</title>

    <script type="text/javascript" src="JScriptFunctionsStore.js">
    </script>

    <style type="text/css">
        .style1
        {
            height: 52px;
            width: 590px;
        }
        .style2
        {
            height: 52px;
            width: 1334px;
        }
    </style>
</head>
<body dir="rtl" style="background-color: #D6E8FF;">
    <form id="form1" runat="server" enctype="multipart/form-data">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="600">
    </asp:ScriptManager>
    <div dir="rtl">
        <table style="width: 100%; vertical-align: middle; direction: rtl; text-align: center;">
            <tr>
                <td scope="row" style="font-size: 14pt; vertical-align: middle; color: #ffffff; direction: rtl;
                    font-family: Tahoma; height: 52px; background-color: #6693cf; text-align: center">
                    עידכון Cost Center
                </td>
            </tr>
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td scope="row" style="font-size: 14pt; vertical-align: middle; color: #ffffff; direction: rtl;
                                        font-family: Tahoma; background-color: #6693cf; text-align: rught" class="style1">
                                        <asp:Button ID="btnRunUpdate" runat="server" Text="עדכן" OnClick="btnRunUpdate_Click" />
                                    </td>
                                    <td scope="row" style="font-size: 14pt; vertical-align: middle; color: #ffffff; font-family: Tahoma;
                                        background-color: #6693cf; text-align: center" class="style2">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
                                            <ProgressTemplate>
                                                <div>
                                                    עידכון cost center מתבצע כעת
                                                    <br />
                                                    אנא המתן לסיום.
                                                </div>
                                                <img src="ajax-loader.gif" />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                        <asp:Label runat="server" ID="labelMsg"></asp:Label>
                                    </td>
                                </tr>
                                <asp:Repeater ID="test" runat="server">
                                    <HeaderTemplate>
                                        <tr>
                                            <td colspan="2" scope="row" style="font-size: 14pt; vertical-align: text-top; color: #000000;
                                                font-family: Tahoma; text-align: right; border:solid 2px #ffffff" class="style2">
                                                <div>דוח שגויים:</div>
                                                <div style="height:300px; overflow:scroll;">
                                                <ol>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li>
                                            <%#Container.DataItem %></li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ol></div> </td> </tr>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
