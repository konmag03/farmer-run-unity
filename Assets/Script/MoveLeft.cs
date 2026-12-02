using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed;

    private float leftBound = -15f;

    private PlayerController playerController;
    private ProgressManager progressManager;

    private bool counted = false; // Ensures each object is counted only once

    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        progressManager = GameObject.FindObjectOfType<ProgressManager>();
    }

    void Update()
    {
        // Stop moving if the game is over or finished
        if (playerController.gameOver || playerController.gameFinished)
            return;

        // Move object to the left in world space
        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);

        // When object passes the left bound, register it and destroy it
        if (transform.position.x < leftBound &&
            (CompareTag("Obstacle") || CompareTag("Enemy") || CompareTag("Platform")))
        {
            if (!counted && progressManager != null)
            {
                progressManager.RegisterPassed(gameObject.tag);
                counted = true;
            }

            Destroy(gameObject);
        }
    }
}


