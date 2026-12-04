using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class playerMove : MonoBehaviour
{
    public Rigidbody2D rb2d;
    public float moveSpeed = 1;
    public float jumpForce = 5f;
    private bool floor = true;
    private float inputValue;
    public float dashSpeed = 35f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.5f;
    private bool isDashing = false;
    private bool canDash = true;
    private int direction = 1;
    public bool hasKey = false;
    public Transform shootDirection;
    public GameObject playerBullet;
    public float shootOffset = 0.6f;
    public GameObject specialBulletPrefab;
    public int maxSpecialAmmo = 3;
    public int currentSpecialAmmo;

    public bool hasSpecialWeapon = false;
    public TMP_Text specialAmmoText;
    public bool isSmall = false;
    public float smallScale = 0.5f;
    private Vector3 originalScale;
    public float smallDuration = 5f;
    private float smallTimer;
    public bool canShrink = true;
    public float smallCooldown = 8f;
    private float smallCooldownTimer;
    public Slider dashBar;
    public Slider shrinkBar;

    void Start()
    {
        UpdateAmmoUI();
        originalScale = transform.localScale;
    }

    void Update()
    {
        inputValue = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                inputValue = -0.3f;
                direction = -1;
            }
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                inputValue = 0.3f;
                direction = 1;
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame && floor)
            {
                rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpForce);
                floor = false;
            }
            
            if (Keyboard.current.leftShiftKey.wasPressedThisFrame && canDash)
            {
                StartCoroutine(Dash());
            }
        }

        if (isSmall)
        {
            smallTimer -= Time.deltaTime;

            if (smallTimer <= 0)
            {
                isSmall = false;
                transform.localScale = originalScale;
            }
        }

        if (!isDashing)
        {
            rb2d.linearVelocity = new Vector2(inputValue * moveSpeed, rb2d.linearVelocity.y);
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            Shoot();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            SpecialShoot();
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleSize();
        }
        UpdateAbilityUI();
    }
    void UpdateAbilityUI()
    {
        // Dash
        dashBar.value = canDash ? 1f : 0f;

        // Encogimiento
        if (isSmall)
        {
            shrinkBar.value = smallTimer / smallDuration;
        }
        else if (!canShrink)
        {
            shrinkBar.value = 1f -
                (smallCooldownTimer / smallCooldown);
        }
        else
        {
            shrinkBar.value = 1f;
        }
    }

    void LateUpdate()
    {
        shootDirection.position = transform.position +
            new Vector3(direction * shootOffset, 0f, 0f);

        shootDirection.rotation = Quaternion.identity;
    }
    public void UpdateAmmoUI()
    {
        specialAmmoText.text = "Special Ammo " +
            currentSpecialAmmo + " / " + maxSpecialAmmo;
    }

    void SpecialShoot()
    {
        if (!hasSpecialWeapon)
            return;

        if (currentSpecialAmmo <= 0)
            return;

        GameObject bullet = Instantiate(
            specialBulletPrefab,
            shootDirection.position,
            Quaternion.identity
        );

        bullet.GetComponent<SpecialBullet>().SetDirection(direction);

        currentSpecialAmmo--;

        UpdateAmmoUI();
    }
    void ToggleSize()
    {
        if (isSmall)
        {
            // Cancelar el encogimiento
            isSmall = false;
            transform.localScale = originalScale;
        }
        else
        {
            if (!canShrink)
                return;

            // Activar el encogimiento
            isSmall = true;
            smallTimer = smallDuration;

            transform.localScale = originalScale * smallScale;
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(playerBullet, shootDirection.position, Quaternion.identity );

        bullet.GetComponent<PlayerBullet>().SetDirection(direction);
       
        if (isSmall)
        {
            bullet.transform.localScale *= smallScale;
        }
    }

    IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        float originalGravity = rb2d.gravityScale;

        rb2d.gravityScale = 0;

        rb2d.linearVelocity = new Vector2(direction * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        rb2d.gravityScale = originalGravity;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            floor = true;
        }
    }
    public void Die()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spikes"))
        {
            Die();
        }
    }
}



