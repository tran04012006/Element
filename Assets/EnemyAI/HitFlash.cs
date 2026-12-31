using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    private Renderer targetRenderer;
    public float duration = 0.08f;
    private static readonly int FlashAmount = Shader.PropertyToID("_FlashAmount");
    private MaterialPropertyBlock mpb;
    private Coroutine current;
    private IHealth health; // PlayerHealth hoac EnemyHealth


    private void Awake()
    {
        mpb = new MaterialPropertyBlock();
        health = GetComponent<IHealth>();
        targetRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable() { health.OnDamaged += Play; }
    private void OnDisable() { health.OnDamaged -= Play; }

    private void Play()
    {
        if (current != null) StopCoroutine(current); // consecutive hits re-trigger the flash
        current = StartCoroutine(Run());
    }


    private void SetAmount(float value)
    {
        targetRenderer.GetPropertyBlock(mpb);
        mpb.SetFloat(FlashAmount, value);
        targetRenderer.SetPropertyBlock(mpb);
    }


    private IEnumerator Run()
    {
        SetAmount(1f);
        yield return new WaitForSeconds(duration);
        SetAmount(0f);
        current = null;
    }

}
