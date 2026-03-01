using System;
using AppKit;
using WebKit;

namespace WebKit
{
    public class WebKitDelegate : WKNavigationDelegate
    {
        public string CurrentUrl { get; private set; } = "";
        public Action DidFinishCallback { get; set; }

        public WebKitDelegate()
        {
        }

        public override void DidFinishNavigation(WKWebView webView, WKNavigation navigation)
        {
            CurrentUrl = webView.Url?.ToString() ?? "";

            DidFinishCallback?.Invoke();
        }
    }
}
