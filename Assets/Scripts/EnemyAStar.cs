using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyAStar : MonoBehaviour
{
    public Transform player;
    public GridManager grid;
    public float moveSpeed = 3f;
    public float pathUpdateRate = 0.2f;
    public float rePathDistance = 1.0f;
    public float catchDistance = 0.5f;

    private List<Node> path = new List<Node>();
    private int currentIndex = 0;
    private float timer = 0f;
    private Vector3 lastTargetPos;

    private Animator anim;
    public TMP_Text caughtText;

    private Vector3 playerStartPos;
    private Vector3 enemyStartPos;

    void Start()
    {
        anim = GetComponent<Animator>();

        playerStartPos = player.position;
        enemyStartPos = transform.position;

        if (player != null)
            lastTargetPos = player.position;

        caughtText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (player == null || grid == null) return;

        // Update path setiap beberapa waktu
        timer += Time.deltaTime;
        if (timer >= pathUpdateRate)
        {
            if (Vector3.Distance(player.position, lastTargetPos) > rePathDistance)
            {
                path = FindPath(transform.position, player.position);
                lastTargetPos = player.position;
                currentIndex = 0;
            }
            timer = 0f;
        }

        FollowPath();

        // ✅ Deteksi tangkap player
        if (Vector3.Distance(transform.position, player.position) < catchDistance)
        {
            Debug.Log("Enemy caught the player!");
            anim.SetBool("isCatch", true);
            // Tambahkan logika game over / respawn di sini
        }
    }

    //void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("Player"))
    //    {
    //        Debug.Log("❌ Player tertangkap oleh Enemy!");
    //        moveSpeed = 0f; // berhenti gerak
    //        path.Clear();   // hapus jalur supaya benar-benar stop
    //        anim.SetBool("isCatch", true);
    //    }
    //}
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

    List<Node> FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);


        if (startNode == null || targetNode == null) return null;

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost ||
                    (openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost))
                    currentNode = openSet[i];
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
                return RetracePath(startNode, targetNode);

            foreach (Node neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                    continue;

                int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour);
                if (newMovementCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openSet.Contains(neighbour))
                        openSet.Add(neighbour);
                }
            }
        }

        return null;
    }

    List<Node> RetracePath(Node startNode, Node endNode)
    {
        List<Node> newPath = new List<Node>();
        Node current = endNode;

        while (current != startNode)
        {
            newPath.Add(current);
            current = current.parent;
        }

        newPath.Reverse();
        return newPath;
    }

    int GetDistance(Node a, Node b)
    {
        int dstX = Mathf.Abs(a.gridX - b.gridX);
        int dstY = Mathf.Abs(a.gridY - b.gridY);
        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }

    void FollowPath()
    {
        if (player == null) return;
        bool isMoving = false;

        // Jika masih punya path
        if (path != null && path.Count > 0 && currentIndex < path.Count)
        {
            Node targetNode = path[currentIndex];
            Vector3 targetPos = targetNode.worldPosition;

            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            transform.LookAt(new Vector3(targetPos.x, transform.position.y, targetPos.z));

            isMoving = true;

            if (Vector3.Distance(transform.position, targetPos) < 0.2f)
            {
                currentIndex++;
            }
        }
        else
        {
            // ✅ Kalau path habis, langsung kejar player
            Vector3 playerPos = player.position;

            transform.position = Vector3.MoveTowards(transform.position, playerPos, moveSpeed * Time.deltaTime);
            transform.LookAt(new Vector3(playerPos.x, transform.position.y, playerPos.z));

            isMoving = true;
        }

        anim.SetBool("isWalking", isMoving);
    }
}
