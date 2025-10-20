using UnityEngine;

public class cameraController : MonoBehaviour
{
    private float Camspeed = 20f;
    public float CamBoder = 10f;

    public float zoomSpeed = 10f;    
    public float minY = 20f;           
    public float maxY = 100f;          

    
    public float minX = -100f;
    public float maxX = 100f;
    public float minZ = -100f;
    public float maxZ = 100f;

    void Update()
    {
        
        Vector3 pos = transform.position;
        float speed = Camspeed;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        { speed *= 2.5f; }


        if (Input.GetKey("w") || Input.mousePosition.y >= Screen.height - CamBoder)
        {
            pos.z += speed * Time.deltaTime;
        }
        if (Input.GetKey("s") || Input.mousePosition.y <= CamBoder)
        {
            pos.z -= speed * Time.deltaTime;
        }
        if (Input.GetKey("d") || Input.mousePosition.x >= Screen.width - CamBoder)
        {
            pos.x += speed * Time.deltaTime;
        }
        if (Input.GetKey("a") || Input.mousePosition.x <= CamBoder)
        {
            pos.x -= speed * Time.deltaTime;
        }

        

        

        Debug.Log(":швидкість " + speed);
        
       
transform.position = pos;


        float scroll = Input.GetAxis("Mouse ScrollWheel");
        pos.y -= scroll * zoomSpeed;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);



        transform.position = pos;
    }
}