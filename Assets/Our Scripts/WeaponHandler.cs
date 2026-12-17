using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    [Header("Kamera (Góra / Dół)")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 85f;
    public bool invertY = false;

    [Header("Podnoszenie i trzymanie")]
    public Transform weaponHolder;
    public KeyCode dropKey = KeyCode.G;
    public float pickupCooldown = 1.0f; // Czas po wyrzuceniu, przez który broń nie podniesie się ponownie

    [Header("Strzelanie (Raycast)")]
    public float damage = 25f;
    public float fireRate = 0.25f;
    public float shootRange = 100f;

    private float xRotation = 0f;
    private GameObject currentWeapon;
    private Rigidbody weaponRb;
    private Collider[] weaponColliders;
    private float nextTimeToFire = 0f;
    private float nextTimeCanPickup = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cameraTransform != null)
        {
            xRotation = cameraTransform.localEulerAngles.x;
            if (xRotation > 180f) xRotation -= 360f;
        }
    }

    void Update()
    {
        LookVertical();

        if (Input.GetKeyDown(dropKey) && currentWeapon != null)
        {
            DropWeapon();
        }

        if (currentWeapon != null && Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void LookVertical()
    {
        if (cameraTransform == null) return;

        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        xRotation += invertY ? mouseY : -mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    // Automatyczne podniesienie po wejściu w strefę Triggera broni
    private void OnTriggerEnter(Collider other)
    {
        if (currentWeapon == null && Time.time >= nextTimeCanPickup && other.CompareTag("Gun"))
        {
            EquipWeapon(other.gameObject);
        }
    }

    void EquipWeapon(GameObject weapon)
    {
        currentWeapon = weapon;
        weaponRb = currentWeapon.GetComponent<Rigidbody>();
        // Pobieramy wszystkie collidery na broni (zarówno fizyczny, jak i strefę triggera)
        weaponColliders = currentWeapon.GetComponents<Collider>();

        if (weaponRb != null) weaponRb.isKinematic = true;
        foreach (Collider col in weaponColliders)
        {
            col.enabled = false;
        }

        currentWeapon.transform.SetParent(weaponHolder);
        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;
    }

    void DropWeapon()
    {
        currentWeapon.transform.SetParent(null);

        if (weaponColliders != null)
        {
            foreach (Collider col in weaponColliders)
            {
                col.enabled = true;
            }
        }

        if (weaponRb != null)
        {
            weaponRb.isKinematic = false;
            weaponRb.AddForce(cameraTransform.forward * 3f, ForceMode.Impulse);
        }

        currentWeapon = null;
        weaponRb = null;
        weaponColliders = null;

        // Blokujemy natychmiastowe ponowne podniesienie podczas wyrzucania
        nextTimeCanPickup = Time.time + pickupCooldown;
    }

    void Shoot()
    {
        if (cameraTransform == null) return;

        Debug.Log("Pif-paf! Wystrzał z pistoletu.");

        RaycastHit hit;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, shootRange))
        {
            Debug.Log("Trafiono w: " + hit.transform.name);

            // Zadaj obrażenia, jeśli trafiony obiekt (lub jego rodzic) ma Health
            Health health = hit.collider.GetComponentInParent<Health>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }
            else if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * 300f);
            }
        }
    }
}