using UnityEngine;

// Thanh mau lon tren dau man hinh. Doc mau tu IHealth (PlayerHealth hoac EnemyHealth) cua target.
// Doc Percent moi frame thay vi nghe OnDamaged, vi Heal khong goi event nao.
public class HudHealthBar : MonoBehaviour
{
    [Tooltip("Nhan vat co PlayerHealth hoac EnemyHealth.")]
    public GameObject target;
    [Tooltip("Bat: mau dinh vao mep phai (thanh ben trai man hinh). Tat: dinh vao mep trai.")]
    public bool anchorRight;

    [Header("Parts")]
    public RectTransform fill;
    [Tooltip("Vet trang: phan mau vua mat.")]
    public RectTransform trail;
    [Tooltip("Dai mau phia tren, doi mau khi mau thap.")]
    public UnityEngine.UI.Graphic topStrip;

    [Header("Low health")]
    public Color normalColor = Color.white;
    public Color lowColor = new Color32(255, 107, 90, 255);
    [Range(0f, 1f)] public float lowThreshold = 0.25f;

    [Header("Trail")]
    [Tooltip("So giay vet trang dung yen truoc khi rut.")]
    public float trailDelay = 0.4f;
    [Tooltip("Toc do rut (1 = het ca thanh trong 1 giay).")]
    public float trailSpeed = 0.6f;

    private IHealth health;
    private float lastPercent;
    private float trailPercent;
    private float delayLeft;

    // Start: luc nay Awake cua PlayerHealth/EnemyHealth da dat mau day
    private void Start()
    {
        health = target != null ? target.GetComponent<IHealth>() : null;
        if (health == null)
        {
            Debug.LogWarning("HudHealthBar: target chua gan hoac khong co PlayerHealth/EnemyHealth.", this);
            enabled = false;
            return;
        }

        lastPercent = trailPercent = Mathf.Clamp01(health.Percent);
        Refresh();
    }

    private void LateUpdate()
    {
        // target bi Destroy: coi nhu het mau
        float percent = target != null ? Mathf.Clamp01(health.Percent) : 0f;

        if (percent < lastPercent)
            delayLeft = trailDelay; // moi lan trung don thi cho lai tu dau
        lastPercent = percent;

        if (trailPercent <= percent)
            trailPercent = percent; // hoi mau: vet trang nhay theo ngay
        else if (delayLeft > 0f)
            delayLeft -= Time.deltaTime;
        else
            trailPercent = Mathf.MoveTowards(trailPercent, percent, trailSpeed * Time.deltaTime);

        Refresh();
    }

    private void Refresh()
    {
        SetLength(fill, lastPercent);
        SetLength(trail, trailPercent);
        topStrip.color = lastPercent <= lowThreshold ? lowColor : normalColor;
    }

    private void SetLength(RectTransform part, float percent)
    {
        part.anchorMin = new Vector2(anchorRight ? 1f - percent : 0f, 0f);
        part.anchorMax = new Vector2(anchorRight ? 1f : percent, 1f);
    }
}
