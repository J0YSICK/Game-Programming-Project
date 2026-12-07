using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Inventory))]
public class PlayerStealth : MonoBehaviour
{
    public static bool IsInvisible { get; private set; }

    [SerializeField] private float invisibleDuration = 5f;

    private Inventory inventory;
    private float remaining;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;   // paused / game over

        if (IsInvisible)
        {
            remaining -= Time.deltaTime;
            if (remaining <= 0f) EndInvisibility();
            return;
        }

        if (Keyboard.current != null && Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            TryEatApple();
        }
    }

    private void TryEatApple()
    {
        if (!inventory.UseItem(ItemType.Apple))
        {
            HUDManager.Instance?.ShowTip("You have no apples.");
            return;
        }

        IsInvisible = true;
        remaining = invisibleDuration;
        HUDManager.Instance?.ShowTip($"The nurse can't see you for {invisibleDuration:0}s!");
    }

    private void EndInvisibility()
    {
        IsInvisible = false;
        HUDManager.Instance?.ShowTip("You're visible again.");
    }

    private void OnDestroy()
    {
        IsInvisible = false;   // static, so reset on scene change
    }
}