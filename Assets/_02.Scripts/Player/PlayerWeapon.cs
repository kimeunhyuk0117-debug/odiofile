using UnityEngine;
using UnityEngine.UIElements;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private GameObject Weapon1;
    [SerializeField] private GameObject Weapon2;
    [SerializeField] private GameObject CurrentWeapon;
    [SerializeField] private ParticleSystem SwapParticle;

    void Start()
    {
        CurrentWeapon = Weapon1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            WeaponSwap();
        }
    }

    private void WeaponSwap()
    {
        CurrentWeapon = CurrentWeapon == Weapon1 ? Weapon2 : Weapon1;
        ParticleSystem newParticle = Instantiate(SwapParticle, transform.position, Quaternion.identity, transform);
        newParticle.Play();
    }
    
}
