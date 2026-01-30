using Unity.VisualScripting;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    public int width = 256;
    public int height = 256;
    public int depth = 20;

    [Header("Fractal Settings")]
    public float scale = 20f;
    public int octaves = 4;              // no of layers of noise
    [Range(0, 1)]
    public float persistence = 0.5f;     // how much the amplitude decreases per octave
    public float lacunarity = 2.0f;      // how much the frequency increases per octave

    public float offsetX = 100f;
    public float offsetY = 100f;

    void Start()
    {
        offsetX = Random.Range(0f, 9999f);
        offsetY = Random.Range(0f, 9999f);
    }

    void Update()
    {
        Terrain terrain = GetComponent<Terrain>();
        terrain.terrainData = GenerateTerrain(terrain.terrainData);
    }

    TerrainData GenerateTerrain(TerrainData terrainData)
    {
        terrainData.heightmapResolution = width + 1;
        terrainData.size = new Vector3(width, depth, height);
        terrainData.SetHeights(0, 0, GenerateHeights());
        return terrainData;
    }

    float[,] GenerateHeights()
    {
        float[,] heights = new float[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                heights[x, y] = CalculateHeight(x, y);
            }
        }
        return heights;
    }

    float CalculateHeight(int x, int y)
    {
        float total = 0;
        float frequency = 1;
        float amplitude = 1;
        float maxValue = 0; // for normalizing the result back to 0-1

        for (int i = 0; i < octaves; i++)
        {
          
            float xCoord = (float)x / width * scale * frequency + offsetX;
            float yCoord = (float)y / height * scale * frequency + offsetY;

            float perlinValue = Mathf.PerlinNoise(xCoord, yCoord);

            total += perlinValue * amplitude;

            maxValue += amplitude;

            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxValue; //return normalized value
    }
}