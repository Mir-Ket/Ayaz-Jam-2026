using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RabbitAI : MonoBehaviour
{
    public static List<RabbitAI> AllRabbits = new List<RabbitAI>();

    public enum State { Wandering, SeekingMate, Mating }
    public State currentState = State.Wandering;

    [Header("Hareket ve Çiftleşme")]
    public float moveSpeed = 3.5f;
    public float mateDetectRadius = 8f;
    public float mateTriggerDistance = 1.4f;
    public float growDuration = 10f;
    public float mateCooldownTime = 20f;
    public float cancelCooldownTime = 4f;

    [Header("Durum Bilgisi")]
    public bool isAdult = true;
    private float cooldownTimer = 0f;
    private RabbitAI targetMate;
    private Vector3 adultScale;
    private NavMeshAgent agent;

    private void Awake()
    {
        adultScale = transform.localScale;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
    }

    private void OnEnable() => AllRabbits.Add(this);
    private void OnDisable() => AllRabbits.Remove(this);

    private void Start()
    {
        PickNewWanderTarget();
    }

    public void InitializeAsBaby()
    {
        isAdult = false;
        transform.localScale = adultScale * 0.4f;

        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
            rend.material.color = Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.7f, 1f);

        StartCoroutine(GrowUpRoutine());
    }

    private IEnumerator GrowUpRoutine()
    {
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;

        while (elapsed < growDuration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, adultScale, elapsed / growDuration);
            yield return null;
        }

        transform.localScale = adultScale;
        isAdult = true;
    }

    private void Update()
    {
        if (!agent.isOnNavMesh) return;

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (currentState == State.Mating)
            return;

        // Korkuluk tam üstüne konduysa alan dışına kaç
        if (AvoidScarecrows())
            return;

        if (CanMate())
        {
            FindNearestMate();
        }

        if (currentState == State.SeekingMate)
        {
            if (targetMate == null || !targetMate.CanMate())
            {
                targetMate = null;
                currentState = State.Wandering;
                PickNewWanderTarget();
                return;
            }

            agent.SetDestination(targetMate.transform.position);

            if (Vector3.Distance(transform.position, targetMate.transform.position) <= mateTriggerDistance)
            {
                StartMating(targetMate);
            }
        }
        else // Wandering
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f)
            {
                PickNewWanderTarget();
            }
        }
    }

    public bool CanMate()
    {
        return isAdult && cooldownTimer <= 0f && currentState != State.Mating;
    }

    private void FindNearestMate()
    {
        RabbitAI closest = null;
        float minDist = mateDetectRadius;

        foreach (RabbitAI other in AllRabbits)
        {
            if (other == this || !other.CanMate()) continue;
            if (IsInsideAnyScarecrow(other.transform.position)) continue;

            float dist = Vector3.Distance(transform.position, other.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = other;
            }
        }

        if (closest != null)
        {
            targetMate = closest;
            currentState = State.SeekingMate;
        }
    }

    private void StartMating(RabbitAI partner)
    {
        if (currentState == State.Mating || partner.currentState == State.Mating) return;

        StopForMating();
        partner.StopForMating();

        Vector3 heartPos = (transform.position + partner.transform.position) / 2f + Vector3.up * 1.5f;
        GameObject heartObj = Instantiate(GameManager.Instance.heartPrefab, heartPos, Quaternion.identity);
        heartObj.GetComponent<MatingHeart>().Setup(this, partner);
    }

    public void StopForMating()
    {
        currentState = State.Mating;
        targetMate = null;
        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    public void FinishMating(bool wasSuccessful)
    {
        currentState = State.Wandering;
        cooldownTimer = wasSuccessful ? mateCooldownTime : cancelCooldownTime;
        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            PickNewWanderTarget();
        }
    }

    private bool AvoidScarecrows()
    {
        foreach (Scarecrow sc in Scarecrow.AllScarecrows)
        {
            float dist = Vector3.Distance(transform.position, sc.transform.position);
            if (dist < sc.repelRadius)
            {
                Vector3 awayDir = (transform.position - sc.transform.position).normalized;
                awayDir.y = 0f;
                if (awayDir == Vector3.zero) awayDir = Vector3.forward;

                Vector3 escapeTarget = sc.transform.position + awayDir * (sc.repelRadius + 2f);
                if (NavMesh.SamplePosition(escapeTarget, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                {
                    agent.SetDestination(hit.position);
                }

                targetMate = null;
                currentState = State.Wandering;
                return true;
            }
        }
        return false;
    }

    private bool IsInsideAnyScarecrow(Vector3 pos)
    {
        foreach (Scarecrow sc in Scarecrow.AllScarecrows)
        {
            if (Vector3.Distance(pos, sc.transform.position) < sc.repelRadius)
                return true;
        }
        return false;
    }

    private void PickNewWanderTarget()
    {
        if (!agent.isOnNavMesh) return;

        for (int i = 0; i < 15; i++)
        {
            Vector3 randomPoint = GameManager.Instance.GetRandomPointInArena();
            if (IsInsideAnyScarecrow(randomPoint)) continue;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 4f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                return;
            }
        }
    }
}