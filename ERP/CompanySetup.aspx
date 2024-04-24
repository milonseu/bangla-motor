<%@ Page Title="Company Setup" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="CompanySetup.aspx.cs" Inherits="ERP.CompanySetup" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">  
        function ShowPreview(input) {
            if (input.files && input.files[0]) {
                var ImageDir = new FileReader();
                ImageDir.onload = function (e) {
                    $('.impPrev').attr('src', e.target.result);
                }
                ImageDir.readAsDataURL(input.files[0]);
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">Company Information</div>
            <div class="card-body">
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Name :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Tag Line :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Address :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox3" TextMode="MultiLine" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Contact No :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label5" runat="server" Text="Email :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="VAT Registration No :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="TIN No :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label8" runat="server" Text="Website Link :" CssClass="required"></asp:Label>
                            <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row mb-1">
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label10" runat="server" Text="Note 1 :"></asp:Label>
                            <asp:TextBox ID="TextBox10" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label11" runat="server" Text="Note 2 :"></asp:Label>
                            <asp:TextBox ID="TextBox11" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label12" runat="server" Text="Note 3 :"></asp:Label>
                            <asp:TextBox ID="TextBox12" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label ID="Label13" runat="server" Text="Note 4 :"></asp:Label>
                            <asp:TextBox ID="TextBox13" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="form-group">
                        <asp:Label ID="Label9" runat="server" CssClass="control-label col-md-2" Text="Upload Logo:"></asp:Label>
                        <div class="col-md-3">
                            <asp:FileUpload ID="FileUpload1" runat="server" onchange="ShowPreview(this)" />
                        </div>
                        <div class="col-md-3">
                            <asp:Image ID="impPrev" CssClass="impPrev img-responsive" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="form-group text-center">
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Edit" OnClick="Button2_Click" OnClientClick="return ValidateFields();" />
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-primary" Text="Refresh" OnClick="Button3_Click" />
                </div>
            </div>
        </div>
    </div>
    <asp:Button ID="Button1" runat="server" Text="Button" />
    <asp:TextBox ID="TextBox9" Visible="false" runat="server"></asp:TextBox>
    <script>
        function ValidateFields() {
            if (document.getElementById('<%=TextBox1.ClientID %>').value == "" || document.getElementById('<%=TextBox2.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox3.ClientID %>').value == "" || document.getElementById('<%=TextBox4.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox5.ClientID %>').value == "" || document.getElementById('<%=TextBox6.ClientID %>').value == "" ||
                document.getElementById('<%=TextBox7.ClientID %>').value == "" || document.getElementById('<%=TextBox8.ClientID %>').value == "") {
                alert("Please fill the required field...");
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
