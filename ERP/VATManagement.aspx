<%@ Page Title="VAT Management" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="VATManagement.aspx.cs" Inherits="ERP.VATManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header" style="background-color: #d9d9d9">Vat Management</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Category :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button2" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button2_Click" />
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Product :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-1" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button3" runat="server" Text="Search" CssClass="form-control btn btn-primary btn1" OnClick="Button3_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="card">
            <div class="card-header" style="background-color: #d9d9d9">
                <div class="row">
                    <div class="col-6">
                        Product List
                    </div>
                    <div class="col-2">
                        <div class="form-group">
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm text-right"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-2">
                        <div class="form-group">
                            <asp:Button ID="Button4" runat="server" Text="Copy To All" CssClass="form-control btn btn-outline-success btn1" OnClientClick="javascript:return CheckOrUnCheckAll(false);return false;" />
                        </div>
                    </div>
                    <div class="col-2">
                        <div class="form-group">
                            <asp:Button ID="Button5" runat="server" Text="Save" CssClass="form-control btn btn-info btn1" OnClick="Button5_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnPreRender="GridView1_PreRender" OnRowDataBound="GridView1_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:BoundField DataField="Sl" HeaderText="Sl" />
                                <asp:BoundField DataField="category" HeaderText="Category" />
                                <asp:BoundField DataField="part_no" HeaderText="Code" />
                                <asp:BoundField DataField="part_name" HeaderText="Name" />
                                <asp:BoundField DataField="unit" HeaderText="Unit" />
                                <asp:TemplateField HeaderText="VAT (%)" ItemStyle-CssClass="text-right">
                                    <ItemTemplate>
                                        <asp:TextBox ID="vatTxt" runat="server" CssClass="form-control form-control-sm text-right"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="VAT History" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnVATHistory" CausesValidation="False" class="btn btn-sm btn-light jonibtn" OnClick="btnVATHistory_Click"> <i class="fa fa-eye" style="font-size:24px;color:red" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal VAT -->
    <div id="VATModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="VATModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="VATModalLabel">VAT History</h3>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    </div>
                    <div class="modal-body">
                        <asp:GridView ID="GridView2" runat="server" CssClass="table table-bordered" Width="100%"></asp:GridView>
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
        $(function () {
            GroupDropdownlist('ContentPlaceHolder1_DropDownList2');
            var table = $('#<%= GridView1.ClientID %>').DataTable({
                scrollY: '250',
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

                "order": [[1, "asc"]]
            });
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
        function CheckOrUnCheckAll(obj) {
            var valid = document.getElementById('<%= TextBox1.ClientID %>').value;
            var check = parseFloat(valid);
            if (check > 0) {
                var gridview = document.getElementById('<%= GridView1.ClientID %>');
                    for (var i = 0; i < gridview.getElementsByTagName("input").length; i++) {
                        var node = gridview.getElementsByTagName("input")[i];
                        if (node.type == "text") {
                            node.value = document.getElementById('<%= TextBox1.ClientID %>').value;
                        }
                    }
                    return false;
                }
                else {
                var gridview = document.getElementById('<%= GridView1.ClientID %>');
                for (var i = 0; i < gridview.getElementsByTagName("input").length; i++) {
                    var node = gridview.getElementsByTagName("input")[i];
                    if (node.type == "text") {
                        node.value = "";
                    }
                }
                alert('Must be greater than 0...');
                return false;
            }
        }
    </script>
</asp:Content>
