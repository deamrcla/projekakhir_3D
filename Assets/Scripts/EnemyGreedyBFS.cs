using System.Collections.Generic;
using UnityEngine;

public class EnemyGreedyBFS : MonoBehaviour
{
    public Transform player;
    public GridManager grid;
    public float moveSpeed = 3f;
    public float pathUpdateRate = 0.2f;
    public float rePathDistance = 1.0f;

    private List<Node> path = new List<Node>();
    private int currentIndex = 0;
    private float timer = 0f;
    private Vector3 lastTargetPos;

    void Start()
    {
        if (player != null)
            lastTargetPos = player.position;
    }

    void Update()
    {
        if (player == null || grid == null) return;

        timer += Time.deltaTime;
        if (timer >= pathUpdateRate)
        {

            if (Vector3.Distance(player.position, lastTargetPos) > rePathDistance)
            {
                FindPath(transform.position, player.position);
                lastTargetPos = player.position;
            }
            timer = 0f;
        }

        FollowPath();
    }

    void FindPath(Vector3 startPos, Vector3 targetPos)
    {
        if (grid == null)
        {
            Debug.LogError("❌ GridManager belum diassign di EnemyAStar!");
            return;
        }

        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);

        if (startNode == null || targetNode == null)
        {
            Debug.LogWarning("⚠️ StartNode atau TargetNode NULL (posisi mungkin di luar grid)");
            return;
        }


        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {

                float distA = Vector3.Distance(openSet[i].worldPosition, targetNode.worldPosition) + Random.Range(0f, 0.2f);

                float distB = Vector3.Distance(currentNode.worldPosition, targetNode.worldPosition);
                if (distA < distB)
                    currentNode = openSet[i];
            }

            if (grid.GetNeighbours(currentNode).Count == 0)
            {

                closedSet.Add(currentNode);
                continue;
            }


            openSet.Remove(currentNode);
            closedSet.Add(currentNode);


            if (currentNode.worldPosition == targetNode.worldPosition)
            {
                RetracePath(startNode, currentNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                    continue;

                if (!openSet.Contains(neighbour))
                {
                    neighbour.parent = currentNode;
                    openSet.Add(neighbour);
                }
            }
        }
    }

    List<Node> RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse(); // ✅ penting! biar dari start → target

        return path;
    }


    void FollowPath()
    {
        if (path == null || path.Count == 0 || currentIndex >= path.Count) return;

        Node targetNode = path[currentIndex];
        Vector3 targetPos = targetNode.worldPosition;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        transform.LookAt(new Vector3(targetPos.x, transform.position.y, targetPos.z));

        if (Vector3.Distance(transform.position, targetPos) < 0.2f)
        {
            currentIndex++;
        }
    }
}

