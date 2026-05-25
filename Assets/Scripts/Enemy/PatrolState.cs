using UnityEngine;
using UnityEngine.AI;

public class PatrolState : IVillainState
{
    private Vector3 patrolTarget;
    private float patrolRadius = 10f;

    public void EnterState(VillainAI villain)
    {
        GetNewPatrolPoint(villain);
    }

    public void UpdateState(VillainAI villain)
    {
        if (Vector3.Distance(villain.transform.position, patrolTarget) < 1.5f)
        {
            GetNewPatrolPoint(villain);
        }

        if (Vector3.Distance(villain.transform.position, villain.HeroTransform.position) < villain.ChaseRange)
        {
            villain.SwitchState(new ChaseState());
        }
    }

    private void GetNewPatrolPoint(VillainAI villain)
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
        randomDirection += villain.transform.position;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomDirection, out hit, patrolRadius, 1);
        patrolTarget = hit.position;
        villain.Agent.SetDestination(patrolTarget);
    }
}
