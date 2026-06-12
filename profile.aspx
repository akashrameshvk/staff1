<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="staff.profile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Image ID="Image1" runat="server" Width="156px" />
            <br />
            name:<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
            <br />
            id:<asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
            <br />
            email:<asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
