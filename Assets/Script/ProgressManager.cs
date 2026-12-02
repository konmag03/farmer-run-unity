using UnityEngine;

public class ProgressManager : MonoBehaviour
{
    [Header("Targets")]
    public int totalToPass = 10;
    public int enemiesToPass = 3;

    [Header("Finish Spawn")]
    public GameObject finishPrefab;
    public Vector3 finishSpawnPos = new Vector3(12, 0, -1.64f);

    [Header("Debug")]
    public int totalPassed = 0;
    public int enemiesPassed = 0;

    private bool finishSpawned = false;

    public void RegisterPassed(string tag)
    {
        if (finishSpawned) return;

        // count the items
        if (tag == "Platform" || tag == "Obstacle" || tag == "Enemy")
            totalPassed++;

        if (tag == "Enemy")
            enemiesPassed++;

        // Spawn to Finish when the 2 critiries is done 
        if (totalPassed >= totalToPass && enemiesPassed >= enemiesToPass)
        {
            finishSpawned = true;

            if (finishPrefab != null)
                Instantiate(finishPrefab, finishSpawnPos, finishPrefab.transform.rotation);

            Debug.Log($"Finish spawned! totalPassed={totalPassed}, enemiesPassed={enemiesPassed}");
        }
    }

    public bool IsFinishSpawned() => finishSpawned;
}
