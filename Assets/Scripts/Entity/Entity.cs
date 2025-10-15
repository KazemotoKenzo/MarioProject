using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class Entity : MonoBehaviour
{
    public int max_hp;
    public int hp;
    public float base_speed;

    private void Start()
    {
        hp = max_hp;
    }
}
