using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class createGrid : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GameObject verticlone = gameObject;
        while (verticlone.transform.position.y < 4.5)
        {
            verticlone = Instantiate(verticlone);
            verticlone.transform.position = new Vector3(verticlone.transform.position.x, math.round(100 * (verticlone.transform.position.y + 1f)) / 100);
        }
        GameObject clone = gameObject;
        while (clone.transform.position.x < 8.4)
        {
            clone = Instantiate(clone);
            clone.transform.position = new Vector3(math.round(100*(clone.transform.position.x + 1f))/100, clone.transform.position.y);
            clone.GetComponent<createGrid>().enabled = false;
            verticlone = Instantiate(clone);
            while (verticlone.transform.position.y < 4.5)
            {
                verticlone = Instantiate(verticlone);
                verticlone.transform.position = new Vector3(verticlone.transform.position.x, math.round(100 * (verticlone.transform.position.y + 1f)) / 100);
            }
        }
    }
}
