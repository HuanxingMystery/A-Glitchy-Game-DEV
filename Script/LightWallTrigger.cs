using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightWallTrigger : MonoBehaviour
{

    public GameObject LightWall;
    private LightWall LW;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("playertouchTrigger");
            // Handle player entering the trigger
            LW.chasing = true;
        }
    }    
    // Start is called before the first frame update
    void Start()
    {
        LightWall = GameObject.FindGameObjectWithTag("LightWall");
        if (LightWall) LW = LightWall.GetComponent<LightWall>();
        GetComponent<SpriteRenderer>().color = new Vector4(0,0,0,0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
