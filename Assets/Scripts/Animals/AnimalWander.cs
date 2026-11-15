using System.Collections;
using UnityEngine;

namespace RoiRit.Animals
{
    public class AnimalWander : MonoBehaviour
    {
        [Header("Wander Settings")]
        public float moveSpeed = 40f;
        public float wanderRadius = 150f;
        public float minWaitTime = 2f;
        public float maxWaitTime = 6f;

        private Vector3 startOrigin;
        private Vector3 targetPos;
        public bool isMoving { get; private set; } = false;
        private SpriteRenderer sr;

        private void Awake()
        {
            startOrigin = transform.position;
            sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                sr.spriteSortPoint = SpriteSortPoint.Pivot;
                sr.sortingOrder = 5000 - Mathf.RoundToInt(transform.position.y);
            }
        }

        private void Start()
        {
            StartCoroutine(WanderRoutine());
        }

        private IEnumerator WanderRoutine()
        {
            while (true)
            {
                // Wait at position
                isMoving = false;
                yield return new WaitForSeconds(Random.Range(minWaitTime, maxWaitTime));

                // Pick a new nearby position
                Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
                targetPos = startOrigin + new Vector3(randomCircle.x, randomCircle.y, 0f);
                isMoving = true;

                while (Vector2.Distance(transform.position, targetPos) > 2f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

                    if (sr != null)
                    {
                        if (targetPos.x > transform.position.x + 0.1f)
                            sr.flipX = false;
                        else if (targetPos.x < transform.position.x - 0.1f)
                            sr.flipX = true;

                        // Dynamically sort by pivot Y
                        sr.sortingOrder = 5000 - Mathf.RoundToInt(transform.position.y);
                    }

                    yield return null;
                }
            }
        }

        public void Hop()
        {
            StartCoroutine(HopRoutine());
        }

        private IEnumerator HopRoutine()
        {
            Vector3 basePos = transform.position;
            float height = 15f;
            float dur = 0.25f;
            float t = 0f;

            while (t < dur)
            {
                t += Time.deltaTime;
                float arc = Mathf.Sin((t / dur) * Mathf.PI) * height;
                transform.position = new Vector3(basePos.x, basePos.y + arc, basePos.z);
                yield return null;
            }
            transform.position = basePos;
        }

        private void OnMouseDown()
        {
            Hop();
        }
    }
}
