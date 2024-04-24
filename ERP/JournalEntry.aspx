<%@ Page Title="Voucher Entry" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="JournalEntry.aspx.cs" Inherits="ERP.JournalEntry" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add Voucher</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Business Year:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Branch:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Voucher Type:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Voucher Date:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Remarks:"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-6">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Head of Accounts:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="A\C Type:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label8" runat="server" Text="Amount:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label9" runat="server" Text="Chq. No.:"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label10" runat="server" Text="Chq. Date:"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label12" runat="server" Text="Ref. No.:"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label11" runat="server" Text="Narration:"></asp:Label>
                            <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button4" runat="server" Text="Add" CssClass="form-control btn btn-primary btn1" OnClientClick="return Button4Validate();" OnClick="Button4_Click" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" ShowFooter="true" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" FooterStyle-BackColor="#ccffcc" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnPreRender="GridView1_PreRender">
                            <Columns>
                                <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Sl" HeaderText="Sl" />
                                <asp:BoundField DataField="Head of Accounts" HeaderText="Head of Accounts" />
                                <asp:BoundField DataField="Debit" HeaderText="Debit" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="Credit" HeaderText="Credit" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="Chq No" HeaderText="Chq No" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="Chq Date" HeaderText="Chq Date" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="Ref No" HeaderText="Ref No" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="Narration" HeaderText="Narration" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="chartofaccount_id" HeaderText="chartofaccount_id" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="form-group text-center">
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Submit" OnClick="Button2_Click" OnClientClick="if (!abort()) {return false;};" UseSubmitBehavior="false" />
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-primary" Text="Refresh" OnClick="Button3_Click" />
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <asp:TextBox ID="txtHiddenId" Visible="false" runat="server"></asp:TextBox>
    <script>
        function Button4Validate() {
            var headofaccount = document.getElementById("ContentPlaceHolder1_DropDownList4");
            var accounttype = document.getElementById("ContentPlaceHolder1_DropDownList5");
            var amount = document.getElementById("ContentPlaceHolder1_TextBox3");
            if (headofaccount.value == "") {
                alert('Select Head of Account!');
                return false;
            }
            else if (accounttype.value == "") {
                alert('Select Account Type!');
                return false;
            }
            else if (amount.value == "") {
                alert('Enter Amount!');
                return false;
            }
            else if (ProductInfo.value == "") {
                alert('Select Product');
                return false;
            }
            else {
                return true;
            }
        }
        var fyear = document.getElementById("ContentPlaceHolder1_DropDownList1");
        var branch = document.getElementById("ContentPlaceHolder1_DropDownList2");
        var vouchertype = document.getElementById("ContentPlaceHolder1_DropDownList3");
        var voucherdate = document.getElementById("ContentPlaceHolder1_TextBox1");
        function abort() {
            var check = 0;
            if (fyear.value == "") {
                alert('Select Financial Year!');
                check = 1;
            }
            else if (branch.value == "") {
                alert('Select Branch!');
                check = 1;
            }
            else if (vouchertype.value == "") {
                alert('Select Voucher Type!');
                check = 1;
            }
            else if (voucherdate.value == "") {
                alert('Enter Voucher Date!');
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
                    var btn = document.getElementById('ContentPlaceHolder1_Button2');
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
                scrollY: '200',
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
                    "targets": [0, 1],
                    "orderable": false,
                }]
            });

            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox5').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
    </script>
</asp:Content>
