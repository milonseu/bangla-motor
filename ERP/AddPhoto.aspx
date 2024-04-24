<%@ Page Title="Add Photo" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AddPhoto.aspx.cs" Inherits="ERP.AddPhoto" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add Photo</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-4 offset-md-4">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Upload Image :" CssClass="required"></asp:Label>
                            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control-file" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="form-group text-center">
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Submit" OnClientClick="return ValidateFields();" OnClick="Button2_Click" />
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnPreRender="GridView1_PreRender">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="id" />
                        <asp:TemplateField HeaderText="#">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Sl" HeaderText="Sl" />
                        <asp:BoundField DataField="name" HeaderText="Photo" />
                        <asp:TemplateField HeaderText="Featured">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnFeatured" runat="server" CausesValidation="False" Text='<%# Bind("featured") %>' OnClick="btnFeatured_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="featured1" HeaderText="featured1" />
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
    <!-- Modal Status -->
    <div id="featuredModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="featuredModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="featuredModalLabel">Change Featured</h3>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    </div>
                    <div class="modal-body">
                        Are you sure you want to change featured
                        <asp:Label ID="lblFeatured" runat="server"></asp:Label>
                        ?
                        <asp:TextBox ID="txtFeaturedId" runat="server" Visible="false"></asp:TextBox>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-light" data-dismiss="modal" aria-hidden="true">Cancel</button>
                        <asp:Button ID="btnChangeFeatued" runat="server" Text="Change Featured Status" UseSubmitBehavior="false" data-dismiss="modal" CssClass="btn btn-info" OnClick="btnChangeFeatured_Click" />
                    </div>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <!-- /.modal -->
    <script>
        function ValidateFields() {
            if (document.getElementById('<%=FileUpload1.ClientID %>').value == "") {
                alert("Please fill the required field...");
                return false;
            }
            else {
                return true;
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

                "order": [[1, "asc"]]
            });
        });
    </script>
</asp:Content>
