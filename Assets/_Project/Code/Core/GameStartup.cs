using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStartup : MonoBehaviour
{
    [Header("Startup order (top to bottom)")]
    [SerializeField] private List<MonoBehaviour> _steps = new List<MonoBehaviour>();

    private IEnumerator Start()
    {
        if (_steps.Count == 0)
        {
            Debug.LogWarning("[GameStartup] No startup steps assigned.", this);
        }

        foreach (MonoBehaviour component in _steps)
        {
            IStartupStep step = component as IStartupStep;

            if (step == null)
            {
                Debug.LogError("[GameStartup] An entry is empty or is not a startup step.", this);
                continue;
            }
            yield return step.Initialize();
        }
    }
}