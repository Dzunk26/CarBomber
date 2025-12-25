using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    [SerializeField] private float speed = 21f;
    [SerializeField] private float distanceLimit = 0f;

    private void Awake()
    {
        this.player = PlayerController.instance.transform;
    }

    private void FixedUpdate()
    {
        Follow();
    }

    private void Follow()
    {
        Vector3 vector3 = this.player.position;

        Vector3 distance = vector3 - transform.position;

        if (distance.magnitude >= this.distanceLimit)
        {
            Vector3 targetPoint = this.player.position - distance.normalized * this.distanceLimit;
            transform.position = Vector3.MoveTowards(transform.position, targetPoint, this.speed * Time.fixedDeltaTime);
        }
    }
}
