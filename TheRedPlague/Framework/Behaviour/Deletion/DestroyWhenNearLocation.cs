using UnityEngine;

namespace TheRedPlague.Framework.Behaviour.Deletion;

public class DestroyWhenNearLocation : MonoBehaviour
{
    public float maxSqrDistance = 0.001f;
    public Vector3 location;
    
    private void Start()
    {
        if (Vector3.SqrMagnitude(transform.position - location) <= maxSqrDistance)
        {
            Destroy(gameObject);
        }
    }
}