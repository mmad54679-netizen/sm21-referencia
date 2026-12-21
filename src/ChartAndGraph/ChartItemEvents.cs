using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace ChartAndGraph;

internal class ChartItemEvents : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, InternalItemEvents
{
	[Serializable]
	public class Event : UnityEvent<GameObject>
	{
		public Event()
		{
			throw null;
		}
	}

	public Event OnMouseHover;

	public Event OnMouseLeave;

	public Event OnSelected;

	private bool mMouseOver;

	private bool mMouseDown;

	private IInternalUse mParent;

	private object mUserData;

	IInternalUse InternalItemEvents.Parent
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

	object InternalItemEvents.UserData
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

	private void Start()
	{
		throw null;
	}

	private void OnMouseEnter()
	{
		throw null;
	}

	private void OnMouseExit()
	{
		throw null;
	}

	private void OnMouseDown()
	{
		throw null;
	}

	private void OnMouseUp()
	{
		throw null;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		throw null;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		throw null;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		throw null;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		throw null;
	}

	public ChartItemEvents()
	{
		throw null;
	}
}
