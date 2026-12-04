using UnityEngine;

public class PillarsMoveScript : MonoBehaviour
{
    [SerializeField] private GameObject pillars;
    [SerializeField] private int speed;

    void FixedUpdate()
    {
        pillars.transform.position += Vector3.left * speed * Time.fixedDeltaTime;
    }
    
}
