using TMPro;
using UnityEngine;

public class DroneAI : MonoBehaviour
{
    public float flyHeight = 3f;
    public float moveSpeed = 5f;
    public float attackRange = 5f;
    public float damage = 3f;
    public float attackInterval = 0.5f;

    private Vector3 wanderTarget;
    private float attackTimer = 0f;

    private void Start()
    {
        PickNewTarget();
    }

    private void Update()
    {
        // Rastgele gezme
        transform.position = Vector3.MoveTowards(transform.position, wanderTarget, moveSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, wanderTarget) < 0.5f)
        {
            PickNewTarget();
        }

        // Menzildeki en yakın kalbe 2 güçle vur
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            MatingHeart targetHeart = FindClosestHeartInRange();
            if (targetHeart != null)
            {
                targetHeart.TakeDamage(damage);
                Debug.DrawLine(transform.position, targetHeart.transform.position, Color.cyan, 0.2f);
                attackTimer = attackInterval;
            }
        }
    }

    private MatingHeart FindClosestHeartInRange()
    {
        MatingHeart closest = null;
        float minDist = attackRange;

        foreach (MatingHeart heart in MatingHeart.AllHearts)
        {
            float dist = Vector3.Distance(transform.position, heart.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = heart;
            }
        }
        return closest;
    }

    private void PickNewTarget()
    {
        wanderTarget = GameManager.Instance.GetRandomPointInArena();
        wanderTarget.y = flyHeight;
    }
}