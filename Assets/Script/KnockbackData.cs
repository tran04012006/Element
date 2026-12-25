using System;

// Luc day lui cua mot don danh.
[Serializable]
public struct KnockbackData
{
    public float force;   // luc day ngang
    public float upForce; // luc hat len, 0 = giu nguyen van toc y

    public KnockbackData(float force, float upForce)
    {
        this.force = force;
        this.upForce = upForce;
    }
}
