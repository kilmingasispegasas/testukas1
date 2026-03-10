using UnityEngine;
using Unity.Mathematics;

[System.Serializable]
public struct Biome
{
    public string name;
    public float minTemp, maxTemp;
    public float minHumidity, maxHumidity;
    
    public GameObject[] prefabs;
}

public class NoiseGen : MonoBehaviour
{
    public int width = 50;
    public int height = 50;
    public float scale = 15f;

    public float2 landmassOffset = new float2(0, 0);
    public float2 temperatureOffset = new float2(1000, 1000);
    public float2 humidityOffset = new float2(5000, 5000);

    [Range(0f, 1f)]
    public float waterLevel = 0.4f;
    public GameObject[] waterPrefabs; 

    public Biome[] landBiomes;

    void Start()
    {
        GenerateWorld();
    }

    void GenerateWorld()
    {
        float[,] landmassMap = new float[width, height];
        float[,] temperatureMap = new float[width, height];
        float[,] humidityMap = new float[width, height];
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float2 pos = new float2(x, y) / scale;

                landmassMap[x, y] = (noise.snoise(pos + landmassOffset) + 1f) / 2f;
                temperatureMap[x, y] = (noise.snoise(pos + temperatureOffset) + 1f) / 2f;
                humidityMap[x, y] = (noise.snoise(pos + humidityOffset) + 1f) / 2f;
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                SpawnTile(x, y, landmassMap[x, y], temperatureMap[x, y], humidityMap[x, y]);
            }
        }
    }
    public float heightMultiplier = 10f;
    void SpawnTile(int x, int y, float landmass, float temperature, float humidity)
    {
        GameObject prefabToSpawn = null;
        float yposition = landmass * heightMultiplier;

        if (landmass < waterLevel)
        {
            if (waterPrefabs.Length > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, waterPrefabs.Length);
                prefabToSpawn = waterPrefabs[randomIndex];
            }
        }
        else
        {

            foreach (Biome biome in landBiomes)
            {
                if (temperature >= biome.minTemp && temperature <= biome.maxTemp &&
                    humidity >= biome.minHumidity && humidity <= biome.maxHumidity)
                {
                    if (biome.prefabs.Length > 0)
                    {
                        int randomIndex = UnityEngine.Random.Range(0, biome.prefabs.Length);
                        prefabToSpawn = biome.prefabs[randomIndex];
                    }
                    break; 
                }
            }
        }

        if (prefabToSpawn != null)
        {
            Vector3 spawnPosition = new Vector3(x, yposition, y);
            Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, this.transform);
        }
    }
}