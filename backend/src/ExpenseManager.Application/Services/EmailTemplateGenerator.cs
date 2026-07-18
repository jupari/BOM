namespace ExpenseManager.Application.Services;

public static class EmailTemplateGenerator
{
    public static string ApprovedReportTemplate(string employeeName, string reportTitle, string totalAmount, string? comment = null)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f5f5f5; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; border-bottom: 2px solid #4CAF50; padding-bottom: 15px; }}
        .status {{ color: #4CAF50; font-size: 24px; font-weight: bold; }}
        .content {{ padding: 20px 0; }}
        .field {{ margin: 10px 0; }}
        .label {{ font-weight: bold; color: #333; }}
        .value {{ color: #666; }}
        .comment {{ background-color: #f9f9f9; padding: 15px; border-left: 4px solid #4CAF50; margin: 15px 0; }}
        .footer {{ text-align: center; padding-top: 20px; border-top: 1px solid #ddd; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='status'>✓ Gasto Aprobado</div>
        </div>
        <div class='content'>
            <p>Hola {employeeName},</p>
            <p>Tu reporte de gastos ha sido <strong>aprobado</strong>.</p>
            <div class='field'>
                <div class='label'>Reporte:</div>
                <div class='value'>{reportTitle}</div>
            </div>
            <div class='field'>
                <div class='label'>Monto Total:</div>
                <div class='value'>${totalAmount}</div>
            </div>
            {(string.IsNullOrEmpty(comment) ? "" : $@"
            <div class='comment'>
                <div class='label'>Comentario del Aprobador:</div>
                <div class='value'>{comment}</div>
            </div>")}
            <p>Tu reporte será procesado pronto.</p>
        </div>
        <div class='footer'>
            <p>Sistema de Legalización de Gastos</p>
        </div>
    </div>
</body>
</html>";
    }

    public static string InviteUserTemplate(string userName, string companyName, string email, string tempPassword)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f5f5f5; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; border-bottom: 2px solid #007BFF; padding-bottom: 15px; }}
        .status {{ color: #007BFF; font-size: 24px; font-weight: bold; }}
        .content {{ padding: 20px 0; }}
        .credentials {{ background-color: #f9f9f9; padding: 15px; border-left: 4px solid #007BFF; margin: 15px 0; }}
        .label {{ font-weight: bold; color: #333; }}
        .value {{ color: #666; font-family: monospace; font-size: 15px; }}
        .footer {{ text-align: center; padding-top: 20px; border-top: 1px solid #ddd; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='status'>Has sido invitado a {companyName}</div>
        </div>
        <div class='content'>
            <p>Hola {userName},</p>
            <p>Se ha creado una cuenta para ti en ExpenseManager. Usa estas credenciales para iniciar sesión:</p>
            <div class='credentials'>
                <div class='label'>Email:</div>
                <div class='value'>{email}</div>
                <div class='label' style='margin-top: 10px;'>Contraseña temporal:</div>
                <div class='value'>{tempPassword}</div>
            </div>
            <p>Guarda esta contraseña en un lugar seguro.</p>
        </div>
        <div class='footer'>
            <p>Sistema de Legalización de Gastos</p>
        </div>
    </div>
</body>
</html>";
    }

    public static string TwoFactorCodeTemplate(string userName, string code, int expirationMinutes)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f5f5f5; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; border-bottom: 2px solid #007BFF; padding-bottom: 15px; }}
        .status {{ color: #007BFF; font-size: 22px; font-weight: bold; }}
        .content {{ padding: 20px 0; text-align: center; }}
        .code {{ background-color: #f9f9f9; padding: 20px; border-left: 4px solid #007BFF; margin: 15px 0; font-size: 32px; font-weight: bold; letter-spacing: 8px; color: #333; }}
        .footer {{ text-align: center; padding-top: 20px; border-top: 1px solid #ddd; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='status'>Código de verificación</div>
        </div>
        <div class='content'>
            <p>Hola {userName},</p>
            <p>Estás iniciando sesión desde un dispositivo nuevo. Usa este código para continuar:</p>
            <div class='code'>{code}</div>
            <p>Este código expira en {expirationMinutes} minutos. Si no fuiste tú, ignora este mensaje.</p>
        </div>
        <div class='footer'>
            <p>Sistema de Legalización de Gastos</p>
        </div>
    </div>
</body>
</html>";
    }

    public static string PasswordChangedTemplate(string userName)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f5f5f5; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; border-bottom: 2px solid #4CAF50; padding-bottom: 15px; }}
        .status {{ color: #4CAF50; font-size: 22px; font-weight: bold; }}
        .content {{ padding: 20px 0; }}
        .footer {{ text-align: center; padding-top: 20px; border-top: 1px solid #ddd; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='status'>Contraseña actualizada</div>
        </div>
        <div class='content'>
            <p>Hola {userName},</p>
            <p>Tu contraseña fue cambiada exitosamente. Si no fuiste tú, contacta a tu administrador de inmediato.</p>
        </div>
        <div class='footer'>
            <p>Sistema de Legalización de Gastos</p>
        </div>
    </div>
</body>
</html>";
    }

    public static string PasswordResetByAdminTemplate(string userName, string tempPassword)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f5f5f5; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; border-bottom: 2px solid #007BFF; padding-bottom: 15px; }}
        .status {{ color: #007BFF; font-size: 22px; font-weight: bold; }}
        .content {{ padding: 20px 0; }}
        .credentials {{ background-color: #f9f9f9; padding: 15px; border-left: 4px solid #007BFF; margin: 15px 0; }}
        .label {{ font-weight: bold; color: #333; }}
        .value {{ color: #666; font-family: monospace; font-size: 15px; }}
        .footer {{ text-align: center; padding-top: 20px; border-top: 1px solid #ddd; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='status'>Tu contraseña fue restablecida</div>
        </div>
        <div class='content'>
            <p>Hola {userName},</p>
            <p>Un administrador restableció tu contraseña. Usa esta contraseña temporal para iniciar sesión y cámbiala de inmediato:</p>
            <div class='credentials'>
                <div class='label'>Contraseña temporal:</div>
                <div class='value'>{tempPassword}</div>
            </div>
        </div>
        <div class='footer'>
            <p>Sistema de Legalización de Gastos</p>
        </div>
    </div>
</body>
</html>";
    }

    public static string RejectedReportTemplate(string employeeName, string reportTitle, string totalAmount, string comment)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f5f5f5; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; border-bottom: 2px solid #FF6B6B; padding-bottom: 15px; }}
        .status {{ color: #FF6B6B; font-size: 24px; font-weight: bold; }}
        .content {{ padding: 20px 0; }}
        .field {{ margin: 10px 0; }}
        .label {{ font-weight: bold; color: #333; }}
        .value {{ color: #666; }}
        .comment {{ background-color: #fff3cd; padding: 15px; border-left: 4px solid #FF6B6B; margin: 15px 0; }}
        .action {{ text-align: center; margin: 20px 0; }}
        .button {{ background-color: #007BFF; color: white; padding: 10px 20px; text-decoration: none; border-radius: 4px; display: inline-block; }}
        .footer {{ text-align: center; padding-top: 20px; border-top: 1px solid #ddd; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='status'>✗ Gasto Rechazado</div>
        </div>
        <div class='content'>
            <p>Hola {employeeName},</p>
            <p>Tu reporte de gastos ha sido <strong>rechazado</strong>. Por favor revisa los comentarios y reenvía.</p>
            <div class='field'>
                <div class='label'>Reporte:</div>
                <div class='value'>{reportTitle}</div>
            </div>
            <div class='field'>
                <div class='label'>Monto Total:</div>
                <div class='value'>${totalAmount}</div>
            </div>
            <div class='comment'>
                <div class='label'>Motivo del Rechazo:</div>
                <div class='value'>{comment}</div>
            </div>
            <p>Por favor corrije los problemas indicados y vuelve a enviar el reporte.</p>
        </div>
        <div class='footer'>
            <p>Sistema de Legalización de Gastos</p>
        </div>
    </div>
</body>
</html>";
    }
}
