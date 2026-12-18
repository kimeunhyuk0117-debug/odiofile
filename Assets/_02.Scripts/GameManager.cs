using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private static GameManager Instance;
    private float MaxOxygen;
    private float Oxygen;
    private float MaxPollutionRate;
    private float PollutionRate;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    private void Start()
    {
        MaxOxygen = 100f;
        Oxygen = MaxOxygen;
        MaxPollutionRate = 100f;
        PollutionRate = MaxPollutionRate;
        
    }
}

