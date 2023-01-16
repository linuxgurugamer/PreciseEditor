using System;
using UnityEngine;
using KSP.UI.Screens;
using ToolbarControl_NS;
using static PreciseEditor.RegisterToolbar;

namespace PreciseEditor
{
    [KSPAddon (KSPAddon.Startup.EditorAny, false)]
	public class AppLauncherButton : MonoBehaviour
	{
        const string texPathDefault = "PreciseEditor/Textures/AppLauncherIcon";

        internal const string MODID = "PreciseEditor_NS";
        internal const string MODNAME = "Precise Editor";
        ToolbarControl toolbarControl;
        private const string BlizzyToolbarIconActive = texPathDefault;
        private const string BlizzyToolbarIconInactive = texPathDefault;
        private const string StockToolbarIconActive = texPathDefault;
        private const string StockToolbarIconInactive = texPathDefault;


        public static AppLauncherButton Instance;

        static string[] imgSuffixes = new string[] { ".png", ".jpg", ".gif", ".PNG", ".JPG", ".GIF" };

        //private ApplicationLauncherButton button = null;
        //private Texture2D texture = null;

        static void Toggle()
        {
            PreciseEditor.Instance.vesselWindow.Toggle();
        }
        private void Awake()
        {
            Log.Debug("AppLauncherButton.Awake");
            toolbarControl = gameObject.AddComponent<ToolbarControl>();
            toolbarControl.AddToAllToolbars(Toggle, Toggle,
                ApplicationLauncher.AppScenes.VAB | ApplicationLauncher.AppScenes.SPH,
                MODID,
                "PreciseEditorButton",
                StockToolbarIconActive,
                StockToolbarIconInactive,
                BlizzyToolbarIconActive,
                BlizzyToolbarIconInactive,
                MODNAME
            );
#if false
            if (AppLauncherButton.Instance == null)
            {
                GameEvents.onGUIApplicationLauncherReady.Add(this.OnGuiAppLauncherReady);
                Instance = this;
            }
#endif
        }
        private void OnDestroy()
        {
            if (toolbarControl != null)
                Destroy(toolbarControl);
            toolbarControl = null;
        }
#if false
        private void Start ()
		{
			if (button == null)
            {
				OnGuiAppLauncherReady();
			}
		}

		private void OnDestroy()
		{
			GameEvents.onGUIApplicationLauncherReady.Remove(this.OnGuiAppLauncherReady);
			if (this.button != null)
            {
				ApplicationLauncher.Instance.RemoveModApplication(this.button);
			}
            Destroy(texture);
            texture = null;
		}

        public static Boolean LoadImageFromFile(ref Texture2D texture, String fileNamePath)
        {
            Boolean blnReturn = false;

            try
            {
                string path = fileNamePath;

                if (!System.IO.File.Exists(fileNamePath))
                {
                    for (int i = 0; i < imgSuffixes.Length; i++)
                    {
                        if (System.IO.File.Exists(fileNamePath + imgSuffixes[i]))
                        {
                            path = fileNamePath + imgSuffixes[i];
                            break;
                        }
                    }
                }

                if (System.IO.File.Exists(path))
                {
                    try
                    {
                        texture.LoadImage(System.IO.File.ReadAllBytes(path));
                        blnReturn = true;
                    }
                    catch (Exception ex)
                    {
                        Log.Error("Failed to load the texture:" + path);
                        Log.Error(ex.Message);
                    }
                }
                else
                {
                    Log.Error("Cannot find texture to load:" + fileNamePath);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Failed to load (are you missing a file):" + fileNamePath);
                Log.Error(ex.Message);
            }

            return blnReturn;
        }

        Texture2D GetTexture(string path, bool b)
        {
            texture = new Texture2D(16, 16, TextureFormat.ARGB32, false);
            LoadImageFromFile(ref texture, KSPUtil.ApplicationRootPath + "GameData/" + path);

            return texture;
        }

        private void OnGuiAppLauncherReady()
		{
			if (this.button == null)
            {
				try
                {
					this.button = ApplicationLauncher.Instance.AddModApplication(
                        () => { PreciseEditor.Instance.vesselWindow.Toggle(); }, //RUIToggleButton.onTrue
                        () => {}, //RUIToggleButton.onFalse
                        () => {}, //RUIToggleButton.OnHover
                        () => {}, //RUIToggleButton.onHoverOut                                  
                        () => {}, //RUIToggleButton.onEnable
                        () => {}, //RUIToggleButton.onDisable
                        ApplicationLauncher.AppScenes.VAB | ApplicationLauncher.AppScenes.SPH,
                        GetTexture(texPathDefault, false)
					);
				}
                catch (Exception ex)
                {
					Log.Error("Error adding ApplicationLauncher button: " + ex.Message);
				}
			}

		}

		private void Update()
		{
			if (this.button == null)
            {
				return;
			}

			try
            {
				if (EditorLogic.fetch != null)
                {
                    if (this.button.enabled)
                    {
                        this.button.SetFalse();
                    }
                    else
                    {
                        this.button.SetTrue();
                    }
				}
                else if (this.button.enabled)
                {
					this.button.Disable();
				}
			}
            catch (Exception ex)
            {
				Log.Error ("Error updating ApplicationLauncher button: " + ex.Message);
			}
		}
#endif
    }
}