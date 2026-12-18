using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AIController))]

public class Director : MonoBehaviour
{
    public static Director Instance { get; private set; }

    [Header("Hunt (after the alarm)")]
    [SerializeField] private float huntSpeed = 4.5f;    
    [SerializeField] private string alertTip = "The Director knows where you are. RUN!";

    [Header("Testing")]
    [SerializeField] private bool alertOnStart = false;

    public bool IsAlerted { get; private set; }

    private AIController ai;
    private NavMeshAgent agent;

    private void Awake()
    {
        Instance = this;
        ai = GetComponent<AIController>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (alertOnStart) Alert();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Alert()
    {
        if (IsAlerted) return;
        IsAlerted = true;
        HUDManager.Instance?.ShowTip(alertTip);
        HUDManager.Instance?.SetDetection(DetectionState.Spotted);
    }

    private void LateUpdate()
    {
        if (!IsAlerted || ai.Player == null || agent == null || !agent.isOnNavMesh) return;


        if (ai.currentState == StateType.Attack) return;
 
        if (PlayerStealth.IsInvisible) return;

        agent.isStopped = false;
        agent.speed = huntSpeed;
        agent.destination = ai.Player.position;
    }   
    
    [ContextMenu("Test/Alert")]
    private void TestAlert() => Alert();
}
