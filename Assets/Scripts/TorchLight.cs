using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class TorchLight : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private InputActionReference toggleAction;
    [SerializeField] private Light torchLight;
    [SerializeField] private float battery = 100f;
    [SerializeField] private float batteryDepletionSpeed = 0.7f;
    [SerializeField] private float maxBattery = 100f;
    private bool on;
    public bool IsOn => on && battery > 0f;

    [Header("UI")]
    [SerializeField] private TMP_Text batteryText;
    [SerializeField] private MeterBar batteryMeter;
    [SerializeField] private Image batteryBar; // fallback

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField, Range(0f, 1f)] private float pickupVolume = 1f;
    //private float maxBarWidth;

    /*void Start(){
        if (batteryBar != null)
            maxBarWidth = batteryBar.rectTransform.sizeDelta.x;
    }*/

    private void OnEnable()
    {
        toggleAction.action.performed += OnToggle;
    }

    private void OnDisable()
    {
        toggleAction.action.performed -= OnToggle;
    }

    private void OnToggle (InputAction.CallbackContext ctx){
        //torchLight.enabled = !torchLight.enabled;
        // only allow flashlight to turn on when battery is still alive
        if (battery > 0f){
            on = !on;
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);
        } else {
            on = false;
        }
    }

    private void Update(){
        if (on && battery > 0f){
            battery -= batteryDepletionSpeed * Time.deltaTime;
        }

        if (battery <= 0f){
            battery = 0f;   // prevents negative numbers (e.g. -1%)
            on = false;
        }

        if (batteryMeter != null){
            batteryMeter.SetValue(battery, maxBattery);

        } else if (batteryBar != null){
            batteryBar.fillAmount = maxBattery > 0f ? battery / maxBattery : 0f;
            // Shrinks width proportionally from full width down to 0
            //float newWidth = maxBarWidth * (battery / maxBattery);
            // changes battery bars 'Width' value
            //batteryBar.rectTransform.sizeDelta = new Vector2(newWidth, batteryBar.rectTransform.sizeDelta.y);
        }

        if (batteryText != null)
            batteryText.text = $"Battery: {(int)battery}%";

        torchLight.enabled = on;
    }

    public void RechargeFull()
{
    battery = maxBattery;
}

}
