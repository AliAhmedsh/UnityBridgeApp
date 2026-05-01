using UnityEngine;

public class NativeBridge : MonoBehaviour
{
    private Renderer cubeRenderer;

    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();
        InvokeRepeating("RotateCube", 0f, 0.02f);
    }

    void RotateCube()
    {
        transform.Rotate(0.5f, 1f, 0f);
    }

    // Called FROM React Native via SendMessage
    public void ChangeColor(string colorName)
    {
        switch (colorName)
        {
            case "red":
                cubeRenderer.material.color = Color.red; break;
            case "blue":
                cubeRenderer.material.color = Color.blue; break;
            case "green":
                cubeRenderer.material.color = Color.green; break;
            default:
                cubeRenderer.material.color = Color.white; break;
        }
        // Send message BACK to React Native
        NativeAPI.SendMessageToMobileApp("onColorChanged", "Color set to: " + colorName);
    }
}
