using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MatingHeart : MonoBehaviour
{
    public static List<MatingHeart> AllHearts = new List<MatingHeart>();

    public float maxHealth = 10f;
    public float matingDuration = 5f;

    private float currentHealth;
    private float timer = 0f;
    private RabbitAI parentA;
    private RabbitAI parentB;
    private Vector3 initialScale;

    private void Awake()
    {
        currentHealth = maxHealth;
        initialScale = transform.localScale;
    }

    private void OnEnable() => AllHearts.Add(this);
    private void OnDisable() => AllHearts.Remove(this);

    public void Setup(RabbitAI a, RabbitAI b)
    {
        parentA = a;
        parentB = b;
        currentHealth = maxHealth;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * 90f * Time.deltaTime);

        timer += Time.deltaTime;
        if (timer >= matingDuration)
        {
            CompleteMating();
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log($"Kalbe vuruldu! Kalan can: {Mathf.Max(0, currentHealth)}/{maxHealth}");

        float ratio = Mathf.Clamp01(currentHealth / maxHealth);
        transform.localScale = initialScale * Mathf.Lerp(0.35f, 1f, ratio);

        if (currentHealth <= 0f)
        {
            CancelMating();
        }
    }

    private void CancelMating()
    {
        Debug.Log("Çiftleşme iptal edildi! Para kazanıldı.");
        GameManager.Instance.AddMoney(GameManager.Instance.cancelReward);

        if (parentA != null) parentA.FinishMating(false);
        if (parentB != null) parentB.FinishMating(false);

        Destroy(gameObject);
    }

    private void CompleteMating()
    {
        Vector3 spawnPos = transform.position;
        spawnPos.y = 0f;

        // Yavru tavşanı en yakın geçerli NavMesh noktasına yerleştir
        if (NavMesh.SamplePosition(spawnPos, out NavMeshHit navHit, 5f, NavMesh.AllAreas))
        {
            spawnPos = navHit.position;
        }

        GameObject babyObj = Instantiate(GameManager.Instance.rabbitPrefab, spawnPos, Quaternion.identity);
        babyObj.GetComponent<RabbitAI>().InitializeAsBaby();

        if (parentA != null) parentA.FinishMating(true);
        if (parentB != null) parentB.FinishMating(true);

        Destroy(gameObject);
    }
}