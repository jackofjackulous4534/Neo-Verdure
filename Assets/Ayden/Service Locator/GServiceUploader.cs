using UnityEngine;
using System.Collections.Generic;

public class GServiceUploader<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] T _service;
    [SerializeField] bool _searchServiceInGameObjectIfNotFound = true;
    private void Awake()
    {
        if (!_service)
        {
            if (!_searchServiceInGameObjectIfNotFound)
            {
                FailUpload();
                return;
            }

            if (TryGetComponent(out T internalService))
            {
                _service = internalService;
            }
            else
            {
                FailUpload();
                return;
            }
        }
        ServiceLocator.AddService(_service);
    }
    private void FailUpload()
    {
        Debug.LogAssertion("Service uploader not given service.");
        return;
    }
    private void OnDestroy()
    {
        ServiceLocator.RemoveService(_service);
    }
}
