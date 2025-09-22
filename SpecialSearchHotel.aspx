<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearchHotel.aspx.cs" Inherits="SpecialSearchHotel" %>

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
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Height="324px" Width="726px">
            <Columns>
                <asp:BoundField DataField="Hotel_code" HeaderText="Hotel_code" SortExpression="Hotel_code" />
                <asp:BoundField DataField="Emp_id" HeaderText="Emp_id" SortExpression="Emp_id" />
                <asp:BoundField DataField="Location" HeaderText="Location" SortExpression="Location" />
                <asp:BoundField DataField="Hotel_Name" HeaderText="Hotel_Name" SortExpression="Hotel_Name" />
                <asp:BoundField DataField="Created_date" HeaderText="Created_date" SortExpression="Created_date" />
                <asp:BoundField DataField="Created_by" HeaderText="Created_by" SortExpression="Created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [Hotel]"></asp:SqlDataSource>
    </form>
</body>
</html>
