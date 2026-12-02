using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
  public GameObject obstaclePrefab;
  public GameObject enemyPrefab;
  public GameObject platformPrefab;

  private Vector3 spawnPos = new Vector3(12, 0, -1.64f);
  private float startDelay = 2;
  private float repeatRate = 2;


  private PlayerController playerControllerScript;

  [Range(0f, 1f)]
  public float enemySpawnChance = 0.4f; //40% enemy, 60% obstacle


  void Start()
  {
    playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();

    InvokeRepeating(nameof(SpawnThing), startDelay, repeatRate);
  }

  void SpawnThing()
  {
    if (playerControllerScript.gameOver) return;

    float rand = Random.value;

    if (rand < 0.4f)
    {
      Instantiate(platformPrefab,
          new Vector3(12, 1, -1.64f),
          platformPrefab.transform.rotation);
    }
    else if (rand < 0.6f)
    {
      Instantiate(enemyPrefab, spawnPos, enemyPrefab.transform.rotation);
    }
    else
    {
      Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
    }
  }

  void Update()
  {

  }
}