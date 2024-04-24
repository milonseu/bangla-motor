<%@ Page Title="Add Opening Balances" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="OpeningBalances.aspx.cs" Inherits="ERP.OpeningBalances" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add Opening Balances</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Business Year :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Chart of Accounts :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Accounts Type :" CssClass="required"></asp:Label><br />
                            <asp:RadioButton ID="RadioButton1" runat="server" GroupName="discount" Text="Debit" />
                            <asp:RadioButton ID="RadioButton2" runat="server" GroupName="discount" Text="Credit" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Amount :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="form-group text-center">
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Submit" OnClientClick="return ValidateFields();" OnClick="Button2_Click" />
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-primary" Text="Edit" OnClientClick="return ValidateFields();" OnClick="Button3_Click" />
                    <asp:Button ID="Button4" runat="server" CssClass="btn btn-primary" Text="Delete" Visible="false" OnClientClick="return confirm('Are you sure you want to delete?');" OnClick="Button4_Click" />
                    <asp:Button ID="Button5" runat="server" CssClass="btn btn-primary" Text="Refresh" OnClick="Button5_Click" />
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#ffeded" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnPreRender="GridView1_PreRender">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="id" />
                        <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnEdit" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="sl" HeaderText="Sl" />
                        <asp:BoundField DataField="accno" HeaderText="Acc. No." />
                        <asp:BoundField DataField="name" HeaderText="Name" />
                        <asp:BoundField DataField="opndebit" HeaderText="Debit" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="opncredit" HeaderText="Credit" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="fyear" HeaderText="Business Year" />
                    </Columns>
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <RowStyle CssClass="cursor-pointer" />
                </asp:GridView>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <asp:TextBox ID="txtHiddenId" Visible="false" runat="server"></asp:TextBox>
     <script>
        $(document).ready(function () {
            var table = $('#<%= GridView1.ClientID %>').DataTable({
                scrollY: '300',
                scrollX: true,
                fixedColumns: true,
                fixedHeader: true,
                pageLength: 200,
                "lengthMenu": [[200, 400, 500, -1], [200, 400, 500, "All"]],

                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                    },
                ],

                "order": [[1, "asc"]]
            });
        });
        function ValidateFields() {
            if (document.getElementById('<%=TextBox1.ClientID %>').value == "" ||
                document.getElementById('<%=DropDownList1.ClientID %>').value == "" ||
                document.getElementById('<%=DropDownList2.ClientID %>').value == "") {
                alert("Please fill the required field...");
                return false;
            }
            else {
                return true;
            }
        }
     </script>
</asp:Content>
