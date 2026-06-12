<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="staff_reg.aspx.cs" Inherits="staff.staff_reg" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <br />
            Name:<asp:TextBox ID="Text_name" runat="server"></asp:TextBox><br />
            Email:<asp:TextBox ID="Text_mail" runat="server"></asp:TextBox>
            <br />
            gender<asp:RadioButton ID="RadioButton1" runat="server" Text="Male" OnCheckedChanged="RadioButton1_CheckedChanged" GroupName="gender" />
            <asp:RadioButton ID="RadioButton2" runat="server" Text="Female" GroupName="gender" />
            <br />
            dob<asp:DropDownList ID="DropDownList1" runat="server">
                <asp:ListItem Value="">DATE</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList2" runat="server">
                <asp:ListItem Value="">MONTH</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList3" runat="server">
                <asp:ListItem Value="">YEAR</asp:ListItem>
            </asp:DropDownList>
            <br />
            dept<asp:DropDownList ID="DropDownList4" runat="server">
                <asp:ListItem Value="">Select</asp:ListItem>
                <asp:ListItem>developer</asp:ListItem>
                <asp:ListItem>tester</asp:ListItem>
                <asp:ListItem>network</asp:ListItem>
            </asp:DropDownList>
            <br />
            password<asp:TextBox ID="Text_password" runat="server"></asp:TextBox><br />
            <asp:Button ID="Button1" runat="server" Text="submit" OnClick="Button1_Click" />
            </div>
    </form>
</body>
</html>
