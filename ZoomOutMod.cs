using Mira;
using Mira.Roles;
using UnityEngine;
using System.Reflection;

namespace ZoomOutPlugin
{
    public class ZoomOutMod : MiraPlugin
    {
        public override string Name => "Zoom Out Mod";
        public override string Version => "1.0.0";
        public override string Author => "chef457";
        public override string Description => "Zoom out mod for Mira API 4.0 - END key to toggle";

        private float defaultZoom = 3.5f;
        private float zoomedOut = 10f;
        private bool isZoomedOut = false;
        private Camera gameCamera;
        private CameraController cameraController;

        public override void Load()
        {
            Harmony.Patch(
                original: typeof(CameraController).GetMethod("LateUpdate", BindingFlags.Public | BindingFlags.Instance),
                postfix: new HarmonyLib.HarmonyMethod(typeof(ZoomOutMod), nameof(CameraUpdate_Postfix))
            );

            MiraDebug.Log("Zoom Out Mod loaded successfully!");
        }

        public override void Update()
        {
            if (Input.GetKeyDown(KeyCode.End))
            {
                ToggleZoom();
            }
        }

        private void ToggleZoom()
        {
            try
            {
                if (gameCamera == null)
                {
                    gameCamera = Camera.main;
                }

                if (cameraController == null)
                {
                    cameraController = FindObjectOfType<CameraController>();
                }

                if (cameraController != null && cameraController.cam != null)
                {
                    isZoomedOut = !isZoomedOut;
                    cameraController.cam.orthographicSize = isZoomedOut ? zoomedOut : defaultZoom;
                    MiraDebug.Log($"Zoom toggled: {(isZoomedOut ? "OUT (" + zoomedOut + ")" : "IN (" + defaultZoom + ")")}";
                }
            }
            catch (System.Exception ex)
            {
                MiraDebug.Warn($"Error toggling zoom: {ex.Message}");
            }
        }

        public static void CameraUpdate_Postfix(CameraController __instance)
        {
        }

        public override void Unload()
        {
            if (cameraController != null && cameraController.cam != null)
            {
                cameraController.cam.orthographicSize = 3.5f;
            }
            MiraDebug.Log("Zoom Out Mod unloaded!");
        }
    }
}