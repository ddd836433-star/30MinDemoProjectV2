using UnityEngine;

public class Boss_Attack_2 : MonoBehaviour
{
    public GameObject BossGameObjectHitBox_2 ;

    void Start()
    {
        BossGameObjectHitBox_2.SetActive(false) ;

    }

    void Update()
    {
        
    }

    public void isBossTurnOnHitBox_2() {
        BossGameObjectHitBox_2.SetActive(true) ;

    }

    public void isBossTurnOffHitBox_2() {
        BossGameObjectHitBox_2.SetActive(false) ;
        
    }
}
