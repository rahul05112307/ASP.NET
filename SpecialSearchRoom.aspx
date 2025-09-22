<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearchRoom.aspx.cs" Inherits="SpecialSearchRoom" %>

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
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Height="274px">
            <Columns>
                <asp:BoundField DataField="Room_id" HeaderText="Room_id" SortExpression="Room_id" />
                <asp:BoundField DataField="Hotel_code" HeaderText="Hotel_code" SortExpression="Hotel_code" />
                <asp:BoundField DataField="Room_type_id" HeaderText="Room_type_id" SortExpression="Room_type_id" />
                <asp:BoundField DataField="Total_days" HeaderText="Total_days" SortExpression="Total_days" />
                <asp:BoundField DataField="Room_charge" HeaderText="Room_charge" SortExpression="Room_charge" />
                <asp:BoundField DataField="Created_date" HeaderText="Created_date" SortExpression="Created_date" />
                <asp:BoundField DataField="Created_by" HeaderText="Created_by" SortExpression="Created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [Room]"></asp:SqlDataSource>
    </form>
</body>
</html>
