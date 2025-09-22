<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Room.aspx.cs" Inherits="Room" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 55%;
            background-color: #99CC00;
        }
        .auto-style2 {
            height: 33px;
            text-align: center;
        }
        .auto-style3 {
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table class="auto-style1">
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Room_id"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Hotel_code"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Room_type_id"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                    <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label4" runat="server" Text="Total_days"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label5" runat="server" Text="Room_charge"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label6" runat="server" Text="Created_date"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label7" runat="server" Text="Created_by"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2" colspan="2">
                    <asp:Button ID="Button1" runat="server" Text="New" OnClick="Button1_Click" />
                    <asp:Button ID="Button2" runat="server" Text="Save" OnClick="Button2_Click" />
                    <asp:Button ID="Button3" runat="server" Text="Upadte" OnClick="Button3_Click" />
                    <asp:Button ID="Button4" runat="server" Text="Delete" OnClick="Button4_Click" />
                </td>
            </tr>
            <tr>
                <td class="auto-style3" colspan="2">
                    <asp:Button ID="Button5" runat="server" Text="Allsearch" OnClick="Button5_Click" />
                    <asp:Button ID="Button6" runat="server" Text="Psearch" OnClick="Button6_Click" />
                    <asp:Button ID="Button7" runat="server" Text="Report" OnClick="Button7_Click" />
                    <asp:Button ID="Button8" runat="server" Text="Home" OnClick="Button8_Click" />
                </td>
            </tr>
        </table>
        <asp:GridView ID="GridView1" runat="server" Height="121px" Width="689px" AutoGenerateColumns="False" DataSourceID="SqlDataSource1">
            <Columns>
                <asp:BoundField DataField="room_id" HeaderText="room_id" SortExpression="room_id"></asp:BoundField>
                <asp:BoundField DataField="hotel_code" HeaderText="hotel_code" SortExpression="hotel_code"></asp:BoundField>
                <asp:BoundField DataField="room_type_id" HeaderText="room_type_id" SortExpression="room_type_id"></asp:BoundField>
                <asp:BoundField DataField="total_days" HeaderText="total_days" SortExpression="total_days"></asp:BoundField>
                <asp:BoundField DataField="room_charge" HeaderText="room_charge" SortExpression="room_charge"></asp:BoundField>
                <asp:BoundField DataField="created_date" HeaderText="created_date" SortExpression="created_date"></asp:BoundField>
                <asp:BoundField DataField="created_by" HeaderText="created_by" SortExpression="created_by"></asp:BoundField>
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT * FROM [room]"></asp:SqlDataSource>
    </form>
</body>
</html>
