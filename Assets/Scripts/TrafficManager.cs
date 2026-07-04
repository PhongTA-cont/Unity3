using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class TrafficManager : MonoBehaviour
{
    [Header("References")]
    public VehiclePool vehiclePool;
    public SplineContainer splineContainer;
    public int splineIndex = 0;

    [Header("Spawn")]
    public float spawnInterval = 2f;
    public bool useSpawnWeight = true;

    [Header("Type / SubType Random")]
    public bool spawnByTypeAndSubType = true;
    public int randomTypeMin = 0;
    public int randomTypeMax = 2;
    public int randomSubTypeMin = 0;
    public int randomSubTypeMax = 7;
    public bool fallbackToSameType = true;
    public bool fallbackToAnyType = true;

    private Coroutine spawnCoroutine;

    private void Start()
    {
        if (vehiclePool == null)
        {
            Debug.LogError("Chua gan VehiclePool!");
            return;
        }

        if (splineContainer == null)
        {
            Debug.LogError("Chua gan SplineContainer!");
            return;
        }

        spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnRandomVehicle();

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnRandomVehicle()
    {
        VehiclePoolConfig config = spawnByTypeAndSubType
            ? GetRandomConfigByTypeAndSubTypeWithFallback()
            : GetRandomConfigWithFallback();

        if (config == null) return;

        PooledSplineCar car = vehiclePool.GetVehicle(config.type, config.subType);

        if (car == null) return;

        car.Init(
            splineContainer,
            splineIndex,
            config.speed,
            vehiclePool,
            config.type,
            config.subType
        );
    }

    private VehiclePoolConfig GetRandomConfigByTypeAndSubTypeWithFallback()
    {
        int randomType = GetRandomInclusive(randomTypeMin, randomTypeMax);
        int randomSubType = GetRandomInclusive(randomSubTypeMin, randomSubTypeMax);

        VehiclePoolConfig exactConfig = GetConfigIfSpawnable(randomType, randomSubType);

        if (exactConfig != null)
        {
            return exactConfig;
        }

        if (fallbackToSameType)
        {
            VehiclePoolConfig sameTypeConfig = GetRandomConfigByType(randomType);

            if (sameTypeConfig != null)
            {
                Debug.LogWarning(
                    $"Random ra Type {randomType}, SubType {randomSubType} khong hop le/het xe. Fallback sang xe cung Type {randomType}: {sameTypeConfig.vehicleName}"
                );

                return sameTypeConfig;
            }
        }

        if (fallbackToAnyType)
        {
            VehiclePoolConfig anyConfig = GetRandomConfigWithFallback();

            if (anyConfig != null)
            {
                Debug.LogWarning(
                    $"Random ra Type {randomType}, SubType {randomSubType} khong hop le/het xe. Fallback sang xe bat ky: {anyConfig.vehicleName}"
                );

                return anyConfig;
            }
        }

        Debug.LogWarning(
            $"Khong spawn duoc xe cho Type {randomType}, SubType {randomSubType} vi khong con pool phu hop."
        );

        return null;
    }

    private VehiclePoolConfig GetRandomConfigWithFallback()
    {
        return useSpawnWeight
            ? GetRandomConfigByWeight()
            : GetRandomConfigNormal();
    }

    private VehiclePoolConfig GetRandomConfigNormal()
    {
        return GetRandomFromConfigs(GetSpawnableConfigs());
    }

    private VehiclePoolConfig GetRandomConfigByType(int type)
    {
        List<VehiclePoolConfig> configs = GetSpawnableConfigsByType(type);

        return useSpawnWeight
            ? GetRandomByWeightFromConfigs(configs)
            : GetRandomFromConfigs(configs);
    }

    private VehiclePoolConfig GetRandomConfigByWeight()
    {
        return GetRandomByWeightFromConfigs(GetSpawnableConfigs());
    }

    private VehiclePoolConfig GetRandomByWeightFromConfigs(List<VehiclePoolConfig> configs)
    {
        if (configs == null || configs.Count == 0)
        {
            return null;
        }

        int totalWeight = 0;

        foreach (VehiclePoolConfig config in configs)
        {
            totalWeight += Mathf.Max(0, config.weight);
        }

        if (totalWeight <= 0)
        {
            return GetRandomFromConfigs(configs);
        }

        int randomValue = Random.Range(0, totalWeight);
        int current = 0;

        foreach (VehiclePoolConfig config in configs)
        {
            current += Mathf.Max(0, config.weight);

            if (randomValue < current)
            {
                return config;
            }
        }

        return configs[0];
    }

    private List<VehiclePoolConfig> GetSpawnableConfigs()
    {
        List<VehiclePoolConfig> configs = vehiclePool.GetAllConfigs();
        List<VehiclePoolConfig> spawnableConfigs = new List<VehiclePoolConfig>();

        if (configs == null)
        {
            return spawnableConfigs;
        }

        foreach (VehiclePoolConfig config in configs)
        {
            if (IsConfigSpawnable(config))
            {
                spawnableConfigs.Add(config);
            }
        }

        return spawnableConfigs;
    }

    private List<VehiclePoolConfig> GetSpawnableConfigsByType(int type)
    {
        List<VehiclePoolConfig> configs = vehiclePool.GetAllConfigs();
        List<VehiclePoolConfig> spawnableConfigs = new List<VehiclePoolConfig>();

        if (configs == null)
        {
            return spawnableConfigs;
        }

        foreach (VehiclePoolConfig config in configs)
        {
            if (config.type == type && IsConfigSpawnable(config))
            {
                spawnableConfigs.Add(config);
            }
        }

        return spawnableConfigs;
    }

    private VehiclePoolConfig GetConfigIfSpawnable(int type, int subType)
    {
        VehiclePoolConfig config = vehiclePool.GetConfig(type, subType);

        if (IsConfigSpawnable(config))
        {
            return config;
        }

        return null;
    }

    private bool IsConfigSpawnable(VehiclePoolConfig config)
    {
        if (config == null)
        {
            return false;
        }

        return vehiclePool.GetAvailableCount(config.type, config.subType) > 0;
    }

    private VehiclePoolConfig GetRandomFromConfigs(List<VehiclePoolConfig> configs)
    {
        if (configs == null || configs.Count == 0)
        {
            return null;
        }

        int index = Random.Range(0, configs.Count);
        return configs[index];
    }

    private int GetRandomInclusive(int min, int max)
    {
        int normalizedMin = Mathf.Min(min, max);
        int normalizedMax = Mathf.Max(min, max);

        return Random.Range(normalizedMin, normalizedMax + 1);
    }
}
