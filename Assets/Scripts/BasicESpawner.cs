using UnityEngine;
using UnityEngine.Pool;


public enum EnemyType
{
    Basic,
    Fat
}
public class BasicESpawner : EnemySpawner
{
    [SerializeField] private GameObject basicEnemyPrefab;
    [SerializeField] private GameObject fatEnemyPrefab;

    public int maxPoolSize = 8;
    public int stackDefaultCapacity = 8;

    private float timer = 0;

    public GameObject ObjectPoolSpawnerLocation;
    public GameObject basicPrefab;

    public IObjectPool<Enemy> Pool
    {
        get
        {
            if (_pool == null)
                _pool =
                new ObjectPool<Enemy>(
                CreatedPooledItem,
                OnTakeFromPool,
                OnReturnedToPool,
                OnDestroyPoolObject,
                true,
                stackDefaultCapacity,
                maxPoolSize);
            return _pool;
        }
    }
    private IObjectPool<Enemy> _pool;

    private Enemy CreatedPooledItem()
    {
        var go = Instantiate(basicPrefab, transform.position, Quaternion.identity);
        Enemy poolEnemy = go.GetComponent<Enemy>();
        go.name = "poolEnemy";
        poolEnemy.Pool = Pool;
        return poolEnemy;
    }

    private void OnReturnedToPool(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
    }
    private void OnTakeFromPool(Enemy enemy)
    {
        enemy.gameObject.SetActive(true);
    }
    private void OnDestroyPoolObject(Enemy enemy)
    {
        Destroy(enemy.gameObject);
    }

    public override Enemy SpawnEnemy(EnemyType type, Vector3 position)
    {
        GameObject prefab = type switch
        {
            EnemyType.Basic => basicEnemyPrefab,
            EnemyType.Fat => fatEnemyPrefab,
            _ => throw new System.ArgumentException($"Unknown type: {type}")
        };

        var instance = Instantiate(prefab, position, Quaternion.identity);
        return instance.GetComponent<Enemy>();
    }

    public void ObjectPoolSpawner()
    {
        var enemy = Pool.Get();
        enemy.transform.position = ObjectPoolSpawnerLocation.transform.position;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= 2)
        {
            ObjectPoolSpawner();
            timer = 0;
        }
    }
}
