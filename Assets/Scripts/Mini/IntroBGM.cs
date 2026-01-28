using UnityEngine;

public class IntroBGM : MonoBehaviour
{
    void Start()
    {
        GetComponent<AudioSource>().Play();
    }
}
