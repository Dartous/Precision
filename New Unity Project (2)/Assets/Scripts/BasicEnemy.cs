using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : MonoBehaviour
{
    #region Variables
    private Animator animator;
    //GameObject tracker;
    public Tags tags;
    public NavMeshAgent agent;
    Transform player;
    GameObject bullet;
    public Transform attackPoint;
    public BasicEnemySO enemyType;

    LayerMask whatIsGround;
    LayerMask whatIsPlayer;

    //patrolling
    Vector3 walkPoint;
    bool walkPointSet;
    float walkPointRange;

    //attacking
    public int hp;
    float timeBetweenAttacks;
    float shootForce;
    bool alreadyAttacked;
    bool canAttack;
    int damage;

    //States
    float sightRange;
    float attackRange;

    bool playerInSightRange;
    bool playerInAttackRange;

    //tags
    [Header("Tags")]
    public bool enemy;
    public bool damagable;
    public bool forceAffected;

    bool isDead;
    #endregion

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        isDead = false;
        player = GameObject.Find("Avatar").transform;
        whatIsGround = LayerMask.GetMask("Ground");
        whatIsPlayer = LayerMask.GetMask("Player");
    }

    private void Start()
    {
        //tags
        damagable = enemyType.damagable;
        forceAffected = enemyType.forceAffected;
        enemy = enemyType.enemy;
        damage = enemyType.damage;

        //Assign stuff according to enemyType
        hp = enemyType.hp;
        shootForce = enemyType.shootForce;
        timeBetweenAttacks = enemyType.timeBetweenAttacks;
        attackRange = enemyType.attackRange;
        sightRange = enemyType.sightRange;
        walkPointRange = enemyType.walkPointRange;
        bullet = enemyType.bullet;

        //assign other stuff
        animator = GetComponent<Animator>();
        tags = GetComponent<Tags>();
        canAttack = true;
        alreadyAttacked = false;

        //tracker = GameObject.FindGameObjectWithTag("Player");
        //tracker.GetComponent<EnemyTracker>().enemyList.Add(gameObject);
    }

    private void Update()
    {
        //if 0 hp - destroy
        CheckHP();

        if (!isDead)
        {
            //check if player is in sightRange and attackRange
            playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
            playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

            //set enemy states
            if (!playerInSightRange && !playerInAttackRange) Patrolling();
            if (playerInSightRange && !playerInAttackRange) ChasePlayer();
            if (playerInSightRange && playerInAttackRange) AttackPlayer();
        }        
    }

    //if 0 hp destroy
    private void CheckHP()
    {
        if (hp <= 0)
        {
            isDead = true;
            FindObjectOfType<AudioManager>().Play("SmallSquish");
            FindObjectOfType<AudioManager>().Play("BigSquish");

            Destroy(this.gameObject);
        }
    }

    private void Patrolling()
    {
        //set animations
        animator.SetBool("isAttacking", false);
        animator.SetBool("isWalking", true);

        //if there is no walkPoint - calculate it
        if (!walkPointSet) SearchWalkPoint();

        //if there is a walkPoint - walk there
        if(walkPointSet) agent.SetDestination(walkPoint);

        //set distance to walk point
        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        //check if walkpoint is reached
        if (distanceToWalkPoint.magnitude < 1f)
        {
            walkPointSet = false;
        }
    }

    private void SearchWalkPoint()
    {
        //calculate random walk point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        //set walkpoint
        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        //check if this point is on the map
        if(Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
        {
            walkPointSet = true;
        }
    }

    private void ChasePlayer()
    {
        //set animations
        animator.SetBool("isAttacking", false);
        animator.SetBool("isWalking", true);

        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        //set animations
        animator.SetBool("isWalking", false);
        animator.SetBool("isAttacking", true);

        //make sure enemy doesn't move
        agent.SetDestination(transform.position);

        //look at player
        transform.LookAt(player);

        if (!alreadyAttacked && canAttack)
        {
            //attack code
            Fire();
        }
    }

    public void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void Fire()
    {
        Rigidbody rb = Instantiate(bullet, attackPoint.position, Quaternion.identity).GetComponent<Rigidbody>();

        rb.AddForce(transform.forward * shootForce, ForceMode.Impulse);
        rb.GetComponent<Bullet>().damage = damage;

        alreadyAttacked = true;
        Invoke(nameof(ResetAttack), timeBetweenAttacks);
    }
}
