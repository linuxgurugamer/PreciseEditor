using UnityEngine;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TMPro;

using static PreciseEditor.RegisterToolbar;
using KSP.UI.Screens.DebugToolbar.Screens.Cheats;

namespace PreciseEditor
{


    public class PartEditionWindow : BaseWindow
    {
        private const string CFG_FILE = "PreciseEditor.cfg";
        private const int MAXLENGTH = 8;
        private const float LABEL_WIDTH = 75f;
        private const float LINE_HEIGHT = 25f;
        private const string FORMAT = "F4";

        private float deltaPosition = 0.2f;
        private float deltaRotation = 15f;
        private Part part = null;
        private Part newPart = null;
        private Vector3 position;
        private Quaternion partRotation;
        private Space referenceSpace = Space.World;
        private bool compoundTargetSelected = false;
        private bool showAttachment = false;
        internal static bool showColliders = false;
        private AttachmentWindow attachmentWindow = null;
        private ColliderWindow colliderWindow = null;
        private AxisLines axisLines = null;

        #region Stack
        Stack<StackRec> stack = new Stack<StackRec>();

        void ClearStack()
        {
            stack.Clear();
        }

        void PushRot()
        {
            Vector3 vector = partRotation.eulerAngles;
            Log.Info("Pushrot, vector: " + vector);

            stack.Push(new StackRec(RECTYPE.quaternion, partRotation));
            //stack.Push(new StackRec(RECTYPE.rot, vector));
        }
        void PushPos()
        {
            Vector3 position = PartUtil.GetPosition(part, referenceSpace, compoundTargetSelected);
            stack.Push(new StackRec(RECTYPE.pos, position));
        }

        void PushDeltaPos()
        {
            stack.Push(new StackRec(RECTYPE.deltaPos, deltaPosition));
        }

        void PushDeltaRot()
        {
            stack.Push(new StackRec(RECTYPE.deltaRot, deltaRotation));
        }

        StackRec Pop(out RECTYPE type)
        {
            StackRec rec = stack.Pop();
            type = rec.type;
            return rec;
        }
        #endregion

        public PartEditionWindow()
        {
            Log.Info("PartEditionWinddow instantiator");
            dialogRect = new Rect(0.5f, 0.75f, 825f, 175f);
        }

        public void Start()
        {
            attachmentWindow = gameObject.AddComponent<AttachmentWindow>();
            colliderWindow = gameObject.AddComponent<ColliderWindow>();
            axisLines = gameObject.AddComponent<AxisLines>();
        }

        public void Update()
        {
            if (IsVisible() || attachmentWindow.IsVisible() || colliderWindow.IsVisible())
            {
                if (ValidatePart())
                {
                    position = PartUtil.GetPosition(part, referenceSpace, compoundTargetSelected);
                    partRotation = PartUtil.GetRotation(part, referenceSpace, compoundTargetSelected);
                    axisLines.UpdateAxis(part, referenceSpace, compoundTargetSelected);
                }
            }
        }

        Sprite copySprite = null, pasteSprite, closedLockSprite, openLockSprite;
        Sprite plusMinusSprite, undoSprite;

        //        using UnityEngine;
        //using System.Collections;
        //using System.IO;

        void LoadSprites()
        {
            if (copySprite == null)
            {
                string prefix = KSPUtil.ApplicationRootPath + "GameData/PreciseEditor/Textures/";

                copySprite = IMG2Sprite.instance.LoadNewSprite(prefix + "copy.png");
                pasteSprite = IMG2Sprite.instance.LoadNewSprite(prefix + "paste.png");

                closedLockSprite = IMG2Sprite.instance.LoadNewSprite(prefix + "closedLock.png");
                openLockSprite = IMG2Sprite.instance.LoadNewSprite(prefix + "openLock.png");

                plusMinusSprite = IMG2Sprite.instance.LoadNewSprite(prefix + "PlusMinus.png");
                undoSprite = IMG2Sprite.instance.LoadNewSprite(prefix + "undo.png");
            }
        }


        DialogGUIButton buttonPasteRot, buttonPastePos, buttonRotLock, buttonPosLock;

