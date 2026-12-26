using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public abstract class CollectableObjectBase : MonoBehaviour
{
    [SerializeField] private string _objectId;

    private static readonly Dictionary<string, CollectableObjectBase> _collectableObjectsBaseRegistry
        = new Dictionary<string, CollectableObjectBase>();

    public string ObjectId
    {
        get
        {
            return _objectId;
        }
    }

    private void OnEnable()
    {
        Register();
    }

    private void OnDisable()
    {
        if (string.IsNullOrEmpty(_objectId))
        {
            return;
        }

        if (_collectableObjectsBaseRegistry.TryGetValue(_objectId, out CollectableObjectBase registeredObject)
            && registeredObject == this)
        {
            _collectableObjectsBaseRegistry.Remove(_objectId);
        }
    }

    private void OnValidate()
    {
        ValidateObjectId();
    }

    public void ValidateObjectId()
    {
        if (string.IsNullOrEmpty(_objectId) || IsDuplicateId())
        {
            GenerateNewId();
        }

        Register();
    }

    private void Register()
    {
        if (string.IsNullOrEmpty(_objectId) || IsDuplicateId())
        {
            return;
        }

        _collectableObjectsBaseRegistry[_objectId] = this;
    }

    private bool IsDuplicateId()
    {
        return _collectableObjectsBaseRegistry.TryGetValue(_objectId, out CollectableObjectBase existingObject)
            && existingObject != null
            && existingObject != this;
    }

    private void GenerateNewId()
    {
        _objectId = System.Guid.NewGuid().ToString();

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
#endif
    }
}