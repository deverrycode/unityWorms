using UnityEngine;

public class Wormy : MonoBehaviour
{
    public Rigidbody2D bulletPrefab;
    public Transform currentGun;

    public float wormySpeed = 1f;
    public float maxRelativeVelocity = 5f;

    // Charging shot variables
    public float minForce = 2f;
    public float maxForce = 20f;
    public float chargeSpeed = 10f;

    private float currentCharge;
    private bool isCharging;

    public int wormId;
    WormyHealth wormyHealth;
    SpriteRenderer ren;

    public bool IsTurn { get { return WormyManager.singleton.IsMyTurn(wormId); } }

    private void Start()
    {
        wormyHealth = GetComponent<WormyHealth>();
        ren = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!IsTurn)
            return;

        RotateGun();
        HandleMovement();
        HandleShooting();
    }

    void HandleMovement()
    {
        float hor = Input.GetAxis("Horizontal");

        if (hor != 0)
        {
            currentGun.gameObject.SetActive(false);

            transform.position += Vector3.right *
                                  hor *
                                  Time.deltaTime *
                                  wormySpeed;

            ren.flipX = hor > 0;
        }
        else
        {
            currentGun.gameObject.SetActive(true);
            ren.flipX = currentGun.eulerAngles.z < 180f;
        }
    }

    void HandleShooting()
    {
        // Start charging
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isCharging = true;
            currentCharge = minForce;
        }

        // Charging while holding
        if (Input.GetKey(KeyCode.Q) && isCharging)
        {
            currentCharge += chargeSpeed * Time.deltaTime;
            currentCharge = Mathf.Clamp(currentCharge, minForce, maxForce);
        }

        // Release → fire
        if (Input.GetKeyUp(KeyCode.Q) && isCharging)
        {
            isCharging = false;

            var p = Instantiate(bulletPrefab,
                                currentGun.position - currentGun.right,
                                currentGun.rotation);

            p.AddForce(-currentGun.right * currentCharge, ForceMode2D.Impulse);

            WormyManager.singleton.NextWorm();
        }
    }

    void RotateGun()
    {
        Vector3 diff = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        diff.Normalize();

        float rot_z = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
        currentGun.rotation = Quaternion.Euler(0f, 0f, rot_z);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.relativeVelocity.magnitude > maxRelativeVelocity)
        {
            wormyHealth.ChangeHealth(-3);
            WormyManager.singleton.NextWorm();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Explosion"))
        {
            wormyHealth.ChangeHealth(-10);
            WormyManager.singleton.NextWorm();
        }
    }
}
