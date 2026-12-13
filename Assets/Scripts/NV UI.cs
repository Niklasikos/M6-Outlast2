using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

public class NVUI : MonoBehaviour
{
    [SerializeField] private Image icon1, icon2, icon3;
    [SerializeField] private Light flashlight;
    [SerializeField] private Volume volume;
    [SerializeField] private Camera playerCamera;

    private bool icontriggered = false;
    private bool flashlighttriggered = false;
    private NightVisionPostProcess nvp;

    void Awake()
    {
        if (volume == null || !volume.profile.TryGet(out nvp))
        {
            Debug.LogError("Night Vision Volume or Post Process missing!");
            enabled = false;
            return;
        }

        icontriggered = false;
        flashlighttriggered = false;

        nvp.intensity.value = 0f;
        volume.enabled = true;

        flashlight.gameObject.SetActive(false);

        icon1.CrossFadeAlpha(0.10f, 0, false);
        icon2.CrossFadeAlpha(0.10f, 0, false);
        icon3.CrossFadeAlpha(0.10f, 0, false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            icontriggered = !icontriggered;

            nvp.intensity.value = icontriggered ? 1f : 0f;

            icon2.CrossFadeAlpha(icontriggered ? 0.9f : 0.10f, 0, false);
            icon3.CrossFadeAlpha(icontriggered ? 0.9f : 0.10f, 0, false);

            flashlighttriggered = !flashlighttriggered;
            flashlight.gameObject.SetActive(flashlighttriggered);
        }
    }
}
