<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="viewimage.aspx.cs" Inherits="staff.viewimage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DataList ID="DataList1" runat="server" DataSourceID="SqlDataSource1" RepeatDirection="Horizontal">
                <ItemTemplate>
                    id:<asp:Label ID="Label1" runat="server" Text='<%# Eval("reg_id") %>'></asp:Label>
                    <br />
                    Name:<asp:Label ID="Label2" runat="server" Text='<%# Eval("name") %>'></asp:Label>
                    <br />
                    &nbsp;<asp:Image ID="Image1" runat="server" ImageUrl='<%# "upimage/"+Eval("file_name") %>' Width="201px" />
                </ItemTemplate>
            </asp:DataList>
            <br />
            <asp:SqlDataSource ID="SqlDataSource1" runat="server"
                ConnectionString="Data Source=DESKTOP-DRCQ0NO\SQLEXPRESS;Initial Catalog=staff;Integrated Security=True"
                ProviderName="System.Data.SqlClient"
                SelectCommand="select * from upload_tb inner join registration_tb on upload_tb.reg_id=registration_tb.reg_id"
                ></asp:SqlDataSource>
        </div>
    </form>
</body>
</html>
