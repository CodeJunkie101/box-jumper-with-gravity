using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public float intensity = 0.15f;
    public float duration = 0.2f;

    private float shakeTime;
    private Vector3 originalPos;

    void Awake()
    {
        originalPos = transform.position;
    }

    public void Shake()
    {
        shakeTime = duration;
    }

    void Update()
    {
        if (shakeTime > 0)
        {
            transform.position = originalPos + (Vector3)Random.insideUnitCircle * intensity;
            shakeTime -= Time.deltaTime;
        }
        else
        {
            transform.position = originalPos;
        }
    }
}
