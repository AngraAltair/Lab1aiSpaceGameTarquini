using UnityEngine;

/// <summary>
/// Simple obstacle-avoiding spaceship AI.
/// </summary>
public class SpaceshipAI : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 5f;
    public LayerMask obstacleLayer;

    private Vector3 currentDirection;

    void Start()
    {
        currentDirection = transform.forward;
    }

    void Update()
    {
        DetectObstacle();
        MoveForward();
    }

    void DetectObstacle()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, obstacleLayer))
        {
            Vector3 avoidDirection = Vector3.Cross(hit.normal, Vector3.up);
            currentDirection = Vector3.Lerp(
                currentDirection,
                avoidDirection,
                Time.deltaTime * turnSpeed
            );
        }
        else
        {
            currentDirection = Vector3.Lerp(
                currentDirection,
                transform.forward,
                Time.deltaTime * turnSpeed
            );
        }
    }

    void MoveForward()
    {
        transform.position += currentDirection.normalized * speed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(currentDirection);
    }
}


