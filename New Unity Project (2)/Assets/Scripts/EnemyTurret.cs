using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class EnemyTurret : MonoBehaviour
{
    public Vector3 targetDir;
    public GameObject player;
    public GameObject bullet;
    public Transform attackPoint;

    public float speed;
    public float maxFollowAngle;
    public float maxShootAngle;
    public float sightRange;
    public bool canFire;
    public bool alreadyAttacked;
    public bool hasSeenPlayerTimer;
    public float timeNeedToSeePlayerFor;
    Coroutine hasSeenPlayerTimerCo;

    public float health;

    public float maxBullets;
    public float fireRate;
    public float shootForce;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        speed = 1f;
        maxFollowAngle = 0.5f;
        maxShootAngle = 0.1f;
        sightRange = 20f;
        canFire = false;
        alreadyAttacked = false;
        timeNeedToSeePlayerFor = 2f;
        hasSeenPlayerTimer = false;

        maxBullets = 10f;
        fireRate = 1f;
        shootForce = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        //enemy AI
        if (PlayerVisible() && PlayerWithinDistance())
        {
            //start timer for how long the turret has seen the player
            hasSeenPlayerTimerCo = StartCoroutine(HasSeenPlayerTimer());

            //rotate the turret to face the player
            targetDir = player.transform.position - transform.position;
            Vector3 newDirection = Vector3.RotateTowards(transform.forward, targetDir, speed * Time.deltaTime, 0.0f);
            transform.rotation = Quaternion.LookRotation(newDirection);

            //shoot player if canShoot
            if (canFire && PlayerVisibleToShoot())
            {
                Fire();
            }
        }
        else
        {
            if (hasSeenPlayerTimerCo != null)
            {
                StopCoroutine(hasSeenPlayerTimerCo);
            }
        }
    }

    private void Fire()
    {
        if (!alreadyAttacked)
        {
            //attack
            Rigidbody rb = Instantiate(bullet, attackPoint.position, Quaternion.identity).GetComponent<Rigidbody>();

            rb.AddForce(transform.forward * shootForce, ForceMode.Impulse);

            alreadyAttacked = true;
            Invoke(nameof(ResetFire), fireRate);
        }
    }

    private void ResetFire()
    {
        alreadyAttacked = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }

    private bool PlayerVisible()
    {
        float dot = Vector3.Dot(transform.forward, (player.transform.position - transform.position).normalized);
        if (dot > maxFollowAngle)
        {
            return true;
        }
        return false;
    }

    private bool PlayerVisibleToShoot()
    {
        float dot = Vector3.Dot(transform.forward, (player.transform.position - transform.position).normalized);
        if (dot > maxShootAngle)
        {
            return true;
        }
        return false;
    }

    private bool PlayerWithinDistance()
    {
        float distance = Vector3.Distance(player.transform.position, transform.position);

        if (distance < sightRange)
        {
            return true;
        }
        return false;
    }

    public IEnumerator HasSeenPlayerTimer()
    {
        hasSeenPlayerTimer = true;
        yield return new WaitForSeconds(timeNeedToSeePlayerFor);
        canFire = true;
        hasSeenPlayerTimer = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}
