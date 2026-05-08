using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BasicEnemy", menuName = "Basic Enemy")]
[RequireComponent(typeof(Tags))]
public class BasicEnemySO : ScriptableObject
{
    [Header("Stats")]
    public int hp;
    public float shootForce;
    public float timeBetweenAttacks;
    public float sightRange;
    public float attackRange;
    public float walkPointRange;
    public int damage;

    [Header("Tags")]
    public bool enemy;
    public bool damagable;
    public bool forceAffected;

    [Header("Other")]
    public GameObject bullet;

    //[Serializable]
    //public struct inventory
    //{
    //    public string name;
    //    public string disc;
    //}

    //public List<inventory> inventoryList;
}
