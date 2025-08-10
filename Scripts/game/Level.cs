using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Level : MonoBehaviour
{
    [SerializeField] private int levelNo;
    [SerializeField] private float length = 500;
    [SerializeField] private ToyBase[] _obstaclePrefabs;
    [SerializeField] private ToyBase[] _hazardPrefabs;
    [SerializeField] private ToyBase[] _bonusPrefabs;
    [SerializeField] private float toyRate = 30;

    [SerializeField] private float obstacleRate = 30;
    [SerializeField] private float hazardRate = 10;
    [SerializeField] private float bonusRate = 5;
    
    [SerializeField] private bool twoFloorChunk = false;
    [SerializeField] private float flyToysYLevel;
    [SerializeField] private Material levelMaterial;
    
    public float LevelLength => length;
    public int LevelNo => levelNo;
    
    private Chunk[] _chunks;
    
    public IEnumerator PrepareRoutine(Chunk[] chunks)
    {
        _chunks = chunks;
        float totalDuration = 2f;
        float durationPerChunk = totalDuration / chunks.Length;
        foreach (var chunk in chunks)
        {
            chunk.SetMaterial(levelMaterial);
            yield return DrawOnChunkRoutineA(chunk, durationPerChunk);
        }
    }

    public void Prepare(Chunk[] chunks)
    {
        _chunks = chunks;
        foreach (var chunk in chunks)
        {
            chunk.SetMaterial(levelMaterial);
            DrawOnChunk(chunk);
        }
    }

    private void DrawOnChunk(Chunk chunk)
    {
        for (var x = 0; x < chunk.Canvas.Columns; x++)
        {
            for (var z = 0; z < chunk.Canvas.Rows; z++)
            {
                var roll = Random.Range(0f, 100f);
                if (!(roll <= toyRate)) continue;
                
                roll = Random.Range(0f, 100f);
                if (!(roll <= obstacleRate))
                {
                    var t = Instantiate(_obstaclePrefabs[Random.Range(0, _obstaclePrefabs.Length)]);
                    chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    continue;
                }

                roll = Random.Range(0f, 100f);
                if (!(roll <= hazardRate))
                {
                    var t = Instantiate(_hazardPrefabs[Random.Range(0, _hazardPrefabs.Length)]);

                    chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    continue;
                }
                
                roll = Random.Range(0f, 100f);
                if (!(roll <= bonusRate))
                {
                    var t = Instantiate(RollRandomBonus(_bonusPrefabs));
                    chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                }
            }
        }
    }

    private IEnumerator DrawOnChunkRoutine(Chunk chunk, float frameDelay = 0.005f)
    {
        for (var x = 0; x < chunk.Canvas.Columns; x++)
        {
            for (var z = 0; z < chunk.Canvas.Rows; z++)
            {
                var roll = Random.Range(0f, 100f);
                if (roll <= toyRate)
                {
                    roll = Random.Range(0f, 100f);
                    if (roll <= obstacleRate)
                    {
                        var t = Instantiate(_obstaclePrefabs[Random.Range(0, _obstaclePrefabs.Length)]);
                        chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    }
                    else if ((roll = Random.Range(0f, 100f)) <= hazardRate)
                    {
                        var t = Instantiate(_hazardPrefabs[Random.Range(0, _hazardPrefabs.Length)]);
                        chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    }
                    else if ((roll = Random.Range(0f, 100f)) <= bonusRate)
                    {
                        var t = Instantiate(RollRandomBonus(_bonusPrefabs));
                        chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    }
                }

                // отпускать кадр примерно каждые N итераций
                yield return new WaitForSeconds(frameDelay);
            }
        }
    }
    
    private IEnumerator DrawOnChunkRoutineA(Chunk chunk, float maxDurationPerChunk)
    {
        float startTime = Time.realtimeSinceStartup;
        
        int columns = chunk.Canvas.Columns;
        int rows = chunk.Canvas.Rows;

        for (var x = 0; x < columns; x++)
        {
            for (var z = 0; z < rows; z++)
            {
                var roll = Random.Range(0f, 100f);
                if (roll <= toyRate)
                {
                    roll = Random.Range(0f, 100f);
                    if (roll <= obstacleRate)
                    {
                        var t = Instantiate(_obstaclePrefabs[Random.Range(0, _obstaclePrefabs.Length)]);
                        chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    }
                    else if ((roll = Random.Range(0f, 100f)) <= hazardRate)
                    {
                        var t = Instantiate(_hazardPrefabs[Random.Range(0, _hazardPrefabs.Length)]);
                        chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    }
                    else if ((roll = Random.Range(0f, 100f)) <= bonusRate)
                    {
                        var t = Instantiate(RollRandomBonus(_bonusPrefabs));
                        chunk.Canvas.PutObject(t, x, z, flyToysYLevel);
                    }
                }

                // Если вышли за лимит времени — отпускаем кадр
                if (Time.realtimeSinceStartup - startTime >= maxDurationPerChunk)
                {
                    startTime = Time.realtimeSinceStartup;
                    yield return null;
                }
            }
        }
    }
    
    private static ToyBase RollRandomBonus(ToyBase[] toys)
    {
        float totalWeight = 0f;

        // 1. Считаем сумму всех rate
        foreach (var toy in toys)
            totalWeight += toy.Rate;

        // 2. Рандомное значение от 0 до totalWeight
        float roll = Random.Range(0f, totalWeight);

        // 3. Находим, кто попал под roll
        float cumulative = 0f;
        foreach (var toy in toys)
        {
            cumulative += toy.Rate;
            if (roll <= cumulative)
                return toy;
        }

        return null; // На всякий случай (не должен сработать)
    }
    
    public IEnumerator FreeToys()
    {
        foreach (var chunk in _chunks)
        {
            chunk.Canvas.Clear();
            yield return null;
        }

        _chunks = null;
    }
}
