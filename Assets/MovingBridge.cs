using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingBridge : MonoBehaviour
{
    private bool grow = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var scale = transform.localScale;
        
        if (scale.x <= 100 && grow)
            scale.x += Time.deltaTime * 20;
        else
            grow = false;

        if(scale.x >= 0 && !grow)
            scale.x -= Time.deltaTime * 20;

        if(scale.x < 0 && !grow)
            grow = true;

        transform.localScale = scale;
    }
}
