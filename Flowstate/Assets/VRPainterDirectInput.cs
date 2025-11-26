using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class VRPainterDirectInput : MonoBehaviour
{
    [Header("Brush")]
    public Transform paintTip;            // PaintTip on right controller
    public GameObject strokePrefab;       // StrokePrefab with LineRenderer + BrushStroke
    public Material[] brushMaterials;     // Color palette

    private BrushStroke currentStroke;
    private readonly List<GameObject> allStrokes = new List<GameObject>();
    private int currentColorIndex = 0;

    // Direct input actions for triggers only
    private InputAction rightTrigger;   // paint + part of color combo
    private InputAction leftTrigger;    // clear + part of color combo

    private bool isPainting = false;

    void OnEnable()
    {
        // Right trigger -> paint
        rightTrigger = new InputAction(
            type: InputActionType.Button,
            binding: "<XRController>{RightHand}/trigger");

        // Left trigger -> clear / color combo
        leftTrigger = new InputAction(
            type: InputActionType.Button,
            binding: "<XRController>{LeftHand}/trigger");

        rightTrigger.Enable();
        leftTrigger.Enable();
    }

    void OnDisable()
    {
        rightTrigger?.Disable();
        leftTrigger?.Disable();
    }

    void Update()
    {
        if (paintTip == null || strokePrefab == null)
            return;

        bool rightPressed = rightTrigger.WasPressedThisFrame();
        bool rightHeld = rightTrigger.IsPressed();
        bool rightReleased = rightTrigger.WasReleasedThisFrame();

        bool leftPressed = leftTrigger.WasPressedThisFrame();
        bool leftHeld = leftTrigger.IsPressed();

        // ---------- COLOR CHANGE ----------
        // Hold LEFT trigger and tap RIGHT trigger to change color
        if (leftHeld && rightPressed)
        {
            NextColor();
            return; // don't also start a stroke this frame
        }

        // ---------- CLEAR ----------
        // Tap LEFT trigger (without using it as a modifier)
        if (leftPressed && !rightHeld && !rightPressed)
        {
            ClearAllStrokes();
        }

        // ---------- PAINT ----------
        // Right trigger controls painting
        if (rightPressed)
            BeginStroke();

        if (rightHeld)
            ContinueStroke();

        if (rightReleased)
            EndStroke();
    }

    void BeginStroke()
    {
        isPainting = true;

        GameObject strokeObj = Instantiate(strokePrefab);
        allStrokes.Add(strokeObj);

        currentStroke = strokeObj.GetComponent<BrushStroke>();
        currentStroke.Init(paintTip.position);

        // Apply current color
        if (brushMaterials != null && brushMaterials.Length > 0)
        {
            int safeIndex = Mathf.Clamp(currentColorIndex, 0, brushMaterials.Length - 1);
            currentStroke.SetMaterial(brushMaterials[safeIndex]);
        }
    }

    void ContinueStroke()
    {
        if (!isPainting || currentStroke == null) return;
        currentStroke.AddPoint(paintTip.position);
    }

    void EndStroke()
    {
        isPainting = false;
        currentStroke = null;
    }

    public void ClearAllStrokes()
    {
        foreach (var strokeObj in allStrokes)
        {
            if (strokeObj != null)
                Destroy(strokeObj);
        }

        allStrokes.Clear();
        currentStroke = null;
        isPainting = false;

        Debug.Log("VRPainter: Cleared all strokes.");
    }

    public void NextColor()
    {
        if (brushMaterials == null || brushMaterials.Length == 0)
            return;

        currentColorIndex = (currentColorIndex + 1) % brushMaterials.Length;
        Debug.Log($"VRPainter: Switched to color index {currentColorIndex}");
    }
}
