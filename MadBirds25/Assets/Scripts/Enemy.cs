using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float destroyImpactMagnitude = 6f;
    [SerializeField] bool isLevelTriggerEnemy = false;

    SceneLoader sceneLoader;

    void Start()
{
    sceneLoader = FindFirstObjectByType<SceneLoader>();

    if (sceneLoader == null)
    {
        Debug.LogError("SceneLoader not found in scene!");
    }
}

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Bird>() ||
            collision.relativeVelocity.magnitude > destroyImpactMagnitude)
        {
            Die();
        }
    }

    void Die()
    {
        if (isLevelTriggerEnemy && sceneLoader != null)
        {
            sceneLoader.LoadNextLevel();
        }

        Destroy(gameObject);
    }
}
