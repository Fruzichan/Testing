using UnityEngine;

public class TargetCollisionLogic : MonoBehaviour
{
    //events
    public delegate void CountCollisionChanged(int newCollisionCount);
    public static event CountCollisionChanged OnCountCollisionChanged;


    private int _collisionCount = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _collisionCount++;

            Debug.Log("Collision count: " + _collisionCount);

            OnCountCollisionChanged?.Invoke(_collisionCount);
        }
    }
}