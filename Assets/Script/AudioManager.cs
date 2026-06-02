using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class AudioManager : MonoBehaviour
{
    public static AudioManager singleton;
    public AudioClip[] clips;
    AudioSource AudioSource;
    private void Awake() 
    {
        singleton = this; //kode untuk membuat AudioManager menjadi singleton sehingga bisa diakses dari script lain tanpa harus mencari object yang memiliki script AudioManager
        AudioSource = GetComponent<AudioSource>(); //kode untuk mengambil komponen AudioSource yang ada pada object yang memiliki script AudioManager sehingga bisa digunakan untuk memutar audio
    }

    public void PlaySound(int clipindex) //kode untuk memutar audio berdasarkan index yang sudah ditentukan pada array clips
    {
        AudioSource.PlayOneShot(clips[clipindex]);
    }
}
