using UnityEngine;
using TMPro;

public class SimpleEPrompt : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float floatRange = 0.3f;
    
    private Vector3 startPosition;
    
    void Start()
    {
        startPosition = transform.position;
        
        if (promptText == null)
            promptText = GetComponentInChildren<TextMeshProUGUI>();
            
        if (promptText != null)
        {
            promptText.text = "E";
            promptText.fontSize = 36f;
            promptText.color = Color.white;
        }
    }
    
    void Update()
    {
        // Simple floating animation
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatRange;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
    
    public void SetStartPosition(Vector3 position)
    {
        startPosition = position;
        transform.position = position;
    }
}
