using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float timer;
    public TextMeshProUGUI textTimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textTimer.enabled = true;
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        textTimer.text = timer.ToString("F1");
        timer += Time.deltaTime;
    }
}
