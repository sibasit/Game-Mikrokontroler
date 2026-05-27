using UnityEngine;
using UnityEngine.Events; // Wajib untuk fitur event

public class InteractiveButton : MonoBehaviour
{
    public Animator buttonAnimator;
    public string animationName = "ButtonDownUp"; // Ganti jika nama animasimu beda

    [Header("Apa yang terjadi saat diklik?")]
    public UnityEvent onButtonClicked; // Biar bisa naruh aksi tanpa ngoding lagi

    public void PressButton()
    {
        // 1. Mainkan Animasi
        if (buttonAnimator != null)
        {
            buttonAnimator.Play(animationName);
        }

        // 2. Jalankan efek lainnya (seperti bunyi atau lampu)
        onButtonClicked.Invoke();
    }
}