        void InitDialog()
        {
            DialogGUISpace spaceAxisLeft = new DialogGUISpace(30f);
            DialogGUISpace spaceAxisCenter = new DialogGUISpace(115f);
            DialogGUISpace spaceAxisRight = new DialogGUISpace(110f);
            DialogGUISpace spaceTransform = new DialogGUISpace(15f);
            DialogGUISpace spaceTransformRight = new DialogGUISpace(70f);
            DialogGUIButton buttonReferenceSpace = new DialogGUIButton(GetReferenceSpaceLabel, ToggleReferenceSpace, 100f, LINE_HEIGHT, false);
            DialogGUILabel labelX = new DialogGUILabel(FormatLabel("X"), LINE_HEIGHT);
            DialogGUILabel labelY = new DialogGUILabel(FormatLabel("Y"), LINE_HEIGHT);
            DialogGUILabel labelZ = new DialogGUILabel(FormatLabel("Z"), LINE_HEIGHT);
            DialogGUILabel labelMinusPlus = new DialogGUILabel(FormatLabel("- / +"), LINE_HEIGHT);
            DialogGUILabel labelPosition = new DialogGUILabel(FormatLabel("Position"), LABEL_WIDTH);
            DialogGUILabel labelRotation = new DialogGUILabel(FormatLabel("Rotation"), LABEL_WIDTH);
            DialogGUITextInput inputPositionX = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetPosition(0, value); }, delegate { return GetPosition(0); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUITextInput inputPositionY = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetPosition(1, value); }, delegate { return GetPosition(1); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUITextInput inputPositionZ = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetPosition(2, value); }, delegate { return GetPosition(2); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUITextInput inputDeltaPosition = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetDeltaPosition(value); }, delegate { return deltaPosition.ToString(FORMAT); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUITextInput inputRotationX = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetRotation(0, value); }, delegate { return GetRotation(0); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUITextInput inputRotationY = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetRotation(1, value); }, delegate { return GetRotation(1); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUITextInput inputRotationZ = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetRotation(2, value); }, delegate { return GetRotation(2); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUITextInput inputDeltaRotation = new DialogGUITextInput("", false, MAXLENGTH, delegate (string value) { return SetDeltaRotation(value); }, delegate { return deltaRotation.ToString(FORMAT); }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUIButton buttonPosXMinus = new DialogGUIButton("-", delegate { Translate(0, true); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonPosXPlus = new DialogGUIButton("+", delegate { Translate(0, false); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonPosYMinus = new DialogGUIButton("-", delegate { Translate(1, true); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonPosYPlus = new DialogGUIButton("+", delegate { Translate(1, false); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonPosZMinus = new DialogGUIButton("-", delegate { Translate(2, true); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonPosZPlus = new DialogGUIButton("+", delegate { Translate(2, false); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonDeltaPosDiv = new DialogGUIButton("/10", delegate { SetDeltaPosition((deltaPosition / 10).ToString()); }, 35f, LINE_HEIGHT, false);
            DialogGUIButton buttonDeltaPosMult = new DialogGUIButton("×10", delegate { SetDeltaPosition((deltaPosition * 10).ToString()); }, 35f, LINE_HEIGHT, false);
            DialogGUIButton buttonRotXMinus = new DialogGUIButton("-", delegate { Rotate(0, true); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonRotXPlus = new DialogGUIButton("+", delegate { Rotate(0, false); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonRotYMinus = new DialogGUIButton("-", delegate { Rotate(1, true); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonRotYPlus = new DialogGUIButton("+", delegate { Rotate(1, false); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonRotZMinus = new DialogGUIButton("-", delegate { Rotate(2, true); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonRotZPlus = new DialogGUIButton("+", delegate { Rotate(2, false); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonDeltaRotDiv = new DialogGUIButton("/10", delegate { SetDeltaRotation((deltaRotation / 10).ToString()); }, 35f, LINE_HEIGHT, false);
            DialogGUIButton buttonDeltaRotMult = new DialogGUIButton("×10", delegate { SetDeltaRotation((deltaRotation * 10).ToString()); }, 35f, LINE_HEIGHT, false);

            DialogGUIButton buttonCopyRot = new DialogGUIButton(copySprite, delegate { CopyRot(); }, LINE_HEIGHT, LINE_HEIGHT, false);
            buttonPasteRot = new DialogGUIButton(pasteSprite, delegate { PasteRot(); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUIButton buttonCopyPos = new DialogGUIButton(copySprite, delegate { CopyPos(); }, LINE_HEIGHT, LINE_HEIGHT, false);
            buttonPastePos = new DialogGUIButton(pasteSprite, delegate { PastePos(); }, LINE_HEIGHT, LINE_HEIGHT, false);

            buttonRotLock = new DialogGUIButton(lockRot ? closedLockSprite : openLockSprite, delegate { ToggleRotLock(); }, LINE_HEIGHT, LINE_HEIGHT, false);
            buttonPosLock = new DialogGUIButton(lockPos ? closedLockSprite : openLockSprite, delegate { TogglePosLock(); }, LINE_HEIGHT, LINE_HEIGHT, false);

            DialogGUIButton buttonUndo = new DialogGUIButton(undoSprite, delegate { Undo(); }, LINE_HEIGHT, LINE_HEIGHT, false);
            DialogGUITextInput undoCount= new DialogGUITextInput("", false, 3, delegate (string value) { return null; }, delegate { return "(" +stack.Count.ToString()+")"; }, TMP_InputField.ContentType.DecimalNumber, LINE_HEIGHT);
            DialogGUISpace spaceUndo= new DialogGUISpace(30f);


            DialogGUIButton buttonZeroRot = new DialogGUIButton("Zero", delegate { RotateZero(); }, 70f, LINE_HEIGHT, false);

            DialogGUIToggleButton toggleButtonAttachment = new DialogGUIToggleButton(showAttachment, "Attachment Rules", delegate { ToggleAttachment(); }, -1, LINE_HEIGHT);
            DialogGUIToggleButton toggleButtonColliders = new DialogGUIToggleButton(showColliders, "Colliders", delegate { ToggleColliders(); }, -1, LINE_HEIGHT);


            DialogGUIToggleButton buttonApply = new DialogGUIToggleButton(showColliders, "Apply", delegate { ToggleColliders(); }, -1, LINE_HEIGHT);


            DialogGUISpace spaceToCenter = new DialogGUISpace(-1);
            DialogGUIButton buttonClose = new DialogGUIButton("Close", delegate { CloseWindow(); }, 140f, LINE_HEIGHT, true);

            List<DialogGUIBase> dialogGUIBaseList = new List<DialogGUIBase>
            {
                new DialogGUIHorizontalLayout(TextAnchor.MiddleCenter, buttonReferenceSpace, spaceAxisLeft, labelX, spaceAxisCenter,
                    labelY, spaceAxisCenter, labelZ, spaceAxisRight, labelMinusPlus, spaceTransformRight, buttonUndo, undoCount, spaceUndo),
                new DialogGUIHorizontalLayout(TextAnchor.MiddleCenter, labelPosition, buttonPosXMinus, inputPositionX, buttonPosXPlus,
                    spaceTransform, buttonPosYMinus, inputPositionY, buttonPosYPlus, spaceTransform, buttonPosZMinus, inputPositionZ,
                    buttonPosZPlus, spaceTransform, buttonDeltaPosDiv, inputDeltaPosition, buttonDeltaPosMult, buttonCopyPos, buttonPastePos, buttonPosLock, spaceTransformRight),
                new DialogGUIHorizontalLayout(TextAnchor.MiddleCenter, labelRotation, buttonRotXMinus, inputRotationX, buttonRotXPlus,
                    spaceTransform, buttonRotYMinus, inputRotationY, buttonRotYPlus, spaceTransform, buttonRotZMinus, inputRotationZ,
                    buttonRotZPlus, spaceTransform, buttonDeltaRotDiv, inputDeltaRotation, buttonDeltaRotMult, buttonCopyRot, buttonPasteRot,buttonRotLock, buttonZeroRot)
            };
            if (part.isCompund)
            {
                DialogGUILabel labelCompound = new DialogGUILabel(FormatLabel("Anchor"), LABEL_WIDTH);
                DialogGUIButton buttonCompound = new DialogGUIButton(GetCompoundLabel, ToggleCompound, 100f, LINE_HEIGHT, false);
                dialogGUIBaseList.Add(new DialogGUIHorizontalLayout(TextAnchor.MiddleCenter, labelCompound, buttonCompound));
            }
            dialogGUIBaseList.Add(new DialogGUIHorizontalLayout(toggleButtonAttachment, buttonApply, toggleButtonColliders));
            dialogGUIBaseList.Add(new DialogGUIHorizontalLayout(spaceToCenter, buttonClose, spaceToCenter));

            string windowTitle = FormatLabel("Precise Editor - ") + part.partInfo.title;
            dialog = new MultiOptionDialog("partEditionDialog", "", windowTitle, HighLogic.UISkin, dialogRect, new DialogGUIVerticalLayout(dialogGUIBaseList.ToArray()));
            Hide();
            popupDialog = PopupDialog.SpawnPopupDialog(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), dialog, false, HighLogic.UISkin, false);
            popupDialog.onDestroy.AddListener(SaveWindowPosition);
            popupDialog.onDestroy.AddListener(RemoveControlLock);
            popupDialog.onDestroy.AddListener(OnPopupDialogDestroy);

            SetTextInputColor(inputPositionX, axisLines.red);
            SetTextInputColor(inputPositionY, axisLines.green);
            SetTextInputColor(inputPositionZ, axisLines.cyan);
            SetTextInputColor(inputRotationX, axisLines.red);
            SetTextInputColor(inputRotationY, axisLines.green);
            SetTextInputColor(inputRotationZ, axisLines.cyan);

            SetTextInputListeners(inputPositionX);
            SetTextInputListeners(inputPositionY);
            SetTextInputListeners(inputPositionZ);
            SetTextInputListeners(inputRotationX);
            SetTextInputListeners(inputRotationY);
            SetTextInputListeners(inputRotationZ);
            SetTextInputListeners(inputDeltaPosition);
            SetTextInputListeners(inputDeltaRotation);

            axisLines.Show(part, referenceSpace, compoundTargetSelected);

        }

        public void Show(Part part)
        {
            if (IsVisible())
            {
                Hide();
                newPart = part;
                return;
            }
            this.part = part;
            ClearStack();
            LoadCfgFile();
            LoadSprites();

            InitDialog();

            if (showAttachment)
            {
                attachmentWindow.Show(part);
            }

            if (showColliders)
            {
                colliderWindow.Show(part);
            }

            //axisLines.Show(part, referenceSpace, compoundTargetSelected);
        }

        private string GetCfgPath()
        {
            return KSPUtil.ApplicationRootPath + "GameData/PreciseEditor/PluginData/" + CFG_FILE;
        }

        string[] Load_Cfg_File()
        {
            string[] lines;

            string filePath = GetCfgPath();
            if (File.Exists(filePath))
                lines = System.IO.File.ReadAllLines(filePath);
            else
            {
                lines = new string[4];
                lines[0] = "ANCHOR = source";
                lines[1] = "DELTA_POSITION = 0.2000";
                lines[2] = "DELTA_ROTATION = 15.0000";
                lines[3] = "REFERENCE_SPACE = absolute";
            }

            return lines;
        }
        private void LoadCfgFile()
        {
            var lines = Load_Cfg_File();

            foreach (string line in lines)
            {
                string formattedLine = line.Replace(" ", "");
                string[] splittedLine = formattedLine.Split('=');
                string key = splittedLine[0];
                string value = splittedLine[1];
                switch (key)
                {
                    case "ANCHOR":
                        compoundTargetSelected = (value == "target");
                        break;
                    case "DELTA_POSITION":
                        deltaPosition = float.Parse(value);
                        break;
                    case "DELTA_ROTATION":
                        deltaRotation = float.Parse(value);
                        break;
                    case "REFERENCE_SPACE":
                        referenceSpace = (value == "absolute") ? Space.World : Space.Self;
                        break;
                }
            }
        }

        private void SaveCfgValue(string key, string value)
        {
            string filePath = GetCfgPath();
            //string[] lines = System.IO.File.ReadAllLines(filePath);

            var lines = Load_Cfg_File();

            int lineNumber = 0;

            foreach (string line in lines)
            {
                string formattedLine = line.Replace(" ", "");
                string[] splittedLine = formattedLine.Split('=');

                if (splittedLine[0] == key)
                {
                    lines[lineNumber] = key + " = " + value;
                    break;
                }
                lineNumber++;
            }

            System.IO.File.WriteAllLines(filePath, lines);
        }

        bool dialogRefreshInProgress = false;
        private void OnPopupDialogDestroy()
        {
            if (dialogRefreshInProgress)
            {
                dialogRefreshInProgress = false;
                return;
            }
            axisLines.Hide();
            if (newPart)
            {
                Show(newPart);
                newPart = null;
            }
        }

        private string GetReferenceSpaceLabel()
        {
            return (referenceSpace == Space.Self) ? "Local" : "Absolute";
        }

        private void ToggleReferenceSpace()
        {
            referenceSpace = (referenceSpace == Space.World) ? Space.Self : Space.World;
            SaveCfgValue("REFERENCE_SPACE", (referenceSpace == Space.Self) ? "local" : "absolute");
        }

        private string GetCompoundLabel()
        {
            return compoundTargetSelected ? "Target" : "Source";
        }

        private void ToggleCompound()
        {
            CompoundPart compoundPart = (CompoundPart)part;
            if (compoundTargetSelected || compoundPart.target != null)
            {
                compoundTargetSelected = !compoundTargetSelected;
            }
            SaveCfgValue("ANCHOR", compoundTargetSelected ? "target" : "source");
        }

        private bool ToggleAttachment()
        {
            showAttachment = !showAttachment;

            if (showAttachment)
            {
                attachmentWindow.Show(part);
            }
            else
            {
                attachmentWindow.Hide();
            }

            return showAttachment;
        }

        private bool ToggleColliders()
        {
            showColliders = !showColliders;

            if (showColliders)
            {
                colliderWindow.Show(part);
            }
            else
            {
                colliderWindow.Hide();
            }

            return showColliders;
        }

        private void CloseWindow()
        {
            part = null;
            axisLines.Hide();
            attachmentWindow.Hide();
            colliderWindow.Hide();
            Hide();
        }

        private bool ValidatePart()
        {
            bool partValid = (part != null);

            if (!partValid)
            {
                axisLines.Hide();
                attachmentWindow.Hide();
                colliderWindow.Hide();
                Hide();
            }

            return partValid;
        }

        private string GetPartName()
        {
            return part.partInfo.title;
        }

        private GameObject FindChildGameObjectByName(GameObject parent, string name)
        {
            Transform[] transforms = parent.transform.GetComponentsInChildren<Transform>(true);
            foreach (Transform transform in transforms)
            {
                if (transform.gameObject.name == name)
                {
                    return transform.gameObject;
                }
            }

            return null;
        }

        private string SetPosition(int vectorIndex, string value)
        {
            PushPos();

            Vector3 newPosition = GetWorldPositionToBeSet(vectorIndex, value);
            Vector3 oldPosition = PartUtil.GetPosition(part, Space.World, compoundTargetSelected);
            Bounds partBounds;

            if (PartUtil.IsTargetActive(part, compoundTargetSelected))
            {
                partBounds = FindChildGameObjectByName(part.gameObject, "obj_targetCollider").GetComponent<Collider>().bounds;
            }
            else
            {
                partBounds = part.collider.bounds;
            }

            if (!AreBoundsOutOfHangarBounds(partBounds))
            {
                Vector3 boundsOffset = partBounds.center - oldPosition;

                partBounds.center = newPosition + boundsOffset;
                if (AreBoundsOutOfHangarBounds(partBounds))
                {
                    return value;
                }
            }
            if (newPosition == oldPosition)
            {
                return value;
            }

            if (part.isCompund)
            {
                CompoundPartTransform.SetWorldPosition((CompoundPart)part, newPosition, compoundTargetSelected);
            }
            else
            {
                PartTransform.SetWorldPosition(part, newPosition);
            }

            return value;
        }

        private Vector3 GetWorldPositionToBeSet(int vectorIndex, string value)
        {
            float fValue = float.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
            Vector3 position = PartUtil.GetPosition(part, referenceSpace, compoundTargetSelected);
            position[vectorIndex] = fValue;

            return (referenceSpace == Space.Self && part.parent != null) ? part.parent.transform.TransformPoint(position) : position;
        }

        private bool AreBoundsOutOfHangarBounds(Bounds bounds)
        {
            Bounds editorBounds = EditorBounds.Instance.constructionBounds;

            return !(editorBounds.Contains(bounds.min) && editorBounds.Contains(bounds.max));
        }

        private string GetPosition(int vectorIndex)
        {
            return position[vectorIndex].ToString(FORMAT);
        }

        private string SetRotation(int vectorIndex, string value, bool saveCurrent = true)
        {
            if (saveCurrent)
                PushRot();

            float fValue = float.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
            Quaternion rotation = PartUtil.GetRotation(part, referenceSpace, compoundTargetSelected);
            Vector3 partEulerAngles = rotation.eulerAngles;

            Vector3 eulerAngles = new Vector3(0, 0, 0);
            if (vectorIndex == 2 && EditorDriver.editorFacility == EditorFacility.VAB)
            {
                eulerAngles[vectorIndex] = partEulerAngles[vectorIndex];
            }
            else
            {
                if (vectorIndex == 1)
                    eulerAngles[vectorIndex] = fValue - partEulerAngles[vectorIndex];
                else
                    eulerAngles[vectorIndex] = partEulerAngles[vectorIndex] - fValue;
            }

            if (part.isCompund)
            {
                CompoundPartTransform.Rotate((CompoundPart)part, eulerAngles, referenceSpace, compoundTargetSelected);
            }
            else
            {
                PartTransform.Rotate(part, eulerAngles, referenceSpace);
            }
            
            return value;
        }

        private string GetRotation(int vectorIndex)
        {           
            return partRotation.eulerAngles[vectorIndex].ToString(FORMAT);
        }

        private string SetDeltaPosition(string value)
        {
            PushDeltaPos();
            deltaPosition = float.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
            SaveCfgValue("DELTA_POSITION", deltaPosition.ToString(FORMAT));
            return value;
        }

        private string SetDeltaRotation(string value)
        {
            PushDeltaRot();
            deltaRotation = float.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
            SaveCfgValue("DELTA_ROTATION", deltaRotation.ToString(FORMAT));
            return value;
        }

        private void Translate(int vectorIndex, bool inverse)
        {
            float offset = inverse ? -deltaPosition : deltaPosition;
            Vector3 position = PartUtil.GetPosition(part, referenceSpace, compoundTargetSelected);
            float currentValue = position[vectorIndex];
            float newValue = currentValue + offset;
            SetPosition(vectorIndex, newValue.ToString());
        }

        // 
        // Copy/Paste code
        //
        string rot0 = null, rot1, rot2;
        Quaternion savedRot;
        bool rotClipboard = false;

        string pos0 = null, pos1, pos2;
        bool posClickboard = false;

        bool lockRot = false;
        bool lockPos = false;

        private void CopyRot()
        {
            if (!lockRot)
            {
                rotClipboard = true;
                savedRot = partRotation;
                rot0 = GetRotation(0);
                rot1 = GetRotation(1);
                rot2 = GetRotation(2);
                Log.Info("CopyRot, rot0: " + rot0 + ", rot1: " + rot1 + ", rot2: " + rot2);
            }
            else
                ScreenMessages.PostScreenMessage("Rotation clipboard is locked", 5);

        }
        private void PasteRot()
        {
            if (rot0 != null)
            {
                Log.Info("PasteRot, rot0: " + rot0 + ", rot1: " + rot1 + ", rot2: " + rot2);
                part.transform.rotation = savedRot;
                PartTransform.UpdateEditorGizmo(part);
                GameEvents.onEditorPartEvent.Fire(ConstructionEventType.PartRotated, part);

                return;
                SetRotation(0, rot0);
                SetRotation(1, rot1, false);
                SetRotation(2, rot2, false);
                //rot0 = null;
            }
        }

        private void CopyPos()
        {
            if (!lockPos)
            {
                posClickboard = true;
                pos0 = GetPosition(0);
                pos1 = GetPosition(1);
                pos2 = GetPosition(2);
                Log.Info("CopyPos, pos0: " + pos0 + ", pos1: " + pos1 + ", pos2: " + pos2);
            }
            else
                ScreenMessages.PostScreenMessage("Position clipboard is locked", 5);

        }

        private void PastePos()
        {
            if (pos0 != null)
            {
                SetPosition(0, pos0);
                SetPosition(1, pos1);
                SetPosition(2, pos2);
                //pos0 = null;
            }
        }

        private void ToggleRotLock()
        {
            if (rotClipboard)
            {
                lockRot = !lockRot;
                buttonRotLock.image = lockRot ? closedLockSprite : openLockSprite;
                dialogRefreshInProgress = true;
                SaveWinPos();
                InitDialog();
            }
            else
                ScreenMessages.PostScreenMessage("No data in clipboard to locked", 5);
        }

        private void TogglePosLock()
        {
            if (posClickboard)
            {
                lockPos = !lockPos;
                buttonPosLock.image = lockPos ? closedLockSprite : openLockSprite;
                dialogRefreshInProgress = true;
                SaveWinPos();
                InitDialog();
            }
            else
                ScreenMessages.PostScreenMessage("No data in clipboard to locked", 5);
        }
        //
        // End of Copy/Paste code
        //

        private void Undo()
        {
            if (stack.Count == 0)
                return;

            Log.Info("stack.Count: " + stack.Count);

            var r = stack.Pop();
            Log.Info("type: " + r.type.ToString());
            switch (r.type)
            {
                case RECTYPE.pos:
                    if (part.isCompund)
                    {
                        CompoundPartTransform.SetWorldPosition((CompoundPart)part, r.vector, compoundTargetSelected);
                    }
                    else
                    {
                        PartTransform.SetWorldPosition(part, r.vector);
                    }

                    break;
                case RECTYPE.rot:
                    Log.Info("Undo, vector: " + r.vector);
                    part.transform.rotation = Quaternion.Euler( r.vector);
                    PartTransform.UpdateEditorGizmo(part);
                    GameEvents.onEditorPartEvent.Fire(ConstructionEventType.PartRotated, part);
                    break;
#if false
                    if (part.isCompund)
                    {
                        CompoundPartTransform.Rotate((CompoundPart)part, r.vector, referenceSpace, compoundTargetSelected);
                    }
                    else
                    {
                        PartTransform.Rotate(part, r.vector, referenceSpace);
                    }
                    break;
#endif
                case RECTYPE.quaternion:
                    part.transform.rotation = r.quat;
                    PartTransform.UpdateEditorGizmo(part);
                    GameEvents.onEditorPartEvent.Fire(ConstructionEventType.PartRotated, part);

                    break;

                    //SetRotation(0, r.vector.x.ToString(), false);
                    //SetRotation(1, r.vector.y.ToString(), false);
                    //SetRotation(2, r.vector.z.ToString(), false);
                    break;
                case RECTYPE.deltaPos:
                    deltaPosition = r.delta;
                    SaveCfgValue("DELTA_POSITION", deltaPosition.ToString(FORMAT));
                    break;
                case RECTYPE.deltaRot:
                    deltaRotation = r.delta;
                    SaveCfgValue("DELTA_ROTATION", deltaRotation.ToString(FORMAT));
                    break;
            }
        }

        private void RotateZero()
        {
            for (int i = 0; i < 3; i++)
            {
                SetRotation(0, "0");
                SetRotation(1, "0");
                SetRotation(2, "0");
            }
        }
        private void Rotate(int vectorIndex, bool inverse)
        {
            PushRot();
            Vector3 eulerAngles = new Vector3(0, 0, 0);
            eulerAngles[vectorIndex] = inverse ? -deltaRotation : deltaRotation;

            if (part.isCompund)
            {
                CompoundPartTransform.Rotate((CompoundPart)part, eulerAngles, referenceSpace, compoundTargetSelected);
            }
            else
            {
                PartTransform.Rotate(part, eulerAngles, referenceSpace);
            }
        }
    }
}