<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ERP.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no"/>
    <meta name="description" content=""/>
    <meta name="author" content=""/>
    <link href="favicon.ico" rel="shortcut icon" type="image/x-icon" />
    <title>Login</title>
    <%--CSS File--%>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <style>
        html,
        body {
            height: 100%;
        }

        body {
            display: -ms-flexbox;
            display: -webkit-box;
            display: flex;
            -ms-flex-align: center;
            -ms-flex-pack: center;
            -webkit-box-align: center;
            align-items: center;
            -webkit-box-pack: center;
            justify-content: center;
            padding-top: 40px;
            padding-bottom: 40px;
            background-color: #f5f5f5;
        }

        .form-signin {
            width: 100%;
            max-width: 450px;
            padding: 15px;
            margin: 0 auto;
            background-color: #e3e3f3;
        }

            .form-signin .checkbox {
                font-weight: 400;
            }

            .form-signin .form-control {
                position: relative;
                box-sizing: border-box;
                height: auto;
                padding: 10px;
                font-size: 16px;
            }

                .form-signin .form-control:focus {
                    z-index: 2;
                }

            .form-signin input[type="text"] {
                margin-bottom: 10px;
                border-bottom-right-radius: 0;
                border-bottom-left-radius: 0;
            }

            .form-signin input[type="password"] {
                margin-bottom: 10px;
                border-top-left-radius: 0;
                border-top-right-radius: 0;
            }
    </style>
</head>
<body class="text-center" style="background-image: url('/Images/vc-login-background-5c.png');">
    <form class="form-signin" runat="server">
        <h1 class="h3 mb-3 font-weight-normal">Please sign in</h1>
        <label for="inputEmail" class="sr-only">Employee ID</label>
        <asp:TextBox ID="TextBox1" runat="server" class="form-control" placeholder="User ID" required="required" autofocus="autofocus"></asp:TextBox>
        <label for="inputPassword" class="sr-only">Password</label>
        <asp:TextBox ID="TextBox2" TextMode="Password" runat="server" class="form-control" placeholder="Password" required="required"></asp:TextBox>
        <div class="checkbox mb-3">
            <label>
                <input type="checkbox" value="remember-me" />
                Remember me
            </label>
        </div>
        <asp:Button ID="Button1" runat="server" Text="Sign in" class="btn btn-lg btn-primary btn-block" OnClick="Button1_Click" />
        <p class="mt-5 mb-3 text-muted">&copy; <a href="https://synergyinterface.com/">Synergy Interface Ltd.</a> 2021</p>
    </form>
    <asp:Button ID="Button2" runat="server" Text="Button" />
</body>
</html>


