using UnityEngine;
using TMPro;
public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _collisionCounter;

    void OnEnable()
    {
        TargetCollisionLogic.OnCountCollisionChanged += UpdateCounterText;
    }

    void OnDisable()
    {
        TargetCollisionLogic.OnCountCollisionChanged -= UpdateCounterText;
    }

    private void UpdateCounterText(int count)
    {
        _collisionCounter.text = "Collision:" + count; 
    }
}
