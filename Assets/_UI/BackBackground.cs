using UnityEngine;

public class BackBackground : MonoBehaviour
{
    private Vector2 startPos;
    public GameObject cam;
    [SerializeField]private float parellaxEffect;

    private void Start()
    {
        startPos = transform.position;
    }

    private void FixedUpdate()
    {
        float distancex= cam.transform.position.x * parellaxEffect;

        transform.position = new Vector2(startPos.x+ distancex,startPos.y)  ;
        
    }
}
