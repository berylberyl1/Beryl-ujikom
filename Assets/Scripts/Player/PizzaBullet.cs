using UnityEngine;

public class PizzaBullet : MonoBehaviour
{
    public float pizzaSpeed = 3f;

    private PlayerControl playerControl;
    private Vector2 mapHalfSize;

    public void Initialize(PlayerControl playerControl)
    {
        this.playerControl = playerControl;
    }

    void Update()
    {
        Vector3 direction = Vector3.forward;
        transform.position += direction * Time.deltaTime * pizzaSpeed;
    }

    
}
