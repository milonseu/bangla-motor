<%@ Page Title="Return Stock View" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ReturnStockView.aspx.cs" Inherits="ERP.ReturnStockView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">View Return Stock</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="From Date :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="To Date :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Invoice No :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button3" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button3_Click" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" ShowFooter="true" ShowHeaderWhenEmpty="true" EmptyDataText="No Data Found..." SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnPreRender="GridView1_PreRender">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnPrint" CausesValidation="False" class="btn btn-sm btn-info jonibtn" OnClick="btnPrint_Click"> <i class="fa fa-print" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="sl" HeaderText="Sl" />
                                <asp:BoundField DataField="s_inv_no" HeaderText="Invoice No." ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="product_code" HeaderText="Part No" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="quantity" HeaderText="Quantity" ItemStyle-CssClass="text-center"  />
                                <asp:BoundField DataField="rate" HeaderText="Rate" />
                                <asp:BoundField DataField="mobile_no" HeaderText="Mobile No." />
                                <asp:BoundField DataField="return_date" HeaderText="Return Date" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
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
                //"order": [[2, "asc"]],
                "columnDefs": [{
                    "targets": [0],
                    "orderable": false,
                }]
            });

            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox2').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
    </script>
</asp:Content>
