using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections;

[System.Serializable]
public struct LevelLook
{
    public string name;           // "Menu", "Morning" ... (sirf Inspector ke liye)
    public Color sun;
    [Min(0f)] public float intensity;
    public Color ambient;
    public Color fog;
    [Range(0f, 0.030f)] public float fogDensity;
}
public class LevelLighting : MonoBehaviour

{
    [SerializeField] Door introDoor;          // is level ka door (optional)
    [SerializeField] float riseSeconds = 1.5f;
    [SerializeField] float doorAtSeconds = 0.9f;
    [SerializeField] Light sun;
    [SerializeField] LevelLook[] looks;
    void Start()
    {
        StartCoroutine(SunRise());
        if (introDoor != null) StartCoroutine(OpenDoorAt());
    }

    IEnumerator SunRise()
    {
        float target = Look.intensity;
        sun.intensity = 0f;
        for (float t = 0f; t < riseSeconds; t += Time.deltaTime)
        {
            sun.intensity = Mathf.Lerp(0f, target, Mathf.SmoothStep(0f, 1f, t / riseSeconds));
            yield return null;
        }
        sun.intensity = target;
    }

    IEnumerator OpenDoorAt()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        introDoor.SetOpen(true);              // wohi method jo E key use karti hai
    }

       // index 0 = menu, 1..5 = levels

    public LevelLook Look { get; private set; }

    void Awake()
    {
        int index = SceneManager.GetActiveScene().buildIndex;
        if (index < 0 || index >= looks.Length)
        {
            Debug.LogWarning($"LevelLighting: no row for build index {index}");
            return;
        }

        Look = looks[index];

        RenderSettings.ambientMode = AmbientMode.Flat;   // pehli line, warna ambient ignore hota hai
        RenderSettings.ambientLight = Look.ambient;
        RenderSettings.fog = Look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = Look.fog;
        RenderSettings.fogDensity = Look.fogDensity;

        sun.color = Look.sun;
        sun.intensity = Look.intensity;
    }
}