
using UnityEngine;
using UnityEditor;

public class AddBuildingColliders : Editor
{
    [MenuItem("Tools/Building Colliders/Add Mesh Colliders")]
    static void AddColliders()
    {
        GameObject building = Selection.activeGameObject;

        if (building == null)
        {
            Debug.LogWarning("Select a building first!");
            return;
        }

        MeshFilter[] meshes =
            building.GetComponentsInChildren<MeshFilter>(true);

        int added = 0;

        foreach (MeshFilter mesh in meshes)
        {
            if (mesh.sharedMesh == null)
                continue;

            if (mesh.GetComponent<Collider>() != null)
                continue;

            MeshCollider collider =
                Undo.AddComponent<MeshCollider>(mesh.gameObject);

            collider.sharedMesh = mesh.sharedMesh;
            collider.convex = false;

            added++;
        }

        Debug.Log("Added " + added +
                  " colliders to " + building.name);
    }
}
