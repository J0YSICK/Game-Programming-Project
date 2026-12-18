using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

// The final level needs a NavMesh before its enemies can start patrolling.
[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(NavMeshSurface))]
public sealed class FinalLevelNavigation : MonoBehaviour
{
    private NavMeshSurface surface;
    private NavMeshData runtimeData;

    private void Start()
    {
        surface = GetComponent<NavMeshSurface>();
        if (surface.navMeshData == null)
        {
            surface.BuildNavMesh();
            runtimeData = surface.navMeshData;
        }

        foreach (var enemy in GetComponentsInChildren<AIController>())
            PlaceEnemy(enemy);
    }

    private void PlaceEnemy(AIController enemy)
    {
        var agent = enemy.GetComponent<NavMeshAgent>();
        var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
        var path = new NavMeshPath();
        if (!NavMesh.SamplePosition(enemy.transform.position, out var spawn, 3f, filter))
        {
            Debug.LogError($"{enemy.name} could not find a walkable spawn point.", enemy);
            return;
        }

        enemy.transform.position = spawn.position;
        foreach (var waypoint in enemy.Waypoints)
        {
            if (NavMesh.SamplePosition(waypoint.position, out var point, 3f, filter) &&
                NavMesh.CalculatePath(spawn.position, point.position, filter, path) &&
                path.status == NavMeshPathStatus.PathComplete)
                waypoint.position = point.position;
            else
                waypoint.position = spawn.position;
        }

        agent.enabled = true;
        enemy.enabled = true;
    }

    private void OnDestroy()
    {
        if (runtimeData == null) return;

        surface.RemoveData();
        Destroy(runtimeData);
    }
}
