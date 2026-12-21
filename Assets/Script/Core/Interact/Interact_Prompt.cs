using UnityEngine;

public class Interact_Prompt : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer icon;
    [SerializeField] private Sprite keyboardSprite;
    [SerializeField] private Sprite gamepadSprite;


    [Header("Attributes")]
    [SerializeField] private float bobHeight = 0.1f;
    [SerializeField] private float bobSpeed = 3f;


    private Vector3 basePosition;


    private void Awake()
    {
        basePosition = transform.localPosition;
        icon.enabled = false;
    }

    public void Show(bool visible) 
    {
        icon.enabled = visible;
        if (visible)
        {
            UpdateIcon(Input_DeviceTracker.UsingGamepad);
        }
    }

    private void UpdateIcon(bool gamepad)
    {
        icon.sprite = gamepad ? gamepadSprite : keyboardSprite;
    }

    private void Update()
    {
        if (!icon.enabled) 
        {
            return;
        }

        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        transform.localPosition = basePosition + Vector3.up * offset;
    }

    private void OnEnable() 
    {
        Input_DeviceTracker.OnDeviceChanged += UpdateIcon; 
    }

    private void OnDisable()
    {
        Input_DeviceTracker.OnDeviceChanged -= UpdateIcon; 
    }

}
