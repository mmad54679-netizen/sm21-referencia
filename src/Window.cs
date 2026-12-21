using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class Window : UIBehaviour, IPointerDownHandler, IEventSystemHandler
{
	private bool _dragable;

	private bool _resizable;

	private float _borderSize;

	private float _cornerRisizeArea;

	private Vector2 _minSize;

	private Vector2 _maxSize;

	private Button _closeButton;

	private WindowHeader _header;

	private UnityEvent _onWindowOpened;

	private UnityEvent _onWindowClosed;

	private UnityEvent _onWindowFocused;

	private UnityEvent _onWindowUnfocused;

	private UnityEvent _onWindowDragged;

	private UnityEvent _onWindowResized;

	protected static Window _currentFocusedWindow;

	public static Window currentFocusedWindow
	{
		get
		{
			throw null;
		}
		protected set
		{
			throw null;
		}
	}

	public bool isWindowFocused
	{
		get
		{
			throw null;
		}
	}

	public Vector2 minSize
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

	public Vector2 maxSize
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

	public UnityEvent onWindowClosed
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

	public UnityEvent onWindowOpened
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

	public bool dragable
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

	public bool resizable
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

	public UnityEvent onWindowFocused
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

	public UnityEvent onWindowUnfocused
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

	public UnityEvent onWindowDragged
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

	public UnityEvent onWindowResized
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

	public float borderSize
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

	public float cornerRisizeArea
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

	protected override void Awake()
	{
		throw null;
	}

	protected virtual void Update()
	{
		throw null;
	}

	protected override void OnEnable()
	{
		throw null;
	}

	protected override void OnDisable()
	{
		throw null;
	}

	public virtual void OpenWindow()
	{
		throw null;
	}

	public virtual void OpenWindow(bool focusOnOpen)
	{
		throw null;
	}

	public virtual void CloseWindow()
	{
		throw null;
	}

	public virtual void MoveWindow(Vector2 pos)
	{
		throw null;
	}

	public virtual void MoveWindow(Vector3 pos)
	{
		throw null;
	}

	public virtual void ResizeWindow(Vector2 size, Direction sizedirection)
	{
		throw null;
	}

	public virtual void SetFocus()
	{
		throw null;
	}

	public virtual void UnFocus()
	{
		throw null;
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
		throw null;
	}

	public Window()
	{
		throw null;
	}

	private void _003CAwake_003Eb__56_0()
	{
		throw null;
	}
}
