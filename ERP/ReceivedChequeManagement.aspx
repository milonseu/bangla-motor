<%@ Page Title="Received Cheque Management" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ReceivedChequeManagement.aspx.cs" Inherits="ERP.ReceivedChequeManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Received Cheque Management</div>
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
                            <asp:Label ID="Label1" runat="server" Text="Payment Status :"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="From Date :"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="To Date :"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="View" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-1">
                    </div>
                    <div class="col-md-3 text-right">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Status Updated On The Date :" CssClass="required"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Button ID="Button3" runat="server" Text="Update Status" CssClass="form-control btn btn-primary btn1" OnClick="Button3_Click" OnClientClick="if (!abort()) {return false;};" UseSubmitBehavior="false" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Button ID="Button4" runat="server" Text="Refresh" CssClass="form-control btn btn-primary btn1" OnClick="Button4_Click" />
                        </div>
                    </div>
                    <div class="col-md-2">
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" ShowFooter="true" ShowHeaderWhenEmpty="true" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnPreRender="GridView1_PreRender">
                            <Columns>
                                <asp:BoundField DataField="payment_status" HeaderText="Payment Status" />
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CheckBox11" runat="server" Text="Float" onclick="javascript:HeaderCheckBoxClick1(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="HiddenField1" runat="server" Value='<%# Bind("id") %>' />
                                        <asp:CheckBox ID="CheckBox12" runat="server" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CheckBox13" runat="server" Text="Confirm" onclick="javascript:HeaderCheckBoxClick2(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="HiddenField2" runat="server" Value='<%# Bind("id") %>' />
                                        <asp:CheckBox ID="CheckBox14" runat="server" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CheckBox15" runat="server" Text="Bounced" onclick="javascript:HeaderCheckBoxClick3(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="HiddenField3" runat="server" Value='<%# Bind("id") %>' />
                                        <asp:CheckBox ID="CheckBox16" runat="server" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="id" HeaderText="Payment No" />
                                <asp:BoundField DataField="payment_mode" HeaderText="Payment Mode" />
                                <asp:BoundField DataField="bank_info" HeaderText="Bank Info" />
                                <asp:BoundField DataField="cheque_no" HeaderText="Cheque No" />
                                <asp:BoundField DataField="cheque_date" HeaderText="Cheque Date" />
                                <asp:BoundField DataField="payment_amount" HeaderText="Payment Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="discount_amount" HeaderText="Discount Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="total_amount" HeaderText="Total Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:TemplateField HeaderText="Payment Details" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnPaymentDetails" CausesValidation="False" class="btn btn-sm btn-light jonibtn" OnClick="btnPaymentDetails_Click"> <i class="fa fa-list" style="font-size:16px;color:red" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="accno" HeaderText="accno" />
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
    <!-- Modal Payment History -->
    <div id="SalePaymentModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="SalePaymentModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="SalePaymentModalLabel">Received History</h3>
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
        function HeaderCheckBoxClick1(headercheck) {
            var ischecked = headercheck.checked;
            Parent = document.getElementById('<%=GridView1.ClientID %>');
            var item = Parent.getElementsByTagName('input');
            console.log(item);
            for (i = 0; i < item.length; i++) {
                for (z = 0; z < item.length; z++) {
                    if (item[i].id != headercheck && item[i].id == ("ContentPlaceHolder1_GridView1_CheckBox12_" + z + "")) {
                        if (item[i].checked != ischecked) {
                            item[i].click();
                        }
                    }
                }
            }
        }
        function HeaderCheckBoxClick2(headercheck) {
            var ischecked = headercheck.checked;
            Parent = document.getElementById('<%=GridView1.ClientID %>');
            var item = Parent.getElementsByTagName('input');
            for (i = 0; i < item.length; i++) {
                for (z = 0; z < item.length; z++) {
                    if (item[i].id != headercheck && item[i].id == ("ContentPlaceHolder1_GridView1_CheckBox14_" + z + "")) {
                        if (item[i].checked != ischecked) {
                            item[i].click();
                        }
                    }
                }
            }
        }
        function HeaderCheckBoxClick3(headercheck) {
            var ischecked = headercheck.checked;
            Parent = document.getElementById('<%=GridView1.ClientID %>');
            var item = Parent.getElementsByTagName('input');
            for (i = 0; i < item.length; i++) {
                for (z = 0; z < item.length; z++) {
                    if (item[i].id != headercheck && item[i].id == ("ContentPlaceHolder1_GridView1_CheckBox16_" + z + "")) {
                        if (item[i].checked != ischecked) {
                            item[i].click();
                        }
                    }
                }
            }
        }
        var paymentDate = document.getElementById("ContentPlaceHolder1_TextBox3");
        function abort() {
            var check = 0;
            if (paymentDate.value == "") {
                alert('Enter Payment Date');
                check = 1;
            }
            else {
                check = 0;
            }
            if (check == 1) {
                return false;
            }
            else {
                if (confirm('<asp:Literal runat="server" Text="Do you want to submit?" />')) {
                    var btn = document.getElementById('ContentPlaceHolder1_Button3');
                    btn.disabled = true;
                    btn.innerText = 'Pending...';
                    return true;
                }
                else {
                    return false;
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
                //"order": [[2, "asc"]],
                "columnDefs": [{
                    "targets": [0, 1, 2, 3],
                    "orderable": false,
                }]
            });
            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox2').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox3').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
    </script>
</asp:Content>
