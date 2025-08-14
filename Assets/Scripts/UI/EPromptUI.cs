using UnityEngine;
using TMPro;

public class EPromptUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private RectTransform promptBackground;
    [SerializeField] private float floatHeight = 1.5f;
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float floatRange = 0.3f;
    
    private Vector3 initialPosition;
    private Camera mainCamera;
    
    void Start()
    {
        mainCamera = Camera.main;
        initialPosition = transform.position;
        
        if (promptText == null)
            promptText = GetComponentInChildren<TextMeshProUGUI>();
            
        if (promptText != null)
            promptText.text = "E";
    }
    
    void Update()
    {
        // Create floating animation
        FloatingAnimation();
        
        // Make the prompt face the camera
        FaceCamera();
    }
    
    private void FloatingAnimation()
    {
        float newY = initialPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatRange;
        transform.position = new Vector3(initialPosition.x, newY, initialPosition.z);
    }
    
    private void FaceCamera()
    {
        if (mainCamera != null)
        {
            Vector3 lookDirection = mainCamera.transform.position - transform.position;
            transform.rotation = Quaternion.LookRotation(-lookDirection);
        }
    }
    
    public void SetPosition(Vector3 worldPosition)
    {
        transform.position = worldPosition + Vector3.up * floatHeight;
        initialPosition = transform.position;
    }
    
    public void Show()
    {
        gameObject.SetActive(true);
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
