<%@ Page Title="Add Spare Parts" Language="C#" MasterPageFile="~/MasterPage.Master" EnableEventValidation="false" ValidateRequest="false" AutoEventWireup="true" CodeBehind="AddSpareParts.aspx.cs" Inherits="ERP.AddSpareParts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add Spare Parts</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Category :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label14" runat="server" Text="Part No :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Part Name :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Brand :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label8" runat="server" Text="Unit:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label18" runat="server" Text="Rack Level:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1">
                        <div class="form-group">
                            <asp:Label ID="Label9" runat="server" Text="Green:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm" BackColor="Green" ForeColor="White"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1">
                        <div class="form-group">
                            <asp:Label ID="Label10" runat="server" Text="Yellow:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm" BackColor="Yellow"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-1">
                        <div class="form-group">
                            <asp:Label ID="Label11" runat="server" Text="Red:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm" BackColor="Red" ForeColor="White"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label16" runat="server" Text="Alter Part No :"></asp:Label>
                            <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:CheckBox ID="CheckBox1" runat="server" Text="Exclude" OnCheckedChanged="CheckBox1_CheckedChanged" AutoPostBack="true" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label17" runat="server" Text="Short Description:"></asp:Label>
                            <asp:TextBox ID="TextBox7" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-9">
                        <div class="card">
                            <div class="card-header" style="background-color: #d9d9d9">
                                Supporting Vehicles
                            </div>
                            <div class="card-body">
                                <div class="row mb-1">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="Label1" runat="server" Text="Maker:" CssClass="required"></asp:Label>
                                            <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="Label4" runat="server" Text="Model:" CssClass="required"></asp:Label>
                                            <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="Label5" runat="server" Text="Year:" CssClass="required"></asp:Label>
                                            <asp:DropDownList ID="DropDownList6" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="Label12" runat="server" Text="Chesis No:"></asp:Label>
                                            <asp:TextBox ID="TextBox9" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="Label15" runat="server" Text="Engine No:"></asp:Label>
                                            <asp:TextBox ID="TextBox10" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-2" style="padding-top: 23px">
                                        <div class="form-group">
                                            <asp:Button ID="Button6" runat="server" Text="Add" CssClass="form-control btn btn-primary btn1" OnClick="Button6_Click" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" FooterStyle-BackColor="#ccffcc" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label13" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="maker" HeaderText="Maker" />
                                                <asp:BoundField DataField="model" HeaderText="Model" />
                                                <asp:BoundField DataField="myear" HeaderText="Year" ItemStyle-CssClass="text-center" />
                                                <asp:BoundField DataField="chesis_no" HeaderText="Chesis No" />
                                                <asp:BoundField DataField="eng_no" HeaderText="Eng. No" />
                                                <asp:BoundField DataField="model_id" HeaderText="model_id" />
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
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
                </div>
            </div>
            <div class="card-footer">
                <div class="form-group text-center">
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Submit" OnClientClick="return ValidateFields();" OnClick="Button2_Click" />
                    <asp:HiddenField ID="HiddenField1" runat="server" />
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-primary" Text="Edit" OnClientClick="return ValidateFields();" OnClick="Button3_Click" />
                    <asp:Button ID="Button5" runat="server" CssClass="btn btn-primary" Text="Refresh" OnClick="Button5_Click" />
                </div>
            </div>
        </div>
        <div class="card">
            <div class="card-header" style="background-color: #d9d9d9">
                <div class="row">
                    <div class="col-md-3">
                    </div>
                    <div class="col-md-2 text-right">
                        <asp:Label ID="Label6" runat="server" Text="Part No: "></asp:Label>
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Button ID="Button4" runat="server" Text="Search For Edit" CssClass="form-control btn btn-primary btn1" OnClick="Button4_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView2" Width="100%" RowStyle-Wrap="false" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered" OnRowDataBound="GridView2_RowDataBound" OnSelectedIndexChanged="GridView2_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnEdit" CausesValidation="False" CommandName="Select" class="btn btn-sm btn-info jonibtn"> <i class="fa fa-pencil-square-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="category" HeaderText="Category" />
                                <asp:BoundField DataField="part_no" HeaderText="Part No" />
                                <asp:BoundField DataField="part_name" HeaderText="Part Name" />
                                <asp:BoundField DataField="short_description" HeaderText="Description" />
                                <asp:BoundField DataField="alter_part_no" HeaderText="Alter Part No" />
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
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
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
                        <asp:GridView ID="GridView3" runat="server" CssClass="table table-bordered" Width="100%" ShowHeaderWhenEmpty="true"></asp:GridView>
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
            GroupDropdownlist('ContentPlaceHolder1_DropDownList1');
            //$('#ContentPlaceHolder1_CheckBox1 input:checkbox').click(function () {
            //    alert('test');
            //    if ($('#ContentPlaceHolder1_CheckBox1 input:checkbox').checked) {

            //    }
            //    $('#ContentPlaceHolder1_TextBox4').val("0");
            //});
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
                //console.log($(this).length);
                var test = "";
                for (var i = 0; i < $(this).length; i++) {
                    test = test + $(this)[i]
                }
                //console.log(test);
                var Group = jQuery('<optgroup/>', { label: test }).appendTo(selectControl);
                var grpItems = $(selectControl).find('option[data-group="' + test + '"]');
                $(grpItems).each(function () {
                    var item = $(this);
                    item.appendTo(Group);
                });
            });
        }
    </script>
    <script>
        function ValidateFields() {
            if (document.getElementById('<%=TextBox1.ClientID %>').value == "" || document.getElementById('<%=TextBox2.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox3.ClientID %>').value == "" || document.getElementById('<%=TextBox4.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox5.ClientID %>').value == "" || document.getElementById('<%=TextBox6.ClientID %>').value == "" ||
                document.getElementById('<%=DropDownList2.ClientID %>').value == "" || document.getElementById('<%=DropDownList3.ClientID %>').value == "" ||
                document.getElementById('<%=DropDownList1.ClientID %>').value == "") {
                alert("Please fill the required field...");
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
