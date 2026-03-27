using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickyWallHandler : MonoBehaviour
{
    public float stickyDuration = 2f;
    [Range(-0.1f, 1f)]
    public float velocityReductionFactor = 0.5f;

    private List<StuckObject> stuckObjects = new List<StuckObject>();
    private List<GameObject> _struckObjects = new List<GameObject>();
    void Update()
    {
        List<StuckObject> objectsToRemove = new List<StuckObject>();

        foreach (StuckObject stuckObj in stuckObjects)
        {
            if (!stuckObj.Update(stickyDuration, velocityReductionFactor))
            {
                objectsToRemove.Add(stuckObj);
            }
        }

        foreach (StuckObject stuckObj in objectsToRemove)
        {
            stuckObjects.Remove(stuckObj);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (_struckObjects.Contains(collision.gameObject))
        {
            return;
        }
        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.bodyType = RigidbodyType2D.Static;
            _struckObjects.Add(collision.gameObject);
        }
    }

    private class StuckObject
    {
        private Rigidbody2D rb;
        private float stickyTimer;

        public StuckObject(Rigidbody2D rigidbody)
        {
            rb = rigidbody;
            stickyTimer = 0f;
        }

        public bool Update(float stickyDuration, float velocityReductionFactor)
        {
            if (rb == null || rb.Equals(null))
                return false;

            stickyTimer += Time.deltaTime;

            if (stickyTimer >= stickyDuration)
            {
                if (rb != null)
                    rb.bodyType = RigidbodyType2D.Dynamic;
                return false;
            }

            if (velocityReductionFactor > 0 && rb != null)
            {
                rb.velocity *= velocityReductionFactor;
            }
            else
            {
                rb.bodyType = RigidbodyType2D.Static;
            }

            return true;
        }
    }
}
