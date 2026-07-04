using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class VehiclePoolConfig
{
    public string vehicleName;

    public int type;
    public int subType;

    public GameObject prefab;

    public int initialCount = 5;

    public float speed = 0.08f;

    [Header("Spawn Weight")]
    public int weight = 10;
}
public class VehiclePool : MonoBehaviour
{
    [Header("Vehicle Configs")]
    public List<VehiclePoolConfig> vehicleConfigs = new List<VehiclePoolConfig>();

    private Dictionary<string, int> totalCountDict =
        new Dictionary<string, int>();
    private Dictionary<string, Queue<PooledSplineCar>> poolDict =
        new Dictionary<string, Queue<PooledSplineCar>>();

    private Dictionary<string, VehiclePoolConfig> configDict =
        new Dictionary<string, VehiclePoolConfig>();

    private void Awake()
    {
        InitPool();
    }

    private void InitPool()
    {
        foreach (VehiclePoolConfig config in vehicleConfigs)
        {
            string key = MakeKey(config.type, config.subType);

            if (!poolDict.ContainsKey(key))
            {
                poolDict.Add(key, new Queue<PooledSplineCar>());
                configDict.Add(key, config);
                totalCountDict.Add(key, config.initialCount);
            }

            for (int i = 0; i < config.initialCount; i++)
            {
                GameObject obj = Instantiate(config.prefab, transform);
                obj.SetActive(false);

                PooledSplineCar car = obj.GetComponent<PooledSplineCar>();

                if (car == null)
                {
                    car = obj.AddComponent<PooledSplineCar>();
                }

                poolDict[key].Enqueue(car);
            }
        }
    }
    public PooledSplineCar GetVehicle(int type, int subType)
    {
        string key = MakeKey(type, subType);

        if (!poolDict.ContainsKey(key))
        {
            Debug.LogWarning($"Không có pool cho xe Type {type}, SubType {subType}");
            return null;
        }

        if (poolDict[key].Count == 0)
        {
            Debug.LogWarning($"Pool xe Type {type}, SubType {subType} đã hết xe.");
            return null;
        }

        return poolDict[key].Dequeue();
    }

    public void ReturnVehicle(PooledSplineCar car)
    {
        if (car == null) return;

        car.gameObject.SetActive(false);
        car.transform.SetParent(transform);

        string key = MakeKey(car.Type, car.SubType);

        if (!poolDict.ContainsKey(key))
        {
            Debug.LogWarning($"Không tìm thấy pool để trả xe Type {car.Type}, SubType {car.SubType}");
            return;
        }

        poolDict[key].Enqueue(car);
    }

    public VehiclePoolConfig GetConfig(int type, int subType)
    {
        string key = MakeKey(type, subType);

        if (configDict.ContainsKey(key))
        {
            return configDict[key];
        }

        return null;
    }

    public List<VehiclePoolConfig> GetAllConfigs()
    {
        return vehicleConfigs;
    }

    private string MakeKey(int type, int subType)
    {
        return type + "_" + subType;
    }
    public int GetAvailableCount(int type, int subType)
    {
    string key = MakeKey(type, subType);

    if (!poolDict.ContainsKey(key))
    {
        return 0;
    }

    return poolDict[key].Count;
    }

    public int GetTotalCount(int type, int subType)
    {
        string key = MakeKey(type, subType);

        if (!totalCountDict.ContainsKey(key))
        {
            return 0;
        }

        return totalCountDict[key];
    }

    public int GetActiveCount(int type, int subType)
    {
        int total = GetTotalCount(type, subType);
        int available = GetAvailableCount(type, subType);

        return total - available;
    }
}
