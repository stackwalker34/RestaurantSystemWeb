using System.Web.Optimization;

public class BundleConfig
{
    public static void RegisterBundles(BundleCollection bundles)
    {
        // ── CSS Bundle ────────────────────────────────
        bundles.Add(new StyleBundle("~/Content/css").Include(
            "~/Content/bootstrap.min.css",
            "~/Content/font-awesome.min.css",
            "~/Content/Site.css"
        ));

        // ── JS Bundle ─────────────────────────────────
        bundles.Add(new ScriptBundle("~/bundles/js").Include(
            "~/Scripts/jquery-3.7.1.min.js",
            "~/Scripts/bootstrap.bundle.min.js"
        ));

        // Optimizasyonu aç
        BundleTable.EnableOptimizations = true;
    }
}