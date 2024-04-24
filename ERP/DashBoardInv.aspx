<%@ Page Title="DashBoard" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="DashBoardInv.aspx.cs" Inherits="ERP.DashBoardInv" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card-deck">
            <div class="card mb-3 mt-3" style="max-width: 25rem;">
                <div class="card-header text-white bg-danger">Today's Purchase</div>
                <div class="card-body">
                    <asp:Label ID="Label1" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label><br />
                    <asp:Label ID="Label2" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label>
                </div>
            </div>
            <div class="card mb-3 mt-3" style="max-width: 25rem;">
                <div class="card-header text-white bg-danger">Monthly Purchase</div>
                <div class="card-body">
                    <asp:Label ID="Label3" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label><br />
                    <asp:Label ID="Label4" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label>
                </div>
            </div>
            <div class="card mb-3 mt-3" style="max-width: 25rem;">
                <div class="card-header text-white bg-danger">Yearly Purchase</div>
                <div class="card-body">
                    <asp:Label ID="Label9" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label><br />
                    <asp:Label ID="Label10" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label>
                </div>
            </div>
        </div>
        <div class="card-deck">
            <div class="card mb-3" style="max-width: 25rem;">
                <div class="card-header text-white bg-info ">Today's Sale</div>
                <div class="card-body">
                    <asp:Label ID="Label5" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label><br />
                    <asp:Label ID="Label6" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label>
                </div>
            </div>
            <div class="card mb-3" style="max-width: 25rem;">
                <div class="card-header text-white bg-info">Monthly Sale</div>
                <div class="card-body">
                    <asp:Label ID="Label7" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label><br />
                    <asp:Label ID="Label8" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label>
                </div>
            </div>
            <div class="card mb-3" style="max-width: 25rem;">
                <div class="card-header text-white bg-info">Yearly Sale</div>
                <div class="card-body">
                    <asp:Label ID="Label11" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label><br />
                    <asp:Label ID="Label12" runat="server" Font-Size="20px" Font-Bold="true"></asp:Label>
                </div>
            </div>
        </div>
        <div class="card-deck">
            <div class="card mb-3">
                <div class="card-header text-white bg-danger">
                    Monthly Top 10 Product Sales
                </div>
                <div class="card-body">
                    <asp:Literal ID="ltChart" runat="server"></asp:Literal>
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
</asp:Content>
