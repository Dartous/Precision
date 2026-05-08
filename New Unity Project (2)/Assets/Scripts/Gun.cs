using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

//change Instantiate to use Object Pool for optimization
//[RequireComponent(typeof(Animator))]
public class Gun : MonoBehaviour
{
    #region Variables
    public PlayerMovement playerMovement;
    private PlayerManager playerManager;
    [Header("Assign stuff")]
    public Camera cam;
    public GameObject manager;
    public GameObject player;
    public Transform attackPoint;

    //fire
    public GameObject[] bulletHolePrefabs;
    private Coroutine mzFlash;

    [Header("Main Fire")]
    public int gunDamage;
    public int maxAmmo;
    public float force;
    public float reloadTimeMax;
    public float gunCoolTimeMax;
    public float speed;

    public int currentAmmo;
    public float reloadTime;
    public float gunCoolTime;
    public bool gunCool;
    public bool canFire;
    public bool canReload;
    public bool isReloading;

    [SerializeField]
    private GameObject shootingSystem;
    [SerializeField]
    private ParticleSystem impactParticleSystem;
    [SerializeField]
    private TrailRenderer bulletTrail;
    [SerializeField]
    private LayerMask canHitLayers;

    //public Animator animator

    [Header("Alt Fire")]
    public int altDamage;
    public int altAmmo;
    public int altAmmoMax;
    public int altKillsToReloadMax;
    public int altKillsToReload;
    public float altCoolTimeMax;
    [SerializeField]
    private float bounceDistance;
    public float altSpeed;

    public float altCoolTime;
    public bool altCool;
    public bool altCanFire;
    public bool altCanReload;
    public bool altIsReloading; 
    
    [SerializeField]
    private GameObject altShootingSystem;
    [SerializeField]
    private ParticleSystem altImpactParticleSystem;
    [SerializeField]
    private TrailRenderer altBulletTrail;

    [Header("Streak")]
    public int totalKillCount;
    public int enemiesHit;
    public float streakTimer;
    public float streakTimerMax;
    public bool isStreakTimer;
    Coroutine enemiesHitStreakCo;

    [Header("UI")]
    [SerializeField]
    private Text enemiesHitStreakText;
    [SerializeField]
    private Text ammoText;
    [SerializeField]
    private Text reloadingText;
    [SerializeField]
    private Text altReloadText;
    [SerializeField]
    private Image altAmmoImg;
    #endregion

    private void Awake()
    {
        playerManager = FindObjectOfType<PlayerManager>();
        playerMovement = FindObjectOfType<PlayerMovement>();
        shootingSystem.SetActive(false);
        altShootingSystem.SetActive(false);
        //animator = GetComponent<Animator>();
    }

    // Start is called before the first frame update
    void Start()
    {
        //fire
        speed = 300;
        reloadingText.enabled = false;
        maxAmmo = 3;
        currentAmmo = maxAmmo;
        reloadTime = 0f;
        reloadTimeMax = 3f;
        gunCoolTimeMax = 0.2f;
        gunCoolTime = 0f;
        gunCool = true;
        canFire = true;
        canReload = false;
        isReloading = false;
        force = 300f;
        gunDamage = 1;

        //altFire
        altSpeed = 300;
        altDamage = 1;
        altAmmo = 0;
        altAmmoMax = 1;
        altKillsToReloadMax = 3;
        altKillsToReload = 0;
        altCoolTimeMax = 2f;
        altCoolTime = 0f;
        altCool = true;
        altCanFire = false;
        altCanReload = true;
        altIsReloading = true;
        bounceDistance = 100;

        //streak
        totalKillCount = 0;
        enemiesHitStreakText.gameObject.SetActive(false);
        enemiesHit = 0;
        streakTimerMax = 4f;
        isStreakTimer = false;
        enemiesHitStreakText.fontSize = 10;
    }

