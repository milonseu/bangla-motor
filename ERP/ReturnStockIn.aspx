<%@ Page Title="Return Stock In" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ReturnStockIn.aspx.cs" Inherits="ERP.ReturnStockIn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add Return Product</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Invoice No:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Part No:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Quantity:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Mobile No:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Rate:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Return Date :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="form-group text-center">
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Submit" OnClientClick="return ValidateFields();" OnClick="Button2_Click" />
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-primary" Text="Refresh" OnClick="Button3_Click" />
                </div>
            </div>
        </div>
        <div class="card">
            <div class="card-header">Get Invoice Number</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Invoice No:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button4" runat="server" CssClass="btn btn-primary" Text="Search" OnClick="Button4_Click" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No Data Found..." SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnPreRender="GridView1_PreRender">
                            <Columns>
                                <asp:BoundField DataField="s_inv_no" HeaderText="Invoice No." ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="PART_NO" HeaderText="PART NO" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="quantity" HeaderText="Quantity" ItemStyle-CssClass="text-center"  />
                                <asp:BoundField DataField="rate" HeaderText="Rate" />
                                <asp:BoundField DataField="bill_date" HeaderText="Bill Date" />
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
        function ValidateFields() {
            if (document.getElementById('<%=TextBox1.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox2.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox3.ClientID %>').value == "" || 
                document.getElementById('<%=TextBox4.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox5.ClientID %>').value == "") {
                alert("Please fill the required field...");
                return false;
            }
            else {
                return true;
            }
        }
        $(function () {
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
            $('#ContentPlaceHolder1_TextBox5').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
    </script>
</asp:Content>
