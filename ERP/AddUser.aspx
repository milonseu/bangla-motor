<%@ Page Title="Add User" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AddUser.aspx.cs" Inherits="ERP.AddUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add User</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label9" runat="server" Text="Branch :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="User Name :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Name :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Address :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" TextMode="MultiLine" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Contact No :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Email :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="User Type :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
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
                <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnPreRender="GridView1_PreRender">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="id" />
                        <asp:TemplateField HeaderText="#">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnEdit" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                                <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Sl" HeaderText="Sl" />
                        <asp:BoundField DataField="branch" HeaderText="Branch" />
                        <asp:BoundField DataField="user_name" HeaderText="User Name" />
                        <asp:BoundField DataField="password" HeaderText="Password" />
                        <asp:BoundField DataField="name" HeaderText="Name" />
                        <asp:BoundField DataField="address" HeaderText="Address" />
                        <asp:BoundField DataField="contact_no" HeaderText="Contact No" />
                        <asp:BoundField DataField="email" HeaderText="Email" />
                        <asp:BoundField DataField="user_type" HeaderText="User Type" />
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
    <script>
        function ValidateFields() {
            if (document.getElementById('<%=TextBox1.ClientID %>').value == "" || document.getElementById('<%=TextBox2.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox3.ClientID %>').value == "" || document.getElementById('<%=TextBox4.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox5.ClientID %>').value == "" || document.getElementById('<%=DropDownList1.ClientID %>').value == "" ||
                document.getElementById('<%=DropDownList2.ClientID %>').value == "") {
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
