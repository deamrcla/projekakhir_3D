using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyBFS : MonoBehaviour
{
    public Transform player;
    public GridManager grid;
    public float moveSpeed = 3f;
    public float pathUpdateRate = 0.2f;
    public float catchDistance = 0.5f;

    private List<Node> path = new List<Node>();
    private int currentIndex = 0;
    private float timer = 0f;

    private Animator anim;
    public TMP_Text caughtText;

    private Vector3 playerStartPos;
    private Vector3 enemyStartPos;

    void Start()
    {
        anim = GetComponent<Animator>();

        playerStartPos = player.position;
        enemyStartPos = transform.position;

        caughtText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (player == null || grid == null) return;

        // Update path secara periodik
        timer += Time.deltaTime;
        if (timer >= pathUpdateRate)
        {
            path = BFS_FindPath(transform.position, player.position);
            currentIndex = 0;
            timer = 0f;
        }

        FollowPath();

        // cek jarak tangkap
        if (Vector3.Distance(transform.position, player.position) < catchDistance)
        {
            Debug.Log("Enemy caught the player!");
            anim.SetBool("isCatch", true);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Debug.Log("Player tertangkap!");

            moveSpeed = 0f;
            anim.SetBool("isCatch", true);

            if (caughtText != null)
                caughtText.gameObject.SetActive(true);

            Invoke(nameof(ResetPositions), 2f);
        }
    }

    private void ResetPositions()
    {
        player.position = playerStartPos;
        transform.position = enemyStartPos;

        anim.SetBool("isCatch", false);

        caughtText.gameObject.SetActive(false);

        moveSpeed = 3f;
        path.Clear();
        currentIndex = 0;
    }

    // ============================================
    // BFS PATHFINDING
    // ============================================

    List<Node> BFS_FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);

        if (startNode == null || targetNode == null)
            return new List<Node>();

        Queue<Node> queue = new Queue<Node>();
        HashSet<Node> visited = new HashSet<Node>();
        Dictionary<Node, Node> cameFrom = new Dictionary<Node, Node>();

        queue.Enqueue(startNode);
        visited.Add(startNode);

        while (queue.Count > 0)
        {
            Node current = queue.Dequeue();

            if (current == targetNode)
            {
                return RetraceBFS(startNode, targetNode, cameFrom);
            }

            foreach (Node neigh in grid.GetNeighbours(current))
            {
                if (!neigh.walkable || visited.Contains(neigh))
                    continue;

                visited.Add(neigh);
                queue.Enqueue(neigh);
                cameFrom[neigh] = current;
            }
        }

        return new List<Node>(); // tidak ada path
    }

    List<Node> RetraceBFS(Node startNode, Node targetNode, Dictionary<Node, Node> cameFrom)
    {
        List<Node> path = new List<Node>();
        Node current = targetNode;

        while (current != startNode)
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Reverse();
        return path;
    }

    // ============================================
    // FOLLOW PATH
    // ============================================

    void FollowPath()
    {
        bool isMoving = false;

        if (path != null && path.Count > 0 && currentIndex < path.Count)
        {
            Node targetNode = path[currentIndex];
            Vector3 targetPos = targetNode.worldPosition;

            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            transform.LookAt(new Vector3(targetPos.x, transform.position.y, targetPos.z));

            isMoving = true;

            if (Vector3.Distance(transform.position, targetPos) < 0.2f)
                currentIndex++;
        }
        else
        {
            // fallback langsung kejar player
            Vector3 playerPos = player.position;

            transform.position = Vector3.MoveTowards(transform.position, playerPos, moveSpeed * Time.deltaTime);
            transform.LookAt(new Vector3(playerPos.x, transform.position.y, playerPos.z));

            isMoving = true;
        }

        anim.SetBool("isWalking", isMoving);
    }
}
