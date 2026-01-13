using UnityEngine;

public class SampleOnTrigger : MonoBehaviour
{
    public float damage = 50f;

    public MeshRenderer enemyMesh;
    void Start()
    {
        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 5f;

        Destroy(gameObject, 0.5f);
    }
    void OnTriggerEnter (Collider other)
    {
        enemyMesh = other.GetComponent<MeshRenderer>();
        enemyMesh.material.color = Color.red;
        Debug.Log("Damage enemy; " + other.name);
    }
}
