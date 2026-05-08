using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTracker : MonoBehaviour
{
    #region Variables
    public List<GameObject> enemyList;
    public GameObject closestEnemy;
    #endregion
    // Start is called before the first frame update
    void Awake()
    {
        enemyList = new List<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        CheckDistanceToEnemies(enemyList);
    }

    public GameObject CheckDistanceToEnemies(List<GameObject> objectsToCheck)
    {
        float minDistance = float.MaxValue;
        foreach (GameObject enemy in objectsToCheck)
        {
            float distance = Vector3.Distance(enemy.transform.position, transform.position);
            if (distance < minDistance)
            {
                closestEnemy = enemy;
                minDistance = distance;
            }
        }
        return closestEnemy;
    }
}
