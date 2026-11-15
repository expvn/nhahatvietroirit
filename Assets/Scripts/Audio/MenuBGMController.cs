using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MenuBGMController : MonoBehaviour
{
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Khi Menu hiển thị (Active) -> Bật nhạc
    void OnEnable()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    // Khi Menu bị ẩn/tắt (Disable để vào chơi game) -> Dừng nhạc ngay
    void OnDisable()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}