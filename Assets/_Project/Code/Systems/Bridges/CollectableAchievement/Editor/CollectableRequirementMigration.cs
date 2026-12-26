using System.IO;
using UnityEditor;
using UnityEngine;

public static class CollectableRequirementMigration
{
    [MenuItem("Tools/Migrate Collectable Requirements")]
    private static void Migrate()
    {
        int migratedCount = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:AchievementType"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AchievementType achievement = AssetDatabase.LoadAssetAtPath<AchievementType>(path);

            if (achievement.CompletionEnumRequirement != CompletionRequirementType.CollectableRequirement || achievement.Requirement != null)
            {
                continue;
            }

            CollectableRequirement requirement = ScriptableObject.CreateInstance<CollectableRequirement>();

            SerializedObject source = new SerializedObject(achievement);
            SerializedObject target = new SerializedObject(requirement);
            target.CopyFromSerializedProperty(source.FindProperty("_collectableData"));
            target.ApplyModifiedPropertiesWithoutUndo();

            string folder = Path.GetDirectoryName(path).Replace("\\", "/");
            string requirementPath = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + achievement.name + " Requirement.asset");
            AssetDatabase.CreateAsset(requirement, requirementPath);

            source.FindProperty("_requirement").objectReferenceValue = requirement;
            source.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(achievement);
            migratedCount++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Migrated " + migratedCount + " collectable requirements.");
    }
}