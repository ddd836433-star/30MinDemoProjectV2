using UnityEngine;

public class Boss_Attack_1 : MonoBehaviour
{
    public GameObject BossGameObjectHitBox_1 ;

    void Start()
    {
        BossGameObjectHitBox_1.SetActive(false) ;
        
    }

    void Update()
    {
        
    }

    public void isBossTurnOnHitBox_1() {
        BossGameObjectHitBox_1.SetActive(true) ;

    }

    public void isBossTurnOffHitBox_1() {
        BossGameObjectHitBox_1.SetActive(false) ;

    }
}
