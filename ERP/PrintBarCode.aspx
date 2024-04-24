<%@ Page Title="Print Bar Code" Language="C#" MasterPageFile="~/BarCodeMaster.Master" AutoEventWireup="true" CodeBehind="PrintBarCode.aspx.cs" Inherits="ERP.PrintBarCode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:DataList ID="DataList1" runat="server" BorderStyle="None" CellPadding="0" OnItemDataBound="DataList1_ItemDataBound"
        RepeatColumns="2" EnableTheming="False"
        Font-Names="Calibri" Font-Size="small" RepeatDirection="Horizontal"
        BorderWidth="0px">
        <ItemStyle BorderStyle="None" HorizontalAlign="Center"
            VerticalAlign="Middle" Width="4.5cm" />
        <ItemTemplate>
            <asp:Literal ID="Literal2" runat="server"></asp:Literal>
            <tr>
                <td align="center" valign="top">&nbsp;
                </td>
            </tr>
            <tr>
                <td align="center" valign="top">
                    <div align="center"
                        style="padding: 0px; border-style: solid; border-width: 0px;">
                        <div class="demo" style="border: 0px solid #000000; font-size: 15px; font-weight: bold; height: 22px; overflow: hidden;">
                            <asp:Literal ID="Literal3" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div align="center" style="height: 33px; overflow: hidden; display: none;">
                        <asp:Image ID="Image3" runat="server" />
                    </div>
                </td>
            </tr>
            <tr>
                <td align="center" valign="bottom">
                    <asp:Label ID="Label1" runat="server" Text="INV-" Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("p_inv_no") %>' Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" valign="top">
                    <asp:Label ID="Label17" runat="server" Text="Part-" Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                    <asp:Label ID="Label12" runat="server" Text='<%# Eval("part_no") %>' Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" valign="top">
                    <asp:Label ID="Label19" runat="server" Text="Rack-" Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                    <asp:Label ID="Label14" runat="server" Text='<%# Eval("rack_level") %>' Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" valign="top">
                    <asp:Label ID="Label3" runat="server" Text="PP" Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("cost_price") %>' Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                    <br />
                    <asp:Label ID="Label18" runat="server" Text="SP" Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                    <asp:Label ID="Label13" runat="server" Text='<%# Eval("mrp") %>' Font-Size="small" Font-Bold="true" Font-Names="arial"></asp:Label>
                </td>
            </tr>
            </tr>
                  <tr>
                      <td align="center" valign="top">
                          <asp:Label ID="Label5" runat="server" Text="SNM Auto Service" Font-Bold="True" Font-Size="small" Font-Names="arial"></asp:Label>
                      </td>
                  </tr>
            <asp:Literal ID="Literal4" runat="server"></asp:Literal>
        </ItemTemplate>
    </asp:DataList>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <asp:TextBox ID="TextBox1" runat="server" Visible="False"></asp:TextBox>
    <asp:TextBox ID="TextBox2" runat="server" Visible="False"></asp:TextBox>
    <asp:Literal ID="Literal1" runat="server" Visible="False"></asp:Literal>
</asp:Content>
