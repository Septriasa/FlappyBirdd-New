using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//pipespawner posisi untuk spam pipa secara terus-menurus

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float spawnTime; //variabel untuk mengatur waktu spawn pipa
    public float yPosMin, yPosMax; //variabel untuk mengatur pipa nya berubah-ubah posisinya secara random

    //memanggil function spawnpipecoroutine
    void Start()
    {
        StartCoroutine(SpawnPipeCoroutine());
    }

    IEnumerator SpawnPipeCoroutine() //untuk mengatur jarak waktu spawn pipa sesuai dengan yang sudah diatur pada variabel spawnTime
    {
        yield return new WaitForSeconds(spawnTime);

        Instantiate(
            pipe,
            transform.position + Vector3.up * Random.Range(yPosMin, yPosMax),
            Quaternion.identity
        ); //untuk membuat pipa muncul dengan posisi yang sudah diatur pada variabel yPosMin dan yPosMax secara random

        StartCoroutine(SpawnPipeCoroutine());
    }
}