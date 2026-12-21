using UnityEngine;
using UnityEngine.EventSystems;

public class WindowHeader : UIBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private Window _mainWindow;

	private Vector3 _mousepos;

	protected override void Awake()
	{
		throw null;
	}

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		throw null;
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		throw null;
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		throw null;
	}

	public WindowHeader()
	{
		throw null;
	}
}
