using UnityEngine;


public class Crouch : MonoBehaviour
{
    public CharacterController controller;
    private float originalHeight;
    private float originalCenterY;
    public float reducedHeight = 1.0f;
    public float crouchSpeed = 10f;


    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;
        originalCenterY = controller.center.y;  // Spara original center
    }

    void Update()
    {
        float targetHeight = Input.GetKey(KeyCode.LeftControl) ? reducedHeight : originalHeight;
        float targetCenterY = targetHeight * 0.5f;  // Centret är alltid halva höjden

        // Smooth ändring
        controller.height = Mathf.Lerp(controller.height, targetHeight, crouchSpeed * Time.deltaTime);
        controller.center = new Vector3(
            controller.center.x,
            Mathf.Lerp(controller.center.y, targetCenterY, crouchSpeed * Time.deltaTime),
            controller.center.z
        );
    }
}