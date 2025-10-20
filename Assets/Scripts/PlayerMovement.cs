using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public Transform cameraTransform;
    public Collider moveLimitCollider;

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // カメラ基準で入力方向取得
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * moveZ + camRight * moveX;

        Vector3 move = moveDir * moveSpeed * Time.deltaTime;
        Vector3 nextPosition = rb.position + new Vector3(move.x, 0, move.z);

        if (IsInsideMoveLimit(nextPosition))
        {
            rb.MovePosition(nextPosition);
        }
        else
        {
            // 外に出そうなら、コライダー内の最近接点に強制移動
            Vector3 safePos = moveLimitCollider.ClosestPoint(nextPosition);
            rb.MovePosition(safePos);
        }

        // 移動しているときだけプレイヤーの向きを更新
        if (moveDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.1f);
        }

        // ジャンプ
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private bool IsInsideMoveLimit(Vector3 position)
    {
        if (moveLimitCollider == null) return true;
        Vector3 closest = moveLimitCollider.ClosestPoint(position);
        // カプセルの内側なら一致する。0.01fは誤差吸収用
        return Vector3.Distance(closest, position) < 0.01f;
    }
}
