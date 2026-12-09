using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class Zoom : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private GameObject ball;
    [SerializeField] private Transform[] points;
    [SerializeField] private float speed = 200f;
    [SerializeField] private TextMeshProUGUI fCount;
    [SerializeField] private float[] fValues;
    [SerializeField] private float[] zoomLevels = new float[] { 70f, 60f, 50f, 40f, 30f };
    private int arrayindex = 2;
    void Start()
    {
        fCount.text = $"F{fValues[arrayindex].ToString("F1")}";
    }

    void Update()
    {
        float scrollY = Mouse.current.scroll.ReadValue().y;
        if (scrollY > 0f && arrayindex < points.Length - 1)
        {
            arrayindex++;
            fCount.text = $"F{fValues[arrayindex].ToString("F1")}";
        }
        if (scrollY < 0f && arrayindex > 0)
        {
            arrayindex--;
            fCount.text = $"F{fValues[arrayindex].ToString("F1")}";
        }
        ball.transform.position = Vector3.Lerp(ball.transform.position, points[arrayindex].position, speed * Time.deltaTime);

        if (camera.orthographic)
        {
            camera.orthographicSize = Mathf.Lerp(camera.orthographicSize, zoomLevels[arrayindex], speed * Time.deltaTime);
        }
        else
        {
            camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, zoomLevels[arrayindex], speed * Time.deltaTime);
        }
    }
}
