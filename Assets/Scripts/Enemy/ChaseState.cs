using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseState : IVillainState
{
    public void EnterState(VillainAI villain)
    {
        Debug.Log("Villain detected Hero! Chasing...");
    }

    public void UpdateState(VillainAI villain)
    {
        villain.Agent.SetDestination(villain.HeroTransform.position);

        if (Vector3.Distance(villain.transform.position, villain.HeroTransform.position) > villain.ChaseRange * 1.3f)
        {
            villain.SwitchState(new PatrolState());
        }
    }
}
