using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectionPanel : Selectable, ISelectHandler, IEventSystemHandler, IDeselectHandler, IPointerEnterHandler
{
	private Text optionText;

	private Text selectionText;

	private HoldButton leftButton;

	private HoldButton rightButton;

	private string[] _selectionOptions;

	private bool _useNumbersOnly;

	private int _minValue;

	private int _maxValue;

	private bool _allowOverflow;

	private StringChangeEvent _onTextChanged;

	private float _changeTimerMin;

	private float _changeTimerMax;

	private float _currentChangeTime;

	private float _changeTimer;

	private bool _isSelected;

	private int _index;

	public bool useNumbersOnly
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

	public int minValue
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

	public int maxValue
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

	public bool allowOverflow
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

	private bool isSelected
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

	public float changeTimerMin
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

	public float changeTimerMax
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

	public StringChangeEvent onTextChanged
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

	public string[] selectionOptions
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

	public int Index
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

	public string GetIndexedValueAsString()
	{
		throw null;
	}

	public int GetIndexedValueAsInteger()
	{
		throw null;
	}

	public bool GetIndexedValueAsBoolean()
	{
		throw null;
	}

	private void IncrementIndex()
	{
		throw null;
	}

	private void DecrementIndex()
	{
		throw null;
	}

	public override void OnSelect(BaseEventData eventData)
	{
		throw null;
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		throw null;
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		throw null;
	}

	public SelectionPanel()
	{
		throw null;
	}
}
