using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class HoldButton : Selectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	private float _upperLimit;

	private float _lowerLimit;

	private float _limitTimercounter;

	private float _limitTimer;

	private UnityEvent _onButtonHeld;

	private bool _isButtonHeld;

	private bool isButtonHeld
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public UnityEvent OnButtonHeld
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public float upperLimit
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public float lowerLimit
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	protected override void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		throw null;
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		throw null;
	}

	public HoldButton()
	{
		throw null;
	}
}
