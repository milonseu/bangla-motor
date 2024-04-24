<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="IDAutomationStreamingLinear.aspx.cs" Inherits="ERP.IDAutomationStreamingLinear" %>

<%@ Register TagPrefix="cc1" Namespace="IDAutomation.LinearServerControl" Assembly="IDAutomation.LinearServerControl" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>ERUDITE</title>
    <meta content="Microsoft Visual Studio 7.0" name="GENERATOR" />
    <meta content="C#" name="CODE_LANGUAGE" />
    <meta content="JavaScript" name="vs_defaultClientScript" />
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
</head>
<body>
    <form method="post" runat="server">
        <cc1:LinearBarcode ID="LinearBarcode1" Style="z-index: 101; left: 0px; position: absolute; top: 0px"
            runat="server" StreamImage="True" Height="100px" Width="152px"></cc1:LinearBarcode>
    </form>
</body>
</html>
