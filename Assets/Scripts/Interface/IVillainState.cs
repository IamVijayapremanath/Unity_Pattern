using UnityEngine;
using UnityEngine.AI;

public interface IVillainState
{
    void EnterState(VillainAI villain);
    void UpdateState(VillainAI villain);
}
