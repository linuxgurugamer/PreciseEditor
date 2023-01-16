using UnityEngine;
using static PreciseEditor.RegisterToolbar;

namespace PreciseEditor
{
    [KSPAddon(KSPAddon.Startup.EditorAny, false)]
    public class PreciseEditor : MonoBehaviour
    {
        public static PreciseEditor Instance { get; private set; }

        public PartEditionWindow partEditionWindow = null;
        public VesselWindow vesselWindow = null;

        public void Start()
        {
            Instance = this;
            partEditionWindow = gameObject.AddComponent<PartEditionWindow>();
            vesselWindow = gameObject.AddComponent<VesselWindow>();
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                Part part = GetPartUnderCursor();
                if (part)
                {
                    partEditionWindow.Show(part);
                }
            }
        }

        public static Part GetPartUnderCursor()
        {
            if (EditorLogic.SelectedPart)
            {
                return EditorLogic.SelectedPart;
            }
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            EditorLogic editorLogic = EditorLogic.fetch;

            if (editorLogic && Physics.Raycast(ray, out RaycastHit rayCastHit, 1000f, LayerUtil.DefaultEquivalent))
            {
                Part part = editorLogic.ship.Parts.Find(p => p.gameObject == rayCastHit.transform.gameObject);
                if (part != null) return part;

                return FlightGlobals.GetPartUpwardsCached(rayCastHit.collider.gameObject);
            }

            return null;
        }
    }
}