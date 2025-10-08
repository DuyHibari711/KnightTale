using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement parameters")]
    [SerializeField] private float speed = 5f;
    private Vector3 initScale;
    private bool movingLeft;

    [Header("Idle Behaviour")]
    [SerializeField] private float idleDuration = 1.5f;
    private float idleTimer;

    [Header("Enemy Animator")]
    [SerializeField] private Animator anim;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolDistanceLeft = 5f;
    [SerializeField] private float patrolDistanceRight = 5f;

    private Vector3 leftEdge;
    private Vector3 rightEdge;

    private bool dead = false;
    private bool isStopped = false; 

    private void Awake()
    {
        initScale = transform.localScale;

        leftEdge = new Vector3(transform.position.x - patrolDistanceLeft, transform.position.y, transform.position.z);
        rightEdge = new Vector3(transform.position.x + patrolDistanceRight, transform.position.y, transform.position.z);
    }

    private void OnDisable()
    {
        if (anim != null)
            anim.SetBool("Running", false);
    }

    public void StopMoving()
    {
        dead = true;
        anim.SetBool("Running", false);
    }

    public void SetMovement(bool active)
    {
        isStopped = !active;
        if (!active)
            anim.SetBool("Running", false);
    }

    private void Update()
    {
        if (dead || isStopped) return;
        if (PauseController.IsGamePaused)
        {
            anim.SetBool("Running", false); // Tắt animation
            return;
        }

        if (movingLeft)
        {
            if (transform.position.x >= leftEdge.x)
                MoveInDirection(-1);
            else
                DirectionChange();
        }
        else
        {
            if (transform.position.x <= rightEdge.x)
                MoveInDirection(1);
            else
                DirectionChange();
        }
    }

    private void DirectionChange()
    {
        anim.SetBool("Running", false);
        idleTimer += Time.deltaTime;

        if (idleTimer > idleDuration)
            movingLeft = !movingLeft;
    }

    private void MoveInDirection(int _direction)
    {
        idleTimer = 0;
        anim.SetBool("Running", true);

        transform.localScale = new Vector3(Mathf.Abs(initScale.x) * _direction, initScale.y, initScale.z);
        transform.position = new Vector3(transform.position.x + Time.deltaTime * _direction * speed, transform.position.y, transform.position.z);
    }
}
