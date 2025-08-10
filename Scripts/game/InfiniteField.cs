using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class InfiniteField : LevelGenerator
{
    [SerializeField] private ChunkProvider chunkProvider;
    [SerializeField] private Transform spawnPoint; // Center point of the chunk
    [SerializeField] private Transform finishPoint; // Player position (Point B)

    private readonly Queue<Chunk> _activeChunks = new();

    private Player _player;

    private float _traveledDistance = 0;
    private float _nextTravelPoint = 0;

    private int _levelToPrepare = 0;
    private int _levelUnderPlayer = 0;

    private bool _isPaused = true;

    private Dictionary<int, Level> levels = new();

    private void Start()
    {
        levels.Clear();

        for (var i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            var level = child.GetComponent<Level>();

            if (level == null) continue;
            if (!levels.TryAdd(level.LevelNo, level))
                throw new Exception($"Level field already exists {level.LevelNo}");
        }

        chunkProvider.LevelInSceneOver += ChunkProviderOnLevelInSceneOver;
    }

    private void ChunkProviderOnLevelInSceneOver(Level obj)
    {
        StartCoroutine(levels[obj.LevelNo].FreeToys());
    }

    void Update()
    {
        if (_isPaused) return;

        MoveChunks();
        CheckChunks();
    }

    private void StartingBuild()
    {
        _lastLevelRunning = false;
        _activeChunks.Clear();
        _traveledDistance = 0;
        _levelToPrepare = 0;
        _nextTravelPoint = levels[_levelToPrepare].LevelLength;
        chunkProvider.PreparePageAndSetCurrent(levels[_levelToPrepare]);

        var zCursor = finishPoint.position.z;

        while (zCursor <= spawnPoint.position.z)
        {
            var chunk = chunkProvider.GetChunk();
            
            chunk.transform.position = new Vector3(finishPoint.position.x, 0, zCursor);
            _activeChunks.Enqueue(chunk);

            if (zCursor >= _nextTravelPoint)
            {
                var halfChunk1 = chunkProvider.ChunkSizeZ / 2;
                _levelToPrepare++;
                chunkProvider.PreparePageAndSetCurrent(levels[_levelToPrepare]);
                var halfChunk2 = chunkProvider.ChunkSizeZ / 2;
                zCursor += halfChunk1 + halfChunk2;
                _nextTravelPoint += levels[_levelToPrepare].LevelLength;
            }
            else
                zCursor += chunkProvider.ChunkSizeZ;
        }

        _levelUnderPlayer = chunkProvider.GetLevelOfPage(_activeChunks.Peek().PageID).LevelNo;
        RaiseLevelChanged(_levelUnderPlayer);
        _levelToPrepare++;
        chunkProvider.StartPreparingPageFor(levels[_levelToPrepare]);
        _traveledDistance += zCursor;
        Debug.Log("INITIAL build completed");
    }

    void MoveChunks()
    {
        foreach (var chunk in _activeChunks)
            chunk.Move(_player.Velocity);
        
        _traveledDistance += Mathf.Abs(_player.Velocity.z * Time.deltaTime);
    }

    private bool _lastLevelRunning = false;
    void CheckChunks()
    {
        //if (_activeChunks.Count <= 0 || _activeChunks.Peek().transform.position.z >= finishPoint.position.z) return;
        if (_activeChunks.Count <= 0 || _activeChunks.Peek().transform.position.z + chunkProvider.ChunkSizeZ / 2 >= finishPoint.position.z) return;
        chunkProvider.ReleaseChunk(_activeChunks.Dequeue());
        
        var cl = chunkProvider.GetLevelOfPage(_activeChunks.Peek().PageID).LevelNo;
        if (cl != _levelUnderPlayer)
        {
            _levelUnderPlayer = cl;
            RaiseLevelChanged(_levelUnderPlayer);
        }
        
        float chunkInterval = 0;        
        if(_levelUnderPlayer == levels.Keys.Max()) chunkInterval = chunkProvider.ChunkSizeZ;
        else if (_traveledDistance >= _nextTravelPoint && !_lastLevelRunning)
        {
            Debug.Log($"CheckChunks() : >>>>>>>>> TRAVEL POINT OF LEVEL {chunkProvider.GetLevelOfCurrentPage().LevelNo} ({_traveledDistance:0000}) IS DONE <<<<<<<<<<<");
            var halfChunk1 = chunkProvider.ChunkSizeZ / 2;
            chunkProvider.NextPage();
            Debug.Log($"CheckChunks() : We ENTERED To Page of level {chunkProvider.GetLevelOfCurrentPage().LevelNo} ");
            var halfChunk2 = chunkProvider.ChunkSizeZ / 2;
            _nextTravelPoint += chunkProvider.GetLevelOfCurrentPage().LevelLength;
            chunkInterval = halfChunk1 + halfChunk2;
            
            _levelToPrepare++;
            if(_levelToPrepare <= levels.Keys.Max())
                chunkProvider.StartPreparingPageFor(levels[_levelToPrepare]);
            else _lastLevelRunning = true;
        }
        else
        {
            chunkInterval = chunkProvider.ChunkSizeZ;
        }

        var chunk = chunkProvider.GetChunk();
        chunk.transform.position = new Vector3(spawnPoint.position.x, 0,
            _activeChunks.Last().transform.position.z + chunkInterval);

        _activeChunks.Enqueue(chunk);
    }
    
    public override void StopGame()
    {
        _isPaused = true;
        Debug.Log("STOPPED");
        chunkProvider.ResetPages();
    }

    protected override void OnStartGame()
    {
        if (levels.Count <= 0) throw new InvalidOperationException("No chunks provider.");
        StartingBuild();
        _isPaused = false;
    }

    protected override IEnumerator OnBuild()
    {
        _player ??= FindFirstObjectByType<Player>();
        _player ??= Resources.FindObjectsOfTypeAll<Player>()
            .FirstOrDefault(p => p.gameObject.scene.IsValid() && p.hideFlags == HideFlags.None);

        if (_player == null) throw new InvalidOperationException("No player found.");

        //if (levels.Count <= 0) throw new InvalidOperationException("No chunks provider.");
        
        yield return chunkProvider.BuildChunkPagesRoutine(Vector3.Distance(spawnPoint.position, finishPoint.position));
    }
}