using UnityEngine;
using ToolbarControl_NS;
using KSP_Log;


namespace PreciseEditor
{
    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    public class RegisterToolbar : MonoBehaviour
    {
        public static Log Log = null;
        public static void InitLog()
        {
            if (Log == null)
#if DEBUG
                Log = new Log("PreciseEditor", Log.LEVEL.INFO);
#else
          Log = new Log("PreciseEditor", Log.LEVEL.ERROR);
#endif
        }

        void Awake()
        {
            InitLog();
        }

        void Start()
        {
            ToolbarControl.RegisterMod(AppLauncherButton.MODID, AppLauncherButton.MODNAME);
        }
    }
}
