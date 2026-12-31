using UnityEngine;
using UnityEngine.Pool;

// Pool tia lua dung chung cho ca Player va Enemy.
public class HitSparkPool : MonoBehaviour
{
    public static HitSparkPool Instance { get; private set; }

    [SerializeField] private HitSpark prefab;
    [SerializeField] private int defaultCapacity = 5;
    [Tooltip("So ban cat giu toi da, du thi Destroy.")]
    [SerializeField] private int maxSize = 20;

    private ObjectPool<HitSpark> pool;

    private void Awake()
    {
        Instance = this;
        pool = new ObjectPool<HitSpark>(
            createFunc: CreateSpark,
            actionOnRelease: spark => spark.gameObject.SetActive(false),
            actionOnDestroy: spark => Destroy(spark.gameObject),
            defaultCapacity: defaultCapacity,
            maxSize: maxSize);
    }

    public void Play(Vector3 position)
    {
        pool.Get().Play(position);
    }

    // chi chay khi pool khong con ban nao ranh
    private HitSpark CreateSpark()
    {
        HitSpark spark = Instantiate(prefab, transform);
        spark.SetPool(pool);
        return spark;
    }
}
