using UnityEngine;

public class PlayerMouseRotation : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 2f;

    [SerializeField] private bool hideCharacterInFirstPerson;

    private void Awake()
    {
        if (!hideCharacterInFirstPerson) return;

        foreach (var mesh in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            mesh.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
    }

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked ||
            Time.timeScale == 0f)
        {
            return;
        }

        float mouseX = Input.GetAxis("Mouse X");

        transform.Rotate(0f, mouseX * mouseSensitivity, 0f);
    }
}