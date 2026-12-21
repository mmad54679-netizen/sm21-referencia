using UnityEngine;
using UnityEngine.EventSystems;

public class ResizeZone : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private Window _mainWindow;

	private Direction _borderDirection;

	private Vector2 _mousepos;

	private Direction _direction;

	private Vector2 _targetsize;

	protected virtual void Awake()
	{
		throw null;
	}

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		throw null;
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		throw null;
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		throw null;
	}

	public ResizeZone()
	{
		throw null;
	}
}
