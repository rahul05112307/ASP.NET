<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialSearchPayment.aspx.cs" Inherits="SpecialSearchPayment" %>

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
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1" Height="334px" Width="888px">
            <Columns>
                <asp:BoundField DataField="Payment_id" HeaderText="Payment_id" SortExpression="Payment_id" />
                <asp:BoundField DataField="Invoice_id" HeaderText="Invoice_id" SortExpression="Invoice_id" />
                <asp:BoundField DataField="Payment_date" HeaderText="Payment_date" SortExpression="Payment_date" />
                <asp:BoundField DataField="Total_amt" HeaderText="Total_amt" SortExpression="Total_amt" />
                <asp:BoundField DataField="Paid_date" HeaderText="Paid_date" SortExpression="Paid_date" />
                <asp:BoundField DataField="Created_date" HeaderText="Created_date" SortExpression="Created_date" />
                <asp:BoundField DataField="Created_by" HeaderText="Created_by" SortExpression="Created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [Payment]"></asp:SqlDataSource>
    </form>
</body>
</html>
