using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootBox : MonoBehaviour
{
    public GameObject power_up;

    private void Start()
    {
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameObject.transform.parent.gameObject.GetComponent<SpriteRenderer>().color = new Color32(0x49, 0x2C, 0x0C, 0xFF);
            Instantiate(power_up, new Vector3(transform.parent.position.x, 0.75f, 0) ,Quaternion.identity, transform.parent);
            Destroy(this.gameObject);
        }
    }
}