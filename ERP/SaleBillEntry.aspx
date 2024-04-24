<%@ Page Title="Sale Bill Entry" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="SaleBillEntry.aspx.cs" Inherits="ERP.SaleBillEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .ui-menu-item {
            background-color: #fbd9d9 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="card">
            <div class="card-header">Sale Bill Entry</div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-2" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="Add New Customer" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Customer Search:"></asp:Label>
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control form-control-sm" 	onKeyDown="javascript: txtSearch();"></asp:TextBox>
                            <asp:HiddenField ID="hfCustomerId" runat="server" />
                            
                        </div>
                    </div>
                     <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button6" runat="server" OnClick="Button6_Click" CssClass="form-control btn btn-primary btn1" Text="Search" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label20" runat="server" Text="Fin Year :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Bill Date:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Branch :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <div style="overflow: auto">
                            <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" BackColor="lemonchiffon" ShowHeaderWhenEmpty="true" EmptyDataText="No Data Found..." CssClass="table table-bordered mb-0" OnRowDataBound="GridView1_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="id" HeaderText="id" />
                                    <asp:BoundField DataField="cont_no" HeaderText="Cont No" />
                                    <asp:BoundField DataField="name" HeaderText="Name" />
                                    <asp:BoundField DataField="address" HeaderText="Address" />
                                    <asp:BoundField DataField="email_id" HeaderText="Mail ID" />
                                    <asp:BoundField DataField="previous_due" HeaderText="Previous Due" DataFormatString="{0:N2}" ItemStyle-CssClass="text-center" />
                                </Columns>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <RowStyle CssClass="cursor-pointer" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-2" style="padding-top: 23px; display: none;">
                        <div class="form-group">
                            <asp:CheckBox ID="CheckBox2" runat="server" Text="Change Amount" OnCheckedChanged="CheckBox2_CheckedChanged" AutoPostBack="true" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Barcode:"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox2_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="display: none">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Availability :"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="padding-top: 23px; display: none;">
                        <div class="form-group">
                            <asp:Button ID="Button3" runat="server" Text="Add" CssClass="form-control btn btn-primary btn1" OnClick="Button3_Click" />
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label32" runat="server" Text="Parts Search:"></asp:Label>
                            <asp:TextBox ID="txtPartNo" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:HiddenField ID="hfPartNo" runat="server" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Quantity :"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Rate :"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px;">
                        <div class="form-group">
                            <asp:Button ID="Button7" runat="server" Text="Add" CssClass="form-control btn btn-primary btn1" OnClick="Button7_Click" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-8">
                        <asp:GridView ID="GridView2" Width="100%" AutoGenerateColumns="false" ShowFooter="true" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" FooterStyle-BackColor="#ccffcc" CssClass="table table-bordered" OnRowDataBound="GridView2_RowDataBound" OnPreRender="GridView2_PreRender">
                            <Columns>
                                <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="sl" HeaderText="Sl" />
                                <asp:BoundField DataField="prodcut_info" HeaderText="Product Info" />
                                <asp:BoundField DataField="rate" HeaderText="Rate" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="quantity" HeaderText="Qty" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="total_price" HeaderText="Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="vat" HeaderText="VAT" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="vat_amt" HeaderText="VAT Amt" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="discount_amt" HeaderText="Dis. Amt" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="product_id" HeaderText="product_id" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                    <div class="col-md-4">
                        <div class="card" style="margin-top: 25px">
                            <div class="card-header">Payment Details</div>
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label8" runat="server" Text="Gross Amount:" CssClass="required"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label35" runat="server" Text="Cash Discount(%):"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox25" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox25_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label11" runat="server" Text="Cash Discount:" CssClass="required"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox7_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label10" runat="server" Text="Product Discount:" CssClass="required"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <asp:CheckBox ID="CheckBox1" runat="server" Text="Coupon" OnCheckedChanged="CheckBox1_CheckedChanged" AutoPostBack="true" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="CouponCode" runat="server">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label13" runat="server" Text="Coupon Code:"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox11_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="CouponAmount" runat="server">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label15" runat="server" Text="Coupon Amount:" CssClass="required"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox12" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label12" runat="server" Text="Net Amount:" CssClass="required"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox9" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label33" runat="server" Text="VAT(%):"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox13" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox13_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label14" runat="server" Text="Vat Amount:" CssClass="required"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label34" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label9" runat="server" Text="Grand Total:" CssClass="required"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <asp:Label ID="Label31" runat="server" Font-Size="Large" BackColor="Red" ForeColor="White" Width="100%" style="padding:0 3px 0 3px"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <asp:Label ID="Label21" runat="server" Text="Receive Amount:" CssClass="required"></asp:Label>
                                    <asp:TextBox ID="TextBox14" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox14_TextChanged" AutoPostBack="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <asp:Label ID="Label28" runat="server" Text="Change Amount:" CssClass="required"></asp:Label>
                                    <asp:Label ID="Label24" runat="server" Font-Size="Large" BackColor="Red" ForeColor="White" Width="100%" style="padding:0 3px 0 3px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <asp:Label ID="Label16" runat="server" Text="Payment Mode:" CssClass="required"></asp:Label>
                                    <asp:DropDownList ID="DropDownList4" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="row">
                            <div class="col-md-4" id="MFSHide" runat="server">
                                <div class="form-group">
                                    <asp:Label ID="Label29" runat="server" Text="MFS Type:"></asp:Label>
                                    <asp:DropDownList ID="DropDownList8" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4" id="CardHide" runat="server">
                                <div class="form-group">
                                    <asp:Label ID="Label30" runat="server" Text="Card Type:"></asp:Label>
                                    <asp:DropDownList ID="DropDownList9" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4" id="ChequeHide1" runat="server">
                                <div class="form-group">
                                    <asp:Label ID="Label17" runat="server" Text="Bank A\C:"></asp:Label>
                                    <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4" id="ChequeHide2" runat="server">
                                <div class="form-group">
                                    <asp:Label ID="Label18" runat="server" Text="Cheque No:"></asp:Label>
                                    <asp:TextBox ID="TextBox15" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4" id="ChequeHide3" runat="server">
                                <div class="form-group">
                                    <asp:Label ID="Label19" runat="server" Text="Cheque Date:"></asp:Label>
                                    <asp:TextBox ID="TextBox16" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <asp:Label ID="Label36" runat="server" Text="Remarks:"></asp:Label>
                                    <asp:TextBox ID="TextBox26" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <asp:Label ID="Label38" runat="server" Text="Delivered By:"></asp:Label>
                                    <asp:DropDownList ID="DropDownList11" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="row">
                    <div class="col-md-2 text-right">
                        <div class="form-group">
                            <asp:Label ID="Label27" runat="server" Text="SR Name:" CssClass="required"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:DropDownList ID="DropDownList7" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2 text-right">
                        <div class="form-group">
                            <asp:Label ID="Label37" runat="server" Text="Sale From:" Visible="false"></asp:Label>
                            <asp:Label ID="Label39" runat="server" Text="Transport Cost:"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:DropDownList ID="DropDownList12" runat="server" CssClass="form-control form-control-sm select" Visible="false"></asp:DropDownList>
                            <asp:TextBox ID="TextBox10" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Button ID="Button5" runat="server" CssClass="form-control btn btn-primary btn1" Text="Save Sale Bill" OnClick="Button5_Click" OnClientClick="if (!abort()) {return false;};" UseSubmitBehavior="false" />
                        </div>
                    </div>
                    <div class="col-md-2"></div>
                </div>
            </div>
        </div>
        <%-- Add Cutomer Modal Value --%>
        <asp:HiddenField ID="HiddenField1" runat="server" />
        <asp:HiddenField ID="HiddenField2" runat="server" />
        <asp:HiddenField ID="HiddenField3" runat="server" />
        <asp:HiddenField ID="HiddenField4" runat="server" />
        <asp:HiddenField ID="HiddenField5" runat="server" />

        <!-- Modal Cutomer -->
        <div id="customerModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="customerModalLabel" aria-hidden="true">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modalForm">
                        <div class="modal-header">
                            <h3 id="vendorModalLabel">Add New Customer</h3>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <asp:Label ID="Label23" runat="server" Text="Mobile No :" CssClass="required"></asp:Label>
                                        <asp:TextBox ID="TextBox17" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <asp:Label ID="Label22" runat="server" Text="Customer Name :"></asp:Label>
                                        <asp:TextBox ID="TextBox18" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <asp:Label ID="Label25" runat="server" Text="Email :"></asp:Label>
                                        <asp:TextBox ID="TextBox19" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <asp:Label ID="Label26" runat="server" Text="Address :"></asp:Label>
                                        <asp:TextBox ID="TextBox20" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12" style="padding-top: 23px">
                                    <div class="form-group">
                                        <asp:Button ID="Button4" runat="server" Text="Save" CssClass="btn btn-primary btn1" Width="100%" OnClientClick="if (!DoCustomPost()) {return false;};" UseSubmitBehavior="false" OnClick="Button4_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
        <!-- /.modal -->

        <asp:Button ID="Button1" runat="server" Text="Button" />
    </div>
    <script>
        <%--function txtSearch() {
            var evnt = (window.event) ? event.keyCode : event.which;
            if (evnt == 13) {
                $("#<%= Button6.ClientID %>").click();
            }
        }--%>

        function DoCustomPost() {
            var MobileNoText = document.getElementById("ContentPlaceHolder1_TextBox17");
            var NameText = document.getElementById("ContentPlaceHolder1_TextBox18");
            var EmailText = document.getElementById("ContentPlaceHolder1_TextBox19");
            var AddressText = document.getElementById("ContentPlaceHolder1_TextBox20");

            var MobileNoHidden = document.getElementById("ContentPlaceHolder1_HiddenField1");
            var NameHidden = document.getElementById("ContentPlaceHolder1_HiddenField2");
            var AddressHidden = document.getElementById("ContentPlaceHolder1_HiddenField4");
            var EmailHidden = document.getElementById("ContentPlaceHolder1_HiddenField5");

            if (MobileNoText.value == "") {
                alert("Please, Enter customer mobile number!...");
                return false;
            }
            else {
                MobileNoHidden.value = MobileNoText.value;
                NameHidden.value = NameText.value;
                AddressHidden.value = AddressText.value;
                EmailHidden.value = EmailText.value;
                return true;
            }
        }

        var finYear = document.getElementById("ContentPlaceHolder1_DropDownList2");
        var branch = document.getElementById("ContentPlaceHolder1_DropDownList3");
        var paymentMode = document.getElementById("ContentPlaceHolder1_DropDownList4");
        var srName = document.getElementById("ContentPlaceHolder1_DropDownList7");

        var billDate = document.getElementById("ContentPlaceHolder1_TextBox1");
        var cashDiscount = document.getElementById("ContentPlaceHolder1_TextBox7");
        var receiveAmount = document.getElementById("ContentPlaceHolder1_TextBox14");

        function abort() {
            var check = 0;
            if (finYear.value == "") {
                alert('Select Financial Year...');
                check = 1;
            }
            else if (branch.value == "") {
                alert('Select Branch...');
                check = 1;
            }
            else if (paymentMode.value == "") {
                alert('Select Payment Mode...');
                check = 1;
            }
            else if (srName.value == "") {
                alert('Select SR...');
                check = 1;
            }
            else if (billDate.value == "") {
                alert('Enter Bill Date...');
                check = 1;
            }
            else if (cashDiscount.value == "") {
                alert('Cash Discount must be grater or equal to 0');
                check = 1;
            }
            else if (receiveAmount.value == "") {
                alert('Receive Amount must be grater or equal to 0');
                check = 1;
            }
            else {
                check = 0;
            }
            if (check == 1) {
                return false;
            }
            else {
                if (confirm('<asp:Literal runat="server" Text="Do you want to save sale bill?" />')) {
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

        $(function () {
            //$("#CouponCode").hide();
            //$("#CouponAmount").hide();

            $('#ContentPlaceHolder1_TextBox5').keyup(function () {
                <%--var pcs = document.getElementById('<%=TextBox5.ClientID %>').value;
                var pcs_color = document.getElementById('<%=TextBox5.ClientID %>');
                //console.log(parseInt(pcs));
                if (parseInt(pcs) > 0) {
                    document.getElementById('<%=TextBox5.ClientID %>').value = parseInt(pcs);
                    var availability = document.getElementById('<%=TextBox4.ClientID %>').value;
                    if (parseInt(pcs) > parseInt(availability) || parseInt(pcs) < 1 || availability == "") {
                        pcs_color.style.color = "White";
                        pcs_color.style.backgroundColor = "Red";
                        $("#<%=Button3.ClientID %>").hide();
                    }
                    else {
                        pcs_color.style.backgroundColor = "White";
                        pcs_color.style.color = "Black";
                        $("#<%=Button3.ClientID %>").show();
                    }
                }
                else {
                    pcs_color.style.color = "White";
                    pcs_color.style.backgroundColor = "Red";
                    $("#<%=Button3.ClientID %>").hide();
                }--%>
            });
            //$('#ContentPlaceHolder1_CheckBox1').change(function () {
            //    if (this.checked) {
            //        $("#CouponCode").show();
            //        $("#CouponAmount").show();
            //    }
            //    else {
            //        $("#CouponCode").hide();
            //        $("#CouponAmount").hide();
            //    }
            //});

            var table = $('#<%= GridView2.ClientID %>').DataTable({
                scrollY: 200,
                scrollX: true,
                //scrollCollapse: true,
                paging: false,
                dom: 'lrtip',
                bInfo: false,
            });
            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox16').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });

            $("#<%=txtSearch.ClientID %>").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/WebService1.asmx/GetCustomers") %>',
                        data: "{ 'prefix': '" + request.term + "'}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            response($.map(data.d, function (item) {
                                return {
                                    label: item.split(',')[0],
                                    val: item.split(',')[1]
                                }
                            }))
                        },
                        error: function (response) {
                            alert(response.responseText);
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        }
                    });
                },
                select: function (e, i) {
                    $("#<%=hfCustomerId.ClientID %>").val(i.item.val);
                    //txtSearch();
                },
                minLength: 1
            });
            $("#<%=txtPartNo.ClientID %>").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/API_PartNoWithPrice.asmx/GetParts") %>',
                            data: "{ 'prefix': '" + request.term + "'}",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                response($.map(data.d, function (item) {
                                    return {
                                        label: item.split(',')[0],
                                        val: item.split(',')[1]
                                    }
                                }))
                            },
                            error: function (response) {
                                alert(response.responseText);
                            },
                            failure: function (response) {
                                alert(response.responseText);
                            }
                        });
                    },
                    select: function (e, i) {
                    $("#<%=hfPartNo.ClientID %>").val(i.item.val);
                },
                minLength: 1
            });
        });
    </script>
</asp:Content>
