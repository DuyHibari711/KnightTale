using UnityEngine;

public class FloatingEffect : MonoBehaviour
{
    public float floatStrength = 0.2f;
    public float floatSpeed = 2f;
    public float delay = 1.5f;

    private Vector3 startPos;
    private float timer;
    private bool shouldFloat = false;

    void Start()
    {
        startPos = transform.position;
        timer = 0f;

        if (GetComponentInParent<Canvas>() == null)
        {
            shouldFloat = true;
        }
    }

    void Update()
    {
        if (!shouldFloat) return;

        timer += Time.deltaTime;
        if (timer >= delay)
        {
            transform.position = startPos + Vector3.up * Mathf.Sin((timer - delay) * floatSpeed) * floatStrength;
        }
    }
}
