using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events; // <- TAMBAHKAN INI

namespace NavKeypad
{
    public class KeypadButton : MonoBehaviour
    {
        [Header("Value")]
        [SerializeField] private string value;

        // ===== TAMBAHAN UNTUK MQTT BRIDGE =====
        [Header("Event saat ditekan")]
        public UnityEvent<string> onButtonPressed; // Event yang mengirim 'value'
        // ======================================

        [Header("Button Animation Settings")]
        [SerializeField] private float bttnspeed = 0.1f;
        [SerializeField] private float moveDist = 0.0025f;
        [SerializeField] private float buttonPressedTime = 0.1f;
        [Header("Component References")]
        [SerializeField] private Keypad keypad;

        public void PressButton()
        {
            if (!moving)
            {
                keypad.AddInput(value);
                StartCoroutine(MoveSmooth());

                // ===== TAMBAHAN: Panggil Event =====
                onButtonPressed?.Invoke(value);
                // ===================================
            }
        }

        private bool moving;

        private IEnumerator MoveSmooth()
        {
            moving = true;
            Vector3 startPos = transform.localPosition;
            Vector3 endPos = transform.localPosition + new Vector3(0, 0, moveDist);

            float elapsedTime = 0;
            while (elapsedTime < bttnspeed)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / bttnspeed);
                transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }
            transform.localPosition = endPos;
            yield return new WaitForSeconds(buttonPressedTime);
            startPos = transform.localPosition;
            endPos = transform.localPosition - new Vector3(0, 0, moveDist);

            elapsedTime = 0;
            while (elapsedTime < bttnspeed)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / bttnspeed);
                transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }
            transform.localPosition = endPos;

            moving = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                PressButton();
            }
        }
    }
}