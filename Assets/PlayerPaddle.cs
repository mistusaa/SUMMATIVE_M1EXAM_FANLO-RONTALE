using UnityEngine;

public class PlayerPaddle : MonoBehaviour
{
    public float moveSpeed = 10f;   // Speed of paddle

    private float fixedY;  // Store Y position
    private float fixedZ;  // Store Z position

    // Boundaries
    private float minX = 474.1f;
    private float maxX = 626.4f;

    void Start()
    {
        // Save the starting Y and Z so the paddle doesn’t sink or fly away
        fixedY = transform.position.y;
        fixedZ = transform.position.z;
    }

    void Update()
    {
        // Get horizontal input (A/D or Left/Right arrows)
        float move = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;

        // Apply movement along X axis
        float newX = transform.position.x + move;

        // Clamp X so paddle stays between 474.1 and 626.4
        newX = Mathf.Clamp(newX, minX, maxX);

        // Update paddle position, keep Y and Z fixed
        transform.position = new Vector3(newX, fixedY, fixedZ);
    }
}
