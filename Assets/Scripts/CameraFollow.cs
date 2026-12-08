using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -10);
    [SerializeField] private float smoothSpeed = 8f;

    private Transform target;

    private void OnEnable()
    {
        GameController.OnPlayerSpawned += SetTarget;
    }

    private void OnDisable()
    {
        GameController.OnPlayerSpawned -= SetTarget;
    }

    private void SetTarget(GameObject player)
    {
        if (player != null)
        {
            target = player.transform;

            transform.position = target.position + offset;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
