<%@ Page Title="Customer Ledger Details" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="CustomerLedgerDetails.aspx.cs" Inherits="ERP.CustomerLedgerDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Customer Ledger Details</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Branch :"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Customers :"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="From Date :" ></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="To Date :" ></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button3" runat="server" Text="View" CssClass="form-control btn btn-primary btn1" OnClick="Button3_Click" />
                        </div>
                    </div>
                    <div class="col-md-2" style="display: none;">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Print Type :"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px;display: none;">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="Print" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GridView1" Width="100%" RowStyle-Wrap="false" ShowFooter="true" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnPreRender="GridView1_PreRender">
                    <Columns>
                        <asp:BoundField DataField="Sl" HeaderText="Sl" />
                        <asp:BoundField DataField="inv_no" HeaderText="Inv. No" />
                        <asp:BoundField DataField="bill_date" HeaderText="Bill Date" />
                        <asp:BoundField DataField="reg_no" HeaderText="Reg. No" />
                        <asp:BoundField DataField="total" HeaderText="Total" />
                        <asp:BoundField DataField="paid" HeaderText="Paid Amount" />
                        <asp:BoundField DataField="due" HeaderText="Due Amount" />
                    </Columns>
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <RowStyle CssClass="cursor-pointer" />
                </asp:GridView>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <script>
        $(document).ready(function () {
            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox2').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
    </script>
</asp:Content>
