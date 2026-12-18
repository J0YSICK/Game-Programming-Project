using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerEquipment : MonoBehaviour
{
    [SerializeField] private float scrollCooldown = 0.15f;

    public ItemType Equipped { get; private set; } = ItemType.Flashlight;
    public event Action<ItemType> EquippedChanged;

    private PlayerInteractor interactor;
    private Inventory inventory;
    private OxygenSystem oxygenSystem;
    private TorchLight torchLight;
    private int slotCount;
    private float lastScrollTime = -1f;

    private void Start()
    {
        interactor = GetComponent<PlayerInteractor>();
        inventory = GetComponent<Inventory>();
        oxygenSystem = GetComponent<OxygenSystem>();
        if (oxygenSystem == null)
            oxygenSystem = GetComponentInChildren<OxygenSystem>(true);
        torchLight = GetComponentInChildren<TorchLight>(true);

        slotCount = Enum.GetNames(typeof(ItemType)).Length;
        Equip(Equipped);
        
    }

    private void Update(){
        if (interactor == null || !interactor.IsEnteringCode)
            ReadNumberKeys();
        ReadScrollWheel();

    }

    private void ReadNumberKeys(){
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if(keyboard.digit1Key.wasPressedThisFrame){
            Equip(ItemType.Flashlight);
            UseFlashlightBattery();
        }
        else if(keyboard.digit2Key.wasPressedThisFrame){
            Equip(ItemType.Apple);
        }
        else if(keyboard.digit3Key.wasPressedThisFrame){
            Equip(ItemType.OxygenTank);
            UseOxygenTank();
        }
        else if(keyboard.digit4Key.wasPressedThisFrame){
            Equip(ItemType.Keycard);
        }
    }

    private void ReadScrollWheel(){
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        float scrollValue = mouse.scroll.ReadValue().y;
        if (scrollValue == 0) return;

        if(Time.time - lastScrollTime < scrollCooldown) return;
        lastScrollTime = Time.time;

        int step = scrollValue > 0 ? 1 : -1;
        int newIndex = ((int)Equipped + step + slotCount) % slotCount;
        Equip((ItemType)newIndex);
    }

    public void Equip(ItemType item){
        Equipped = item;
        HUDManager.Instance?.SetEquipped(item);
        EquippedChanged?.Invoke(item);
    }

    private void UseOxygenTank()
    {
        if (inventory == null)
        {
            Debug.LogError("Player has no Inventory component!");
            return;
        }

        if (oxygenSystem == null)
        {
            Debug.LogError("Player has no OxygenSystem component!");
            return;
        }

        if (!inventory.UseItem(ItemType.OxygenTank))
        {
            HUDManager.Instance?.ShowTip("You have no oxygen tanks.");
            return;
        }

        oxygenSystem.RefillTank();
        HUDManager.Instance?.ShowTip("Oxygen tank used.");
    }

    private void UseFlashlightBattery()
    {
        if (inventory == null)
        {
            Debug.LogError("Player has no Inventory component!");
            return;
        }

        if (torchLight == null)
        {
            Debug.LogError("Player has no TorchLight component!");
            return;
        }

        if (!inventory.UseItem(ItemType.Flashlight))
        {
            HUDManager.Instance?.ShowTip("You have no flashlight batteries.");
            return;
        }

        torchLight.RechargeFull();
        HUDManager.Instance?.ShowTip("Flashlight battery recharged.");
    }

}
