using UnityEngine;

public class SamplePhysicsOverlap : MonoBehaviour
{
    public float radius = 5f;
    public float damage = 50f;

    public GameObject player;
    void Start()
    {
        //Scan immediately
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in hits)
        {
            if (hits.CompareTag("Enemy"))
            {
                Debug.Log("Damaged enemy :" + hits.name);
                MeshRenderer mesh = hit.GetComponent<MeshRenderer>();
                mesh.material.color = Color.blueViolet;

                float dis = Vector3.Distance(hit.transform.position, player.transform.position);
                Debug Log("Distance of enemy (hit.name) to (player.name) is {dis}");
            }
        }
        Destroy(gameObject, 0.1f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}