
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform grabTarget;

    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float rotationSpeed = 6f;
    public float stoppingDistance = 0.2f;

    [Header("Sequence Timing")]
    public float idleDuration = 1f;
    public float lookAroundDuration = 4.5f;
    public float reachOutDuration = 2f;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null || grabTarget == null)
        {
            Debug.LogError("Animator or Grab Target is missing!");
            return;
        }

        StartCoroutine(PlayTrailerSequence());
    }

    IEnumerator PlayTrailerSequence()
    {
        // 1. Start with Idle
        animator.SetBool("IsWalking", false);
        animator.ResetTrigger("LookAround");
        animator.ResetTrigger("ReachOut");

        yield return new WaitForSeconds(idleDuration);

        // 2. Look Around
        animator.SetTrigger("LookAround");

        yield return new WaitForSeconds(lookAroundDuration);

        // 3. Walk towards the object
        animator.SetBool("IsWalking", true);

        while (true)
        {
            Vector3 targetPosition = grabTarget.position;
            targetPosition.y = transform.position.y;

            Vector3 direction = targetPosition - transform.position;

            if (direction.magnitude <= stoppingDistance)
                break;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        // 4. Stop walking
        animator.SetBool("IsWalking", false);

        yield return new WaitForSeconds(0.3f);

        // 5. Reach out and grab
        animator.SetTrigger("ReachOut");

        yield return new WaitForSeconds(reachOutDuration);

        Debug.Log("Trailer character sequence completed!");
    }
}
