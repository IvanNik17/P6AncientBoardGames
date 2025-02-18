using UnityEngine;

public class CameraControl : MonoBehaviour
{
  public Transform CameraTransform;
    public float normalSpeed;
    public float fastSpeed;
    private float movementSpeed;
    public float movementTime;
    public float rotationamount;
    public float scrollzoom;
    public Vector3 zoomAmount;

    public Vector3 newPostion;
    public Quaternion newRotation;
    public Vector3 newZoom;

    public Vector3 dragStartpoisition;
    public Vector3 dragCurrentPosition;

    public Vector3 rotateStartPosition;
    public Vector3 rotateCurrentPosition;
    // Start is called before the first frame update
    void Start()
    {
        newPostion = transform.position;
        newRotation = transform.rotation;
        newZoom = CameraTransform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovementInput();
        HandleMouseInput();
    }

    void HandleMouseInput()
    {
        if (Input.mouseScrollDelta.y!=0)
        {
            newZoom += zoomAmount * (Input.mouseScrollDelta.y * scrollzoom);
        }
        if (Input.GetMouseButtonDown(1))
        {
            Plane plane = new Plane(Vector3.up,Vector3.zero);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            float entry;
            if (plane.Raycast(ray, out entry))
            {
                dragStartpoisition = ray.GetPoint(entry);
            }
        }
        if (Input.GetMouseButton(1))
        {
            Plane plane = new Plane(Vector3.up,Vector3.zero);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            float entry;
            if (plane.Raycast(ray, out entry))
            {
                dragCurrentPosition = ray.GetPoint(entry);
                newPostion = transform.position + dragStartpoisition - dragCurrentPosition;
            }
        }

        if (Input.GetMouseButtonDown(2))
        {
            rotateStartPosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(2))
        {
            rotateCurrentPosition = Input.mousePosition;
            Vector3 difference = rotateStartPosition - rotateCurrentPosition;
            rotateStartPosition = rotateCurrentPosition;
            newRotation*=Quaternion.Euler(Vector3.up*(-difference.x/5f));
        }
    }

  
    void HandleMovementInput()
    {
        //movement
        if (Input.GetKey(KeyCode.LeftShift))
        {
            movementSpeed = fastSpeed;
        }
        else
        {
            movementSpeed = normalSpeed;
        }
        if (Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow))
        {
            newPostion += (transform.forward * movementSpeed);
        }
        if (Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow))
        {
            newPostion += (transform.forward * -movementSpeed);
        }
        if (Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))
        {
            newPostion += (transform.right * movementSpeed);
        }
        if (Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))
        {
            newPostion += (transform.right * -movementSpeed);
        }
        //rotation
        if (Input.GetKey(KeyCode.Q))
        {
            newRotation*=Quaternion.Euler(Vector3.up*rotationamount);
        }
        if (Input.GetKey(KeyCode.E))
        {
            newRotation*=Quaternion.Euler(Vector3.up*-rotationamount);
        }
        //zoom
        if (Input.GetKey(KeyCode.R))
        {
            newZoom += zoomAmount;
        }
        if (Input.GetKey(KeyCode.F))
        {
            newZoom -= zoomAmount;
        }

        transform.position = Vector3.Lerp(transform.position, newPostion, Time.deltaTime * movementTime);
        transform.rotation = Quaternion.Lerp(transform.rotation,newRotation,Time.deltaTime*movementTime);
        CameraTransform.localPosition = Vector3.Lerp(CameraTransform.localPosition, newZoom,Time.deltaTime*movementTime);
    }
}
