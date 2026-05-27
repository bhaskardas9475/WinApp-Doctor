using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Web.WebView2.Core;
using System.Linq;
using System.Net;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.prescriptions
{
    public sealed partial class PrescriptionPrintPage : Page
    {
        private readonly PrescriptionRepository _repository = new();
        private long _prescriptionId;
        private string? _pendingHtml;

        public PrescriptionPrintPage()
        {
            InitializeComponent();
            PreviewWebView.CoreWebView2Initialized += PreviewWebView_CoreWebView2Initialized;
            Loaded += PrescriptionPrintPage_Loaded;
        }

        private void PrescriptionPrintPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (PreviewWebView.CoreWebView2 is null)
            {
                _ = PreviewWebView.EnsureCoreWebView2Async();
            }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is long prescriptionId && prescriptionId > 0)
            {
                _prescriptionId = prescriptionId;
                LoadPreview();
            }
        }

        private void LoadPreview()
        {
            var details = _repository.GetPrescriptionDetails(_prescriptionId);
            if (details is null)
            {
                NavigateWhenReady("<html><body><h3>Prescription not found.</h3></body></html>");
                return;
            }

            NavigateWhenReady(BuildPrintableHtml(details));
        }

        private void NavigateWhenReady(string html)
        {
            if (PreviewWebView.CoreWebView2 is null)
            {
                _pendingHtml = html;
                _ = PreviewWebView.EnsureCoreWebView2Async();
                return;
            }

            PreviewWebView.CoreWebView2?.NavigateToString(html);
        }

        private void PreviewWebView_CoreWebView2Initialized(WebView2 sender, CoreWebView2InitializedEventArgs args)
        {
            if (PreviewWebView.CoreWebView2 is null || string.IsNullOrWhiteSpace(_pendingHtml))
            {
                return;
            }

            PreviewWebView.CoreWebView2?.NavigateToString(_pendingHtml);
            _pendingHtml = null;
        }

        private static string BuildPrintableHtml(PrescriptionDetails details)
        {
            var h = details.Header;
            var medicinesRows = details.Medicines.Count == 0
                ? "<tr><td colspan='3'>No medicines</td></tr>"
                : string.Join("", details.Medicines.Select((m, i) =>
                    $"<tr><td>{i + 1}</td><td>{Encode(m.DisplayNameForPrint)}</td><td>{Encode(m.Comments)}</td></tr>"));

            var testsRows = details.Tests.Count == 0
                ? "<tr><td colspan='3'>No tests</td></tr>"
                : string.Join("", details.Tests.Select((t, i) =>
                    $"<tr><td>{i + 1}</td><td>{Encode(t.DisplayNameForPrint)}</td><td>{Encode(t.Comments)}</td></tr>"));

            return $@"<!doctype html>
<html>
<head>
  <meta charset=""utf-8"" />
  <style>
    @page {{ size: A4; margin: 14mm; }}
    body {{ font-family: Segoe UI, Arial, sans-serif; background:#f3f4f6; margin:0; }}
    .sheet {{ width: 210mm; min-height: 297mm; margin:0 auto; background:white;}}
    h1 {{ margin:0 0 8px 0; font-size:20px; }}
    h2 {{ margin:14px 0 8px 0; font-size:16px; border-bottom:1px solid #e5e7eb; padding-bottom:4px; font-weight: normal }}
    .meta {{ display:grid; grid-template-columns: repeat(6, 1fr); gap:8px; font-size:12px; }}
    .meta div {{ border:1px solid #e5e7eb; padding:6px; border-radius:4px; }}
    .label {{ display:block; font-weight:700; font-size:11px; color:#374151; margin-bottom:2px; }}
    table {{ width:100%; border-collapse:collapse; font-size:12px; }}
    th, td {{ border:1px solid #d1d5db; padding:6px; text-align:left; vertical-align:top; }}
    th {{ background:#f9fafb; }}
    .header-spacing {{height: 200px;}}
  </style>
</head>
<body>
  <div class=""sheet"">
    <div class=""header-spacing""></div>
    <div style=""font-size:12px; margin-bottom:8px;"">Created: {Encode(h.CreatedAtDisplay)}</div>
    <h2>General</h2>
    <div class=""meta"">
      <div><span class=""label"">Patient</span>{Encode(h.PatientDisplay)}</div>
      <div><span class=""label"">BP</span>{Encode(h.BloodPressure)}</div>
      <div><span class=""label"">Pulse</span>{Encode(h.Pulse)}</div>
      <div><span class=""label"">Temperature</span>{Encode(h.Temperature)}</div>
      <div><span class=""label"">Chief Complaints</span>{Encode(h.ChiefComplaints)}</div>
      <div><span class=""label"">Diagnosis</span>{Encode(h.Diagnosis)}</div>
    </div>

    <h2>Medicines (Rx)</h2>
    <table>
      <thead>
        <tr><th style=""width:44px"">#</th><th style=""width:38%"">Medicine</th><th>Comments</th></tr>
      </thead>
      <tbody>{medicinesRows}</tbody>
    </table>

    <h2>Tests</h2>
    <table>
      <thead>
        <tr><th style=""width:44px"">#</th><th style=""width:38%"">Test</th><th>Comments</th></tr>
      </thead>
      <tbody>{testsRows}</tbody>
    </table>
  </div>
</body>
</html>";
        }

        private static string Encode(string value)
        {
            return WebUtility.HtmlEncode(value ?? string.Empty);
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            if (PreviewWebView.CoreWebView2 is null)
            {
                _ = PreviewWebView.EnsureCoreWebView2Async();
                return;
            }

            PreviewWebView.CoreWebView2.ShowPrintUI(CoreWebView2PrintDialogKind.Browser);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
