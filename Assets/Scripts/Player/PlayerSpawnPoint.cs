using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{
    [SerializeField] Transform _spawnTransform;
    [SerializeField] bool _useRotation = true;
    [SerializeField] bool _logOnSpawn;

    void Start()
    {
        if (!Application.isPlaying)
            return;

        Transform spawn = _spawnTransform != null ? _spawnTransform : transform;
        GameObject player = FindPlayer();
        if (player == null)
        {
            Debug.LogWarning("PlayerSpawnPoint: No Player found to teleport.");
            return;
        }

        TeleportPlayer(player, spawn.position, _useRotation ? spawn.rotation : player.transform.rotation);
    }

    void TeleportPlayer(GameObject player, Vector3 position, Quaternion rotation)
    {
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;

        player.transform.SetPositionAndRotation(position, rotation);

        if (controller != null)
            controller.enabled = true;

        if (_logOnSpawn)
            Debug.Log($"PlayerSpawnPoint: Teleported {player.name} to {position}");
    }

    GameObject FindPlayer()
    {
        PlayerController controller = FindObjectOfType<PlayerController>();
        if (controller != null)
            return controller.gameObject;

        PlayerStats stats = FindObjectOfType<PlayerStats>();
        if (stats != null)
            return stats.gameObject;

        GameObject tagged = GameObject.FindGameObjectWithTag("Player");
        return tagged;
    }
}
