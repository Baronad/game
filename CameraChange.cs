using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    [Header("Kameror")]
    public Camera thirdPersonCamera;
    public Camera firstPersonCamera;

    [Header("Växlingsinställningar")]
    public KeyCode switchKey = KeyCode.C;   // Tryck C för att växla (eller ändra till valfri tangent)
    
    private Camera currentCamera;

    private void Start()
    {
        // Säkert startläge – bara en kamera aktiv
        thirdPersonCamera.enabled = true;
        firstPersonCamera.enabled = false;
        currentCamera = thirdPersonCamera;

        // Valfritt: lås musen i first person från början om du vill
        // Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            SwitchCamera();
        }

        // Bonus: stöd för tangent 1 och 2 (som du ville ha)
        if (Input.GetKeyDown(KeyCode.Alpha1)) // Tangent 1 → First Person
        {
            SwitchToFirstPerson();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) // Tangent 2 → Third Person
        {
            SwitchToThirdPerson();
        }
    }

    private void SwitchCamera()
    {
        if (currentCamera == thirdPersonCamera)
            SwitchToFirstPerson();
        else
            SwitchToThirdPerson();
    }

    private void SwitchToFirstPerson()
    {
        thirdPersonCamera.enabled = false;
        firstPersonCamera.enabled = true;
        currentCamera = firstPersonCamera;

        // Cursor.visible = false;
        // Cursor.lockState = CursorLockMode.Locked;
    }

    private void SwitchToThirdPerson()
    {
        firstPersonCamera.enabled = false;
        thirdPersonCamera.enabled = true;
        currentCamera = thirdPersonCamera;

        // Cursor.visible = true;
        // Cursor.lockState = CursorLockMode.None;
    }
}