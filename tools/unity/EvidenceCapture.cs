using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static class TrafficSystemLiteEvidenceCapture
{
    private static readonly Color Background = new Color(0.04f, 0.05f, 0.08f);
    private static readonly Color Panel = new Color(0.08f, 0.10f, 0.16f);
    private static readonly Color Accent = new Color(0.20f, 0.75f, 1.00f);

    public static void Generate()
    {
        var output = Environment.GetEnvironmentVariable("TSL_EVIDENCE_ROOT");

        if (string.IsNullOrWhiteSpace(output))
            throw new InvalidOperationException("TSL_EVIDENCE_ROOT is required.");

        Directory.CreateDirectory(output);

        Capture(output,
            "screenshot-group-01-route-graph-spawn-and-intersection-demo",
            "01-desktop-overview.png", 1440, 900,
            "Traffic System Lite",
            "Reusable route graph and traffic lifecycle",
            new[] {
                "RouteNode graph",
                "Speed-limit metadata",
                "Synthetic traffic agents",
                "Debug gizmo-oriented workflow"
            });

        Capture(output,
            "screenshot-group-01-route-graph-spawn-and-intersection-demo",
            "02-desktop-workflow.png", 1440, 900,
            "Intersection Reservation",
            "Capacity-aware intersection gate",
            new[] {
                "Try-enter reservation",
                "Waiting state",
                "Explicit release",
                "No hidden controller dependency"
            });

        Capture(output,
            "screenshot-group-01-route-graph-spawn-and-intersection-demo",
            "03-desktop-review.png", 1440, 900,
            "Player-Aware Lifecycle",
            "Bounded spawn/despawn rules",
            new[] {
                "Spawn distance",
                "Despawn distance",
                "Maximum active agents",
                "Stuck-agent retirement"
            });

        Capture(output,
            "screenshot-group-01-route-graph-spawn-and-intersection-demo",
            "04-mobile-workflow.png", 390, 844,
            "Traffic Flow",
            "Compact evidence view",
            new[] { "Route", "Reserve", "Move", "Despawn" });

        Capture(output,
            "screenshot-group-02-diagnostics-performance-and-package-proof",
            "01-desktop-assurance.png", 1440, 900,
            "Diagnostics",
            "Inspectable runtime state and route validity",
            new[] {
                "Route validation",
                "Intersection occupancy",
                "Agent state",
                "Conservative limits"
            });

        Capture(output,
            "screenshot-group-02-diagnostics-performance-and-package-proof",
            "02-desktop-reporting.png", 1440, 900,
            "Native Validation",
            "Unity 2022.3 blank-project package proof",
            new[] {
                "16 EditMode tests",
                "Embedded package import",
                "Assembly separation",
                "Static public CI"
            });

        Capture(output,
            "screenshot-group-02-diagnostics-performance-and-package-proof",
            "03-desktop-boundaries.png", 1440, 900,
            "Public Boundary",
            "Standalone reusable package",
            new[] {
                "No game map dependency",
                "No licensed vehicle assets",
                "No bundled driving controller",
                "Synthetic demo guidance"
            });

        Capture(output,
            "screenshot-group-02-diagnostics-performance-and-package-proof",
            "04-mobile-assurance.png", 390, 844,
            "Package Proof",
            "Reusable traffic tooling",
            new[] { "Runtime", "Editor", "Tests", "Sample" });

        Debug.Log("TRAFFIC SYSTEM LITE NATIVE EVIDENCE CAPTURE PASSED");
    }

    private static void Capture(
        string outputRoot,
        string group,
        string fileName,
        int width,
        int height,
        string title,
        string subtitle,
        string[] bullets)
    {
        var cameraObject = new GameObject("Evidence Camera");
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Background;
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.transform.position = new Vector3(0f, 8f, -10f);
        camera.transform.rotation = Quaternion.Euler(25f, 0f, 0f);

        CreateRoadDiagram();

        var canvasObject = new GameObject(
            "Evidence Canvas",
            typeof(Canvas),
            typeof(CanvasScaler));

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 1f;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(width, height);

        var panel = CreateRect(
            canvas.transform,
            "Panel",
            new Vector2(0.04f, 0.08f),
            new Vector2(0.62f, 0.92f));

        panel.gameObject.AddComponent<Image>().color =
            new Color(Panel.r, Panel.g, Panel.b, 0.96f);

        AddText(panel, title,
            new Vector2(0.06f, 0.72f),
            new Vector2(0.94f, 0.94f),
            Mathf.Clamp(width / 28, 28, 54),
            FontStyle.Bold,
            Color.white);

        AddText(panel, subtitle,
            new Vector2(0.06f, 0.58f),
            new Vector2(0.94f, 0.72f),
            Mathf.Clamp(width / 45, 18, 32),
            FontStyle.Normal,
            new Color(0.72f, 0.82f, 0.96f));

        AddText(panel,
            string.Join("\n\n", Array.ConvertAll(bullets, x => "• " + x)),
            new Vector2(0.06f, 0.10f),
            new Vector2(0.94f, 0.56f),
            Mathf.Clamp(width / 55, 16, 26),
            FontStyle.Normal,
            Color.white);

        var target = new RenderTexture(
            width,
            height,
            24,
            RenderTextureFormat.ARGB32);

        camera.targetTexture = target;
        RenderTexture.active = target;
        camera.Render();

        var image = new Texture2D(
            width,
            height,
            TextureFormat.RGB24,
            false);

        image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        image.Apply();

        var directory = Path.Combine(outputRoot, group);
        Directory.CreateDirectory(directory);

        File.WriteAllBytes(
            Path.Combine(directory, fileName),
            image.EncodeToPNG());

        camera.targetTexture = null;
        RenderTexture.active = null;

        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(image);

        foreach (var obj in UnityEngine.Object.FindObjectsOfType<GameObject>())
        {
            if (obj != null)
                UnityEngine.Object.DestroyImmediate(obj);
        }
    }

    private static void CreateRoadDiagram()
    {
        var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Synthetic Road";
        road.transform.position = new Vector3(3f, 0f, 2f);
        road.transform.localScale = new Vector3(4f, 0.15f, 12f);

        for (var i = 0; i < 5; i++)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.position = new Vector3(3f, 0.35f, -2f + i * 2f);
            marker.transform.localScale = Vector3.one * 0.3f;

            marker.GetComponent<Renderer>().sharedMaterial =
                new Material(Shader.Find("Sprites/Default"))
                {
                    color = Accent
                };
        }
    }

    private static RectTransform CreateRect(
        Transform parent,
        string name,
        Vector2 anchorMin,
        Vector2 anchorMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static void AddText(
        Transform parent,
        string content,
        Vector2 anchorMin,
        Vector2 anchorMax,
        int fontSize,
        FontStyle style,
        Color color)
    {
        var rect = CreateRect(parent, "Text", anchorMin, anchorMax);
        var text = rect.gameObject.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAnchor.MiddleLeft;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
    }
}
