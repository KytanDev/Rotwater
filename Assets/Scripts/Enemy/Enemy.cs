using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private PlayerHealth target;
    [SerializeField] private float detectionRange = 35f;
    [SerializeField] private float damageRange = 1.8f;
    [SerializeField] private float damage = 25f;
    [SerializeField] private float attackInverval = 1.2f;

    private NavMeshAgent agent;
    private float nextAttack;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (target == null || !agent.isOnNavMesh) { return; }

        float distance = Vector3.Distance(transform.position, target.transform.position);

        if (target.Health <= 0 || distance > detectionRange) { agent.ResetPath(); return; }

        agent.SetDestination(target.transform.position);
        if (distance <= damageRange && Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackInverval;
            target.Damage(damage);
        }
    }
}