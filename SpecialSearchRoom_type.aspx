<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearchRoom_type.aspx.cs" Inherits="SpecialSearchRoom_type" %>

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
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Height="296px" Width="838px">
            <Columns>
                <asp:BoundField DataField="Room_type_id" HeaderText="Room_type_id" SortExpression="Room_type_id" />
                <asp:BoundField DataField="No_of_bed" HeaderText="No_of_bed" SortExpression="No_of_bed" />
                <asp:BoundField DataField="Type_name" HeaderText="Type_name" SortExpression="Type_name" />
                <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
                <asp:BoundField DataField="Created_date" HeaderText="Created_date" SortExpression="Created_date" />
                <asp:BoundField DataField="Created_by" HeaderText="Created_by" SortExpression="Created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [Room_type]"></asp:SqlDataSource>
    </form>
</body>
</html>
