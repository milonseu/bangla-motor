<%@ Page Title="View Sale Bill" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ReturnSaleBillView.aspx.cs" Inherits="ERP.ReturnSaleBillView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style>
        .hide{
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">View Sale Bill</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Branch :"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px" id="branchall" runat="server">
                        <div class="form-group">
                            <asp:CheckBox ID="CheckBox1" runat="server" Text="All" />
                        </div>
                    </div>
                    <div class="col-md-1" style="padding: 0px!important">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="From Dt:"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding: 0px!important">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="To Dt:"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="display:none">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Sale From:"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Customers:"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" ShowFooter="true" ShowHeaderWhenEmpty="true" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnPreRender="GridView1_PreRender">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CheckBox1" runat="server" onclick="javascript:HeaderCheckBoxClick(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="HiddenField1" runat="server" Value='<%# Bind("id") %>' />
                                        <asp:CheckBox ID="CheckBox2" runat="server" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center" HeaderStyle-Width="7%">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnEdit" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnPrint" CausesValidation="False" class="btn btn-sm btn-info jonibtn" OnClick="btnPrint_Click"> <i class="fa fa-print" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Sl" HeaderText="Sl" />
                                <asp:BoundField DataField="customer" HeaderText="Customer Details" />
                                <asp:BoundField DataField="s_inv_no" HeaderText="Invoice No" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="QUANTITY" HeaderText="QUANTITY" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="rate" HeaderText="Rate" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="Total_Price" HeaderText="Total Price" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="RETURN_DATE" HeaderText="Invoice Date" />
                                <asp:BoundField DataField="R_S_INV_NO" HeaderText="Return Invoice No" ItemStyle-Wrap="false" />
                                <%--<asp:BoundField DataField="vat_amount" HeaderText="VAT Amt" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />--%>
                                <%--<asp:BoundField DataField="cash_discount" HeaderText="Cash Disc." DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />--%>
                                <%--<asp:BoundField DataField="product_discount" HeaderText="Product Disc." DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />--%>
                                <%--<asp:BoundField DataField="total_amount" HeaderText="Total Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />--%>
                                <asp:TemplateField HeaderText="Sale Details" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnProductList" CausesValidation="False" class="btn btn-sm btn-light jonibtn" OnClick="btnProductList_Click"> <i class="fa fa-list" style="font-size:16px;color:red" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="status" HeaderText="status" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Sale History -->
    <div id="SaleProductModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="SaleProductModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="SaleProductModalLabel">Sale History</h3>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    </div>
                    <div class="modal-body">
                        <asp:GridView ID="GridView2" runat="server" CssClass="table table-bordered" Width="100%" ShowHeaderWhenEmpty="true"></asp:GridView>
                    </div>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <!-- /.modal -->
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <script>
        function HeaderCheckBoxClick(headercheck) {
            var ischecked = headercheck.checked;
            Parent = document.getElementById('<%=GridView1.ClientID %>');
            var item = Parent.getElementsByTagName('input');
            for (i = 0; i < item.length; i++) {
                if (item[i].id != headercheck && item[i].type == "checkbox") {
                    if (item[i].checked != ischecked) {
                        item[i].click();
                    }
                }
            }
        }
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
                "order": [[1, "asc"]],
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
