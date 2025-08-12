using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer), typeof(SpriteRenderer))]
public class Enemy : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private SpriteRenderer spriteRenderer;
    private Positions positions;
    private EnemyManager enemyManager;
    private Transform currentPositionTransform;
    private Transform targetPositionTransform;
    private LineRenderer lineRenderer;

    public float moveSpeed = 2f;
    public int blinkCount = 3;
    public float blinkDuration = 0.1f;

    public void Initialize(Positions posManager, Transform startPos, EnemyManager manager, Sprite sprite)
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        positions = posManager;
        enemyManager = manager;
        currentPositionTransform = startPos;
        transform.position = startPos.position;
        spriteRenderer.sprite = sprite;

        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
    }

    public void PrepareNextMove()
    {
        PositionType currentSide = positions.GetPositionType(currentPositionTransform);
        targetPositionTransform = positions.GetNewAvailablePosition(currentSide);

        if (targetPositionTransform != null)
        {
            lineRenderer.SetPosition(0, currentPositionTransform.position);
            lineRenderer.SetPosition(1, targetPositionTransform.position);
        }
    }

    public IEnumerator BlinkPath()
    {
        if (targetPositionTransform == null) yield break;

        for (int i = 0; i < blinkCount; i++)
        {
            lineRenderer.enabled = true;
            yield return new WaitForSeconds(blinkDuration);
            lineRenderer.enabled = false;
            yield return new WaitForSeconds(blinkDuration);
        }
    }

    public void StartMove()
    {
        if (targetPositionTransform != null)
        {
            StartCoroutine(MoveToTarget());
        }
        else
        {
            // If no path, count as "finished" immediately
            enemyManager.OnEnemyFinishedMoving();
        }
    }

    private IEnumerator MoveToTarget()
    {
        Vector2 startPosition = transform.position;
        Vector2 endPosition = targetPositionTransform.position;
        float journeyLength = Vector2.Distance(startPosition, endPosition);

        if (journeyLength > 0)
        {
            Vector2 direction = (endPosition - startPosition).normalized;
            transform.up = direction;

            float startTime = Time.time;
            while (Vector2.Distance(transform.position, endPosition) > 0.01f)
            {
                float distCovered = (Time.time - startTime) * moveSpeed;
                float fractionOfJourney = distCovered / journeyLength;
                transform.position = Vector2.Lerp(startPosition, endPosition, fractionOfJourney);
                yield return null;
            }
        }

        transform.position = endPosition;

        // Update state and notify manager
        positions.ReleasePosition(currentPositionTransform);
        currentPositionTransform = targetPositionTransform;
        enemyManager.OnEnemyFinishedMoving();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(transform.position);
            }
        }
    }
}
