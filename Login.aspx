<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WEB_Proje.Login" %>

<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Giriş Yap - Web Stok Takip</title>
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { 
            background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%); 
            display: flex; 
            align-items: center; 
            justify-content: center;
            height: 100vh; 
            margin: 0;
            color: #fff;
            font-family: 'Segoe UI', system-ui, -apple-system, sans-serif;
        }
        .form-signin { 
            width: 100%; 
            max-width: 420px; 
            padding: 30px; 
            background: #1e293b; 
            border-radius: 16px; 
            box-shadow: 0 15px 35px rgba(0,0,0,0.4);
            border: 1px solid #334155;
        }
        .form-signin .form-control { 
            position: relative; 
            box-sizing: border-box; 
            height: auto; 
            padding: 12px; 
            font-size: 16px; 
            margin-bottom: 15px; 
            background: #0f172a;
            border: 1px solid #334155;
            color: #e2e8f0;
            border-radius: 8px;
        }
        .form-signin .form-control:focus {
            border-color: #4f46e5;
            box-shadow: 0 0 0 3px rgba(79,70,229,.25);
            outline: none;
        }
        .form-signin .form-control::placeholder {
            color: #64748b;
        }
        .btn-login {
            background: linear-gradient(135deg, #4f46e5 0%, #7c3aed 100%);
            border: none;
            border-radius: 8px;
            font-weight: 600;
            padding: 12px;
            letter-spacing: 0.5px;
            color: #fff;
        }
        .btn-login:hover {
            background: linear-gradient(135deg, #4338ca 0%, #6d28d9 100%);
            box-shadow: 0 4px 15px rgba(79,70,229,0.4);
            color: #fff;
        }
        .login-logo {
            font-size: 2.5rem;
            margin-bottom: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="form-signin">
        <div class="text-center mb-4">
            <div class="login-logo">📦</div>
            <h1 class="h3 mb-2 font-weight-normal">Giriş Yap</h1>
            <p style="color: #94a3b8; font-size: 0.9rem;">Mağaza Stok Takip Sistemine Hoş Geldiniz</p>
        </div>
        
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block text-center" style="font-size: 0.85rem; padding: 10px;" Visible="false"></asp:Label>

        <div class="mb-3">
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Kullanıcı Adı" required="required" autofocus="autofocus"></asp:TextBox>
        </div>
        <div class="mb-4">
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Şifre" required="required"></asp:TextBox>
        </div>

        <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-login w-100" Text="Sisteme Giriş" OnClick="btnLogin_Click" />
        
        <div class="mt-4 text-center" style="font-size: 0.75rem; color: #64748b;">
            Test Kullanıcıları: <br/>
            admin / satisci / stokcu / izleyici <br/>
            Şifre: 123456
        </div>
    </form>
</body>
</html>
