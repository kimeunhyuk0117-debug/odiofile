using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;
    [SerializeField] private Slider EXPSlider;
    private float MaxOxygen;
    private float Oxygen;
    private float MaxPollutionRate;
    private float PollutionRate;
    private float EXP;
    private float MaxEXP;
    [SerializeField] private ParticleSystem LvUpParticle;
    
    [SerializeField] private GameObject player;
    
    
    

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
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
        MaxEXP = 75f;
        EXP = 0;
    }
    public void AddEXP(float amount)
    {
        EXP += amount;
        EXPSlider.value = EXP/MaxEXP;
        if (EXP > MaxEXP)
        {
            EXP -= MaxEXP;
            MaxEXP += 150f;
            ParticleSystem newParticle = Instantiate(LvUpParticle, player.transform.position, Quaternion.identity, player.transform);
            newParticle.Play();
        }
    }
}

