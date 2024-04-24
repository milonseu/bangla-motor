<%@ Page Title="View Purchase Bill" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="PurchaseBillView.aspx.cs" Inherits="ERP.PurchaseBillView" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .hide {
            display: none;
        }

        .gvhspadding {
            padding: 3px !important;
            height: 5px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">View Purchase Bill</div>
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
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Vendors :"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Part No"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:HiddenField ID="hfCustomerId" runat="server" />
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button3" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button3_Click" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Part Name"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button4" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button4_Click" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Sup Inv No"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button5" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button5_Click" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label8" runat="server" Text="GRN No"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button6" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button6_Click" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" ShowFooter="true" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnPreRender="GridView1_PreRender">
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
                                <asp:TemplateField HeaderText="#" ItemStyle-Wrap="false" ItemStyle-CssClass="text-center gvhspadding" HeaderStyle-Width="10%" >
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnEdit" ToolTip="Edit Button" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnDelete" ToolTip="Delete Button" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnPrint" ToolTip="Print Button" CausesValidation="False" class="btn btn-sm btn-info jonibtn" OnClick="btnPrint_Click"> <i class="fa fa-print" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnBarcode" ToolTip="Barcode Button" CausesValidation="False" class="btn btn-sm btn-danger jonibtn" OnClick="btnBarcode_Click"> <i class="fa fa-barcode" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Sl" HeaderText="Sl" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="p_inv_no" HeaderText="GRN No" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="bill_no" HeaderText="Sup Inv No" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="bill_date" HeaderText="Bill Date" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="vendor" HeaderText="Vendor Details" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="grn_date" HeaderText="GRN Date" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="bill_amount" HeaderText="Bill Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right gvhspadding" />
                                <asp:BoundField DataField="vat" HeaderText="VAT" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right gvhspadding" />
                                <asp:BoundField DataField="gross_amount" HeaderText="Gross Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right gvhspadding" />
                                <asp:BoundField DataField="user_name" HeaderText="Entry By" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="entry_at" HeaderText="Entry Date" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:TemplateField HeaderText="Purchase Details" ItemStyle-CssClass="text-center">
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
                        <asp:GridView ID="GridView3" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView3_RowDataBound" OnPreRender="GridView3_PreRender" OnSelectedIndexChanged="GridView3_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CheckBox1" runat="server" onclick="javascript:HeaderCheckBoxClick(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="HiddenField2" runat="server" Value='<%# Bind("id") %>' />
                                        <asp:CheckBox ID="CheckBox2" runat="server" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#" ItemStyle-Wrap="false" ItemStyle-CssClass="text-center gvhspadding" HeaderStyle-Width="10%" >
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnEdit" ToolTip="Edit Button" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:BoundField DataField="Sl" HeaderText="Sl" ItemStyle-CssClass="gvhspadding"/>
                                <asp:BoundField DataField="id" HeaderText="Barcode" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="p_inv_no" HeaderText="GRN No" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="bill_no" HeaderText="Sup Inv No" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="bill_date" HeaderText="Bill Date" ItemStyle-CssClass="gvhspadding"/>
                                <asp:BoundField DataField="vendor" HeaderText="Vendor Details" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="grn_date" HeaderText="GRN Date" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="product_info" HeaderText="Parts Info" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="cost_price" HeaderText="Cost Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right gvhspadding" />
                                <asp:BoundField DataField="sailing_price" HeaderText="Billing Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right gvhspadding" />
                                <asp:BoundField DataField="mrp" HeaderText="MRP" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right gvhspadding" />
                                <asp:BoundField DataField="quantity" HeaderText="Quantity" ItemStyle-CssClass="text-center gvhspadding" />
                                <asp:BoundField DataField="total_price" HeaderText="Total Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right gvhspadding" />
                                <asp:BoundField DataField="user_name" HeaderText="Entry By" ItemStyle-CssClass="gvhspadding" />
                                <asp:BoundField DataField="entry_at" HeaderText="Entry Date" ItemStyle-Wrap="false" ItemStyle-CssClass="gvhspadding" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" CssClass="gvhspadding" />
                            <RowStyle CssClass="gvhspadding" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Purchase History -->
    <div id="PurchaseProductModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="PurchaseProductModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="PurchaseProductModalLabel">Purchase History</h3>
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
        function HeaderCheckBoxClick(headercheck) {
            var ischecked = headercheck.checked;
            Parent = document.getElementById('<%=GridView3.ClientID %>');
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
            var table = $('#<%= GridView3.ClientID %>').DataTable({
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
                "order": [[0, "asc"]],
                "columnDefs": [{
                    "targets": [0],
                    "orderable": false,
                }]
            });
            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
            $('#ContentPlaceHolder1_TextBox2').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });


        $(document).ready(function () {
            $("#<%=TextBox3.ClientID %>").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/WebService1.asmx/GetProducts") %>',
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
                },
                minLength: 1
            });
        });


        $(document).ready(function () {  
            $("#<%=TextBox3.ClientID %>").autocomplete({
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
                    $("#<%=TextBox3.ClientID %>").val(i.item.val);
                },
                minLength: 1
            });
        });

    </script>
</asp:Content>
