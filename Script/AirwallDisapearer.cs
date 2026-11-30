using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirwallDisapearer : MonoBehaviour
{
    private SpriteRenderer SpriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        SpriteRenderer.color= new Vector4 (0,0,0,0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
