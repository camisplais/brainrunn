using UnityEngine;

public class SeguirCarro : MonoBehaviour
{

    public Transform objetivo;
    public float suavidad = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 destino = new Vector3(objetivo.position.x, objetivo.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, destino, suavidad * Time.deltaTime);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
