using UnityEngine;
using UnityEngine.Rendering.Universal; 
// Add the new Input System namespace
using UnityEngine.InputSystem; 

public class TorchController : MonoBehaviour
{
    [Header("Light Settings")]
    [SerializeField] private Light2D torchLight;
    [SerializeField] private bool startsOn = true;

    private void Start()
    {
        if (torchLight == null)
        {
            torchLight = GetComponent<Light2D>();
        }

        if (torchLight != null)
        {
            torchLight.enabled = startsOn;
        }
        else
        {
            Debug.LogError("TorchController: No Light2D component found or assigned!", this);
        }
    }

    private void Update()
    {
        // This is the New Input System equivalent of GetKeyDown(KeyCode.Space)
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ToggleTorch();
        }
    }

    private void ToggleTorch()
    {
        if (torchLight != null)
        {
            torchLight.enabled = !torchLight.enabled;
        }
    }
}