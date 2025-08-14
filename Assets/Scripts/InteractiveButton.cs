using UnityEngine;
using TMPro;

public class InteractiveButton : IInteractable
{
    [SerializeField] private GameObject activeSinal;
    [SerializeField] private GameObject deactiveSignal;
    [SerializeField] private GameObject ePromptPrefab; // Prefab for the E prompt
    [SerializeField] private float interactionRange = 2f;
    [SerializeField] private float promptHeight = 1.5f;
    
    private Transform playerTransform;
    private bool playerInRange = false;
    private GameObject currentEPrompt;

    void Start()
    {
        isActivated = false;
        UpdateState(isActivated);
        
        // Find player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    void Update()
    {
        CheckPlayerDistance();
        HandleInput();
        UpdateEPromptPosition();
    }
    
    private void CheckPlayerDistance()
    {
        if (playerTransform == null) return;
        
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        bool wasInRange = playerInRange;
        playerInRange = distance <= interactionRange;
        
        // Show/hide E prompt based on player proximity
        if (playerInRange && !wasInRange)
        {
            ShowEPrompt();
        }
        else if (!playerInRange && wasInRange)
        {
            HideEPrompt();
        }
    }
    
    private void HandleInput()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleButton();
        }
    }
    
    private void ToggleButton()
    {
        isActivated = !isActivated;
        UpdateState(isActivated);
        
        // Notify any listening ButtonManager via SendMessage
        GameObject buttonManagerObj = GameObject.Find("ButtonManager");
        if (buttonManagerObj != null)
        {
            buttonManagerObj.SendMessage("OnButtonStateChanged", SendMessageOptions.DontRequireReceiver);
        }
        
        // Debug output for now
        Debug.Log($"Button {gameObject.name} is now {(isActivated ? "ACTIVATED" : "DEACTIVATED")}");
    }
    
    private void ShowEPrompt()
    {
        if (ePromptPrefab != null && currentEPrompt == null)
        {
            Vector3 promptPosition = transform.position + Vector3.up * promptHeight;
            currentEPrompt = Instantiate(ePromptPrefab, promptPosition, Quaternion.identity);
            currentEPrompt.transform.SetParent(transform);
        }
    }
    
    private void HideEPrompt()
    {
        if (currentEPrompt != null)
        {
            Destroy(currentEPrompt);
            currentEPrompt = null;
        }
    }
    
    private void UpdateEPromptPosition()
    {
        if (currentEPrompt != null)
        {
            // Simple floating animation
            Vector3 basePosition = transform.position + Vector3.up * promptHeight;
            float floatOffset = Mathf.Sin(Time.time * 2f) * 0.2f;
            currentEPrompt.transform.position = basePosition + Vector3.up * floatOffset;
            
            // Make it face the camera
            if (Camera.main != null)
            {
                currentEPrompt.transform.LookAt(Camera.main.transform);
                currentEPrompt.transform.Rotate(0, 180, 0); // Flip to face camera properly
            }
        }
    }
    
    public override void Activate()
    {
        deactiveSignal.SetActive(false);
        activeSinal.SetActive(true);
    }

    public override void Deactivate()
    {
        activeSinal.SetActive(false);
        deactiveSignal.SetActive(true);
    }

    public void UpdateState(bool activate)
    {
        isActivated = activate;
        if (isActivated)
        {
            Activate();
        }
        else
        {
            Deactivate();
        }
    }
    
    private void OnDestroy()
    {
        HideEPrompt();
    }
}
