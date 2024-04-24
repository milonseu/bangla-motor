<%@ Page Title="Spare Parts List" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="SparePartsList.aspx.cs" Inherits="ERP.SparePartsList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="row mb-1">
            <div class="col-md-2"></div>
            <div class="col-md-1">
                <div class="form-group">
                    <asp:Label ID="Label1" runat="server" Text="Filter:"></asp:Label>
                </div>
            </div>
            <div class="col-md-2">
                <div class="form-group">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                </div>
            </div>
            <div class="col-md-1" style="display: none">
                <div class="form-group">
                    <asp:Label ID="Label3" runat="server" Text="Category:"></asp:Label>
                </div>
            </div>
            <div class="col-md-3" style="display: none">
                <div class="form-group">
                    <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                </div>
            </div>
            <div class="col-md-1">
                <div class="form-group">
                    <asp:Label ID="Label2" runat="server" Text="Part No:"></asp:Label>
                </div>
            </div>
            <div class="col-md-3">
                <div class="form-group">
                    <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-1">
                <div class="form-group">
                    <asp:Button ID="Button2" runat="server" Text="Search" OnClick="Button2_Click" CssClass="btn btn-primary jonibtn" />
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GridView1" Width="100%" RowStyle-Wrap="false" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnPreRender="GridView1_PreRender">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="id" />
                        <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Sl" HeaderText="Sl" />
                        <asp:TemplateField HeaderText="Add Photo" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnAddPhoto" CausesValidation="False" class="btn btn-sm btn-light jonibtn" OnClick="btnAddPhoto_Click"> <i class="fa fa-plus" style="font-size:24px;color:green" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="photo_name" HeaderText="Photo" />
                        <asp:TemplateField HeaderText="New Arrival">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnNewArrival" runat="server" CausesValidation="False" Text='<%# Bind("new_arrival") %>' OnClick="btnNewArrival_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Featured">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnFeatured" runat="server" CausesValidation="False" Text='<%# Bind("featured") %>' OnClick="btnFeatured_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Best Selling">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnBestSelling" runat="server" CausesValidation="False" Text='<%# Bind("best_selling") %>' OnClick="btnBestSelling_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="category" HeaderText="Category" />
                        <asp:BoundField DataField="part_no" HeaderText="Part No" />
                        <asp:BoundField DataField="alter_part_no" HeaderText="Alter Part No" />
                        <asp:BoundField DataField="part_name" HeaderText="Part Name" />
                        <asp:BoundField DataField="brand" HeaderText="Brand" />
                        <asp:BoundField DataField="unit" HeaderText="Unit" />
                        <asp:BoundField DataField="rack_level" HeaderText="Rack Level" />
                        <asp:BoundField DataField="green_limit" HeaderText="Green Limit" />
                        <asp:BoundField DataField="yellow_limit" HeaderText="Yellow Limit" />
                        <asp:BoundField DataField="red_limit" HeaderText="Red Limit" />
                        <asp:TemplateField HeaderText="Supp. Vehicles" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnSupportingVehicle" CausesValidation="False" class="btn btn-sm btn-light jonibtn" OnClick="btnSupportingVehicle_Click"> <i class="fa fa-list" style="font-size:16px;color:red" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="a2" HeaderText="a2" />
                        <asp:BoundField DataField="a3" HeaderText="a3" />
                        <asp:BoundField DataField="a4" HeaderText="a4" />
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
    <!-- Modal Sale History -->
    <div id="SupportVehicleModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="SupportVehicleModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="SupportVehicleModalLabel">Supporting Vehicle List</h3>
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
    <script>
        $(document).ready(function () {
            var table = $('#<%= GridView1.ClientID %>').DataTable({
                scrollY: '400',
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
