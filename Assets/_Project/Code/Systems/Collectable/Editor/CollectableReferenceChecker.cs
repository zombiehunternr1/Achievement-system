using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CollectableReferenceChecker
{
    static CollectableReferenceChecker()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            Check();
        }
    }
    private static bool IsInAnyFile(List<string> files, string id)
    {
        foreach (string content in files)
        {
            if (content.Contains(id))
            {
                return true;
            }
        }

        return false;
    }
    [MenuItem("Tools/Check Collectable References")]
    private static void Check()
    {
        HashSet<string> loadedIds = new HashSet<string>();

        foreach (CollectableObject collectableObject in Resources.FindObjectsOfTypeAll<CollectableObject>())
        {
            if (!EditorUtility.IsPersistent(collectableObject))
            {
                loadedIds.Add(collectableObject.ObjectId);
            }
        }

        List<string> closedFiles = ReadClosedScenesAndPrefabs();

        foreach (string guid in AssetDatabase.FindAssets("t:CollectableItem"))
        {
            CollectableItem item = AssetDatabase.LoadAssetAtPath<CollectableItem>(AssetDatabase.GUIDToAssetPath(guid));

            if (item.ItemAmountType != CollectionItemAmount.MultipleItems)
            {
                continue;
            }

            for (int i = 0; i < item.MultiCollectables; i++)
            {
                string id = item.CollectableIdFromList(i);

                if (string.IsNullOrEmpty(id) || (!loadedIds.Contains(id) && !IsInAnyFile(closedFiles, id)))
                {
                    Debug.LogWarning(item.name + ": row " + (i + 1) + " has no collectable object. ID: " + id, item);
                }
            }
        }
    }

    private static List<string> ReadClosedScenesAndPrefabs()
    {
        HashSet<string> openScenes = new HashSet<string>();

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            openScenes.Add(SceneManager.GetSceneAt(i).path);
        }

        List<string> contents = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Scene t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (!openScenes.Contains(path))
            {
                contents.Add(File.ReadAllText(path));
            }
        }

        return contents;
    }
}