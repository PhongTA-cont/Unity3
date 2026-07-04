using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class PooledSplineCar : MonoBehaviour
{
    [Header("Spline")]
    private SplineContainer splineContainer;
    private int splineIndex;

    [Header("Movement")]
    private float speed;
    public float yOffset = 0.2f;
    public float rotationSpeed = 10f;

    [Header("Spawn / Despawn Point")]
    [Range(0f, 1f)]
    public float spawnProgress = 0.05f;

    [Range(0f, 1f)]
    public float despawnProgress = 1f;

    private float t;
    private bool isRunning;

    private VehiclePool pool;

    public int Type { get; private set; }
    public int SubType { get; private set; }

    public void Init(
        SplineContainer spline,
        int splineIndex,
        float speed,
        VehiclePool pool,
        int type,
        int subType
    )
    {
        this.splineContainer = spline;
        this.splineIndex = splineIndex;
        this.speed = speed;
        this.pool = pool;
        this.Type = type;
        this.SubType = subType;

        // Xe xuất hiện tại điểm spawnProgress, không phải luôn luôn t = 0
        t = spawnProgress;

        isRunning = true;

        gameObject.SetActive(true);

        SetTransformBySpline();
    }

    private void Update()
    {
        if (!isRunning) return;
        if (splineContainer == null) return;

        Move();
    }

    private void Move()
    {
        t += speed * Time.deltaTime;

        // Khi xe tới despawnProgress thì trả về pool
        if (t >= despawnProgress)
        {
            ReturnToPool();
            return;
        }

        SetTransformBySpline();
    }

    private void SetTransformBySpline()
    {
        float3 position = splineContainer.EvaluatePosition(splineIndex, t);

        transform.position = new Vector3(
            position.x,
            position.y + yOffset,
            position.z
        );

        float3 tangent = splineContainer.EvaluateTangent(splineIndex, t);

        Vector3 direction = new Vector3(
            tangent.x,
            0f,
            tangent.z
        );

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    private void ReturnToPool()
    {
        isRunning = false;

        if (pool != null)
        {
            pool.ReturnVehicle(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}