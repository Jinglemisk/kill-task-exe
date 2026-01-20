using UnityEngine;

// Temporary test script - randomly walks in different directions every 2 seconds
// Delete this script after testing the blend tree
public class RandomWalkTest : MonoBehaviour
{
    private Animator _animator;
    private float _timer = 0f;
    private float _interval = 2f;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _interval)
        {
            _timer = 0f;
            SetRandomDirection();
        }
    }

    private void SetRandomDirection()
    {
        // Random values between -1 and 1 for both axes
        float moveX = Random.Range(-1f, 1f);
        float moveY = Random.Range(-1f, 1f);

        // 20% chance to idle (both values near zero)
        if (Random.value < 0.2f)
        {
            moveX = 0f;
            moveY = 0f;
        }

        _animator.SetFloat("moveX", moveX);
        _animator.SetFloat("moveY", moveY);

        Debug.Log($"RandomWalk: moveX={moveX:F2}, moveY={moveY:F2}");
    }
}
