using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class MovingBall : MonoBehaviour
{
    //private int currentGroundYPosition;

    private Rigidbody rigidbody;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        var position_ = transform.position;
        if (position_.y < -100)
        {
            position_.x = 0;
            position_.y = 30;
            position_.z = 0;
            transform.position = position_;
        } 

        //Debug.Log(position);
        var velocity = rigidbody.velocity;
        if (Input.GetKey(KeyCode.W)) { velocity.x += Time.deltaTime * -100; }
        if (Input.GetKey(KeyCode.S)) { velocity.x += Time.deltaTime * +100; }
        if (Input.GetKey(KeyCode.D)) { velocity.z += Time.deltaTime * -100; }
        if (Input.GetKey(KeyCode.A)) { velocity.z += Time.deltaTime * +100; }
        if (Input.GetKey(KeyCode.Space)) { velocity.y += Time.deltaTime * 100; }
        velocity.x = Mathf.Clamp(velocity.x, -100, +100);
        velocity.y = Mathf.Clamp(velocity.y, -100, +100);
        velocity.z = Mathf.Clamp(velocity.z, -100, +100);
        rigidbody.velocity = velocity;
    }
}
