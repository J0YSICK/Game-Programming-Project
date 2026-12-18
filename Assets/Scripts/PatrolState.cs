
using UnityEngine;
using System.Collections;

public class PatrolState : IState
{
    private AIController aiController;
    private int currentWaypointIndex = 0;
    private Coroutine waitRoutine;

    public StateType Type => StateType.Patrol;

    public PatrolState(AIController aiController)
    {
        this.aiController = aiController;
    }

    public void Enter()
    {
        aiController.Agent.isStopped = false;
        aiController.Agent.speed = aiController.PatrolSpeed;
        MoveToNextWaypoint();
    }

    public void Execute()
    {
        if (aiController.CanSeePlayer())
        {
            aiController.StateMachine.TransitionToState(
                StateType.Chase
            );
            return;
        }

        if (waitRoutine == null &&
            !aiController.Agent.pathPending &&
            aiController.Agent.remainingDistance <=
                aiController.Agent.stoppingDistance)
        {
            waitRoutine = aiController.StartCoroutine(WaitAndAnimate());
        }
    }

    public void Exit()
    {
        if (waitRoutine != null)
        {
            aiController.StopCoroutine(waitRoutine);
            waitRoutine = null;
        }

        aiController.Agent.isStopped = false;
    }

    private IEnumerator WaitAndAnimate()
    {
        aiController.Agent.isStopped = true;

        // Play patrol point animation
        aiController.aiAnimationController.animator.SetTrigger(
            "doScream"
        );

        yield return new WaitForSeconds(2);

        aiController.Agent.isStopped = false;
        MoveToNextWaypoint();
        waitRoutine = null;
    }

    private void MoveToNextWaypoint()
    {
        if (aiController.Waypoints.Length == 0)
            return;

        aiController.Agent.destination =
            aiController.Waypoints[currentWaypointIndex].position;

        currentWaypointIndex =
            (currentWaypointIndex + 1) %
            aiController.Waypoints.Length;
    }
}
