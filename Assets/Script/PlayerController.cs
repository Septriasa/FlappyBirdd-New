using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class playerCntrolter : MonoBehaviour
{
    Rigidbody2D rb;
    public float jumpForce; //variabel untuk menentukan player melompat seberapa tinggi
    public GameObject LoseScreenUI;
    public int score, hiScore;
    public Text scoreUI, hiScoreUI;
    string HISCORE = "HISCORE"; //variabel untuk menyimpan hiscore
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Ambil HiScore yang tersimpan
        hiScore = PlayerPrefs.GetInt(HISCORE, 0);

        // Tampilkan HiScore
        hiScoreUI.text = "HiScore: " + hiScore.ToString();
        // Tampilkan Score awal
        scoreUI.text = "Score: 0";
    }

    // Update is called once per frame
    void Update()
    {
        playerJump();
    }

    // kode untuk membuat player melompat
    void playerJump()
    {
        if (Input.GetMouseButtonDown(0))
        {
            AudioManager.singleton.PlaySound(0); //kode untuk memutar audio jump ketika player melompat
            rb.velocity = Vector2.up * jumpForce; //kode supaya player melompat dgn kecepatan yg sudah ditentukan  oleh var jumpForce
        }
    }

    //function untuk menandai jika player terkna object yg memiliki tag obstacle maka player akan kalah
    void playerLose()
    {
        AudioManager.singleton.PlaySound(1); //kode untuk memutar audio lose ketika player kalah
        //kode untuk mengecek apakah score yang didapat lebih besar dari hiScore yang tersimpan,
        //jika iya maka hiScore akan di update dengan score yang didapat dan disimpan menggunakan PlayerPrefs.SetInt
        if (score > hiScore) 
        {
            hiScore = score;
            PlayerPrefs.SetInt(HISCORE, hiScore);
        }

        hiScoreUI.text = "HiScore: " + hiScore.ToString(); //kode untuk menampilkan hiScore pada UI setiap kali player kalah
        LoseScreenUI.SetActive(true); //kode untuk menampilkan losescreen pada saat player menyentuh object yang memiliki tag obstacle
        Time.timeScale = 0; //kode untuk menghentikan game sehingga semua object akan berhenti bergerak dan player tidak bisa melakukan apapun kecuali menekan tombol restart
    }

    //function untuk merestart game ketika player menekan tombol restart
    public void RestartGame()
    {
        Time.timeScale = 1; //kode untuk mengembalikan waktu ke normal
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //kode untuk memanggil scene yang sedang aktif sehingga game akan di restart
    }

    void addScore() //function untuk menambahkan score ketika player menyentuh object yang memiliki tag score
    {
        AudioManager.singleton.PlaySound(2); //kode untuk memutar audio score ketika player menyentuh object yang memiliki tag score
        score++;
        scoreUI.text = "Score: " + score.ToString(); //kode untuk menampilkan score pada UI setiap kali player menyentuh object yang memiliki tag score
    }

    //kode untuk menandai jika player terkena object yang memiliki tag obstacle 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("obstacle")) 
        {
            playerLose(); 
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("score")) //kode untuk menandai jika player menyentuh object yang memiliki tag score
        {
            addScore();
        }
    }
}