using UnityEngine;
using System.Collections;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }
    private Coroutine current;
    private void Awake() { Instance = this; }

    public void Play(float duration)
    { 
        if (duration <= 0f) return;
        //chi co 1 cai current duoc chay de tranh xung dot
        if (current != null) StopCoroutine(current);  
        current = StartCoroutine(Run(duration));
    }
    private IEnumerator Run(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        //if (!PauseManager.IsPaused) 
            Time.timeScale = 1f; // don't fight the pause system
        current = null;
    }

}
