<%@ Page Title="Vendor List" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="VendorList.aspx.cs" Inherits="ERP.VendorList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GridView1" Width="100%" RowStyle-Wrap="false" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnPreRender="GridView1_PreRender">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="id" />
                        <asp:BoundField DataField="Sl" HeaderText="Sl" />
                        <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center" ItemStyle-Width="50px">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnEdit" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                                <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="code" HeaderText="Vendor Code" />
                        <asp:BoundField DataField="name" HeaderText="Name" />
                        <asp:BoundField DataField="address" HeaderText="Address" />
                        <asp:BoundField DataField="cont_no" HeaderText="Cont. No" />
                        <asp:BoundField DataField="cont_person" HeaderText="Cont. Person" />
                        <asp:BoundField DataField="email" HeaderText="Email" />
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
         <%-- Add Vendor Modal Value --%>
        <asp:HiddenField ID="HiddenField1" runat="server" />
        <asp:HiddenField ID="HiddenField2" runat="server" />
        <asp:HiddenField ID="HiddenField3" runat="server" />
        <asp:HiddenField ID="HiddenField4" runat="server" />
        <asp:HiddenField ID="HiddenField5" runat="server" />
        <asp:HiddenField ID="HiddenField6" runat="server" />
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
    <!-- Modal Vendor -->
    <div id="vendorModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="vendorModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modalForm">
                    <div class="modal-header">
                        <h3 id="vendorModalLabel">Update Vendor</h3>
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
    <script>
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
