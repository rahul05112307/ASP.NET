<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Mymenu.aspx.cs" Inherits="Mymenu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        #form1 {
            width: 1459px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Menu ID="Menu1" runat="server" Orientation="Horizontal">
            <Items>
                <asp:MenuItem Text="Room Details" Value="Room Details">
                    <asp:MenuItem NavigateUrl="~/Room.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportRoom.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchRoom.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Payment Details" Value="Payment Details">
                    <asp:MenuItem NavigateUrl="~/Payment.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportPayment.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchPayment.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Customer Details" Value="Customer Details">
                    <asp:MenuItem NavigateUrl="~/Customer.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportCustomer.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchCustomer.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Dept info Details" Value="Dept info Details">
                    <asp:MenuItem NavigateUrl="~/Dept_info.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportDept_info.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchDept_info.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Emp info Details" Value="Emp info Details">
                    <asp:MenuItem NavigateUrl="~/Emp_info.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportEmp_info.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchEmp_info.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Hotel Details" Value="Hotel Details">
                    <asp:MenuItem NavigateUrl="~/Hotel.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportHotel.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchHotel.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Invoice Details" Value="Invoice Details">
                    <asp:MenuItem NavigateUrl="~/Invoice.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportInvoice.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearch Invoice.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Job info Details" Value="Job info Details">
                    <asp:MenuItem NavigateUrl="~/Job_info.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportJob_info.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearch Job_info.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Room type Details" Value="Room type Details">
                    <asp:MenuItem NavigateUrl="~/Room_type.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportRoom_type.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchRoom_type.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
                <asp:MenuItem Text="Booking Details" Value="Booking Details">
                    <asp:MenuItem NavigateUrl="~/Booking.aspx" Text="Open" Value="Open"></asp:MenuItem>
                    <asp:MenuItem Text="Report" Value="Report" NavigateUrl="~/ReportBooking.aspx"></asp:MenuItem>
                    <asp:MenuItem NavigateUrl="~/SpecialSearchBooking.aspx" Text="SpecialSearch" Value="SpecialSearch"></asp:MenuItem>
                </asp:MenuItem>
            </Items>
        </asp:Menu>
    </form>
</body>
</html>
