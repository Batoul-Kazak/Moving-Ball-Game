using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingGroundScript : MonoBehaviour
{
    private bool negativePosition = true;

    void Start()
    {

    }

    void Update()
    {
        var position = transform.position;
        if (position.z <= 50 && negativePosition)
            position.z += Time.deltaTime * 20;
        else
            negativePosition = false;

        if (position.z >= -290 && !negativePosition)
            position.z -= Time.deltaTime * 20;

        if (position.z < -290 && !negativePosition)
            negativePosition = true;

        transform.position = position;
    }
}
