using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class ChunkProvider : MonoBehaviour
{
    [SerializeField] private Chunk flatChunkPrefab;
    [SerializeField] private Chunk tunnelChunkPrefab;
    
    public float ChunkSizeZ => flatChunkPrefab.ChunkSizeZ;
    
    private ChunkPage _currentChunkPage = null;
    
    private readonly Queue<ChunkPage> _preparedChunkPagesBuffer = new();
    
    private ChunkPage[] _chunkPages;

    public event Action<Level> LevelInSceneOver;
    
    private void ChunkPageOnLevelIsOver(Level obj)
    {
        LevelInSceneOver?.Invoke(obj);
    }

    public IEnumerator BuildChunkPagesRoutine(float chunkWayLenght)
    {
        if(_chunkPages != null) yield break;
        
        var chunkCount = Mathf.CeilToInt((chunkWayLenght / flatChunkPrefab.ChunkSizeZ) * 1.15f);
        
        _chunkPages = new ChunkPage[3];

        var chunkList = new List<Chunk>();
        for (var i = 0; i < _chunkPages.Length; i++)
        {
            chunkList.Clear();
            for (var j = 0; j < chunkCount; j++)
            {
                var chunk = Instantiate(flatChunkPrefab);
                chunk.gameObject.SetActive(false);
                yield return chunk.GenerateChunkRoutine(false);    
                chunkList.Add(chunk);
            }
            
            _chunkPages[i] = new ChunkPage(i, chunkList.ToArray());
            _chunkPages[i].LevelIsOver += ChunkPageOnLevelIsOver;
        }

        _currentChunkPage = null;
    }

    public Level GetLevelOfPage(int pageId)
    {
        return _chunkPages[pageId].AttachedLevel;
    }

    public Level GetLevelOfCurrentPage()
    {
        return _currentChunkPage?.AttachedLevel;
    }
    
    public void ResetPages()
    {
        _currentChunkPage = null;
        foreach (var chP in _chunkPages)
        {
            foreach (var ch in chP.Chunks) ch.Canvas.Clear();
            chP.ResetPage();
            chP.Hide();
        }

        var x = _chunkPages.Count(f => f.IsEmpty);
        
        _preparedChunkPagesBuffer.Clear();
    }
    
    public void PreparePageAndSetCurrent(Level lvl)
    {
        var freePage = GetEmptyChunkPage();
        lvl.Prepare(freePage.Chunks);
        freePage.AttachLevel(lvl);
        _currentChunkPage = freePage;
    }

    public void StartPreparingPageFor(Level lvl)
    {
        StartCoroutine(PreparePageRoutine(lvl));
    }
    
    private IEnumerator PreparePageRoutine(Level lvl)
    {
        var freePage = GetEmptyChunkPage();
        Debug.Log($"StartPreparingPageFor() : PAGE {freePage.Id} is used FOR LEVEL {lvl.LevelNo}");
        yield return lvl.PrepareRoutine(freePage.Chunks);
        freePage.AttachLevel(lvl);
        _preparedChunkPagesBuffer.Enqueue(freePage);
        Debug.Log($"StartPreparingPageFor() : LEVEL {lvl.LevelNo} ON PAGE {freePage.Id} waits TO RUN");
    }
    
    public void NextPage()
    {
        if (_preparedChunkPagesBuffer.Count == 0) return;
        _currentChunkPage = _preparedChunkPagesBuffer.Dequeue();
        Debug.Log($"=> [NEXT PAGE] NextPage() :: level {_currentChunkPage.AttachedLevel.LevelNo} IS RUNNING NOW");
    }
    
    public Chunk GetChunk()
    {
        if(_currentChunkPage == null) throw new Exception("No chunk page in work");
        var res = _currentChunkPage.GetChunk();
        return res;
    }

    public void ReleaseChunk(Chunk chunk)
    {
        _chunkPages.FirstOrDefault(x => x.Id == chunk.PageID)?.ReturnChunk(chunk);
    }

    private ChunkPage GetEmptyChunkPage()
    {
        foreach (var t in _chunkPages)
        {
            if (t.IsEmpty)
                return t;
        }
        
        throw new IndexOutOfRangeException("No empty chunk page found");
    }
    
    private class ChunkPage
    {
        private readonly Chunk[] _chunks;
        private readonly int _pageId;
        private Level _attachedLevel = null;
        
        private int _activeChunkCount = 0;
        
        public Level AttachedLevel => _attachedLevel;
        public Chunk[] Chunks => _chunks;
        public bool IsEmpty { get; private set; }
        public int Id => _pageId;
        public event Action<Level> LevelIsOver;
        
        public ChunkPage(int id, Chunk[] chunks)
        {
            _pageId = id;
            foreach (var chunk in chunks)
                chunk.AttachToPage(_pageId);
            
            _inactiveChunkBuffer.Clear();
            _chunks = chunks;
            IsEmpty = true;

        }

        public void ResetPage()
        {
            _inactiveChunkBuffer.Clear();
            IsEmpty = true;
            _attachedLevel = null;
            _activeChunkCount = 0;
        }
        
        public void Hide()
        {
            foreach (var chunk in _chunks)
                chunk.gameObject.SetActive(false);
        }
        
        public void ReturnChunk(Chunk chunk)
        {
            if(chunk.PageID != _pageId) throw new Exception("Chunk is not from this page");
            
            chunk.gameObject.SetActive(false);
            
            _activeChunkCount--;
            
            if(_activeChunkCount > 0) return;
            
            IsEmpty = true;
            LevelIsOver?.Invoke(_attachedLevel);
            Debug.Log($"ReturnChunk() : Page of level {_attachedLevel.LevelNo} is RELEASED");
            
            _attachedLevel = null;
            
        }
        
        public void AttachLevel(Level level)
        {
            _attachedLevel = level;
            IsEmpty = false;
            Debug.Log($"AttachLevel() Level {_attachedLevel.LevelNo} is attached to page {_pageId}");
        }

        private readonly List<Chunk> _inactiveChunkBuffer = new();
        public Chunk GetChunk()
        {
            _inactiveChunkBuffer.Clear();

            foreach (var t in _chunks)
            {
                if (!t.gameObject.activeSelf)
                    _inactiveChunkBuffer.Add(t);
            }

            if (_inactiveChunkBuffer.Count == 0)
                return null;

            var res = _inactiveChunkBuffer[Random.Range(0, _inactiveChunkBuffer.Count)];
            res.gameObject.SetActive(true);
            
            _activeChunkCount++;
            
            res.RestoreToys();
            
            return res;
        }
    }
}
