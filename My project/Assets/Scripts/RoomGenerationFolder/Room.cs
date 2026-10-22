
using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform[] connectors;

    [Header("Fixed Connector Settings")]
    public int entryConnectorIndex = 0;
    public int exitConnectorIndex = 1;

    private void Awake()
    {
        Transform connectorParent = transform.Find("Connectors");

        if (connectorParent == null)
        {
            Debug.LogError(
                $"Room '{name}' has no Connectors child.",
                this
            );

            connectors = new Transform[0];
            return;
        }

        connectors = new Transform[connectorParent.childCount];

        for (int i = 0; i < connectorParent.childCount; i++)
        {
            connectors[i] = connectorParent.GetChild(i);
        }
    }

    public Transform GetConnector(int index)
    {
        if (connectors == null ||
            index < 0 ||
            index >= connectors.Length)
        {
            Debug.LogError(
                $"Invalid connector index {index} on room '{name}'.",
                this
            );

            return null;
        }

        return connectors[index];
    }

    public Transform GetEntryConnector()
    {
        return GetConnector(entryConnectorIndex);
    }

   public Transform GetExitConnector()
{
    // A room with only one connector can use it as its exit.
    if (connectors != null && connectors.Length == 1)
    {
        return connectors[0];
    }

    if (entryConnectorIndex == exitConnectorIndex)
    {
        Debug.LogError(
            $"Room '{name}' uses the same entry and exit connector.",
            this
        );

        return null;
    }

    return GetConnector(exitConnectorIndex);
}
}
