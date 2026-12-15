using System.Collections;
using UnityEngine;

public class Battery : MonoBehaviour
{
    [SerializeField] private GameObject[] gameObjects;
    [SerializeField] private float intervalTime = 60f;

    private IEnumerator Start()
    {
        foreach (GameObject go in gameObjects)
        {
            yield return new WaitForSeconds(intervalTime);

            if(go != null)
            {
                go.SetActive(false);
            }
        }
    }
}
