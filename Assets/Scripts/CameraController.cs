using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 2, -5);
    public float rotateSpeed = 5f;
    public float verticalSpeed = 2f;
    public float minYAngle = -20f;
    public float maxYAngle = 60f;

    public float zoomSpeed = 2f;
    public float minZoom = -8f;
    public float maxZoom = -2f;

    private float currentRotationY = 0f;
    private float currentRotationX = 20f;
    private float currentZoomZ;

    void Start()
    {
        currentZoomZ = offset.z;
    }

    void LateUpdate()
    {
        // 右クリック時のみ回転
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * rotateSpeed;
            float mouseY = -Input.GetAxis("Mouse Y") * verticalSpeed;

            currentRotationY += mouseX;
            currentRotationX += mouseY;
            currentRotationX = Mathf.Clamp(currentRotationX, minYAngle, maxYAngle);
        }

        // ホイールズーム
        float scroll = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        currentZoomZ += scroll;
        currentZoomZ = Mathf.Clamp(currentZoomZ, minZoom, maxZoom);

        // カメラ位置計算
        Quaternion rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0);
        Vector3 zoomOffset = new Vector3(offset.x, offset.y, currentZoomZ);

        if(player != null)
        {
        Vector3 desiredPosition = player.position + rotation * zoomOffset;
        transform.position = desiredPosition;
        transform.LookAt(player.position + Vector3.up * 1.5f);
        }
    }
}
