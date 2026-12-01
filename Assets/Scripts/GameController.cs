using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GameController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject playerPrefab;
    public static Action<GameObject> OnPlayerSpawned;

    private void Awake()
    {
        GameObject player = Instantiate(playerPrefab);
    }
    private void start()
    {
        
    }
}
