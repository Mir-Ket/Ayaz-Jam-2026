using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshObstacle))]
public class Scarecrow : MonoBehaviour
{
    public static List<Scarecrow> AllScarecrows = new List<Scarecrow>();

    public float repelRadius = 5f;

    private void Awake()
    {
        NavMeshObstacle obstacle = GetComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Capsule;
        obstacle.radius = repelRadius;
        obstacle.height = 4f;
        obstacle.carving = true; // NavMesh'te yasak bölgeyi gerçek zamanlı oyar
    }

    private void OnEnable() => AllScarecrows.Add(this);
    private void OnDisable() => AllScarecrows.Remove(this);

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, repelRadius);
    }
}