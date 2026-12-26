using UnityEngine;

// Mot vung danh cua Water. Trigger luon bat, chi ghi nho Player dang dung trong vung.
// Vung chinh (EnemyController.attackRange) con bao cho AI biet Player trong tam danh.
public class Attack : MonoBehaviour
{
    private EnemyController owner;

    // Player dang dung trong vung nay, null neu khong co.
    public PlayerController Player { get; private set; }

    private void Awake()
    {
        owner = GetComponentInParent<EnemyController>();
    } 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            SetPlayer(other.GetComponentInParent<PlayerController>());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            SetPlayer(null);
    }

    private void SetPlayer(PlayerController player)
    {
        Player = player;
        if (owner.attackRange == transform)
            owner.attackPlayer = player != null;
    }
}
