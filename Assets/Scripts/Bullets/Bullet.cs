using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Lifetime { get; set; }
    public float Damage { get; set; }

    public void StartLifetimeTimer()
    {
        StartCoroutine(DisableAfterLifetime());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator DisableAfterLifetime()
    {
        yield return new WaitForSeconds(Lifetime);

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameObject.SetActive(false);
    }
}
