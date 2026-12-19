using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

static class MainMenuBuilder
{
    const string ScenePath = "Assets/Scenes/MainMenu.unity";
    const string GameScenePath = "Assets/Scenes/Game.unity";
    const string FontFolder = "Assets/TextMesh Pro/Resources/Fonts & Materials/";
    const string GreenButton = "Assets/UI Art/button_green.png";
    const string BlueButton = "Assets/UI Art/button_blue.png";

    static readonly Vector2 Center = new(0.5f, 0.5f);
    static readonly Color Backdrop = new(0.07f, 0.09f, 0.15f);
    static readonly Color Muted = new(0.56f, 0.65f, 0.8f);
    static readonly Color Green = new(0.25f, 0.64f, 0.3f);
    static readonly Color Blue = new(0.17f, 0.21f, 0.31f);
    static readonly Vector2 MenuButtonSize = new(440f, 96f);

    static TMP_FontAsset font;
    static int uiLayer;

    [MenuItem("Tools/Build Main Menu")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog("Main Menu", "MainMenu scene already exists. Rebuild it?", "Rebuild", "Cancel"))
            return;

        Prepare();
        Random.InitState(320);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera();
        CreateEventSystem();
        var canvas = CreateCanvas();

        Stretch(Node("Background", canvas)).gameObject.AddComponent<Image>().color = Backdrop;
        CreateSwarm(canvas);
        CreateTitle(canvas);

        var player = Picture(canvas, "Player", Load("Assets/Sprites/tile_0097.png"), Color.white, new Vector2(0f, 90f), new Vector2(150f, 150f));
        var bob = player.gameObject.AddComponent<MenuPulse>();
        SetFloat(bob, "scaleAmount", 0.06f);
        SetFloat(bob, "floatAmount", 12f);
        SetFloat(bob, "speed", 2.4f);

        var play = MenuButton(canvas, "PlayButton", "PLAY", Load(GreenButton), Green, new Vector2(0f, -90f), MenuButtonSize, 46f);
        var quit = MenuButton(canvas, "QuitButton", "QUIT", Load(BlueButton), Blue, new Vector2(0f, -210f), MenuButtonSize, 46f);

        var bottom = new Vector2(0.5f, 0f);
        Label(canvas, "Credits", "SE 320  \u2022  Group Project", 24f, WithAlpha(Muted, 0.6f), bottom, new Vector2(0f, 40f), new Vector2(800f, 40f));
        var art = Label(canvas, "ArtCredit", "UI: Kenney.nl", 20f, WithAlpha(Muted, 0.4f), Vector2.right, new Vector2(-30f, 30f), new Vector2(300f, 30f));
        art.alignment = TextAlignmentOptions.Right;
        art.rectTransform.pivot = Vector2.right;

