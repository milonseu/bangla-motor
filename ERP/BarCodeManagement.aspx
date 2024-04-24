<%@ Page Title="Bar Code Print" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="BarCodeManagement.aspx.cs" Inherits="ERP.BarCodeManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header" style="background-color: #d9d9d9">
                <div class="row">
                    <div class="col-md-6">
                        Invoice Wise Bar Code Print
                    </div>
                    <div class="col-md-6 text-right">
                        <asp:Label ID="Label28" runat="server" ForeColor="Red" Font-Size="20px"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-12">
                        <asp:GridView ID="GridView1" Width="100%" AutoGenerateColumns="false" runat="server" SelectedRowStyle-BackColor="#a2a2a2" SelectedRowStyle-ForeColor="White" HeaderStyle-CssClass="" HeaderStyle-ForeColor="" CssClass="table table-bordered"  OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="id" />
                                <asp:BoundField DataField="sl" HeaderText="Sl" />
                                <asp:BoundField DataField="part_no" HeaderText="Product Code" />
                                <asp:BoundField DataField="part_name" HeaderText="Product Name" />
                                <asp:BoundField DataField="quantity" HeaderText="Quantity" ItemStyle-CssClass="text-center" />
                                <asp:BoundField DataField="cost_price" HeaderText="Cost Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="sailing_price" HeaderText="Retail Price" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:BoundField DataField="mrp" HeaderText="MRP" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnPrint" CausesValidation="False" CommandName="Select" class="form-control btn btn-sm btn-primary btn1"> Print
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
    <asp:Button ID="Button1" runat="server" Text="Button" />
</asp:Content>
