// Mau dung chung cho Player va Enemy, de WorldHealthBar doc duoc ca hai.
public interface IHealth
{
    int Current { get; }
    int Max { get; }
    float Percent { get; }
    bool IsDead { get; }
    event System.Action OnDamaged; // goi moi khi bi mat mau (HitFlash dung)
}
