using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private int templateColumns;
    [SerializeField] private int templateRows;
    [SerializeField] private float cubeSizeX;
    [SerializeField] private float cubeSizeZ;
    [SerializeField] private GameObject landCubePrefab;
    [SerializeField] private float _lowY;
    [SerializeField] private float _highY;
    [SerializeField] private float _floorHeight = 2;
    
    public float ChunkSizeZ => cubeSizeZ * templateRows;

    public int PageID { get; private set; }
    
    private int _columns;
    private int _rows;
    private float _xSize;
    private float _zSize;
    
    public ChunkCanvas Canvas { get; private set; }
    
    public void AttachToPage(int pageId)
    {
        PageID = pageId;
    }
    
    public IEnumerator GenerateChunkRoutine(bool twoFloorChunk)
    {
        _columns = templateColumns;
        _rows = templateRows;
        _xSize = cubeSizeX;
        _zSize = cubeSizeZ;
        
        var offsetX = (_columns - 1) * _xSize / 2;
        var offsetZ = (_rows - 1) * _zSize / 2;
        
        List<LandCube> landCubs = new List<LandCube>();

        var points = new ChunkItemPosition[_columns * _rows];
        
        float delay = 1f;
        float elapsedTime = 0f;
        
        for (var x = 0; x < _columns; x++)
        {
            for (var z = 0; z < _rows; z++)
            {
                float landCubeYPos = Random.Range(_lowY, _highY);
                
                // land cube
                var position = new Vector3(x * _xSize - offsetX, landCubeYPos, z * _zSize - offsetZ);
                var cube = Instantiate(landCubePrefab, position, Quaternion.identity, transform);
                cube.transform.localScale = new Vector3(_xSize, 1, _zSize);
                
                landCubs.Add(cube.GetComponent<LandCube>());
                points[z * _columns + x] = new ChunkItemPosition { Position = position, Toy = null };
                
                if (twoFloorChunk)
                {
                    // land cube
                    position = new Vector3(x * _xSize - offsetX, Random.Range(_lowY, _highY) + _floorHeight, z * _zSize - offsetZ);
                    cube = Instantiate(landCubePrefab, position, Quaternion.identity, transform);
                    cube.transform.localScale = new Vector3(_xSize, 1, _zSize);

                    var landCube = cube.GetComponent<LandCube>();
                    
                    landCubs.Add(landCube);
                }
                
                // ⏱ контроль нагрузки через накопленное время
                elapsedTime += Time.unscaledDeltaTime;
                if (elapsedTime >= delay)
                {
                    elapsedTime = 0f;
                    yield return null;
                }
            }
        }
        
        Canvas = new ChunkCanvas(gameObject, _columns, _rows, points);
        CombineChunkMeshes(landCubs.ToArray(), gameObject.transform);
    }

    public void RestoreToys() 
    {
        foreach (var toy in Canvas.Toys)
            if(!toy.gameObject.activeInHierarchy)
                toy.RestoreThis();
    }

    public void Move(Vector3 velocity)
    {
        transform.position -= velocity * Time.deltaTime;
        foreach (var toy in Canvas.Toys)
            toy.UpdateToy();
    }
    
    MeshRenderer _meshRenderer;

    public void SetMaterial(Material material)
    {
        _meshRenderer.sharedMaterial = material;
    }
    
    void CombineChunkMeshes(LandCube[] cubes, Transform parent)
    {
        List<MeshFilter> meshFilters = new List<MeshFilter>();
        foreach (var cube in cubes)
            meshFilters.Add(cube.MeshFilter);

        CombineInstance[] combine = new CombineInstance[meshFilters.Count];
        for (int i = 0; i < meshFilters.Count; i++)
        {
            combine[i].mesh = meshFilters[i].sharedMesh;
            combine[i].transform = meshFilters[i].transform.localToWorldMatrix;
        }

        Mesh combinedMesh = new Mesh();
        combinedMesh.CombineMeshes(combine);

        GameObject combinedObject = new GameObject("Chunk")
        {
            transform =
            {
                parent = parent
            }
        };
        MeshFilter mf = combinedObject.AddComponent<MeshFilter>();
        _meshRenderer = combinedObject.AddComponent<MeshRenderer>();

        mf.mesh = combinedMesh;
        
        // Добавляем BoxCollider по размерам меша
        // BoxCollider box = combinedObject.AddComponent<BoxCollider>();
        // box.center = combinedMesh.bounds.center;
        // box.size = combinedMesh.bounds.size;
        // box.isTrigger = true;
        
        foreach (var cube in cubes)
        {
            Destroy(cube.gameObject);
        }
    }

    public class ChunkItemPosition
    {
        public Vector3 Position;
        public ToyBase Toy;
    }

    public class ChunkCanvas
    {
        public readonly int Columns;
        public readonly int Rows;
        public ToyBase[] Toys => _toys.ToArray();
        
        private readonly GameObject _context;
        private readonly ChunkItemPosition[] _chunkItemPositions;

        private readonly List<ToyBase> _toys = new();
        
        public ChunkCanvas(GameObject cntx, int cols, int rows, ChunkItemPosition[] points)
        {
            Columns = cols;
            Rows = rows;
            _chunkItemPositions = points;
            _context = cntx;
        }
        
        public void PutObject(ToyBase toy, int col, int row, float yLevel)
        {
            if (col < 0 || col >= Columns || row < 0 || row >= Rows) return;

            var index = row * Columns + col;
            var cell = _chunkItemPositions[index];

            toy.transform.SetParent(_context.transform);
            
            var pos = cell.Position;
            pos.y = toy.IsFlying ? yLevel : pos.y;
            //toy.transform.position = pos;
            toy.transform.localPosition = pos;

            if (cell.Toy != null)
            {
                _toys.Remove(cell.Toy);
                Destroy(cell.Toy.gameObject);
                cell.Toy = null;
            }

            cell.Toy = toy;
            _toys.Add(toy);
        }

        public ToyBase Pick(int col, int row)
        {
            var index = row * Columns + col;
            return _chunkItemPositions[index].Toy;
        }
        
        public void Clear()
        {
            foreach (var toy in _toys) Destroy(toy.gameObject);
            foreach (var item in _chunkItemPositions) item.Toy = null;
            _toys.Clear();
        }
    }
}
