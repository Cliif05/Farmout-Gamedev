
using UnityEngine;
using System;
using System.Linq;
using System.Reflection;

public class InventoryDiagnostic : MonoBehaviour
{
    [ContextMenu("Diagnose Inventory Compilation")]
    public void DiagnoseInventory()
    {
        Debug.Log("=== INVENTORY DIAGNOSTIC START ===");

        // Check whether Unity has compiled an Inventory type.
        var matches = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(SafeGetTypes)
            .Where(t => t.Name == "Inventory")
            .ToArray();

        if (matches.Length == 0)
        {
            Debug.LogError(
                "DIAGNOSTIC: No compiled type named Inventory was found. " +
                "Check compiler errors, namespaces, and assembly setup."
            );
        }
        else
        {
            foreach (var type in matches)
            {
                Debug.Log(
                    "DIAGNOSTIC: Found type: " +
                    type.FullName +
                    " | Assembly: " +
                    type.Assembly.GetName().Name
                );
            }
        }

        Debug.Log("=== INVENTORY DIAGNOSTIC END ===");
    }

    private static Type[] SafeGetTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types
                .Where(t => t != null)
                .ToArray();
        }
        catch
        {
            return Array.Empty<Type>();
        }
    }
}

