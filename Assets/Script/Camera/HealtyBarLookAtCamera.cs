using UnityEngine;

public class HealtyBarLookAtCamera : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        // Ana kamerayý buluyoruz
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCamera == null)
            return;

        // Canvas'ý her zaman kameraya doðru döndürür
        // transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,
        //                 mainCamera.transform.rotation * Vector3.up);

        transform.rotation = Quaternion.LookRotation(transform.position - mainCamera.transform.position);
    }
}
