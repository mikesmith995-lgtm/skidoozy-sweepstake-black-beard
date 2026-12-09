using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    private static BackgroundManager _instance = null;
    public static BackgroundManager Instance()
    {
        if (_instance == null)
        {
            _instance = new BackgroundManager();
        }
        return _instance;
    }

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    [SerializeField]
    private List<SpriteRenderer> backgrounds;

    [SerializeField]
    private Animator logo;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartFreeSpin()
    {
        logo.SetInteger("status", 1);
    }

    public void StopFreeSpin()
    {
        logo.SetInteger("status", 0);
    }

    public void SetBackgroundColor(Color startColor, Color endColor, float duration)
    {

        StartCoroutine(SetColorCoroutine(startColor, endColor, duration));
    }

    IEnumerator SetColorCoroutine(Color startColor, Color endColor, float duration)
    {
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            foreach (SpriteRenderer bg in backgrounds)
            {
                bg.color = Color.Lerp(startColor, endColor, t);
            }

            timeElapsed += Time.deltaTime;
            yield return null;

        }
    }
}
