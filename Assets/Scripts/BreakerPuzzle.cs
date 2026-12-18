using UnityEngine;

public class BreakerPuzzle : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 0.8f;
    [SerializeField, Range(0.05f, 0.25f)] private float tolerance = 0.13f;

    // Three electrical calibration targets.
    private readonly float[] targets = { 0.7f, 0.3f, 0.65f };
    private bool running;
    private int completed;
    private float startTime;

    private float Position => Mathf.PingPong((Time.time - startTime) * speed, 1f);

    public string PromptText
    {
        get
        {
            ObjectiveManager manager = ObjectiveManager.Instance;
            if (manager == null) return "Breaker unavailable";
            if (manager.Stage == ObjectiveStage.FindFuses)
                return "Find all 3 fuses first";
            if (manager.Stage != ObjectiveStage.RestorePower)
                return "Power restored";

            if (!running) return "[E] Calibrate breaker";

            // '=' marks the target zone. '|' is the moving signal.
            char[] meter = new char[21];
            float target = targets[completed];
            for (int i = 0; i < meter.Length; i++)
            {
                float value = (float)i / (meter.Length - 1);
                meter[i] = Mathf.Abs(value - target) <= tolerance ? '=' : '-';
            }
            meter[Mathf.RoundToInt(Position * (meter.Length - 1))] = '|';
            return $"Calibrate ({completed}/3) [{new string(meter)}]\n[E] Stop inside the = zone";
        }
    }

    public void Interact()
    {
        ObjectiveManager manager = ObjectiveManager.Instance;
        if (manager == null || manager.Stage != ObjectiveStage.RestorePower)
        {
            HUDManager.Instance?.ShowTip(PromptText);
            return;
        }

        if (!running)
        {
            running = true;
            completed = 0;
            startTime = Time.time;
            return;
        }

        if (Mathf.Abs(Position - targets[completed]) > tolerance)
        {
            Cancel();
            HUDManager.Instance?.ShowTip("Calibration failed. Try again.");
            return;
        }

        completed++;
        if (completed == targets.Length)
        {
            Cancel();
            manager.RestorePower();
        }
        else
        {
            startTime = Time.time;
            HUDManager.Instance?.ShowTip("Circuit calibrated. Continue.");
        }
    }

    public void Cancel()
    {
        running = false;
        completed = 0;
    }
}
