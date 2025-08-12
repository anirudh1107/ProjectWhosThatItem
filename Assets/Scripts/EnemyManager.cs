using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Positions positions;
    public float postMoveWaitTime = 2f;

    private List<Enemy> enemies = new List<Enemy>();
    private int enemiesFinishedMoving;
    private int numberOfEnemies;
    private Sprite enemySprite;

    public void SetupEncounter(Sprite sprite, int count)
    {
        this.gameObject.SetActive(true);
        this.enemySprite = sprite;
        this.numberOfEnemies = count;

        // Clear any old enemies
        foreach (var enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }
        enemies.Clear();

        SpawnEnemies();
        StartCoroutine(GameLoop());
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < numberOfEnemies; i++)
        {
            Transform spawnPoint = positions.GetRandomAvailablePosition();
            if (spawnPoint != null)
            {
                GameObject enemyGO = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                Enemy enemy = enemyGO.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.Initialize(positions, spawnPoint, this, enemySprite);
                    enemies.Add(enemy);
                }
            }
            else
            {
                Debug.LogWarning("Not enough available positions to spawn all enemies.");
                break;
            }
        }
    }

    private IEnumerator GameLoop()
    {
        while (true)
        {
            // 1. Prepare the move for all enemies
            foreach (var enemy in enemies)
            {
                enemy.PrepareNextMove();
            }

            // 2. Blink paths
            List<Coroutine> blinkCoroutines = new List<Coroutine>();
            foreach (var enemy in enemies)
            {
                blinkCoroutines.Add(StartCoroutine(enemy.BlinkPath()));
            }
            // Wait for all blinking to finish
            foreach (var coroutine in blinkCoroutines)
            {
                yield return coroutine;
            }

            // 3. Start moving
            enemiesFinishedMoving = 0;
            foreach (var enemy in enemies)
            {
                enemy.StartMove();
            }

            // 4. Wait for all enemies to finish moving
            while (enemiesFinishedMoving < enemies.Count)
            {
                yield return null;
            }

            // 5. Wait for 2 seconds
            yield return new WaitForSeconds(postMoveWaitTime);
        }
    }

    public void OnEnemyFinishedMoving()
    {
        enemiesFinishedMoving++;
    }
}
