    using UnityEngine;

public class Grass : MonoBehaviour
{
    private float rotation;
    public float cesped_velocidad = 10;
    public float cesped_fuerza = 10;
    private GameObject[] objects;
    private int objectCount;
    private GameObject jugador;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player"); 
        objects = GameObject.FindGameObjectsWithTag("cesped");
        objectCount = objects.Length;
    }
    // Update is called once per frame
    void Update()
    {
    var objects = GameObject.FindGameObjectsWithTag("cesped");
        foreach (var obj in objects) 
        {
            if ((jugador.transform.position - obj.transform.position).magnitude < 1.5)
            {
             
                float dichtbijheid = (jugador.transform.position - obj.transform.position).magnitude * 2;
                //Debug.Log(dichtbijheid);
                obj.transform.rotation = Quaternion.Euler(Mathf.Sin((Time.time+obj.transform.position.x*50)*cesped_velocidad)*cesped_fuerza, (transform.position.x+transform.position.z*0.3f)*999, Mathf.Sin((Time.time+obj.transform.position.z*50)*cesped_velocidad*0.75f)*cesped_fuerza); 
            }
        }
    }
    //probeer deze functie af te maken door grass te instantieren on start
    //je kan een kleine afwijking geven in een random richting
    //dan een kleine gap toevoegen en Victory!!! (dit vraagt wel een graspspriet prefab met code erop die reageert op de speler) 
    public void SpawnGrass(int width, int height)
    {
       
        for(int i = 0; i < width; i++)
        {
            for(int j = 0; j < height; j++)
            {
                
            }
        }
    }
    public void wiggle()
    {
        //keyboardInput();
    }
}
