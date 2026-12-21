using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonClickSound : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public AudioSource AudioSource;

	public AudioClip ClickSound;

	public void OnPointerClick(PointerEventData eventData)
	{
		throw null;
	}

	private void PlayClickSound()
	{
		throw null;
	}

	public ButtonClickSound()
	{
		throw null;
	}
}
