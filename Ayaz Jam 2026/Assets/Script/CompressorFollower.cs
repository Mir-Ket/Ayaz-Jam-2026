using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CompressorFollower : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hoverHeight = 1.5f;   // Yerden ne kadar yukarıda süzülsün
    public float followSpeed = 12f;    // Fareyi takip etme (kayma) hızı

    [Header("Açı ve Dönüş Ayarları")]
    public Vector3 rotationOffset = new Vector3(45f, 180f, 0f); // İstediğin X, Y, Z açısı
    public bool faceMoveDirection = true;                     // True: Gittiği yöne döner + bu açıyı korur | False: Hep bu sabit açıda durur
    public float rotateSpeed = 10f;                           // Dönme yumuşaklığı

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
        transform.rotation = Quaternion.Euler(rotationOffset);
    }

    private void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Plane movePlane = new Plane(Vector3.up, new Vector3(0f, hoverHeight, 0f));
        Ray ray = cam.ScreenPointToRay(GetMousePosition());

        if (movePlane.Raycast(ray, out float enter))
        {
            Vector3 targetPos = ray.GetPoint(enter);
            Vector3 moveDir = targetPos - transform.position;
            moveDir.y = 0f;

            // Fareyi takip ederek kay
            transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

            if (faceMoveDirection)
            {
                if (moveDir.sqrMagnitude > 0.01f)
                {
                    Quaternion lookRot = Quaternion.LookRotation(moveDir.normalized);
                    Quaternion targetRot = lookRot * Quaternion.Euler(rotationOffset);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
                }
            }
            else
            {
                // Yöne dönmeden sadece Inspector'dan verdiğin sabit açıda dursun
                Quaternion targetRot = Quaternion.Euler(rotationOffset);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
            }
        }
    }

    private Vector3 GetMousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
            return Mouse.current.position.ReadValue();
        return Vector3.zero;
#else
        return Input.mousePosition;
#endif
    }
}