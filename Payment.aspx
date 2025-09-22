<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Payment.aspx.cs" Inherits="Payment" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 50%;
            background-color: #CC6699;
        }
        .auto-style2 {
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table class="auto-style1">
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Payment_id"></asp:Label>
                </td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Invoice_id"></asp:Label>
                </td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Payment_date"></asp:Label>
                </td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label4" runat="server" Text="Total_amt"></asp:Label>
                </td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label5" runat="server" Text="Paid_date"></asp:Label>
                </td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label6" runat="server" Text="Created_date"></asp:Label>
                </td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label7" runat="server" Text="Created_by"></asp:Label>
                </td>
                <td class="auto-style2">
                    <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2" colspan="2">
                    <asp:Button ID="Button1" runat="server" Text="New" />
                    <asp:Button ID="Button2" runat="server" Text="Save" OnClick="Button2_Click" />
                    <asp:Button ID="Button3" runat="server" Text="Update" OnClick="Button3_Click" />
                    <asp:Button ID="Button4" runat="server" Text="Delete" OnClick="Button4_Click" />
                </td>
            </tr>
            <tr>
                <td class="auto-style2" colspan="2">
                    <asp:Button ID="Button5" runat="server" Text="Allsearch" OnClick="Button5_Click" />
                    <asp:Button ID="Button6" runat="server" Text="Psearch" OnClick="Button6_Click" />
                    <asp:Button ID="Button7" runat="server" Text="Report" OnClick="Button7_Click" />
                    <asp:Button ID="Button8" runat="server" Text="Home" OnClick="Button8_Click" />
                </td>
            </tr>
        </table>
        <asp:GridView ID="GridView1" runat="server" Height="97px" Width="691px" AutoGenerateColumns="False" DataSourceID="SqlDataSource1">
            <Columns>
                <asp:BoundField DataField="payment_id" HeaderText="payment_id" SortExpression="payment_id" />
                <asp:BoundField DataField="invoice_id" HeaderText="invoice_id" SortExpression="invoice_id" />
                <asp:BoundField DataField="payment_date" HeaderText="payment_date" SortExpression="payment_date" />
                <asp:BoundField DataField="total_amt" HeaderText="total_amt" SortExpression="total_amt" />
                <asp:BoundField DataField="pain_date" HeaderText="pain_date" SortExpression="pain_date" />
                <asp:BoundField DataField="created_date" HeaderText="created_date" SortExpression="created_date" />
                <asp:BoundField DataField="created_by" HeaderText="created_by" SortExpression="created_by" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [payment]"></asp:SqlDataSource>
    </form>
</body>
</html>
