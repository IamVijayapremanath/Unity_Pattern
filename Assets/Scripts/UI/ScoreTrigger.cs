using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private Transform playerTransform;
    private float pointAwardRange = 3.5f; 

    private float scoreCooldown = 1.2f;   
    private float nextScoreTime = 0f;      

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        if (playerTransform == null || GameManager.Instance.IsGameOver) return;

        float distanceXandZ = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(playerTransform.position.x, 0, playerTransform.position.z)
        );

        
        if (distanceXandZ < pointAwardRange &&
            playerTransform.position.y > transform.position.y + 0.8f &&
            Time.time >= nextScoreTime)
        {
           
            nextScoreTime = Time.time + scoreCooldown;

           
            GameManager.Instance.AddScore(1);

            Debug.Log($"Score counted! Next jump score ready in {scoreCooldown}s");
        }
    }
}