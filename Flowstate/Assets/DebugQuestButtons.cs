using UnityEngine;
using UnityEngine.InputSystem;

public class DebugQuestButtons : MonoBehaviour
{
    private InputAction primary;   // A button
    private InputAction secondary; // B button
    private InputAction grip;      // Grip
    private InputAction trigger;   // Trigger

    void OnEnable()
    {
        primary = new InputAction(binding: "<XRController>{RightHand}/primaryButton");
        secondary = new InputAction(binding: "<XRController>{RightHand}/secondaryButton");
        grip = new InputAction(binding: "<XRController>{RightHand}/gripPressed");
        trigger = new InputAction(binding: "<XRController>{RightHand}/trigger");

        primary.Enable();
        secondary.Enable();
        grip.Enable();
        trigger.Enable();
    }

    void Update()
    {
        if (primary.WasPressedThisFrame()) Debug.Log(">> A PRESSED");
        if (secondary.WasPressedThisFrame()) Debug.Log(">> B PRESSED");
        if (grip.WasPressedThisFrame()) Debug.Log(">> GRIP PRESSED");
        if (trigger.WasPressedThisFrame()) Debug.Log(">> TRIGGER PRESSED");
    }
}
