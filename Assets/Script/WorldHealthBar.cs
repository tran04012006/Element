using UnityEngine;

//vẽ thanh máu
// Thanh mau nho tren dau nhan vat. Tu tao sprite nen + fill khi chay,
// khong can Canvas. Doc mau tu IHealth (PlayerHealth hoac EnemyHealth) tren cung GameObject.
public class WorldHealthBar : MonoBehaviour
{
    [Tooltip("Vi tri thanh mau so voi tam nhan vat (don vi world).")]
    public Vector2 offset = new Vector2(0f, 1.5f);
    [Tooltip("Kich thuoc thanh mau (don vi world).")]
    public Vector2 size = new Vector2(1.2f, 0.12f);
    public Color fillColor = new Color(0.85f, 0.15f, 0.15f);
    public Color backgroundColor = new Color(0f, 0f, 0f, 0.6f);
    public int sortingOrder = 100;
    [Tooltip("An thanh mau khi day mau.")]
    public bool hideWhenFull = false;

    private IHealth health;
    private Transform barRoot;
    private Transform fill;

    private static Sprite pixelCenter;
    private static Sprite pixelLeft;

    // Start chu khong phai Awake: Awake van chay khi component bi tat, thanh mau se van hien
    private void Start()
    {
        //lấy IHealth ra, tức là lấy
        //PlayerHealth hoặc EnemyHealth  
        //vì chúng đều kế thừa từ IHealth
        health = GetComponent<IHealth>();
        if (health == null)
        {
            Debug.LogWarning("WorldHealthBar: khong tim thay PlayerHealth/EnemyHealth tren object nay.", this);
            enabled = false;
            return;
        }

        CreateSprites();

        // Bu lai scale cua nhan vat de size tinh theo don vi world.
        barRoot = new GameObject("HealthBar").transform;
        barRoot.SetParent(transform, false);
        Vector3 s = transform.lossyScale;
        barRoot.localScale = new Vector3(1f / NonZero(s.x), 1f / NonZero(s.y), 1f);

        SpriteRenderer owner = GetComponent<SpriteRenderer>();
        int layerId = owner != null ? owner.sortingLayerID : 0;

        SpriteRenderer bg = CreatePart("Background", pixelCenter, backgroundColor, layerId, sortingOrder);
        bg.transform.localScale = new Vector3(size.x, size.y, 1f);

        // fill co pivot ben trai, nen scale x thu nho tu phai sang trai
        SpriteRenderer fillRenderer = CreatePart("Fill", pixelLeft, fillColor, layerId, sortingOrder + 1);
        fill = fillRenderer.transform;
        fill.localPosition = new Vector3(-size.x * 0.5f, 0f, 0f);

        LateUpdate();
    }

    private void LateUpdate()
    {
        if (barRoot == null)
            return;

        // dat theo world de khong bi lech khi scale nhan vat am/duong
        barRoot.position = transform.position + (Vector3)offset;

        float percent = Mathf.Clamp01(health.Percent);
        fill.localScale = new Vector3(size.x * percent, size.y, 1f);

        bool visible = !health.IsDead && !(hideWhenFull && percent >= 1f);
        barRoot.gameObject.SetActive(visible);
    }

    private SpriteRenderer CreatePart(string partName, Sprite sprite, Color color, int layerId, int order)
    {
        var go = new GameObject(partName);
        go.transform.SetParent(barRoot, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingLayerID = layerId;
        sr.sortingOrder = order;
        return sr;
    }

    private static void CreateSprites()
    {
        if (pixelCenter != null)
            return;

        var tex = new Texture2D(1, 1) { filterMode = FilterMode.Point };
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        pixelCenter = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        pixelLeft = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
    }

    private static float NonZero(float v) => Mathf.Approximately(v, 0f) ? 1f : v;
}
