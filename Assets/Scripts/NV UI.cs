using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class NVUI : MonoBehaviour
{
    [SerializeField] private Image battery;
    [SerializeField] private Image icon1, icon2, icon3;
    [SerializeField] private Light flashlight;

    [SerializeField] private Image panel;
    private bool icontriggered=false;
    private bool flashlighttriggered=false;
	private bool nvpaneltriggered = false;
    void Awake()
    {
		icon1.CrossFadeAlpha(icontriggered ? 0.9f : 0.10f, 0, false);
		icon2.CrossFadeAlpha(icontriggered ? 0.9f : 0.10f, 0, false);
		icon3.CrossFadeAlpha(icontriggered ? 0.9f : 0.10f, 0, false);
    }
    void Update()
    {
        if(Keyboard.current.fKey.wasPressedThisFrame)
        {
			if (icontriggered)
			{
                icontriggered = false;
			}
            else if(!icontriggered)
            {
            	icontriggered = true;
            }
			icon2.CrossFadeAlpha(icontriggered ? 0.9f : 0.10f, 0, false);
			icon3.CrossFadeAlpha(icontriggered ? 0.9f : 0.10f, 0, false);

			if (flashlighttriggered)
			{
				flashlighttriggered = false;
			}
			else if (!flashlighttriggered)
			{
				flashlighttriggered = true;
			}
			flashlight.gameObject.SetActive(flashlighttriggered);

			if (nvpaneltriggered)
			{
				nvpaneltriggered = false;
			}
			else if (!nvpaneltriggered)
			{
				nvpaneltriggered = true;
			}
			// panel.gameObject.SetActive(icontriggered);

		}


    }
}