    // Update is called once per frame
    void Update()
    {
        if (!manager.GetComponent<Manager>().paused)
        {
            //check streak
            ManageHitStreak();
            //check ammo
            AmmoCheck();
            AltAmmoCheck();

            //press R - reload if canReload
            if (Input.GetKeyDown(KeyCode.R) && canReload)
            {
                //isReloading = true;

                StartCoroutine(Reload());
            }

            //press Mouse0 - shoot if canFire
            if (Input.GetKeyDown(KeyCode.Mouse0) && canFire && !isReloading && gunCool)
            {
                Fire();
            }

            //press Mouse1 - alt shoot if canAltFire
            if(Input.GetKeyDown(KeyCode.Mouse1) && altCanFire && altCool)
            {
                AltFire();
            }

            //see that the timer is working
            if (isReloading)
            {
                reloadTime += Time.deltaTime;
                if (reloadTime > reloadTimeMax)
                {
                    reloadTime = 0f;
                }
            }

            if (!gunCool)
            {
                gunCoolTime += Time.deltaTime;
                if (gunCoolTime > gunCoolTimeMax)
                {
                    gunCoolTime = 0f;
                    gunCool = true;
                }
            }

            CheckUI();
        }
    }

    #region Main Fire
    public void Fire()
    {
        //animator.SetBool("IsShooting", true);
        //add muzzle flash
        if(mzFlash != null)
        {
            StopCoroutine(mzFlash);
        }
        mzFlash = StartCoroutine(MuzzleFlash(shootingSystem));

        //ray through center of the screen
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5F, 0.5F, 0));
        RaycastHit hit;

        //spend 1 ammo
        currentAmmo -= 1;

        //set random color
        Color randomColor = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f), 0.9f);
        bulletHolePrefabs[0].GetComponentInChildren<SpriteRenderer>().color = randomColor;

        //trail
        TrailRenderer trail = Instantiate(bulletTrail, attackPoint.position, Quaternion.identity);
        trail.material.color = randomColor;

        //set direction
        Vector3 direction = transform.forward;
        Vector3 targetPoint;

        //raycast
        if (Physics.Raycast(ray, out hit, float.MaxValue, canHitLayers))
        {
            targetPoint = hit.point;

            //if forceAffected - apply force
            if (hit.transform.gameObject.tag == "Enemy" || hit.transform.gameObject.tag == "ForceAffected" || hit.transform.gameObject.GetComponent<Tags>().forceAffected)
            {
                hit.rigidbody.AddForceAtPosition(force * Vector3.Normalize(direction), hit.point);
            }
            
            //Instantiate bullet hole 
            var tempBulletHole = Instantiate(bulletHolePrefabs[0], hit.point, Quaternion.LookRotation(hit.normal));
            tempBulletHole.transform.parent = hit.transform;

            //spawn trail
            StartCoroutine(SpawnTrail(trail, hit.point, hit.normal, 0, true, hit));
        }
        //if didn't hit anything
        else
        {
            //set a point from the center screen as a target for direction
            targetPoint = ray.GetPoint(75);
            direction = targetPoint - attackPoint.position;

            //spawn trail
            StartCoroutine(SpawnTrail(trail, transform.position + direction * 100, Vector3.zero, 0, false, hit));
        }
        gunCool = false;
    }

    //check ammo
    private void AmmoCheck()
    {
        //check if theres enough ammo to fire
        if (currentAmmo <= 0)
        {
            canFire = false;
        }
        else
        {
            canFire = true;
        }

        //check if theres enough ammo to reload
        if (currentAmmo < maxAmmo)
        {
            canReload = true;
        }
        else
        {
            canReload = false;
        }
    }

    //reload
    public IEnumerator Reload()
    {
        isReloading = true;

        yield return new WaitForSeconds(reloadTimeMax);
        currentAmmo = maxAmmo;

        isReloading = false;
    }
    #endregion

    #region Alt Fire
    private void AltFire()
    {
        altAmmo--;

        //set random color
        Color randomColor = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f), 0.9f);
        bulletHolePrefabs[0].GetComponentInChildren<SpriteRenderer>().color = randomColor;

        //instantiate trail
        TrailRenderer trail = Instantiate(altBulletTrail, attackPoint.position, Quaternion.identity);
        trail.material.color = randomColor;

        //play muzzle effect
        if (mzFlash != null)
        {
            StopCoroutine(mzFlash);
        }
        mzFlash = StartCoroutine(MuzzleFlash(altShootingSystem));

        //raycast from the center of the screen
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5F, 0.5F, 0));

        //set direction
        Vector3 direction = transform.forward;

        //raycast
        //do stuff if hit sth
        if (Physics.Raycast(ray, out RaycastHit hit, float.MaxValue, canHitLayers))
        {
            //Instantiate bullet hole 
            var tempBulletHole = Instantiate(bulletHolePrefabs[0], hit.point, Quaternion.LookRotation(hit.normal));
            tempBulletHole.transform.parent = hit.transform;

            //spawn trail
            StartCoroutine(SpawnTrail(trail, hit.point, hit.normal, bounceDistance, true, hit));
        }
        //if no hit
        else
        {
            Vector3 targetPoint = ray.GetPoint(75);
            direction = targetPoint - attackPoint.position;
            StartCoroutine(SpawnTrail(trail, transform.position + direction * 100, Vector3.zero, bounceDistance, false, hit));
        }
    }

    private void AltAmmoCheck()
    {
        //reload alt gun if enought kills gained
        if (altKillsToReload >= altKillsToReloadMax)
        {
            altKillsToReload -= altKillsToReloadMax;
            altAmmo++;
        }

        //check if theres enough ammo to fire
        if (altAmmo <= 0)
        {
            altCanFire = false;
        }
        else
        {
            altCanFire = true;
        }

        //check if can reload and set is Reloading
        if (altAmmo < altAmmoMax)
        {
            altCanReload = true;
            altIsReloading = true;
        }
        else
        {
            altCanReload = false;
            altIsReloading = false;
        }
    }

    private void AltReloadManager()
    {
        if (altCanReload && altIsReloading)
        {
            altKillsToReload++;
        }
    }
    #endregion

    //do stuff if hit enemy
    private void OnEnemyHit(RaycastHit hit)
    {
        //if hit an enemy -> refresh magazine and increase the streak counter
        try
        {
            if (hit.transform.gameObject.tag == "Enemy" || hit.transform.gameObject.layer.Equals("Enemy") || hit.transform.gameObject.GetComponent<Tags>().enemy)
            {
                //deal damage
                hit.transform.gameObject.GetComponent<BasicEnemy>().hp -= gunDamage;

                //check if died
                CheckIfDied(hit);
            }
            else
            {
                //Bullet Holes
                Instantiate(bulletHolePrefabs[0], hit.point, Quaternion.LookRotation(hit.normal));
            }
        }
        catch
        {
            print("Didn't hit a gameObject");
        }
    }

    //if enemy hit died, do this stuff
    private void CheckIfDied(RaycastHit hit)
    {
        if (hit.transform.gameObject.GetComponent<BasicEnemy>().hp <= 0)
        {
            //manage reload of alt gun
            AltReloadManager();

            //refresh ammo
            currentAmmo = maxAmmo;

            //streak
            totalKillCount += 1;
            enemiesHit += 1;
            enemiesHitStreakText.text = enemiesHit.ToString();
            if (enemiesHitStreakText.fontSize <= 24)
            {
                enemiesHitStreakText.fontSize += 1;
            }

            //If Coroutine is already running -> stop it
            if (enemiesHitStreakCo != null)
            {
                StopCoroutine(enemiesHitStreakCo);
            }

            //Start a Coroutine for the timer to end EnemyHitStreak if enemies are not hit for streakTimerMax seconds
            enemiesHitStreakCo = StartCoroutine(EnemiesHitStreakTimer());
        }
    }

    #region Hit Streak
    private void ManageHitStreak()
    {
        if (enemiesHit == 0)
        {
            altKillsToReloadMax = 3;
            playerMovement.moveSpeed = 6;
            playerMovement.dashCooldown = 5;
            streakTimerMax = 4f;
        }
        if(enemiesHit >= 5)
        {
            playerMovement.moveSpeed = 7;
            streakTimerMax = 5;
        }
        if(enemiesHit >= 10)
        {
            altKillsToReloadMax = 2;
            playerMovement.dashCooldown = 4;
            streakTimerMax = 5.5f;
        }
        if(enemiesHit >= 15)
        {
            playerMovement.moveSpeed = 9;
            streakTimerMax = 6;
        }
        if(enemiesHit >= 20)
        {
            playerMovement.dashCooldown = 3;
            altKillsToReloadMax = 1;
            streakTimerMax = 7f;
        }
    }

    //hit streak timer
    public IEnumerator EnemiesHitStreakTimer()
    {
        isStreakTimer = true;
        yield return new WaitForSeconds(streakTimerMax);
        enemiesHit = 0;
        enemiesHitStreakText.text = enemiesHit.ToString();
        enemiesHitStreakText.gameObject.SetActive(false);

        isStreakTimer = false;
    }
    #endregion

    //spawn bullet trail
    private IEnumerator SpawnTrail(TrailRenderer trail, Vector3 hitPoint, Vector3 hitNormal, float bounceDistance, bool madeImpact, RaycastHit hitt)
    {
        FindObjectOfType<AudioManager>().Play("Shoot");

        Vector3 startPosition = trail.transform.position;
        Vector3 direction = (hitPoint - trail.transform.position).normalized;

        float distance = Vector3.Distance(trail.transform.position, hitPoint);
        float startingDistance = distance;

        while (distance > 0)
        {
            trail.transform.position = Vector3.Lerp(startPosition, hitPoint, 1 - (distance / startingDistance));
            distance -= Time.deltaTime * speed;

            yield return null;
        }

        trail.transform.position = hitPoint;

        if (madeImpact)
        {
            FindObjectOfType<AudioManager>().Play("Explosion");

            //on enemy hit action
            OnEnemyHit(hitt);

            //Instantiate bullet hole 
            var tempBulletHole = Instantiate(bulletHolePrefabs[0], hitt.point, Quaternion.LookRotation(hitt.normal));
            tempBulletHole.transform.parent = hitt.transform;

            //impact particle
            Instantiate(impactParticleSystem, hitPoint, Quaternion.LookRotation(hitNormal));

            if (bounceDistance > 0)
            {
                //set bounce direction
                Vector3 bounceDirection = Vector3.Reflect(direction, hitNormal);

                //raycast again with the remaining bounce distance
                if (Physics.Raycast(hitPoint, bounceDirection, out RaycastHit hit, bounceDistance, canHitLayers))
                {
                    yield return StartCoroutine(SpawnTrail(trail, hit.point, hit.normal, bounceDistance - Vector3.Distance(hit.point, hitPoint), true, hit));
                }
                //if no hit
                else
                {
                    yield return StartCoroutine(SpawnTrail(trail, bounceDirection * bounceDistance, Vector3.zero, 0, false, hit));
                }
            }
        }
        Destroy(trail.gameObject, trail.time);
    }

    private void CheckUI()
    {
        //set ammo text
        ammoText.text = currentAmmo.ToString() + " / " + maxAmmo.ToString();

        //manage alt ammo image opacity, depending if its charged or not
        Color cc = altAmmoImg.color;
        if (altCanFire)
        {
            cc.a = 1f;
        }
        else if (altKillsToReload == 0)
        {
            cc.a = 0.1f;
        }
        else if (altKillsToReload == 1)
        {
            cc.a = 0.3f;
        }
        else if (altKillsToReload == 2)
        {
            cc.a = 0.5f;
        }
        altAmmoImg.color = cc;

        //show isReloading
        if (isReloading)
        {
            reloadingText.enabled = true;
        }
        else
        {
            reloadingText.enabled = false;
        }

        //show HitStreak
        if (enemiesHit > 0)
        {
            enemiesHitStreakText.gameObject.SetActive(true);
        }
    }

    private IEnumerator MuzzleFlash(GameObject mzFlash)
    {
        mzFlash.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        mzFlash.SetActive(false);
    }
}
