<%@ Page Title="Coupon" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Coupon.aspx.cs" Inherits="ERP.Coupon" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add Coupon</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="No of Coupons :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Coupon Code :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Minimum Purchase :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Discount Amount :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Discount Type :" CssClass="required"></asp:Label><br />
                            <asp:RadioButton ID="RadioButton1" runat="server" GroupName="discount" Text="%age" onclick="active();" />
                            <asp:RadioButton ID="RadioButton2" runat="server" GroupName="discount" Text="Fixed" onclick="active();" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Maximum Discount :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-2 offset-md-5">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Expired Date :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="form-group text-center">
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Submit" OnClientClick="return ValidateFields();" OnClick="Button2_Click" />
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-primary" Text="Edit" OnClientClick="return ValidateFields();" OnClick="Button3_Click" />
                    <asp:Button ID="Button4" runat="server" CssClass="btn btn-primary" Text="Delete" OnClientClick="return confirm('Are you sure you want to delete?');" OnClick="Button4_Click" />
                    <asp:Button ID="Button5" runat="server" CssClass="btn btn-primary" Text="Refresh" OnClick="Button5_Click" />
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#ffeded" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnPreRender="GridView1_PreRender">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="id" />
                        <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnEdit" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Sl" HeaderText="Sl" />
                        <asp:BoundField DataField="no_of_coupon" HeaderText="No of Coupons" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="coupon_code" HeaderText="Coupon Code" />
                        <asp:BoundField DataField="expired" HeaderText="Expired Date" />
                        <asp:TemplateField HeaderText="Coupon Details" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnCouponDetails" CausesValidation="False" class="btn btn-sm btn-light jonibtn" OnClick="btnCouponDetails_Click"> <i class="fa fa-eye" style="font-size:24px;color:red" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnStatus" runat="server" CausesValidation="False" Text='<%# Bind("status") %>' OnClick="btnStatus_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="status1" HeaderText="status1" />
                    </Columns>
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <RowStyle CssClass="cursor-pointer" />
                </asp:GridView>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <asp:TextBox ID="txtHiddenId" Visible="false" runat="server"></asp:TextBox>
    <!-- Modal Status -->
    <div id="statusModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="statusModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="statusModalLabel">Change Status</h3>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    </div>
                    <div class="modal-body">
                        Are you sure you want to change status
                        <asp:Label ID="lblStatus" runat="server"></asp:Label>
                        ?
                        <asp:TextBox ID="txtStatusId" runat="server" Visible="false"></asp:TextBox>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-light" data-dismiss="modal" aria-hidden="true">Cancel</button>
                        <asp:Button ID="btnChangeStatus" runat="server" Text="Change Status" UseSubmitBehavior="false" data-dismiss="modal" CssClass="btn btn-info" OnClick="btnChangeStatus_Click" />
                    </div>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <!-- /.modal -->
    <!-- Modal Coupon Details -->
    <div id="CouponDetailsModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="CouponDetailsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="CouponDetailsModalLabel">Coupon Details</h3>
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

                "order": [[1, "asc"]]
            });

            $('#ContentPlaceHolder1_TextBox6').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
        function ValidateFields() {
            if (document.getElementById('<%=TextBox1.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox2.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox3.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox4.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox5.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox6.ClientID %>').value == "") {
                alert("Please fill the required field...");
                return false;
            }
            else {
                return true;
            }
        }
        function active() {
            var No = document.getElementById('<%= RadioButton1.ClientID %>').checked;
            var Yes = document.getElementById('<%= RadioButton2.ClientID %>').checked;
            if (No == true) {
                document.getElementById('<%= TextBox5.ClientID %>').disabled = false;
            }
            if (Yes == true) {
                document.getElementById('<%= TextBox5.ClientID %>').disabled = true;
                $('#<%= TextBox5.ClientID %>').val('0');
            }
        }
    </script>
</asp:Content>
