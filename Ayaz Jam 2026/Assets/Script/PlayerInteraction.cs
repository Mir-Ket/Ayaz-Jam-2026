using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Kompresör Vuruş Hızı")]
    public float compressorFireInterval = 0.35f;
    private float compressorTimer = 0f;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;

        if (cam == null)
            Debug.LogError("Kamera bulunamadı! Main Camera objesinin Tag'ini 'MainCamera' yap.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            GameManager.Instance.AddMoney(1000);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            GameManager.Instance.ToggleCompressor();
        }

        if (GameManager.Instance.isCompressorActive)
        {
            compressorTimer -= Time.deltaTime;
            if (compressorTimer <= 0f)
            {
                if (TryHitHeart(GameManager.Instance.compressorPower))
                {
                    compressorTimer = compressorFireInterval;
                }
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                bool hitHeart = TryHitHeart(GameManager.Instance.clickPower);
                if (!hitHeart)
                {
                    Debug.Log("Tıklandı ama fare altında kalp (Collider) algılanmadı.");
                }
            }
        }
    }

    private bool TryHitHeart(float damage)
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        // RaycastAll: Önünde tavşan/zemin olsa bile içinden geçip kalbi bulur.
        // QueryTriggerInteraction.Collide: Collider'da "Is Trigger" açık olsa bile yakalar.
        RaycastHit[] hits = Physics.RaycastAll(ray, 500f, ~0, QueryTriggerInteraction.Collide);

        foreach (RaycastHit hit in hits)
        {
            MatingHeart heart = hit.collider.GetComponentInParent<MatingHeart>();
            if (heart != null)
            {
                heart.TakeDamage(damage);
                return true;
            }
        }
        return false;
    }
}