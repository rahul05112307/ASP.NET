<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearchDept_info.aspx.cs" Inherits="SpecialSearchDept_info" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
        <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True">
        </asp:DropDownList>
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Find" />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Height="213px" Width="391px">
            <Columns>
                <asp:BoundField DataField="dept_id" HeaderText="dept_id" SortExpression="dept_id" />
                <asp:BoundField DataField="dept_name" HeaderText="dept_name" SortExpression="dept_name" />
                <asp:BoundField DataField="dept_desc" HeaderText="dept_desc" SortExpression="dept_desc" />
                <asp:BoundField DataField="status" HeaderText="status" SortExpression="status" />
                <asp:BoundField DataField="created_date" HeaderText="created_date" SortExpression="created_date" />
                <asp:BoundField DataField="created_by" HeaderText="created_by" SortExpression="created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [dept_info]"></asp:SqlDataSource>
    </form>
</body>
</html>
