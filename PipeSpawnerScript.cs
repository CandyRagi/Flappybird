using UnityEngine;
using System.Collections;
public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public  float spawnRate=3.5f;
    private float timer=0;

    public float heightOffset=6f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if(timer<spawnRate)
        {
            timer+=Time.deltaTime;
        }
        else
        {
        SpawnPipe();
        timer=0;
        }
    }

    void SpawnPipe()
    {   
        float lowestPoint = transform.position.y-heightOffset;
        float highestPoint = transform.position.y+heightOffset;
        transform.position = new Vector3(transform.position.x,Random.Range(lowestPoint,highestPoint),transform.position.z);
        Instantiate(pipe, transform.position, transform.rotation);
    }
}
