<%@ Page Title="View Chart of Accounts" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ChartofAccountsView.aspx.cs" Inherits="ERP.ChartofAccountsView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">
                View Chart of Accounts
            </div>
            <div class="card-body">
                <div style="overflow-x: scroll; overflow-y: scroll; width: 100%; height: 500px">
                    <asp:TreeView ID="TreeView1" runat="server" ImageSet="BulletedList3" ShowLines="True" ForeColor="#019645">
                        <ParentNodeStyle Font-Bold="True" />
                        <HoverNodeStyle Font-Underline="True" ForeColor="#5555DD" />
                        <SelectedNodeStyle Font-Underline="True" HorizontalPadding="0px" VerticalPadding="0px" ForeColor="#5555DD" />
                        <NodeStyle Font-Names="Verdana" Font-Size="8pt" ForeColor="black" HorizontalPadding="5px" NodeSpacing="0px" VerticalPadding="0px" />
                        <RootNodeStyle Font-Bold="True" />
                    </asp:TreeView>
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
</asp:Content>
