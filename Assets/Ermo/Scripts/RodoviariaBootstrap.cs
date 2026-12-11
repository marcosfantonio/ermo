using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Ermo
{
    // Phase entry point for "A Rodoviária Sem Destino". It owns the same
    // camera pipeline as the other Ermos phases (Dreamcore profile, 4:3
    // 480-line capture, permanent distance fog) and builds the terminal once.
    public sealed class RodoviariaBootstrap : MonoBehaviour
    {
        [SerializeField] private WorldSettings settings;
        [SerializeField] private Shader skyShader;
        [SerializeField] private Shader duskSkyShader;
        [SerializeField] private Shader lensShader;
        [SerializeField] private Camera outputCamera;
        public WorldSettings Configuration => settings;
        public Shader SurfaceShader => skyShader;
        public FirstPersonWalker Walker => walker;
        public RodoviariaWorld World => world;

        private WorldSettings runtimeSettings;
        private CyberShotProfile runtimeCameraProfile;
        private RodoviariaWorld world;
        private FirstPersonWalker walker;
        private PixelDisplay display;
        private GameObject session;
        private GameObject playerObject;
        private Material sky;
        private string seedInput;
        private bool showInfo = true;
        private bool showJournal;
        private RodoviariaClue latestClue;
        private float latestClueAt = -1000f;
        private GUIStyle title, label, small, note;
        private float startedAt;
        private Vector2 menuScroll, journalScroll;
        private const float IntroFadeDuration = 2.4f;
        private static readonly string[] ClueTrail =
        {
            "Banheiro sul",
            "Ônibus 23, portão 3",
            "Corredor de serviço (Portão 3)",
            "Doca norte, nos caixotes"
        };

        private void Start()
        {
            foreach (var preview in ErmoPreview.FindLive())
            {
                preview.gameObject.SetActive(false);
                Destroy(preview.gameObject);
            }
            if (settings == null || skyShader == null || lensShader == null)
            {
                Debug.LogError("Ermo: abra Assets/Ermo/Scenes/Rodoviaria.unity. Referências da fase ausentes.");
                enabled = false;
                return;
            }
            SceneManager.SetActiveScene(gameObject.scene);
            if (WaterWorld.Instance != null) WaterWorld.Instance.SetVisible(false);
            StartStation();
        }

        private void StartStation()
        {
            if (playerObject != null) { playerObject.SetActive(false); Destroy(playerObject); }
            if (session != null) { session.SetActive(false); Destroy(session); }
            if (sky != null) Destroy(sky);

            runtimeSettings = Instantiate(settings);
            runtimeCameraProfile = CyberShotProfile.CreateGameplayProfile();
            runtimeCameraProfile.ApplyTo(runtimeSettings);
            runtimeSettings.seed = "rodoviaria-sem-destino";
            runtimeSettings.fogStyle = FogStyle.GodotExponential;
            runtimeSettings.godotFogDensity = .0086f;
            runtimeSettings.hazeColor = new Color(.10f, .115f, .135f);
            runtimeSettings.fieldOfView = 60f;
            runtimeSettings.audioVolume = Mathf.Clamp01(runtimeSettings.audioVolume);
            runtimeSettings.breezeVolume = 0f;
            seedInput = runtimeSettings.seed;

            session = new GameObject("ERMO — A Rodoviária Sem Destino");
            session.transform.SetParent(transform, false);
            world = session.AddComponent<RodoviariaWorld>();
            world.Initialize(runtimeSettings);
            if (!world.Ready)
            {
                Debug.LogError("Rodoviaria: construção falhou. " + world.LastError);
                enabled = false;
                return;
            }

            playerObject = new GameObject("Walkers");
            playerObject.transform.SetParent(session.transform, false);
            playerObject.transform.position = world.Spawn;
            playerObject.transform.rotation = Quaternion.Euler(0f, world.SpawnYaw, 0f);
            playerObject.AddComponent<CharacterController>();
            walker = playerObject.AddComponent<FirstPersonWalker>();
            walker.Initialize(runtimeSettings);
            playerObject.AddComponent<RodoviariaInteraction>().Initialize(walker.View, world);
            playerObject.AddComponent<RodoviariaAudio>().Initialize(walker, runtimeSettings, world);
            world.ClueRead += OnClueRead;
            display = playerObject.AddComponent<PixelDisplay>();
            display.Initialize(walker.View, runtimeSettings, lensShader, outputCamera);

            ConfigureAtmosphere();
            startedAt = Time.unscaledTime;
            Debug.Log($"Rodoviária pronta: {world.SnackBars.Count} lanchonetes fechadas, " +
                      $"{world.ModelsPlaced} modelos importados, {world.LightCount} luzes.");
        }

        private void ConfigureAtmosphere()
        {
            GodotAtmosphere.Apply(runtimeSettings);
            // The phase is an interior at dusk. Override the meadow's blue
            // horizon fog with a darker terminal haze while keeping the same
            // exponential distance model.
            Color haze = new Color(.10f, .115f, .135f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = haze;
            RenderSettings.fogDensity = runtimeSettings.godotFogDensity;
            Shader.SetGlobalColor("_ErmoHazeColor", haze.linear);
            // The station sky is a dusk dome, not the summer blue of the
            // outdoor phases: push the sky shader toward the interior haze.
            Shader.SetGlobalVector("_ErmoGodotFog",
                new Vector4(runtimeSettings.godotFogDensity, runtimeSettings.fogAerialPerspective, .65f, .38f));
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.38f, .375f, .345f);
            RenderSettings.reflectionIntensity = .35f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
            QualitySettings.shadowDistance = 165f;

            Shader chosenSky = duskSkyShader != null ? duskSkyShader : skyShader;
            sky = new Material(chosenSky) { name = "Rodoviaria dusk sky" };
            sky.SetColor("_Zenith", new Color(.10f, .13f, .22f));
            sky.SetColor("_Horizon", new Color(.32f, .35f, .40f));
            sky.SetColor("_Glow", new Color(.60f, .42f, .26f));
            sky.SetColor("_Cloud", new Color(.20f, .22f, .24f));
            RenderSettings.skybox = sky;
            var sunObject = new GameObject("Dusk through the skylight");
            sunObject.transform.SetParent(session.transform, false);
            var sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, .82f, .63f);
            sun.intensity = .55f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .65f;
            sun.transform.rotation = Quaternion.Euler(34f, -38f, 0f);
            RenderSettings.sun = sun;
        }

        private void Update()
        {
            if (walker == null || Keyboard.current == null) return;
            var keyboard = Keyboard.current;
            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.f1Key.wasPressedThisFrame)
            {
                walker.MenuOpen = !walker.MenuOpen;
                FirstPersonWalker.LockCursor(!walker.MenuOpen);
            }
            if (keyboard.hKey.wasPressedThisFrame && !walker.MenuOpen) showInfo = !showInfo;
            if (keyboard.jKey.wasPressedThisFrame && !walker.MenuOpen) showJournal = !showJournal;
        }

        private void OnClueRead(RodoviariaClue clue)
        {
            latestClue = clue;
            latestClueAt = Time.unscaledTime;
        }

        private void OnGUI()
        {
            if (walker == null) return;
            if (title == null)
            {
                title = new GUIStyle(GUI.skin.label) { fontSize = 27, fontStyle = FontStyle.Bold };
                label = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
                small = new GUIStyle(GUI.skin.label) { fontSize = 12 };
                note = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            }
            float scale = Mathf.Clamp(Screen.height / 800f, .8f, 1.8f);
            GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
            float width = Screen.width / scale, height = Screen.height / scale;
            DrawEnding(width, height);
            GUI.color = new Color(.90f, .91f, .80f, .92f);
            if (!walker.MenuOpen && showInfo && Time.unscaledTime - startedAt < 16f && !world.Completed)
                GUI.Label(new Rect(28, height - 62, 760, 48),
                    "WASD  caminhar    SHIFT  correr    ESPAÇO  pular    MOUSE  olhar    E  examinar / ler\nESC / F1  opções    H  interface    J  caderno de pistas", small);
            if (!walker.MenuOpen)
            {
                DrawClueHud(width, height);
                DrawIntroFade(width, height);
                return;
            }

            GUI.color = Color.white;
            float panelHeight = Mathf.Min(560, height - 24);
            var box = new Rect((width - 500) / 2, Mathf.Max(12, (height - panelHeight) / 2), 500, panelHeight);
            GUI.Box(box, GUIContent.none);
            GUILayout.BeginArea(new Rect(box.x + 24, box.y + 18, box.width - 48, box.height - 32));
            menuScroll = GUILayout.BeginScrollView(menuScroll);
            GUILayout.Label("E R M O  /  RODOVIÁRIA", title);
            GUILayout.Label("A rodoviária sem destino", label);
            GUILayout.Space(14);
            GUILayout.Label("Volume", label);
            runtimeSettings.audioVolume = GUILayout.HorizontalSlider(runtimeSettings.audioVolume, 0f, 1f);
            GUILayout.Space(10);
            runtimeSettings.captureFourThree = GUILayout.Toggle(runtimeSettings.captureFourThree,
                " Enquadramento digital 4:3 (desmarque para widescreen)");
            GUILayout.Label("ERMO Dreamcore • captura a 30 fps", small);
            string[] resolutionLabels = { "320×240", "640×480", "800×600", "Nativa" };
            int[] heights = { 240, 480, 600, 0 };
            int resolution = System.Array.IndexOf(heights, runtimeSettings.renderHeight);
            int chosen = GUILayout.SelectionGrid(resolution, resolutionLabels, 4);
            if (chosen >= 0 && chosen != resolution) runtimeSettings.renderHeight = heights[chosen];
            runtimeSettings.pixelatedUpscale = GUILayout.Toggle(runtimeSettings.pixelatedUpscale,
                " Upscale nearest (desmarque para bilinear)");
            GUILayout.Space(16);
            if (GUILayout.Button("Continuar caminhando", GUILayout.Height(32)))
            {
                walker.MenuOpen = false;
                FirstPersonWalker.LockCursor(true);
            }
            if (GUILayout.Button("Reiniciar a fase", GUILayout.Height(30)))
            {
                walker.MenuOpen = false;
                FirstPersonWalker.LockCursor(true);
                SceneManager.LoadScene(gameObject.scene.name);
            }
            GUILayout.Space(12);
            GUILayout.Label(world.Completed ? "O quadro foi examinado." : "Ainda há uma lanchonete fechada.", small);
            if (!world.Completed)
                GUILayout.Label($"Pistas anotadas: {world.CluesFound}/{world.ClueCount}  •  J abre o caderno", small);
            for (int n = 1; n <= world.ClueCount; n++)
                if (TryFindNote(world, n, out var foundNote))
                    GUILayout.Label("— " + foundNote.Title, small);
            GUILayout.Label(world.LastError == null ? "Modelos importados • 13 lanchonetes" : "Erro: " + world.LastError, small);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            DrawIntroFade(width, height);
        }

        private void DrawClueHud(float width, float height)
        {
            if (world == null || world.ClueCount <= 0 || world.Completed) return;
            GUI.color = new Color(.86f, .85f, .70f, .86f);
            GUI.Label(new Rect(28, 22, 340, 24),
                $"PISTAS  {world.CluesFound}/{world.ClueCount}    [J] caderno", small);
            DrawClueToast(width, height);
            if (showJournal) DrawJournal(width, height);
            GUI.color = Color.white;
        }

        private void DrawClueToast(float width, float height)
        {
            if (latestClue == null) return;
            float age = Time.unscaledTime - latestClueAt;
            if (age > 9f) return;
            float alpha = Mathf.Clamp01(Mathf.Min(age * 3.5f, (9f - age) / 1.4f));
            // Tall enough for the longest note without clipping its last line.
            var box = new Rect(28, height - 290, Mathf.Min(460, width - 56), 184);
            GUI.color = new Color(.09f, .10f, .095f, .84f * alpha);
            GUI.DrawTexture(box, Texture2D.whiteTexture);
            GUI.color = new Color(.92f, .90f, .74f, alpha);
            GUI.Label(new Rect(box.x + 14, box.y + 10, box.width - 28, 24),
                latestClue.Title.ToUpperInvariant(), small);
            GUI.Label(new Rect(box.x + 14, box.y + 36, box.width - 28, box.height - 70),
                latestClue.Note, label);
            GUI.Label(new Rect(box.x + 14, box.y + box.height - 26, box.width - 28, 20),
                "J   abrir o caderno de pistas", small);
            GUI.color = Color.white;
        }

        private void DrawJournal(float width, float height)
        {
            if (world == null) return;
            float w = Mathf.Min(460, width - 48);
            float h = Mathf.Min(height - 120, 240 + world.Notes.Count * 96);
            var box = new Rect(width - w - 24, 54, w, h);
            GUI.color = new Color(.075f, .085f, .08f, .92f);
            GUI.DrawTexture(box, Texture2D.whiteTexture);
            GUI.color = new Color(.92f, .90f, .74f);
            GUILayout.BeginArea(new Rect(box.x + 16, box.y + 12, box.width - 32, box.height - 24));
            journalScroll = GUILayout.BeginScrollView(journalScroll);
            GUILayout.Label($"CADERNO DE PISTAS   {world.CluesFound}/{world.ClueCount}", label);
            GUILayout.Space(6);
            if (world.Notes.Count == 0)
                GUILayout.Label("Nada anotado ainda. Procure papéis, avisos e pranchetas.", note);
            for (int n = 1; n <= world.ClueCount; n++)
            {
                if (TryFindNote(world, n, out var foundNote))
                {
                    GUILayout.Label(foundNote.Title, label);
                    GUILayout.Label(foundNote.Note, note);
                }
                else
                {
                    GUILayout.Label($"Lacre {n}/{world.ClueCount} - ainda não encontrado.", small);
                }
                GUILayout.Space(8);
            }
            GUILayout.Space(2);
            GUILayout.Label("ONDE PROCURAR", label);
            for (int n = 1; n <= ClueTrail.Length; n++)
            {
                bool found = TryFindNote(world, n, out _);
                GUILayout.Label((found ? "[x] " : "[ ] ") + n + "/" + world.ClueCount + "  " + ClueTrail[n - 1], small);
            }
            GUILayout.Space(6);
            GUILayout.Label(world.CluesFound >= world.ClueCount
                    ? "Quatro lacres abertos. A porta da sala técnica, no fundo da doca, pode ser aberta."
                    : $"Faltam {world.ClueCount - world.CluesFound} lacre(s). Cada bilhete tem uma chave.",
                note);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            GUI.color = Color.white;
        }

        private static bool TryFindNote(RodoviariaWorld station, int number, out RodoviariaNote found)
        {
            string prefix = "Lacre " + number + "/" + station.ClueCount;
            for (int i = 0; i < station.Notes.Count; i++)
            {
                if (!station.Notes[i].Title.StartsWith(prefix)) continue;
                found = station.Notes[i];
                return true;
            }
            found = default;
            return false;
        }

        private void DrawEnding(float width, float height)
        {
            if (world == null || !world.Completed) return;
            float since = Time.unscaledTime - world.CompletedAt;
            float fade = Mathf.Clamp01((since - 1.2f) / 5.2f);
            fade = fade * fade * (3f - 2f * fade);
            if (fade > 0f)
            {
                GUI.color = new Color(0f, 0f, 0f, fade);
                GUI.DrawTexture(new Rect(0, 0, width, height), Texture2D.whiteTexture);
            }
            if (since > 7.2f)
            {
                float textAlpha = Mathf.Clamp01((since - 7.2f) / 2.2f) * .74f;
                GUI.color = new Color(.78f, .79f, .70f, textAlpha);
                var style = new GUIStyle(GUI.skin.label) { fontSize = 17, alignment = TextAnchor.MiddleCenter };
                GUI.Label(new Rect(0, height * .5f - 14, width, 28), "a rodoviária sem destino", style);
            }
            GUI.color = Color.white;
        }

        private void DrawIntroFade(float width, float height)
        {
            float progress = Mathf.Clamp01((Time.unscaledTime - startedAt) / IntroFadeDuration);
            float eased = progress * progress * (3f - 2f * progress);
            float alpha = 1f - eased;
            if (alpha <= 0f) return;
            GUI.color = new Color(0f, 0f, 0f, alpha);
            GUI.DrawTexture(new Rect(0, 0, width, height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void OnDestroy()
        {
            if (world != null) world.ClueRead -= OnClueRead;
            if (runtimeSettings != null) Destroy(runtimeSettings);
            if (runtimeCameraProfile != null) Destroy(runtimeCameraProfile);
            if (sky != null) Destroy(sky);
            FirstPersonWalker.LockCursor(false);
        }
    }
}
