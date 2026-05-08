using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    #region Variables
    private Transform player;
    public List<GameObject> enemies = new List<GameObject>();
    public float xPos;
    public float zPos;
    public float yPos;
    public int enemyCount;
    public float waitForS;
    public int waveNumber;

    //timer
    private float time = 0.0f;
    public float difficultyIncreaseTimer = 30f;

    public enum DIFFICULTY { EASY, MEDIUM, HARD };
    public static DIFFICULTY dIFFICULTY;
    #endregion

    private void Start()
    {
        waveNumber = 0;
        enemyCount = 2;

        player = GameObject.Find("Avatar").transform;

        //spawn enemies
        StartCoroutine(EnemySpawn(0, enemyCount));
        StartCoroutine(EnemySpawn(1, enemyCount));
    }

    private void Update()
    {
        //timer
        time += Time.deltaTime;

        if (time >= difficultyIncreaseTimer)
        {
            time = 0.0f;

            //spawn enemies
            StartCoroutine(EnemySpawn(0, enemyCount));
            StartCoroutine(EnemySpawn(1, enemyCount));

            StartCoroutine(EnemySpawn(2, (int)waveNumber/2));
            StartCoroutine(EnemySpawn(3, (int)waveNumber/2));

            //increase difficulty
            DifficultyIncrease();
        }

    }

    private IEnumerator EnemySpawn(int enemyType, int numberOfEnemies)
    {
        int count = 0;
        while (count <= numberOfEnemies)
        {
            xPos = Random.Range(player.position.x - 50, player.position.x + 50);
            zPos = Random.Range(player.position.z - 50, player.position.z + 50);
            yPos = player.position.y;

            Vector3 pos = new Vector3(xPos, yPos, zPos);

            Instantiate(enemies[enemyType], pos, Quaternion.identity);

            yield return new WaitForSeconds(waitForS);
            count++;
        }
    }

    private void DifficultyIncrease()
    {
        waveNumber++;
        enemyCount += enemyCount / 2;
    }
}
