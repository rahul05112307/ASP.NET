<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearch Job_info.aspx.cs" Inherits="SpecialSearch_Job_info" %>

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
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Height="247px" Width="915px">
            <Columns>
                <asp:BoundField DataField="job_id" HeaderText="job_id" SortExpression="job_id" />
                <asp:BoundField DataField="job_title" HeaderText="job_title" SortExpression="job_title" />
                <asp:BoundField DataField="status" HeaderText="status" SortExpression="status" />
                <asp:BoundField DataField="created_date" HeaderText="created_date" SortExpression="created_date" />
                <asp:BoundField DataField="created_by" HeaderText="created_by" SortExpression="created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [job_info]"></asp:SqlDataSource>
    </form>
</body>
</html>
