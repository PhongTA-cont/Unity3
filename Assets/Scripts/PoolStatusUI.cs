using System.Text;
using UnityEngine;
using TMPro;

public class PoolStatusUI : MonoBehaviour
{
    [Header("References")]
    public VehiclePool vehiclePool;
    public TextMeshProUGUI statusText;

    [Header("Refresh")]
    public float refreshInterval = 0.2f;

    private float timer;
    private StringBuilder builder = new StringBuilder();

    private void Update()
    {
        if (vehiclePool == null || statusText == null)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= refreshInterval)
        {
            timer = 0f;
            RefreshUI();
        }
    }

    private void RefreshUI()
    {
        builder.Clear();

        builder.AppendLine("TRAFFIC POOL STATUS");

        foreach (VehiclePoolConfig config in vehiclePool.GetAllConfigs())
        {
            int available = vehiclePool.GetAvailableCount(config.type, config.subType);
            int active = vehiclePool.GetActiveCount(config.type, config.subType);
            int total = vehiclePool.GetTotalCount(config.type, config.subType);

            builder.AppendLine(
                $"{config.vehicleName}  ({config.type}, {config.subType})"
            );

            builder.AppendLine(
                $"Pool: {available}/{total} | Running: {active}"
            );

            builder.AppendLine();
        }

        statusText.text = builder.ToString();
    }
}