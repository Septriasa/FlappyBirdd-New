using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeController : MonoBehaviour
{
    public float pipeSpeed; //untuk mengatur kecepatan pipa bergerak ke kiri
    void Start()
    {
        
    }

    //code untuk menggerakkan pipa kekiri sesuai dengan kecepatan yang sudah diatur
    void Update()
    {
        transform.Translate(Vector2.left * pipeSpeed * Time.deltaTime);
    }
}
