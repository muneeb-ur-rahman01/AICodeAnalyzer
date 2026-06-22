namespace AICodeAnalyzer.Helpers
{
    public static class HtmlGenerator
    {
        public static string GenerateReportHtml(string title, string content)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <title>{title}</title>
    <style>
        body {{
            font-family: Arial;
            margin: 20px;
        }}
        .header {{
            background: #222;
            color: white;
            padding: 10px;
        }}
        .content {{
            margin-top: 20px;
        }}
    </style>
</head>
<body>
    <div class='header'>
        <h2>{title}</h2>
    </div>

    <div class='content'>
        <pre>{content}</pre>
    </div>
</body>
</html>";
        }
    }
}