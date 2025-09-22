<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearch Invoice.aspx.cs" Inherits="SpecialSearch_Invoice" %>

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
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Height="242px" Width="850px">
            <Columns>
                <asp:BoundField DataField="Invoice_id" HeaderText="Invoice_id" SortExpression="Invoice_id" />
                <asp:BoundField DataField="Customer_id" HeaderText="Customer_id" SortExpression="Customer_id" />
                <asp:BoundField DataField="Booking_id" HeaderText="Booking_id" SortExpression="Booking_id" />
                <asp:BoundField DataField="Discount" HeaderText="Discount" SortExpression="Discount" />
                <asp:BoundField DataField="GST" HeaderText="GST" SortExpression="GST" />
                <asp:BoundField DataField="Created_date" HeaderText="Created_date" SortExpression="Created_date" />
                <asp:BoundField DataField="Created_by" HeaderText="Created_by" SortExpression="Created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [Invoice]"></asp:SqlDataSource>
    </form>
</body>
</html>
