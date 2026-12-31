using UnityEngine;

// Dong ho dem nguoc o giua 2 thanh mau. Chi hien thi, het gio khong xu thang thua.
public class HudTimer : MonoBehaviour
{
    public UnityEngine.UI.Text label;
    public float startTime = 99f;
    [Tooltip("Mot trong cac nhan vat nay chet thi dong ho dung.")]
    public GameObject[] fighters;

    private IHealth[] healths;
    private float timeLeft;
    private int shownSeconds = -1;

    private void Start()
    {
        healths = new IHealth[fighters.Length];
        for (int i = 0; i < fighters.Length; i++)
            healths[i] = fighters[i] != null ? fighters[i].GetComponent<IHealth>() : null;

        timeLeft = startTime;
        Refresh();
    }

    private void Update()
    {
        foreach (IHealth health in healths)
        {
            if (health != null && health.IsDead)
                return;
        }

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        Refresh();
    }

    private void Refresh()
    {
        int seconds = Mathf.CeilToInt(timeLeft);
        if (seconds == shownSeconds)
            return;

        shownSeconds = seconds;
        label.text = seconds.ToString("00");
    }
}
