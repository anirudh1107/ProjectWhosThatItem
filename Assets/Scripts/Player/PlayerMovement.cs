using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _movementSpeed = 5f;
    [SerializeField] private float _dashSpeed = 10f;

    private bool isDashing;
    private float dashTime;
    private float dashTimeLimit = 0.3f;
    private float horizontalAxis;
    private float verticalAxis;
    private Vector2 lastDir;
    private bool canMove = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isDashing = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove) return;

        horizontalAxis = Input.GetAxis("Horizontal");
        verticalAxis = Input.GetAxis("Vertical");

        if (!isDashing)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                isDashing = true;
                dashTime = 0f;
                StartCoroutine(DashMovement(lastDir));
                isDashing = false;
            }

            Vector2 direction = new Vector2(horizontalAxis, verticalAxis);
            lastDir = direction;
            this.transform.Translate(direction * _movementSpeed * Time.deltaTime);
        }
    }

    public IEnumerator DashMovement(Vector2 dashDir)
    {
        while (dashTime < dashTimeLimit)
        {
            this.transform.Translate(dashDir * _dashSpeed * Time.deltaTime);
            dashTime += Time.deltaTime;
            yield return null;
        }
    }

    public void ApplyPushback(Vector2 direction, float force, float duration)
    {
        StartCoroutine(PushbackCoroutine(direction, force, duration));
    }

    private IEnumerator PushbackCoroutine(Vector2 direction, float force, float duration)
    {
        canMove = false;
        float timer = 0;
        while (timer < duration)
        {
            transform.Translate(direction * force * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }
        canMove = true;
    }
}
