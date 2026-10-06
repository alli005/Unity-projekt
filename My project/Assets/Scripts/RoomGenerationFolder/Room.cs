using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform[] connectors;

    private void Awake()
    {
        Transform connectorParent = transform.Find("Connectors");
        connectors = new Transform[connectorParent.childCount];

        for (int i = 0; i < connectorParent.childCount; i++)
        {
            connectors[i] = connectorParent.GetChild(i);
        }
    }

    public Transform GetRandomConnector(Transform excludedConnector = null)
    {
        List<Transform> availableConnectors = new List<Transform>();

        foreach (Transform connector in connectors)
        {
            if (connector != excludedConnector)
            {
                availableConnectors.Add(connector);
            }
        }

        if (availableConnectors.Count == 0)
        {
            return null;
        }

        return availableConnectors[
            Random.Range(0, availableConnectors.Count)
        ];
    }
}
