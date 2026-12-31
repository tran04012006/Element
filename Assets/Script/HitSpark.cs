using UnityEngine;
using UnityEngine.Pool;

// Gan tren prefab HitSparks. Chay xong thi tu tra ve pool.
// Stop Action cua ParticleSystem phai la Callback, neu khong OnParticleSystemStopped khong duoc goi.
[RequireComponent(typeof(ParticleSystem))]
public class HitSpark : MonoBehaviour
{
    private ParticleSystem particles;
    private IObjectPool<HitSpark> pool;

    private void Awake()
    {
        particles = GetComponent<ParticleSystem>();
    }

    public void SetPool(IObjectPool<HitSpark> owner)
    {
        pool = owner;
    }

    public void Play(Vector3 position)
    {
        transform.position = position; // dat vi tri truoc khi bat
        gameObject.SetActive(true);
        particles.Play();
    }

    // Unity goi khi het Duration va khong con hat nao song
    private void OnParticleSystemStopped()
    {
        if (pool != null)
            pool.Release(this);
    }
}
