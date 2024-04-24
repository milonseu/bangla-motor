<%@ Page Title="Edit Transfer Stock" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="TransferStockEdit.aspx.cs" Inherits="ERP.TransferStockEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="card">
            <div class="card-header">
                <div class="row">
                    <div class="col-md-6">
                        Edit Transfer Stock
                    </div>
                    <div class="col-md-6 text-right">
                        <asp:Label ID="Label28" runat="server" ForeColor="Red" Font-Size="20px"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Challan Date:" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="dtpicker form-control form-control-sm" data-inputmask-alias="datetime" data-inputmask-inputformat="dd/mm/yyyy" data-mask="data-mask"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Folio No :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="From Branch :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-sm select" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="To Branch :" CssClass="required"></asp:Label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-sm select"></asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Product Code :"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm" OnTextChanged="TextBox3_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Availability :"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Quantity :"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2" style="padding-top: 23px">
                        <div class="form-group">
                            <asp:Button ID="Button3" runat="server" Text="Add" CssClass="form-control btn btn-primary btn1" OnClick="Button3_Click" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-8">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" ShowFooter="true" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" FooterStyle-BackColor="#ccffcc" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnPreRender="GridView1_PreRender">
                            <Columns>
                                <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnDelete" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete?');" class="btn btn-sm btn-danger jonibtn" OnClick="btnDelete_Click"> <i class="fa fa-trash-o" aria-hidden="true"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="sl" HeaderText="Sl" />
                                <asp:BoundField DataField="prodcut_info" HeaderText="Product Info" />
                                <asp:BoundField DataField="quantity" HeaderText="Qty" ItemStyle-CssClass="text-center" />
                                <asp:BoundField DataField="product_id" HeaderText="product_id" />
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <RowStyle CssClass="cursor-pointer" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-2 text-right">
                        <div class="form-group">
                            <asp:Label ID="Label27" runat="server" Text="Remarks:"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="form-group">
                            <asp:Button ID="Button5" runat="server" CssClass="btn btn-primary" Text="Edit Transfer" OnClick="Button5_Click" OnClientClick="if (!abort()) {return false;};" UseSubmitBehavior="false" />
                        </div>
                    </div>
                    <div class="col-md-4"></div>
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <script>
        var fromBranch = document.getElementById("ContentPlaceHolder1_DropDownList1");
        var toBranch = document.getElementById("ContentPlaceHolder1_DropDownList2");

        var challanDate = document.getElementById("ContentPlaceHolder1_TextBox1");
        var folioNo = document.getElementById("ContentPlaceHolder1_TextBox2");

        function abort() {
            var check = 0;
            if (fromBranch.value == "") {
                alert('Select From Branch...');
                check = 1;
            }
            else if (toBranch.value == "") {
                alert('Select To Branch...');
                check = 1;
            }
            else if (challanDate.value == "") {
                alert('Enter Challan Date...');
                check = 1;
            }
            else if (folioNo.value == "") {
                alert('Enter Folio No....');
                check = 1;
            }
            else {
                check = 0;
            }
            if (check == 1) {
                return false;
            }
            else {
                if (confirm('<asp:Literal runat="server" Text="Do you want to save that transfer?" />')) {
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
            $('#ContentPlaceHolder1_TextBox5').keyup(function () {
                var pcs = document.getElementById('<%=TextBox5.ClientID %>').value;
                var pcs_color = document.getElementById('<%=TextBox5.ClientID %>');
                //console.log(parseInt(pcs));
                if (parseInt(pcs) > 0) {
                    document.getElementById('<%=TextBox5.ClientID %>').value = parseInt(pcs);
                    var availability = document.getElementById('<%=TextBox4.ClientID %>').value;
                    if (parseInt(pcs) > parseInt(availability) || parseInt(pcs) < 1 || availability == "") {
                        pcs_color.style.color = "White";
                        pcs_color.style.backgroundColor = "Red";
                        $("#<%=Button3.ClientID %>").hide();
                    }
                    else {
                        pcs_color.style.backgroundColor = "White";
                        pcs_color.style.color = "Black";
                        $("#<%=Button3.ClientID %>").show();
                    }
                }
                else {
                    pcs_color.style.color = "White";
                    pcs_color.style.backgroundColor = "Red";
                    $("#<%=Button3.ClientID %>").hide();
                }
            });

            var table = $('#<%= GridView1.ClientID %>').DataTable({
                scrollY: 200,
                scrollX: true,
                //scrollCollapse: true,
                paging: false,
                dom: 'lrtip',
                bInfo: false,
                responsive: true
            });
            $('#ContentPlaceHolder1_TextBox1').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' });
        });
    </script>
</asp:Content>
