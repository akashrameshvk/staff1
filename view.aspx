<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="view.aspx.cs" Inherits="staff.view" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
        <div>
            <br />
            </div>
    <form id="form1" runat="server">
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="reg_id" HeaderText="Id" />
                <asp:BoundField DataField="name" HeaderText="Name" />
                <asp:BoundField DataField="gender" HeaderText="Gender" />
                <asp:BoundField DataField="dob" HeaderText="DOB" />
                <asp:BoundField DataField="dept" HeaderText="Department" />
                <asp:BoundField DataField="email" HeaderText="e-mail" />
                <asp:BoundField DataField="password" HeaderText="Password" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" 
                            CommandArgument='<%# Eval("reg_id") %>'
                            OnClick="LinkButton1_Click1">Edit</asp:LinkButton>
                        &nbsp;
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton2"  runat="server" 
                            CommandArgument='<%# Eval("reg_id") %>' onclick="LinkButton2_Click" >
                            
            Delete
        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <div>
            <br />
            id<asp:TextBox ID="id" runat="server"></asp:TextBox>
            <br />
            
        </div>
        <div>
            Name:<asp:TextBox ID="Text_name" runat="server"></asp:TextBox><br />
            Email:<asp:TextBox ID="Text_mail" runat="server"></asp:TextBox>
            <br />
            gender<asp:RadioButton ID="RadioButton1" runat="server" Text="Male" />
            <asp:RadioButton ID="RadioButton2" runat="server" Text="Female" />
            <br />
            dob<asp:DropDownList ID="DropDownList1" runat="server">
                <asp:ListItem Value="">Select</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList2" runat="server">
                <asp:ListItem Value="">Select</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList3" runat="server">
                <asp:ListItem Value="">Select</asp:ListItem>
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
