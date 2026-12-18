using System.Collections;
using UnityEngine;

public class OxygenSystem : MonoBehaviour
{
    [SerializeField] private float maxOxygen = 100f;
    [SerializeField] private float depletionPerSecond = 0.5f;
    [SerializeField] private float sprintDepletionMultiplier = 1.5f;
    [Tooltip("Lets oxygen reach zero before the game over screen appears.")]
    [SerializeField] private float delayBeforeGameOver = 0.6f;
    [SerializeField] private string gameOverMessage = "You ran out of oxygen";

    private float oxygen;
    private bool gameOverStarted;
    private FpsMovement movement;

    private void Awake()
    {
        oxygen = maxOxygen;
        movement = GetComponent<FpsMovement>();
    }

    private void Start()
    {
        HUDManager.Instance?.SetOxygen(oxygen, maxOxygen);
    }

    private void Update()
    {
        if (gameOverStarted) return;

        float rate = depletionPerSecond;
        if (movement != null && movement.IsRunning)
        {
            rate *= sprintDepletionMultiplier;
        }

        oxygen = Mathf.Max(0f, oxygen - rate * Time.deltaTime);
        HUDManager.Instance?.SetOxygen(oxygen, maxOxygen);

        if (oxygen <= 0f)
        {
            gameOverStarted = true;
            StartCoroutine(GameOverAfterDelay());
        }
    }

    private IEnumerator GameOverAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeGameOver);
        UIManager.Instance?.ShowGameOver(gameOverMessage);
    }

    public void RefillTank()
    {
        if (gameOverStarted) return;

        oxygen = maxOxygen;
        HUDManager.Instance?.SetOxygen(oxygen, maxOxygen);
    }
}