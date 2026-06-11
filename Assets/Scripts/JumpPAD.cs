using UnityEngine;

public class JumpPAD : MonoBehaviour
{
    public float JumpPower;
    
    private void OnCollisionEnter(Collision collision)
    {
       if(collision.gameObject.TryGetComponent(out Rigidbody   rb))
       {
           rb.AddForce(transform.up * JumpPower, ForceMode.Impulse);
        }
    }
}