        var menu = canvas.gameObject.AddComponent<MainMenu>();
        var links = new SerializedObject(menu);
        links.FindProperty("playButton").objectReferenceValue = play;
        links.FindProperty("quitButton").objectReferenceValue = quit;
        links.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuild();
        Selection.activeGameObject = canvas.gameObject;
        Debug.Log("Main menu built: " + ScenePath);
    }

    [MenuItem("Tools/Add Game Over Screen")]
    static void AddGameOver()
    {
        var hud = Object.FindFirstObjectByType<HUD>(FindObjectsInactive.Include);
        if (hud == null)
        {
            EditorUtility.DisplayDialog("Game Over", "Open the Game scene first.", "OK");
            return;
        }

        Prepare();
        var canvas = (RectTransform)hud.transform;
        var old = canvas.Find("GameOverPanel");
        if (old != null) Object.DestroyImmediate(old.gameObject);

        var panel = Stretch(Node("GameOverPanel", canvas));
        panel.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);
        var group = panel.gameObject.AddComponent<CanvasGroup>();

        var title = Label(panel, "Title", "YOU DIED", 88f, Color.white, Center, new Vector2(0f, 130f), new Vector2(900f, 120f));
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 8f;
        title.enableVertexGradient = true;
        title.colorGradient = new VertexGradient(new Color(1f, 0.4f, 0.4f), new Color(1f, 0.4f, 0.4f), new Color(0.75f, 0.1f, 0.12f), new Color(0.75f, 0.1f, 0.12f));
        Outline(title);

        var wave = Label(panel, "WaveReached", "You reached wave 1", 30f, Muted, Center, new Vector2(0f, 50f), new Vector2(800f, 44f));
        var size = new Vector2(320f, 70f);
        var retry = MenuButton(panel, "RetryButton", "RETRY", Load(GreenButton), Green, new Vector2(0f, -50f), size, 34f);
        var quit = MenuButton(panel, "QuitButton", "QUIT", Load(BlueButton), Blue, new Vector2(0f, -140f), size, 34f);
        panel.gameObject.SetActive(false);

        var screen = canvas.GetComponent<GameOverUI>();
        if (screen == null) screen = canvas.gameObject.AddComponent<GameOverUI>();

        var links = new SerializedObject(screen);
        links.FindProperty("player").objectReferenceValue = Object.FindFirstObjectByType<PlayerHealth>(FindObjectsInactive.Include);
        links.FindProperty("waves").objectReferenceValue = Object.FindFirstObjectByType<WaveManager>(FindObjectsInactive.Include);
        links.FindProperty("panel").objectReferenceValue = group;
        links.FindProperty("waveText").objectReferenceValue = wave;
        links.FindProperty("retryButton").objectReferenceValue = retry;
        links.FindProperty("quitButton").objectReferenceValue = quit;
        links.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);
        EditorSceneManager.SaveScene(hud.gameObject.scene);
        Selection.activeGameObject = panel.gameObject;
        Debug.Log("Game over screen added to " + hud.gameObject.scene.name);
    }

    static void Prepare()
    {
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontFolder + "LiberationSans SDF.asset");
        uiLayer = LayerMask.NameToLayer("UI");
    }

    static void Outline(TextMeshProUGUI label)
    {
        var outline = AssetDatabase.LoadAssetAtPath<Material>(FontFolder + "LiberationSans SDF - Outline.mat");
        if (outline != null) label.fontSharedMaterial = outline;
    }

    static void CreateCamera()
    {
        var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
        go.transform.position = new Vector3(0f, 0f, -10f);
        var camera = go.GetComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Backdrop;
    }

    static void CreateEventSystem() =>
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

    static RectTransform CreateCanvas()
    {
        var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)) { layer = uiLayer };
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        return (RectTransform)go.transform;
    }

    static void CreateSwarm(RectTransform canvas)
    {
        var swarm = Stretch(Node("Swarm", canvas));
        var enemy = Load("Assets/Sprites/tile_0121.png");

        for (int i = 0; i < 16; i++)
        {
            float size = Random.Range(56f, 120f);
            var position = new Vector2(Random.Range(-900f, 900f), Random.Range(-500f, 500f));
            var tint = WithAlpha(Color.white, Random.Range(0.1f, 0.22f));
            Picture(swarm, "Enemy", enemy, tint, position, new Vector2(size, size)).gameObject.AddComponent<MenuDrifter>();
        }
    }

    static void CreateTitle(RectTransform canvas)
    {
        var title = Label(canvas, "Title", "SWARM FIGHTER", 130f, Color.white, Center, new Vector2(0f, 300f), new Vector2(1600f, 170f));
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 6f;
        title.enableVertexGradient = true;
        title.colorGradient = new VertexGradient(Color.white, Color.white, new Color(0.56f, 0.83f, 1f), new Color(0.56f, 0.83f, 1f));

        Outline(title);
        title.gameObject.AddComponent<MenuPulse>();

        var subtitle = Label(canvas, "Subtitle", "SURVIVE THE SWARM", 34f, Muted, Center, new Vector2(0f, 205f), new Vector2(1000f, 50f));
        subtitle.characterSpacing = 18f;
    }

    static Button MenuButton(RectTransform parent, string name, string text, Sprite sprite, Color fallback, Vector2 position, Vector2 size, float fontSize)
    {
        var rect = Place(Node(name, parent), Center, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
        image.color = sprite != null ? Color.white : fallback;

        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        rect.gameObject.AddComponent<ButtonHover>();

        var label = Label(rect, "Text (TMP)", text, fontSize, Color.white, Center, new Vector2(0f, fontSize * 0.08f), rect.sizeDelta);
        label.fontStyle = FontStyles.Bold;
        label.characterSpacing = 6f;
        return button;
    }

    static Image Picture(RectTransform parent, string name, Sprite sprite, Color color, Vector2 position, Vector2 size)
    {
        var image = Place(Node(name, parent), Center, position, size).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    static TextMeshProUGUI Label(RectTransform parent, string name, string text, float size, Color color, Vector2 anchor, Vector2 position, Vector2 box)
    {
        var label = Place(Node(name, parent), anchor, position, box).gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    static RectTransform Node(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)) { layer = uiLayer };
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        return rect;
    }

    static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = Center;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    static RectTransform Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    static Sprite Load(string path)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) Debug.LogWarning("Sprite not found, using plain color: " + path);
        return sprite;
    }

    static void SetFloat(Object target, string field, float value)
    {
        var data = new SerializedObject(target);
        data.FindProperty(field).floatValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    static Color WithAlpha(Color color, float alpha)
    {
        color.a = alpha;
        return color;
    }

    static void AddToBuild()
    {
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        foreach (var scene in EditorBuildSettings.scenes)
            if (scene.path != ScenePath) scenes.Add(scene);
        if (!scenes.Exists(s => s.path == GameScenePath)) scenes.Add(new EditorBuildSettingsScene(GameScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
