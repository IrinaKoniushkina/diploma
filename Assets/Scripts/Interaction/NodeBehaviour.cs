using UnityEngine;
using TMPro;
using System.Text;

public class NodeBehaviour : MonoBehaviour
{
    public NodeData data;
    public TextMeshPro titleText;

    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    public void Initialize(NodeData nodeData)
    {
        data = nodeData;
        titleText.text = nodeData.title;
    }

    public void OnSelect()
    {
        UIManager.Instance.ShowNode(data);
    }

    public void OnHoverEnter()
    {
        rend.material.color = Color.yellow;
    }

    public void OnHoverExit()
    {
        rend.material.color = Color.white;
    }

    public string GetFullText()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine(data.description);

        if (!string.IsNullOrEmpty(data.h2))
        {
            sb.AppendLine();
            sb.AppendLine(data.h2.ToUpper());
        }

        if (!string.IsNullOrEmpty(data.part2))
        {
            sb.AppendLine();
            sb.AppendLine(data.part2);
        }

        return sb.ToString();
    }
}
