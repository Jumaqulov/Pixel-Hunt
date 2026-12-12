package test.pixelhunt.preview;

import android.app.Activity;
import android.net.Uri;
import android.os.Bundle;
import android.view.View;
import android.webkit.WebChromeClient;
import android.webkit.WebResourceRequest;
import android.webkit.WebResourceResponse;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;

public final class Preview extends Activity {
    private static final Uri LOCAL = Uri.parse("http://127.0.0.1:8592/");

    // Playwright intercepts SDK scripts. Restrict top-level navigation only.
    private static boolean blocked(WebResourceRequest request) {
        Uri url = request.getUrl();
        return request.isForMainFrame() && (!LOCAL.getScheme().equals(url.getScheme())
                || !LOCAL.getEncodedAuthority().equals(url.getEncodedAuthority()));
    }

    @Override
    @SuppressWarnings("deprecation") // Immersive mode also works on the API 28 test image.
    public void onCreate(Bundle saved) {
        super.onCreate(saved);
        WebView.setWebContentsDebuggingEnabled(true);
        WebView view = new WebView(this);
        view.setWebChromeClient(new WebChromeClient());
        view.setWebViewClient(new WebViewClient() {
            @Override public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest request) {
                return blocked(request);
            }

            // shouldOverrideUrlLoading is skipped for POST and app-driven navigation.
            @Override public WebResourceResponse shouldInterceptRequest(WebView view, WebResourceRequest request) {
                return blocked(request)
                        ? new WebResourceResponse("text/plain", "utf-8", 403, "Local QA only", null, null)
                        : null;
            }
        });
        WebSettings settings = view.getSettings();
        settings.setJavaScriptEnabled(true);
        settings.setDomStorageEnabled(true);
        settings.setAllowFileAccess(false);
        settings.setAllowContentAccess(false);
        settings.setUseWideViewPort(true);
        settings.setLoadWithOverviewMode(true);
        setContentView(view);
        getWindow().getDecorView().setSystemUiVisibility(View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY
                | View.SYSTEM_UI_FLAG_HIDE_NAVIGATION | View.SYSTEM_UI_FLAG_FULLSCREEN);

        // Let the runner seed local storage before it navigates to the game.
        view.loadDataWithBaseURL(LOCAL.toString(), "<!doctype html><title>Local test</title>PixelHunt QA",
                "text/html", "utf-8", null);
    }
}
