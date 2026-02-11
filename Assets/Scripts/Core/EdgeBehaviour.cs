using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class EdgeBehaviour : MonoBehaviour
{
    public Transform startNode;
    public Transform endNode;

    private LineRenderer line;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (startNode == null || endNode == null)
            return;

        line.SetPosition(0, startNode.position);
        line.SetPosition(1, endNode.position);
    }
}
