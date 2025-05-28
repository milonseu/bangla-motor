<%@ Page Title="Edit Purchase Bill" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="PurchaseBillEdit.aspx.cs" Inherits="ERP.PurchaseBillEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="card">
            <div class="card-header">
                <div class="row">
                    <div class="col-md-6">
                        Edit Purchase Bill
                    </div>
                    <div class="col-md-6 text-right">
                        <asp:Label ID="Label21" runat="server" ForeColor="Red" Font-Size="20px"></asp:Label>
                        <asp:Label ID="Label200" runat="server" ForeColor="Red" Font-Size="20px" style="display:none"></asp:Label>
                        
                    </div>
                </div>
            </div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Vendor :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="Add New" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label20" runat="server" Text="Fin Year :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Branch :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="LC No :"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-left: 0px;">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Bill Dt:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-left: 0px;">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="GRN Dt:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-2 pr-0">
                        <div class="form-group">
                            <asp:Label ID="Label11" runat="server" Text="Category:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4 pr-0">
                        <div class="form-group">
                            <asp:Label ID="Label12" runat="server" Text="Part No/Part Name:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-1 pr-0">
                        <div class="form-group">
                            <asp:Label ID="Label13" runat="server" Text="Cost:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox9" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1 pr-0">
                        <div class="form-group">
                            <asp:Label ID="Label14" runat="server" Text="Billing:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox10" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1 pr-0">
                        <div class="form-group">
                            <asp:Label ID="Label15" runat="server" Text="MRP:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1 pr-0">
                        <div class="form-group">
                            <asp:Label ID="Label16" runat="server" Text="Qty:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox12" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                     <div class="col-md-1">
                        <div class="form-group">
                            <asp:CheckBox ID="CheckBox1" runat="server" Text="Recondition" />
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
                        <hr />
                        <div style="height: 300px; overflow: auto">
                            <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" ShowFooter="true" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" FooterStyle-BackColor="#ccffcc" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnPreRender="GridView1_PreRender">
                                <Columns>
                                    <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="btnEdit" ToolTip="Edit Button" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Sl" HeaderText="Sl" />
                                    <asp:BoundField DataField="Product Info" HeaderText="Product Info" />
                                    <asp:BoundField DataField="Cost Price" HeaderText="Cost Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="Billing Price" HeaderText="Billing Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="MRP" HeaderText="MRP" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="Total Price" HeaderText="Total Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="Recondition" HeaderText="Recondition" />
                                    <asp:BoundField DataField="product_id" HeaderText="product_id" />
                                </Columns>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <RowStyle CssClass="cursor-pointer" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="row">
                    <div class="col-md-2"></div>
                    <div class="col-md-2" style="display:none;">
                        <div class="form-group">
                            <asp:Label ID="Label17" runat="server" Text="Net Amount :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox13" TextMode="Number" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="display:none;">
                        <div class="form-group">
                            <asp:Label ID="Label18" runat="server" Text="VAT Amount :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox14" TextMode="Number" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox14_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label19" runat="server" Text="Gross Amount :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox15" TextMode="Number" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2 mt-4">
                        <div class="form-group">
                            <asp:Button ID="Button5" runat="server" CssClass="btn btn-primary" Text="Edit Purchase Bill" OnClick="Button5_Click" OnClientClick="if (!abort()) {return false;};" UseSubmitBehavior="false" />
                        </div>
                    </div>
                    <div class="col-md-2"></div>
                </div>
            </div>
            <asp:TextBox ID="TextBox16" runat="server" Visible="false"></asp:TextBox>
            <%-- Add Vendor Modal Value --%>
            <asp:HiddenField ID="HiddenField1" runat="server" />
            <asp:HiddenField ID="HiddenField2" runat="server" />
            <asp:HiddenField ID="HiddenField3" runat="server" />
            <asp:HiddenField ID="HiddenField4" runat="server" />
            <asp:HiddenField ID="HiddenField5" runat="server" />
        </div>
    </div>
    <!-- Modal Vendor -->
    <div id="vendorModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="vendorModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="vendorModalLabel">Add New Vendor</h3>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:Label ID="Label6" runat="server" Text="Vendor Name :" CssClass="required"></asp:Label>
                                    <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:Label ID="Label7" runat="server" Text="Mobile No :" CssClass="required"></asp:Label>
                                    <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:Label ID="Label8" runat="server" Text="Contact Person :" CssClass="required"></asp:Label>
                                    <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:Label ID="Label9" runat="server" Text="Email :" CssClass="required"></asp:Label>
                                    <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:Label ID="Label10" runat="server" Text="Address :" CssClass="required"></asp:Label>
                                    <asp:TextBox ID="TextBox8" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12" style="padding-top: 23px">
                                <div class="form-group">
                                    <asp:Button ID="Button3" runat="server" Text="Save" CssClass="form-control btn btn-primary btn1" OnClientClick="Javascript:DoCustomPost();" UseSubmitBehavior="false" OnClick="Button3_Click" />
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
    <script type="text/javascript">
        function DoCustomPost() {
            var NameText = document.getElementById("ContentPlaceHolder1_TextBox4");
            var MobileNoText = document.getElementById("ContentPlaceHolder1_TextBox5");
            var ContactPersonText = document.getElementById("ContentPlaceHolder1_TextBox6");
            var EmailText = document.getElementById("ContentPlaceHolder1_TextBox7");
            var AddressText = document.getElementById("ContentPlaceHolder1_TextBox8");

            var NameHidden = document.getElementById("ContentPlaceHolder1_HiddenField1");
            var MobileNoHidden = document.getElementById("ContentPlaceHolder1_HiddenField2");
            var ContactPersonHidden = document.getElementById("ContentPlaceHolder1_HiddenField3");
            var EmailHidden = document.getElementById("ContentPlaceHolder1_HiddenField4");
            var AddressHidden = document.getElementById("ContentPlaceHolder1_HiddenField5");
            // This is the value I want to Post
            NameHidden.value = NameText.value
            MobileNoHidden.value = MobileNoText.value
            ContactPersonHidden.value = ContactPersonText.value
            EmailHidden.value = EmailText.value
            AddressHidden.value = AddressText.value
        }
        function Button4Validate() {
            var CostPrice = document.getElementById("ContentPlaceHolder1_TextBox9");
            var BillingPrice = document.getElementById("ContentPlaceHolder1_TextBox10");
            var MRP = document.getElementById("ContentPlaceHolder1_TextBox11");
            var ProductInfo = document.getElementById("ContentPlaceHolder1_DropDownList4");
            if (CostPrice.value == "") {
                alert('Select Enter Cost Price');
                return false;
            }
            //else if (BillingPrice.value == "") {
            //    alert('Select Enter Billing Price');
            //    return false;
            //}
            //else if (MRP.value == "") {
            //    alert('Select Enter MRP');
            //    return false;
            //}
            else if (ProductInfo.value == "") {
                alert('Select Product');
                return false;
            }
            //else if (parseFloat(BillingPrice.value) <= parseFloat(CostPrice.value)) {
            //    alert('Billing Price must be greater than Cost Price');
            //    return false;
            //}
            //else if (parseFloat(MRP.value) <= parseFloat(BillingPrice.value)) {
            //    alert('MRP Price must be greater than Billing Price');
            //    return false;
            //}
            else {
                return true;
            }
        }
        var vendor = document.getElementById("ContentPlaceHolder1_DropDownList1");
        var branch = document.getElementById("ContentPlaceHolder1_DropDownList2");
        var lc = document.getElementById("ContentPlaceHolder1_TextBox1");
        var billDate = document.getElementById("ContentPlaceHolder1_TextBox2");
        var grnDate = document.getElementById("ContentPlaceHolder1_TextBox3");
        function abort() {
            var check = 0;
            if (vendor.value == "") {
                alert('Select Vendor');
                check = 1;
            }
            else if (branch.value == "") {
                alert('Select Branch');
                check = 1;
            }
            //else if (lc.value == "") {
            //    alert('Enter LC');
            //    check = 1;
            //}
            else if (billDate.value == "") {
                alert('Enter Bill Date');
                check = 1;
            }
            else if (grnDate.value == "") {
                alert('Enter GRN Date');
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
            GroupDropdownlist('ContentPlaceHolder1_DropDownList3');
            $('#ContentPlaceHolder1_TextBox2').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox3').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
        function GroupDropdownlist(id) {
            var selectControl = $('#' + id);
            var groups = [];
            $(selectControl).find('option').each(function () {
                if ($(this)[0].value != "") {
                    groups.push($(this).attr('data-group'));
                }
            });
            var uniqueGroup = groups.filter(function (itm, i, a) {
                return i == a.indexOf(itm);
            });
            $(uniqueGroup).each(function () {
                var test = "";
                for (var i = 0; i < $(this).length; i++) {
                    test = test + $(this)[i]
                }
                var Group = jQuery('<optgroup/>', { label: test }).appendTo(selectControl);
                var grpItems = $(selectControl).find('option[data-group="' + test + '"]');
                $(grpItems).each(function () {
                    var item = $(this);
                    item.appendTo(Group);
                });
            });
        }
    </script>
</asp:Content>
