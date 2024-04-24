<%@ Page Title="Edit Vendor Payment" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="VendorPaymentEdit.aspx.cs" Inherits="ERP.VendorPaymentEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Edit Vendor Payment</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-4">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Vendors :"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-5">
                    </div>
                    <div class="col-md-3 text-right" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" ForeColor="Red" Font-Size="20px"></asp:Label>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" BackColor="lemonchiffon" ShowHeaderWhenEmpty="true" EmptyDataText="No Data Found..." CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:BoundField DataField="code" HeaderText="Code" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="name" HeaderText="Name" />
                                <asp:BoundField DataField="address" HeaderText="Address" />
                                <asp:BoundField DataField="cont_no" HeaderText="Cont No" />
                                <asp:BoundField DataField="cont_person" HeaderText="Cont Person" />
                                <asp:BoundField DataField="net_amount" HeaderText="Net Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="confirmed_payment" HeaderText="Confirmed Payment" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="float_payment" HeaderText="Float Payment" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="bounced_payment" HeaderText="Bounced Payment" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="due_payment" HeaderText="Due Payment" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
                <div class="row" runat="server" id="hide">
                    <div class="col-md-12">
                        <h5>Due Invoice List</h5>
                    </div>
                    <div class="col-md-12">
                        <asp:GridView ID="GridView2" Width="100%" AutoGenerateColumns="false" runat="server" BackColor="lemonchiffon" ShowFooter="true" ShowHeaderWhenEmpty="true" EmptyDataText="No Data Found..." SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView2_RowDataBound" OnSelectedIndexChanged="GridView2_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:BoundField DataField="Sl" HeaderText="Sl" />
                                <asp:BoundField DataField="p_inv_no" HeaderText="Invoice No" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="vendor" HeaderText="Vendor Details" />
                                <asp:BoundField DataField="bill_no" HeaderText="LC No" />
                                <asp:BoundField DataField="bill_date" HeaderText="Bill Date" />
                                <asp:BoundField DataField="grn_date" HeaderText="GRN Date" />
                                <asp:BoundField DataField="gross_amount" HeaderText="Net Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="due_amount" HeaderText="Due Payment" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:TemplateField HeaderText="Paid Payment" ItemStyle-CssClass="text-right" HeaderStyle-Width="130px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="amountTxt" runat="server" CssClass="form-control form-control-sm text-right" OnTextChanged="amountTxt_TextChanged" AutoPostBack="true"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                    <div class="col-md-9">
                    </div>
                    <div class="col-md-3">
                        <asp:Button ID="Button4" runat="server" Text="Calculate" CssClass="form-control btn btn-primary btn1" OnClick="Button4_Click" />
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Total Payable Amt:" class="required"></asp:Label>
                             <asp:Label ID="Label14" runat="server" BackColor="Red" ForeColor="White" Width="100%"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Payment Date:" class="required"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                     <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label12" runat="server" Text="Branch:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Payment Mode:" class="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2" id="MFSHide" runat="server">
                        <div class="form-group">
                            <asp:Label ID="Label29" runat="server" Text="MFS Type:"></asp:Label>
                            <asp:DropDownList ID="DropDownList8" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2" id="CardHide" runat="server">
                        <div class="form-group">
                            <asp:Label ID="Label30" runat="server" Text="Card Type:"></asp:Label>
                            <asp:DropDownList ID="DropDownList9" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4" id="ChequeHide1" runat="server">
                        <div class="form-group">
                            <asp:Label ID="Label8" runat="server" Text="Bank Accounts:"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2" id="ChequeHide2" runat="server">
                        <div class="form-group">
                            <asp:Label ID="Label9" runat="server" Text="Cheque No:" ></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" id="ChequeHide3" runat="server">
                        <div class="form-group">
                            <asp:Label ID="Label10" runat="server" Text="Cheque Date:" ></asp:Label>
                            <asp:TextBox ID="TextBox7" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label11" runat="server" Text="Discount Amt:" ></asp:Label>
                            <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="col-md-4">
                        <div class="form-group">
                            <asp:Label ID="Label13" runat="server" Text="Remarks:" ></asp:Label>
                            <asp:TextBox ID="TextBox9" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="row">
                    <div class="col-md-5"></div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Button ID="Button5" runat="server" CssClass="form-control btn btn-primary btn1" Text="Edit" OnClick="Button5_Click" OnClientClick="if (!abort()) {return false;};" UseSubmitBehavior="false" />
                        </div>
                    </div>
                    <div class="col-md-5"></div>
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <script>
        var payableAmount = document.getElementById("ContentPlaceHolder1_Label14");
        var paymentDate = document.getElementById("ContentPlaceHolder1_TextBox5");
        var paymentType = document.getElementById("ContentPlaceHolder1_DropDownList2");
        var branch = document.getElementById("ContentPlaceHolder1_DropDownList4");
        function abort() {
            var check = 0;
            if (paymentType.value == "") {
                alert('Select Payment Type!...');
                check = 1;
            }
            else if (branch.value == "") {
                alert('Select Branch!...');
                check = 1;
            }
            else if (payableAmount.innerText == "") {
                alert('Enter Payable Amount!...');
                check = 1;
            }
            else if (payableAmount.innerText == "0") {
                alert('Payable Amount must be grater than zero!...');
                check = 1;
            }
            else if (paymentDate.value == "") {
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
                if (confirm('<asp:Literal runat="server" Text="Do you want to edit?" />')) {
                    var btn = document.getElementById('ContentPlaceHolder1_Button5');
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
            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox2').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox5').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox7').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
    </script>
</asp:Content>
