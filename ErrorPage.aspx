<%@ Page Language="C#" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    EnableViewState="true" CodeBehind="ErrorPage.aspx.cs" Inherits="ZirNetExelLoader.ErrorPage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Excel loader</title>

    <script type="text/javascript" src="JScriptFunctionsStore.js">
    </script>

</head>
<body dir="rtl" style="overflow: auto; background-color: #D6E8FF; height: 100%">
    <form id="form1" runat="server" enctype="multipart/form-data" style="height: 100%;">
    <div style="float:left;width:30%;">
    <asp:Button ID="Button1" runat="server" Text="Save log" Width="178px" BorderColor="#C5C5C5"
        Visible="True" OnClick="Button1_Click" /><br />
    <asp:Button ID="GoBack" runat="server" Text="Go Back..." Width="178px" BorderColor="#C5C5C5"
        Visible="True" OnClick="Button2_Click" />
    </div>
    <div dir="rtl" style="overflow: auto; height: 500px;float:right;">
        <asp:Panel ID="Panel3" runat="server" Height="500px" ScrollBars="Auto"
            BorderColor="White" HorizontalAlign="Center">
            <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#6699CC"
                BorderWidth="2px" ForeColor="Black" Font-Bold="False" HorizontalAlign="Left"
                BorderStyle="Solid" AllowSorting="True" CaptionAlign="Top" Font-Names="Tahoma"
                Font-Size="12pt" GridLines="Horizontal">
                <RowStyle BackColor="White" BorderColor="#6699CC" BorderStyle="None" BorderWidth="1px"
                    HorizontalAlign="Right" VerticalAlign="Middle" Font-Size="10pt" Font-Names="Tahoma"
                    Font-Underline="False" ForeColor="#15428B" />
                <HeaderStyle BackColor="#6693CF" Font-Bold="True" BorderStyle="Solid" BorderWidth="1px"
                    Font-Names="Tahoma" HorizontalAlign="Center" VerticalAlign="Middle" Font-Size="11pt"
                    ForeColor="Black" />
                <AlternatingRowStyle BackColor="White" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px"
                    Font-Size="10pt" ForeColor="#15428B" HorizontalAlign="Right" VerticalAlign="Middle"
                    Wrap="True" Font-Names="Tahoma" Font-Overline="True" />
            </asp:GridView>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
