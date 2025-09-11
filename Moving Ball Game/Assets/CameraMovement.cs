using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private float _movementSpeed = 2;
    [SerializeField, Range(5, 20)] private float _rotationSpeed = 10;

    [SerializeField] private KeyCode _rotateLeftKey = KeyCode.Q;
    [SerializeField] private KeyCode _rotateRightKey = KeyCode.E;

   [SerializeField] private Transform _sphere;

    private float ROTATION_DEGREES = 90f;

    private Quaternion _rotation = Quaternion.identity;

    private void Start()
    {
        _rotation = transform.rotation;
    }

    private void Update()
    {
        HandleRotation();
    }

    private void LateUpdate() //it will be called after Update (we want the camera to move after the player move)
    {
        HandleMovement();
    }

    private void HandleMovement() //it move the camera to the player position
    {
        //lerp change a number from value to another value in linear way (constant way) we do that using lerp because it is a vector
        //linear enterpolation
        //the first parameter (the first position, to position, the increase value)
        transform.position = Vector3.Lerp(transform.position, _sphere.position, _movementSpeed * Time.deltaTime);
    }

    private void HandleRotation()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, _rotation, _rotationSpeed * Time.deltaTime);
        //(from where we started the rotation of the camera, the destination, variable * time.delta);

        var dotProduct = Quaternion.Dot(transform.rotation, _rotation); //if it was 0 then there is no rotation between the two variables
        bool isRotating = Mathf.Abs(1 - Mathf.Abs(dotProduct)) > 0.001f; //if 1 then the camera is still rotating

        if (isRotating) { return; } //we won't let the player play

        //if the player clicked Q or E the 
        if (Input.GetKeyDown(_rotateLeftKey))
        {
            _rotation = Quaternion.Euler(0, _rotation.eulerAngles.y + ROTATION_DEGREES, 0); //x , y, x => x, y, z, w //will increase
        }

        if (Input.GetKeyDown(_rotateRightKey))
        {
            _rotation = Quaternion.Euler(0, _rotation.eulerAngles.y - ROTATION_DEGREES, 0); //will decrease 90 degree
        }
    }
}