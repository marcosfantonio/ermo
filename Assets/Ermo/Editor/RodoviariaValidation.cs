using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ermo.Editor
{
    // Batch smoke test for the bus station. It opens the scene, enters play
    // mode, validates the constructed terminal, walks the player down the
    // stairs, reads the four seal notes, checks that the sealed canteen cannot
    // be entered until all four are found, opens it and inspects the painting.
    [InitializeOnLoad]
    public static class RodoviariaValidation
    {
        private const string Key = "Ermo.Rodoviaria.Batch";
        private const string ScenePath = "Assets/Ermo/Scenes/Rodoviaria.unity";

        static RodoviariaValidation()
        {
            if (!SessionState.GetBool(Key, false)) return;
            Attach();
        }

        private static void Attach()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            Application.logMessageReceived -= CaptureError;
            Application.logMessageReceived += CaptureError;
        }

        public static void RunBatch()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode for the full bus station test.");
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit play mode first.");
            EditorSceneManager.OpenScene(ScenePath);
            SessionState.SetBool(Key, true);
            SessionState.SetInt(Key + ".phase", 0);
            SessionState.SetFloat(Key + ".start", (float)EditorApplication.timeSinceStartup);
            SessionState.SetFloat(Key + ".wait", 0f);
            SessionState.SetString(Key + ".error", "");
            SessionState.SetString(Key + ".editorWarning", "");
            Attach();
            EditorApplication.isPlaying = true;
        }

        private static void Fail(string message)
        {
            SessionState.SetString(Key + ".error", message);
            SessionState.SetInt(Key + ".phase", 90);
            if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
        }

        private static void CaptureError(string condition, string trace, LogType type)
        {
            if (trace.Contains("UnityEditor.Search."))
            {
                SessionState.SetString(Key + ".editorWarning", condition);
                return;
            }
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                string existing = SessionState.GetString(Key + ".error", "");
                if (string.IsNullOrEmpty(existing))
                    SessionState.SetString(Key + ".error", condition + "\n" + trace);
            }
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(Key, false)) return;
            if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Key + ".start", 0) > 180)
            {
                SessionState.SetBool(Key, false);
                Debug.LogError("RODOVIARIA VALIDATION FAILED: timeout");
                EditorApplication.Exit(1);
                return;
            }
            int phase = SessionState.GetInt(Key + ".phase", 0);
            float wait = SessionState.GetFloat(Key + ".wait", 0);
            if (phase == 90)
            {
                if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    string error = SessionState.GetString(Key + ".error", "unknown");
                    SessionState.SetBool(Key, false);
                    Debug.LogError("RODOVIARIA VALIDATION FAILED: " + error);
                    EditorApplication.Exit(1);
                }
                return;
            }
            if (phase == 91)
            {
                if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    SessionState.SetBool(Key, false);
                    string warning = SessionState.GetString(Key + ".editorWarning", "");
                    if (!string.IsNullOrEmpty(warning)) Debug.LogWarning("Unity Search startup issue: " + warning);
                    Debug.Log("RODOVIARIA VALIDATION PASSED: world, navigation, painting interaction and captures.");
                    EditorApplication.Exit(0);
                }
                return;
            }
            if (!EditorApplication.isPlaying) return;
            if (Time.time < wait) return;
            try
            {
                string pendingPath = SessionState.GetString(Key + ".capturePath", "");
                if (!string.IsNullOrEmpty(pendingPath))
                {
                    var pendingDisplay = UnityEngine.Object.FindFirstObjectByType<PixelDisplay>();
                    if (pendingDisplay == null || pendingDisplay.ProcessedFrame == null)
                        throw new InvalidOperationException("Capture rig missing.");
                    Capture(pendingDisplay.ProcessedFrame, pendingPath);
                    Debug.Log("Rodoviaria capture: " + Path.GetFullPath(pendingPath));
                    SessionState.SetString(Key + ".capturePath", "");
                    SessionState.SetInt(Key + ".phase", SessionState.GetInt(Key + ".capturePhase", 0));
                    SessionState.SetFloat(Key + ".wait", Time.time + .25f);
                    return;
                }
                if (phase == 0)
                {
                    if (Time.time < 3f) return;
                    ValidateWorld();
                    CaptureCamera(0f, RodoviariaWorld.MezzanineY, -104f,
                        "Logs/RodoviariaSpawn.png", 0f, 1);
                    return;
                }
                if (phase == 1)
                {
                    CaptureCamera(0f, 0f, -62f, "Logs/RodoviariaHall.png", 0f, 2);
                    return;
                }
                if (phase == 2)
                {
                    ValidateStairs();
                    ValidateUpperRoute();
                    CaptureCamera(-20f, 2.4f, -88f,
                        "Logs/RodoviariaStairs.png", -102f, 22, -8f);
                    return;
                }
                if (phase == 22)
                {
                    CaptureCamera(-34f, RodoviariaWorld.MezzanineY + .5f, -99.3f,
                        "Logs/RodoviariaStairsTop.png", 0f, 23, 32f);
                    return;
                }
                if (phase == 23)
                {
                    CaptureCamera(-41f, 3f, -84f,
                        "Logs/RodoviariaEscalator.png", -139f, 24, 0f);
                    return;
                }
                if (phase == 24)
                {
                    CaptureCamera(67f, RodoviariaWorld.MezzanineY + .05f, -111f,
                        "Logs/RodoviariaRing.png", 0f, 21, 6f);
                    return;
                }
                if (phase == 21)
                {
                    CaptureCamera(115f, RodoviariaWorld.MezzanineY, -10f,
                        "Logs/RodoviariaFoodCourt.png", 0f, 3);
                    return;
                }
                if (phase == 3)
                {
                    CaptureCamera(161f, RodoviariaWorld.MezzanineY, 20f,
                        "Logs/RodoviariaAnnex.png", 0f, 4);
                    return;
                }
                if (phase == 4)
                {
                    CaptureCamera(-48.45f, 0f, -103.1f,
                        "Logs/RodoviariaClue.png", 180f, 5);
                    return;
                }
                if (phase == 5)
                {
                    CaptureCamera(-41f, .7f, 33.5f,
                        "Logs/RodoviariaBusClue.png", 0f, 6);
                    return;
                }
                if (phase == 6)
                {
                    CaptureCamera(190f, RodoviariaWorld.MezzanineY, 116f,
                        "Logs/RodoviariaDock.png", 0f, 7);
                    return;
                }
                if (phase == 7)
                {
                    CaptureCamera(190f, RodoviariaWorld.MezzanineY, 134.5f,
                        "Logs/RodoviariaSeal.png", 0f, 8);
                    return;
                }
                if (phase == 8)
                {
                    ValidateClues();
                    CaptureCamera(190f, RodoviariaWorld.MezzanineY, 136.5f,
                        "Logs/RodoviariaCanteen.png", 0f, 9);
                    return;
                }
                if (phase == 9)
                {
                    CaptureCamera(190f, RodoviariaWorld.MezzanineY, 141f,
                        "Logs/RodoviariaPainting.png", 0f, 10);
                    return;
                }
                if (phase == 10)
                {
                    ValidatePainting();
                    SessionState.SetInt(Key + ".phase", 91);
                    SessionState.SetFloat(Key + ".wait", Time.time + .4f);
                    EditorApplication.isPlaying = false;
                    return;
                }
            }
            catch (Exception error)
            {
                Fail(error.ToString());
            }
        }

        private static void ValidateWorld()
        {
            var bootstrap = UnityEngine.Object.FindFirstObjectByType<RodoviariaBootstrap>();
            var world = UnityEngine.Object.FindFirstObjectByType<RodoviariaWorld>();
            var player = UnityEngine.Object.FindFirstObjectByType<FirstPersonWalker>();
            if (bootstrap == null || world == null || player == null)
                throw new InvalidOperationException("Scene bootstrap, station or player is missing.");
            if (!world.Ready)
                throw new InvalidOperationException("Station construction failed: " + world.LastError);
            if (world.SnackBarCount != 13) throw new InvalidOperationException("Expected 13 closed snack bars, found " + world.SnackBarCount);
            if (world.Painting == null) throw new InvalidOperationException("The goal painting was not placed.");
            if (world.ModelsPlaced < 60) throw new InvalidOperationException("Too few imported models: " + world.ModelsPlaced);
            if (world.BusCount < 10) throw new InvalidOperationException("Missing platform buses.");
            if (world.BenchCount < 20) throw new InvalidOperationException("Missing waiting benches.");
            if (world.LightCount < 35) throw new InvalidOperationException("Terminal lighting is too sparse: " + world.LightCount);
            if (world.Footprint.size.x < 150f || world.Footprint.size.z < 280f)
                throw new InvalidOperationException("The station footprint is too small.");
            if (world.SnackBarCount != world.SnackBars.Count) throw new InvalidOperationException("Snack bar list mismatch.");
            int paintings = UnityEngine.Object.FindObjectsByType<RodoviariaPainting>(FindObjectsSortMode.None).Length;
            if (paintings != 1) throw new InvalidOperationException("Exactly one painting expected, found " + paintings);
            if (world.Settings.cameraProfile == null || world.Settings.cameraProfile.preset != CyberShotPreset.Dreamcore ||
                !world.Settings.foundFootage || world.Settings.legacyVhs)
                throw new InvalidOperationException("The Dreamcore digital-camera profile is not active.");
            // Batch mode does not hold the cursor lock, so the walker's Update
            // returns before applying gravity. Settle it through the same
            // character controller path the game uses.
            for (int i = 0; i < 40; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            Physics.SyncTransforms();
            if (!player.Grounded || Mathf.Abs(player.transform.position.y - RodoviariaWorld.MezzanineY) > 1f)
                throw new InvalidOperationException("Player did not settle on the mezzanine: " + player.transform.position);
            if (Vector3.Distance(player.transform.position, world.Spawn) > 2f)
                throw new InvalidOperationException("Player did not spawn at the south mezzanine.");
            if (world.GoalSnackBar == null || !world.GoalSnackBar.IsGoal)
                throw new InvalidOperationException("The goal snack bar is not marked.");
            Vector3 goal = world.GoalSnackBar.transform.position;
            if (goal.x < 175f || goal.z < 140f)
                throw new InvalidOperationException("The goal snack bar is not hidden in the service canteen: " + goal);
            if (world.ClueCount != 4)
                throw new InvalidOperationException("Expected exactly four clue seals, found " + world.ClueCount);
            if (world.CluesFound != 0)
                throw new InvalidOperationException("Clues were recorded before the player read them.");
            if (world.CanteenDoor == null || world.CanteenDoor.IsOpen)
                throw new InvalidOperationException("The canteen door is missing or already open.");
            Vector3 painting = world.Painting.transform.position;
            // The painting is behind the sealed door: a ray from the dock must
            // stop on the door, not reach the canvas.
            var dockRay = new Vector3(painting.x - .5f, painting.y, 136f);
            if (!Physics.Raycast(dockRay, Vector3.forward, out var sealedHit, 8f) ||
                sealedHit.collider.GetComponentInParent<RodoviariaSealedDoor>() == null)
                throw new InvalidOperationException("The canteen door does not seal the painting from the dock: " +
                    (sealedHit.collider != null ? sealedHit.collider.name : "nothing"));
            // And the player physically cannot walk into the canteen yet.
            player.transform.position = new Vector3(190f, RodoviariaWorld.MezzanineY + .1f, 135.5f);
            player.transform.rotation = Quaternion.identity;
            Physics.SyncTransforms();
            for (int i = 0; i < 40; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            for (int i = 0; i < 200; i++) player.MoveCharacter(Vector3.forward * 3.3f, 1f / 60f);
            if (player.transform.position.z > 139.1f)
                throw new InvalidOperationException("The sealed canteen door let the player through: " + player.transform.position);
            player.transform.position = world.Spawn;
            Physics.SyncTransforms();
            for (int i = 0; i < 60; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            var rayOrigin = new Vector3(painting.x, painting.y + .7f, painting.z - 3f);
            if (!Physics.Raycast(rayOrigin, Vector3.forward, out var hit, 6f) ||
                hit.collider.GetComponentInParent<RodoviariaPainting>() == null)
                throw new InvalidOperationException("Ray to the painting hit the wrong object: " + (hit.collider != null ? hit.collider.name : "nothing"));
            Debug.Log($"Rodoviaria validated: {world.SnackBarCount} bars, {world.ModelsPlaced} models, {world.LightCount} lights, " +
                      $"{world.ShopCount} shops, {world.CounterCount} counters, {world.TableCount} tables, {world.ClueCount} clues.");
        }

        private static void ValidateStairs()
        {
            var player = UnityEngine.Object.FindFirstObjectByType<FirstPersonWalker>();
            var world = UnityEngine.Object.FindFirstObjectByType<RodoviariaWorld>();
            if (player == null || world == null) throw new InvalidOperationException("Player missing for stair test.");

            // Down.
            player.transform.position = new Vector3(-34f, RodoviariaWorld.MezzanineY + .2f, -98.2f);
            player.transform.rotation = Quaternion.identity;
            for (int i = 0; i < 60; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            for (int i = 0; i < 320; i++)
            {
                player.MoveCharacter(Vector3.forward * 3.3f, 1f / 60f);
                if (player.transform.position.y < .8f && player.transform.position.z > -84f) break;
            }
            if (player.transform.position.y > 2f)
                throw new InvalidOperationException("The player could not descend the nave stairs: " + player.transform.position);
            if (!player.Grounded)
                throw new InvalidOperationException("The player is not grounded after descending the stairs.");

            // Up. Start on the apron south of the flight and walk north into it.
            player.transform.position = new Vector3(-34f, .2f, -80.5f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Physics.SyncTransforms();
            for (int i = 0; i < 60; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            for (int i = 0; i < 360; i++)
            {
                player.MoveCharacter(Vector3.back * 3.3f, 1f / 60f);
                if (player.transform.position.y > RodoviariaWorld.MezzanineY - .35f) break;
            }
            if (player.transform.position.y < RodoviariaWorld.MezzanineY - .6f)
                throw new InvalidOperationException("The player could not climb the nave stairs: " + player.transform.position);
            if (!player.Grounded)
                throw new InvalidOperationException("The player is not grounded after climbing the stairs.");

            player.transform.position = world.Spawn;
            Physics.SyncTransforms();
            for (int i = 0; i < 90; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
        }

        private static void ValidateUpperRoute()
        {
            var player = UnityEngine.Object.FindFirstObjectByType<FirstPersonWalker>();
            var world = UnityEngine.Object.FindFirstObjectByType<RodoviariaWorld>();
            if (player == null || world == null) throw new InvalidOperationException("Player missing for the upper route test.");

            // The south band reaches the rest of the ring through the corners.
            // These used to be fenced off by the inner-edge railings, so the
            // only way up was jumping the barrier.
            player.transform.position = new Vector3(0f, RodoviariaWorld.MezzanineY + .2f, -108f);
            player.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            Physics.SyncTransforms();
            for (int i = 0; i < 40; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            for (int i = 0; i < 1300 && player.transform.position.x < 66f; i++)
                player.MoveCharacter(Vector3.right * 3.3f, 1f / 60f);
            if (player.transform.position.x < 64f)
                throw new InvalidOperationException("The south-east corner is fenced off: " + player.transform.position);

            // Follow the east mezzanine north to the food court portal.
            player.transform.rotation = Quaternion.identity;
            for (int i = 0; i < 1900 && player.transform.position.z < -8f; i++)
                player.MoveCharacter(Vector3.forward * 3.3f, 1f / 60f);
            if (player.transform.position.z < -10f)
                throw new InvalidOperationException("The east mezzanine has no continuous walkway: " + player.transform.position);

            // East through the portal into the food court.
            player.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            for (int i = 0; i < 320 && player.transform.position.x < 82f; i++)
                player.MoveCharacter(Vector3.right * 3.3f, 1f / 60f);
            if (player.transform.position.x < 80f)
                throw new InvalidOperationException("The food court portal is blocked: " + player.transform.position);

            player.transform.position = world.Spawn;
            player.transform.rotation = Quaternion.identity;
            Physics.SyncTransforms();
            for (int i = 0; i < 90; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            Debug.Log("Rodoviaria upper route validated: south band -> east corner -> east mezzanine -> food court.");
        }

        private static void ValidateClues()
        {
            var world = UnityEngine.Object.FindFirstObjectByType<RodoviariaWorld>();
            if (world == null) throw new InvalidOperationException("Station missing for the clue test.");
            var clues = UnityEngine.Object.FindObjectsByType<RodoviariaClue>(FindObjectsSortMode.None);
            if (clues.Length != world.ClueCount)
                throw new InvalidOperationException("Clue components do not match the world count: " + clues.Length + " / " + world.ClueCount);
            foreach (var clue in clues)
            {
                Vector3 forward = clue.transform.forward;
                Vector3 origin = clue.transform.position + forward * 2f;
                if (!Physics.Raycast(origin, -forward, out var hit, 4f) ||
                    hit.collider.GetComponentInParent<RodoviariaClue>() != clue)
                    throw new InvalidOperationException("A clue cannot be read from the walkway: " + clue.Title +
                        " at " + clue.transform.position + " facing " + forward +
                        "; hit " + (hit.collider != null ? hit.collider.name : "nothing") +
                        " at " + hit.point);
                clue.Read();
            }
            if (world.CluesFound != world.ClueCount)
                throw new InvalidOperationException("Only " + world.CluesFound + " of " + world.ClueCount + " clues were recorded.");
            var door = world.CanteenDoor;
            if (door == null) throw new InvalidOperationException("The canteen door is missing.");
            if (door.IsOpen)
                throw new InvalidOperationException("The canteen door opened before all four seals were read.");
            if (!door.Open())
                throw new InvalidOperationException("The canteen door refused to open after all four seals.");
            door.ForceOpen();
            Physics.SyncTransforms();
            Vector3 painting = world.Painting.transform.position;
            var doorway = new Vector3(painting.x, painting.y, 136f);
            if (!Physics.Raycast(doorway, Vector3.forward, out var openHit, 14f) ||
                openHit.collider.GetComponentInParent<RodoviariaPainting>() == null)
                throw new InvalidOperationException("The opened canteen door still hides the painting: " +
                    (openHit.collider != null ? openHit.collider.name : "nothing"));
            var player = UnityEngine.Object.FindFirstObjectByType<FirstPersonWalker>();
            if (player == null) throw new InvalidOperationException("Player missing for the canteen access test.");
            player.transform.position = new Vector3(190f, RodoviariaWorld.MezzanineY + .1f, 135.5f);
            player.transform.rotation = Quaternion.identity;
            Physics.SyncTransforms();
            for (int i = 0; i < 40; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            for (int i = 0; i < 220; i++) player.MoveCharacter(Vector3.forward * 3.3f, 1f / 60f);
            if (player.transform.position.z < 140.5f)
                throw new InvalidOperationException("The opened canteen door still blocks the player: " + player.transform.position);
            player.transform.position = world.Spawn;
            Physics.SyncTransforms();
            for (int i = 0; i < 60; i++) player.MoveCharacter(Vector3.zero, 1f / 60f);
            Debug.Log($"Rodoviaria clues validated: {world.CluesFound}/{world.ClueCount}, canteen door opened and entered.");
        }

        private static void CaptureCamera(float x, float y, float z, string path, float yaw, int nextPhase,
            float pitch = -3f)
        {
            var player = UnityEngine.Object.FindFirstObjectByType<FirstPersonWalker>();
            var display = UnityEngine.Object.FindFirstObjectByType<PixelDisplay>();
            if (player == null || display == null || display.ProcessedFrame == null)
                throw new InvalidOperationException("Capture rig missing.");
            player.enabled = false;
            if (player.Handheld != null)
            {
                player.Handheld.enabled = false;
                player.Handheld.transform.localPosition = Vector3.zero;
                player.Handheld.transform.localRotation = Quaternion.identity;
            }
            player.transform.position = new Vector3(x, y, z);
            player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            player.ViewOrientation.localPosition = Vector3.up * RodoviariaWorld.EyeHeight;
            player.ViewOrientation.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            Physics.SyncTransforms();
            // ProcessedFrame only updates when the camera actually renders, and
            // this tick runs before the frame. Defer the read to the next update
            // so the captured image matches the requested pose.
            SessionState.SetString(Key + ".capturePath", path);
            SessionState.SetInt(Key + ".capturePhase", nextPhase);
            SessionState.SetFloat(Key + ".wait", Time.time + .9f);
        }

        private static void ValidatePainting()
        {
            var world = UnityEngine.Object.FindFirstObjectByType<RodoviariaWorld>();
            if (world == null || world.Painting == null) throw new InvalidOperationException("Painting missing.");
            Physics.SyncTransforms();
            var origin = new Vector3(world.Painting.transform.position.x, world.Painting.transform.position.y,
                world.Painting.transform.position.z - 3f);
            if (!Physics.Raycast(origin, Vector3.forward, out var hit, 6f) ||
                hit.collider.GetComponentInParent<RodoviariaPainting>() == null)
                throw new InvalidOperationException("The painting cannot be aimed at from the aisle.");
            world.Painting.Inspect();
            if (!world.Completed) throw new InvalidOperationException("Inspecting the painting did not complete the phase.");
            if (!world.Painting.Inspected) throw new InvalidOperationException("Painting inspect flag was not set.");
        }

        private static void Capture(RenderTexture target, string path)
        {
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var texture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            texture.Apply();
            RenderTexture.active = previous;
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            File.WriteAllBytes(Path.GetFullPath(path), texture.EncodeToPNG());
            UnityEngine.Object.Destroy(texture);
        }
    }
}
