using UnityEngine;

public class Boss_Move : MonoBehaviour
{
    private Rigidbody2D BossRigidbody2D ;

    public Transform PlayerTransform ;

    private float direction ;

    void Start() {
        BossRigidbody2D = GetComponent<Rigidbody2D>() ;

    }

    void Update()
    {
        direction = PlayerTransform.position.x - transform.position.x ;

    }

    void FixedUpdate() {
        if (direction > 0) {
            BossRigidbody2D.linearVelocity = new Vector2 (5, BossRigidbody2D.linearVelocity.y) ;

        }

        if (direction < 0) {
            BossRigidbody2D.linearVelocity = new Vector2 (-5, BossRigidbody2D.linearVelocity.y) ;

        }
    }
}
