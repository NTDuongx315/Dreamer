using System;
using System.Collections;
using UnityEngine;

public class Object_Buff : MonoBehaviour
{
    private Player_Stats statsToModify; //chỉ nên được gọi khi player collide(nhặt được) items.

    [Header("Buff details")]
    [SerializeField] private BuffDataSO[] buffs;
    [SerializeField] private string buffName;
    [SerializeField] private float buffDuration;
    
    [Header("Floating Movement")]
    [SerializeField] private float floatingSpeed;
    [SerializeField] private float floatingRange;
    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        float yOffset = Mathf.Sin(Time.time * floatingSpeed) * floatingRange;  //the candle will move up-down just like sin() graph
        transform.position = startPos + new Vector3(0,yOffset);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        statsToModify = collision.GetComponent<Player_Stats>();

        if (statsToModify.CanApplyBuff(buffName))
        {
            statsToModify.ApplyBuff(buffs, buffDuration, buffName);
            Destroy(gameObject);
        }
    }
}
