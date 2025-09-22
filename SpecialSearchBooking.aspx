<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearchBooking.aspx.cs" Inherits="SpecialSearchBooking" %>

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
        <p>
            &nbsp;</p>
        <p>
            &nbsp;</p>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1">
            <Columns>
                <asp:BoundField DataField="Booking_id" HeaderText="Booking_id" SortExpression="Booking_id" />
                <asp:BoundField DataField="Room_id" HeaderText="Room_id" SortExpression="Room_id" />
                <asp:BoundField DataField="Customer_id" HeaderText="Customer_id" SortExpression="Customer_id" />
                <asp:BoundField DataField="Check_in" HeaderText="Check_in" SortExpression="Check_in" />
                <asp:BoundField DataField="Check_out" HeaderText="Check_out" SortExpression="Check_out" />
                <asp:BoundField DataField="Phone_no" HeaderText="Phone_no" SortExpression="Phone_no" />
                <asp:BoundField DataField="Reference" HeaderText="Reference" SortExpression="Reference" />
                <asp:BoundField DataField="Created_date" HeaderText="Created_date" SortExpression="Created_date" />
                <asp:BoundField DataField="Created_by" HeaderText="Created_by" SortExpression="Created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [Booking]"></asp:SqlDataSource>
    </form>
</body>
</html>
