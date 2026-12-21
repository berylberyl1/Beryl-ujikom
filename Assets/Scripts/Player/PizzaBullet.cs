using UnityEngine;

public class PizzaBullet : MonoBehaviour
{
    public float pizzaSpeed = 3f;

    void Update()
    {
        Vector3 direction = Vector3.forward;
        transform.position += direction * Time.deltaTime * pizzaSpeed;
    }
}
