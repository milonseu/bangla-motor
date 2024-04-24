<%@ Page Title="Add Import Vehicles" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AddImportVehicles.aspx.cs" Inherits="ERP.AddImportVehicles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Add Import Vehicles</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Category:" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label14" runat="server" Text="Product Code:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Product Name:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label18" runat="server" Text="Rack Level :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Unit :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Maker :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Model :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Year :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label8" runat="server" Text="Engine No:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm" Style="text-transform: uppercase"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label9" runat="server" Text="Chesis No:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm" Style="text-transform: uppercase"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <div class="form-group">
                            <asp:Label ID="Label17" runat="server" Text="Short Description :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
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
                        <asp:Label ID="Label6" runat="server" Text="Product Code: "></asp:Label>
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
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
                                <asp:BoundField DataField="part_no" HeaderText="Product Code" />
                                <asp:BoundField DataField="part_name" HeaderText="Product Name" />
                                <asp:BoundField DataField="rack_level" HeaderText="Rack Level" />
                                <asp:BoundField DataField="unit" HeaderText="Unit" />
                                <asp:BoundField DataField="maker" HeaderText="Maker" />
                                <asp:BoundField DataField="model" HeaderText="Model" />
                                <asp:BoundField DataField="myear" HeaderText="Year" />
                                <asp:BoundField DataField="eng_no" HeaderText="Eng. No." />
                                <asp:BoundField DataField="chesis_no" HeaderText="Chesis No." />
                                <asp:BoundField DataField="short_description" HeaderText="Short Description" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <script type="text/javascript">
        $(function () {
            GroupDropdownlist('ContentPlaceHolder1_DropDownList1');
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
                document.getElementById('<%=TextBox5.ClientID %>').value == "" || document.getElementById('<%=DropDownList5.ClientID %>').value == "" || 
                document.getElementById('<%=DropDownList2.ClientID %>').value == "" || document.getElementById('<%=DropDownList3.ClientID %>').value == "" ||
                document.getElementById('<%=DropDownList4.ClientID %>').value == "" || document.getElementById('<%=DropDownList1.ClientID %>').value == "") {
                alert("Please fill the required field...");
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
