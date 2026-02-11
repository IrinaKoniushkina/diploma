using UnityEngine;
using System.Collections.Generic;

public class GraphManager : MonoBehaviour
{
    public GameObject nodePrefab;
    public GameObject edgePrefab;

    public float radius = 4f;

    private Dictionary<string, GameObject> spawnedNodes =
        new Dictionary<string, GameObject>();

    private GraphLoader loader;

    void Start()
    {
        loader = GetComponent<GraphLoader>();

        SpawnNodes();
        SpawnEdges();
    }

    void SpawnNodes()
    {
        foreach (var node in loader.graphData.nodes)
        {
            Vector3 position = Random.onUnitSphere * radius;

            GameObject nodeObj =
                Instantiate(nodePrefab, position, Quaternion.identity);

            nodeObj.GetComponent<NodeBehaviour>().Initialize(node);

            spawnedNodes.Add(node.id, nodeObj);
        }
    }

    void SpawnEdges()
    {
        foreach (var link in loader.graphData.links)
        {
            if (!spawnedNodes.ContainsKey(link.source) ||
                !spawnedNodes.ContainsKey(link.target))
                continue;

            GameObject edgeObj = Instantiate(edgePrefab);

            EdgeBehaviour edge = edgeObj.GetComponent<EdgeBehaviour>();

            edge.startNode = spawnedNodes[link.source].transform;
            edge.endNode = spawnedNodes[link.target].transform;
        }
    }
}
