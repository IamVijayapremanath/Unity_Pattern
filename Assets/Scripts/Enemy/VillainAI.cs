using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class VillainAI : MonoBehaviour
{
    private IVillainState currentState;

    public NavMeshAgent Agent { get; private set; }
    public Transform HeroTransform { get; private set; }
    public float ChaseRange = 6f;

    private void Start()
    {
        Agent = GetComponent<NavMeshAgent>();
        HeroTransform = GameObject.FindWithTag("Player")?.transform;

        SwitchState(new PatrolState());
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            Agent.isStopped = true;
            return;
        }

        if (currentState != null)
            currentState.UpdateState(this);
    }

    public void SwitchState(IVillainState newState)
    {
        currentState = newState;
        currentState.EnterState(this);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.TriggerGameOver();
        }
    }
}
