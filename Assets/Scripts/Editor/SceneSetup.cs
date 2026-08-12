using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.IO;

public class SceneSetup
{
    [MenuItem("Tools/Rhino Runner/Setup Scenes")]
    public static void SetupScenes()
    {
        var buildScenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true)
        };
        EditorBuildSettings.scenes = buildScenes;

        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");

        SetupMainMenuScene();
        SetupGameScene();

        // Load Main Menu back as active
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");

        Debug.Log("Scene setup complete.");
    }

    private static void SetupMainMenuScene()
    {
        Scene mainMenuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        mainMenuScene.name = "MainMenu";

        // Global Managers (Persist across scenes)
        GameObject globalManagers = new GameObject("GlobalManagers");
        globalManagers.AddComponent<SaveManager>();
        AudioManager audioManager = globalManagers.AddComponent<AudioManager>();

        AudioClip mainMenuClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/main menu.mp3");
        AudioClip game1Clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/game1.mp3");
        AudioClip game2Clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/game2.mp3");
        AudioClip jump = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Casual Game Sounds U6/CasualGameSounds/DM-CGS-09.wav");
        AudioClip coin = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Casual Game Sounds U6/CasualGameSounds/DM-CGS-02.wav");
        AudioClip hit  = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Casual Game Sounds U6/CasualGameSounds/DM-CGS-32.wav");
        AudioClip click = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Casual Game Sounds U6/CasualGameSounds/DM-CGS-01.wav");

        audioManager.mainMenuBGM = mainMenuClip;
        audioManager.game1BGM = game1Clip;
        audioManager.game2BGM = game2Clip;
        audioManager.jumpSFX = jump;
        audioManager.coinSFX = coin;
        audioManager.hitSFX = hit;
        audioManager.clickSFX = click;

        // UI Controller
        GameObject menuController = new GameObject("MainMenuController");
        MainMenuController menuCtrlComp = menuController.AddComponent<MainMenuController>();

        // Load Stone UI Sprites
        Sprite stoneBtn = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/StoneUI/Buttons_256x256/button_rock_yellow.png");
        Sprite stonePanel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/StoneUI/OtherUI_4k+/plate_rock_yellow.png");
        
        if (stoneBtn == null) Debug.LogWarning("Stone UI button sprite not found!");
        menuCtrlComp.buttonSprite = stoneBtn;

        // Lighting (Desert)
        SetupDesertLighting();

        // Environment for Main Menu (Start Chunk)
        GameObject startChunkPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Chunks/StartChunk.prefab");
        if (startChunkPrefab != null)
        {
            GameObject chunk = (GameObject)PrefabUtility.InstantiatePrefab(startChunkPrefab);
            chunk.transform.position = Vector3.zero;
            // Disable its mover script so it doesn't move in the menu
            var mover = chunk.GetComponent<EnvironmentMover>();
            if (mover != null) Object.DestroyImmediate(mover);
        }
        else
        {
            // Fallback ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.transform.localScale = new Vector3(30f, 1f, 50f);
            ground.transform.position = new Vector3(0, -0.5f, 20f);
        }

        // Rhino Player (Cinematic only, no PlayerController)
        GameObject rhinoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Rhino/Prefab/Rhino_PBR.prefab");
        GameObject rhinoInstance = null;
        if (rhinoPrefab != null)
        {
            rhinoInstance = (GameObject)PrefabUtility.InstantiatePrefab(rhinoPrefab);
            rhinoInstance.name = "RhinoPlayer";
            rhinoInstance.transform.position = Vector3.zero;
            rhinoInstance.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        // Cameras
        GameObject mainCam = new GameObject("Main Camera");
        Camera cam = mainCam.AddComponent<Camera>();
        mainCam.tag = "MainCamera";
        mainCam.AddComponent<CinemachineBrain>();

        // Cutscene Controller
        GameObject cutsceneObj = new GameObject("CutsceneController");
        CutsceneController cutsceneCtrl = cutsceneObj.AddComponent<CutsceneController>();

        // 1. Orbit Cam
        GameObject cmOrbitGO = new GameObject("CM_Orbit");
        CinemachineCamera cmOrbit = cmOrbitGO.AddComponent<CinemachineCamera>();
        cmOrbit.Priority = 20;
        if (rhinoInstance != null)
        {
            cmOrbit.Target.TrackingTarget = rhinoInstance.transform;
            cmOrbit.Target.LookAtTarget = rhinoInstance.transform;
        }
        var orbiter = cmOrbitGO.AddComponent<CinemachineOrbitalFollow>();
        orbiter.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.Sphere;
        orbiter.Radius = 8f;
        var rotator = cmOrbitGO.AddComponent<CinemachineRotationComposer>();
        rotator.TargetOffset = new Vector3(0, 2f, 0);

        // 2. Face Zoom Cam
        GameObject cmZoomGO = new GameObject("CM_FaceZoom");
        CinemachineCamera cmZoom = cmZoomGO.AddComponent<CinemachineCamera>();
        cmZoom.Priority = 10;
        if (rhinoInstance != null)
            cmZoom.Target.TrackingTarget = rhinoInstance.transform;
        cmZoomGO.transform.position = rhinoInstance != null
            ? rhinoInstance.transform.position + new Vector3(0, 2.5f, 2.5f)
            : new Vector3(0, 2.5f, 2.5f);
        cmZoomGO.transform.rotation = Quaternion.Euler(10f, 180f, 0f);
        cmZoom.Lens.FieldOfView = 28f;

        cutsceneCtrl.cmOrbit = cmOrbit;
        cutsceneCtrl.cmFaceZoom = cmZoom;

        EditorSceneManager.SaveScene(mainMenuScene, "Assets/Scenes/MainMenu.unity");
    }

    private static void SetupGameScene()
    {
        Scene gameScene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");

        foreach (GameObject obj in gameScene.GetRootGameObjects())
        {
            if (obj.name != "Directional Light" && obj.name != "Main Camera")
                Object.DestroyImmediate(obj);
        }

        SetupDesertLighting();

        // Rhino Player (Gameplay)
        GameObject rhinoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Rhino/Prefab/Rhino_PBR.prefab");
        GameObject rhinoInstance = null;
        if (rhinoPrefab != null)
        {
            rhinoInstance = (GameObject)PrefabUtility.InstantiatePrefab(rhinoPrefab);
            rhinoInstance.name = "RhinoPlayer";
            rhinoInstance.transform.position = Vector3.zero;
            rhinoInstance.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            rhinoInstance.tag = "Player";

            rhinoInstance.AddComponent<PlayerController>();
            rhinoInstance.AddComponent<CollisionHandler>();

            Rigidbody rb = rhinoInstance.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            BoxCollider col = rhinoInstance.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 1.5f, 0);
            col.size = new Vector3(1.2f, 3f, 2f);
        }

        // Gameplay Cam
        GameObject mainCam = GameObject.Find("Main Camera");
        if (mainCam == null)
        {
            mainCam = new GameObject("Main Camera");
            mainCam.AddComponent<Camera>();
            mainCam.tag = "MainCamera";
        }
        if (mainCam.GetComponent<CinemachineBrain>() == null)
            mainCam.AddComponent<CinemachineBrain>();
        if (mainCam.GetComponent<CameraController>() == null)
            mainCam.AddComponent<CameraController>();

        GameObject cmGameGO = new GameObject("CM_Gameplay");
        CinemachineCamera cmGame = cmGameGO.AddComponent<CinemachineCamera>();
        cmGame.Priority = 30; // Always active in game scene
        if (rhinoInstance != null)
            cmGame.Target.TrackingTarget = rhinoInstance.transform;
        cmGameGO.transform.position = rhinoInstance != null
            ? rhinoInstance.transform.position + new Vector3(0, 6f, -10f)
            : new Vector3(0, 6f, -10f);
        cmGameGO.transform.rotation = Quaternion.Euler(20f, 0f, 0f);
        cmGame.Lens.FieldOfView = 60f;

        // Managers
        GameObject managers = new GameObject("Managers");
        managers.AddComponent<GameManager>();
        managers.AddComponent<PoolManager>();
        managers.AddComponent<ScoreManager>();
        UIManager uiManager = managers.AddComponent<UIManager>();

        // Wire Stone UI Sprites for Game Scene
        Sprite stoneBtnGame = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/StoneUI/Buttons_256x256/button_rock_yellow.png");
        Sprite stonePanelGame = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/StoneUI/OtherUI_4k+/plate_rock_yellow.png");
        uiManager.buttonSprite = stoneBtnGame;
        uiManager.panelSprite = stonePanelGame;

        EditorSceneManager.SaveScene(gameScene, "Assets/Scenes/SampleScene.unity");
    }

    private static void SetupDesertLighting()
    {
        // Directional Light
        GameObject dirLight = GameObject.Find("Directional Light");
        if (dirLight == null) { dirLight = new GameObject("Directional Light"); dirLight.AddComponent<Light>(); }
        Light lightComp = dirLight.GetComponent<Light>();
        lightComp.type = LightType.Directional;
        lightComp.color = new Color(1f, 0.92f, 0.72f);
        lightComp.intensity = 1.4f;
        lightComp.shadows = LightShadows.Soft;
        lightComp.shadowStrength = 0.6f;
        dirLight.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

        // Fill Light
        GameObject fillLight = GameObject.Find("Fill Light");
        if (fillLight == null) { fillLight = new GameObject("Fill Light"); fillLight.AddComponent<Light>(); }
        Light fill = fillLight.GetComponent<Light>();
        fill.type = LightType.Directional;
        fill.color = new Color(0.6f, 0.7f, 0.9f);
        fill.intensity = 0.35f;
        fill.shadows = LightShadows.None;
        fillLight.transform.rotation = Quaternion.Euler(20f, 150f, 0f);

        // Environment Lighting (Skybox settings are saved per scene)
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.9f, 0.85f, 0.7f);
        RenderSettings.ambientEquatorColor = new Color(0.8f, 0.7f, 0.5f);
        RenderSettings.ambientGroundColor = new Color(0.6f, 0.5f, 0.35f);

        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.85f, 0.78f, 0.60f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 80f;
        RenderSettings.fogEndDistance = 250f;
    }
}
