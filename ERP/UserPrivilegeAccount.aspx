<%@ Page Title="Account User Privilege" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="UserPrivilegeAccount.aspx.cs" Inherits="ERP.UserPrivilegeAccount" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">
                Create User Privilege
            </div>
            <div class="card-body">
                <div class="row center-block">
                    <div class="col-md-3">
                        <asp:Label ID="Label1" runat="server" Text="Select User :" CssClass="control-label pull-right" Font-Size="16px"></asp:Label>
                    </div>
                    <div class="col-md-3">
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control select" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary" Text="Give Permission" OnClientClick="javascript:return confirm('Are you sure you want to give permission this/those user/users?');" OnClick="Button1_Click" />
                    </div>
                    <div class="col-md-4"></div>
                </div>
                <div class="row">
                    <div class="col-md-6" style="display: none">
                        <div class="card card-default">
                            <div class="card-header">
                                <asp:CheckBox ID="CheckBox1" runat="server" Text="All" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged" />
                                <asp:Label ID="Label2" runat="server" Text="List of Users" Font-Size="16px" Font-Bold="True" Font-Underline="True"></asp:Label>
                            </div>
                            <div class="card-body">
                                <div style="overflow-x: hidden; overflow-y: scroll; width: 100%; height: 400px">
                                    <asp:CheckBoxList ID="CheckBoxList1" runat="server"></asp:CheckBoxList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="card card-default">
                            <div class="card-header">
                                <asp:CheckBox ID="CheckBox2" runat="server" Text="All" OnCheckedChanged="CheckBox2_CheckedChanged" AutoPostBack="true" />
                                <asp:Label ID="Label3" runat="server" Text="Menu Structure" Font-Size="16px" Font-Bold="True" Font-Underline="True"></asp:Label>
                            </div>
                            <div class="card-body">
                                <div style="overflow-x: hidden; overflow-y: scroll; width: 100%; height: 400px">
                                    <asp:TreeView ID="TreeView1" runat="server" ImageSet="BulletedList3" ShowLines="True" ShowCheckBoxes="All" ForeColor="#019645">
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
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button2" runat="server" Text="Button" />
    <script type="text/javascript">
        $(document).ready(function () {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_initializeRequest(InitializeRequest);
            prm.add_endRequest(EndRequest);
            SetAutoComplete();
        });
        function InitializeRequest(sender, args) {
        }
        function EndRequest(sender, args) {
            SetAutoComplete();
        }
        function SetAutoComplete() {
            $(".select").select2();
        }
    </script>
</asp:Content>
