using System.Data.SqlTypes;
using UnityEngine;

public class SpriteShake : MonoBehaviour
{
    public float strength = 0.25f; // độ lệch, 0.25 = 4 pixel
    public float frequency = 2f;  // số lần đổi bên mỗi giây
    public float duration = 0.4f; // rung trong bao lâu
    private float elapsed;        // đã rung được bao lâu
    private bool isShaking;       // có đang rung không
    private SpriteRenderer source; // hình gốc
    private SpriteRenderer copy;   // bản sao để rung
                                   // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        source = GetComponent<SpriteRenderer>();

        GameObject gameObject = new GameObject("ShakeVisual");
        gameObject.transform.SetParent(transform, false); // làm con của Water

        copy = gameObject.AddComponent<SpriteRenderer>();
        copy.enabled = false;
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play()
    {
        elapsed = 0f;
        isShaking = true;
    }

    public void Stop()
    {
        isShaking = false;
        source.enabled = true;
        copy.enabled = false;
    }

    //LateUpdate se chay sau Animator, nhu vay copy se ko bi tre
    //animation voi source
    private void LateUpdate()
    {
        if (!isShaking) return;
        if (elapsed >= duration) { Stop(); return; }
        CopySprite();
        //bien dung de giam do shake cua enemy
        float remaining = 1f - elapsed / duration;

        //lam tron xuong
        float side = Mathf.FloorToInt(elapsed * frequency) % 4 == 0 ? 1f : -1f;
        copy.transform.localPosition = new Vector3(side * strength * remaining, 0f, 0f);

        source.enabled = false;
        copy.enabled = true;
        elapsed += Time.deltaTime;
    }

    private void CopySprite()
    {
        //cho copy bat chuoc source
        copy.sprite = source.sprite;
        copy.flipX = source.flipX;
        copy.color = source.color;
        copy.sharedMaterial = source.sharedMaterial;
        copy.sortingLayerID = source.sortingLayerID;
        copy.sortingOrder = source.sortingOrder;
    }
}
