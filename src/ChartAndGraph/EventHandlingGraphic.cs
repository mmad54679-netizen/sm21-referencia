using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

public abstract class EventHandlingGraphic : MaskableGraphic
{
	public delegate void GraphicEvent(int index, int type, object data, Vector2 position);

	private ChartItemEffect mHoverPrefab;

	private ChartItemEffect mCurrentHover;

	private List<ChartItemEffect> mHoverObjectes;

	private List<ChartItemEffect> mHoverFreeObjects;

	protected Rect? ViewRect;

	protected Rect? mUvRect;

	private bool mForceMouseMove;

	private bool mIsMouseIn;

	private Transform mHoverTransform;

	private int mPickedIndex;

	private int mPickedType;

	private object mPickedData;

	private Vector2 mLastMousePosition;

	private GraphicRaycaster mCaster;

	private int _003CrefrenceIndex_003Ek__BackingField;

	private SensitivityControl mControl;

	protected int refrenceIndex
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public float Sensitivity
	{
		get
		{
			throw null;
		}
	}

	protected abstract Vector2 Min { get; }

	protected abstract Vector2 Max { get; }

	protected abstract float MouseInThreshold { get; }

	public event GraphicEvent Hover
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public event GraphicEvent Click
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public event Action Leave
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public void SetRefrenceIndex(int index)
	{
		throw null;
	}

	public void ClearEvents()
	{
		throw null;
	}

	public void SetViewRect(Rect r, Rect uvRect)
	{
		throw null;
	}

	public void HoverTransform(Transform t)
	{
		throw null;
	}

	public void SetHoverPrefab(ChartItemEffect prefab)
	{
		throw null;
	}

	public void RefreshInputs()
	{
		throw null;
	}

	protected virtual void Update()
	{
		throw null;
	}

	protected abstract void SetUpHoverObject(ChartItemEffect hover, int index, int type, object selectionData);

	protected abstract void Pick(Vector3 mouse, out int pickedIndex, out int pickedType, out object SelectionData);

	protected void SetUpAllHoverObjects()
	{
		throw null;
	}

	protected void SetupHoverObjectToRect(ChartItemEffect hover, int index, int type, Rect rect)
	{
		throw null;
	}

	private void TriggerOut(ChartItemEffect hover)
	{
		throw null;
	}

	private void TriggerIn(ChartItemEffect hover)
	{
		throw null;
	}

	public ChartItemEffect LockHoverObject(int index, int type, object selectionData)
	{
		throw null;
	}

	private void Effect_Deactivate(ChartItemEffect obj)
	{
		throw null;
	}

	private void SetUpHoverObject(ChartItemEffect hover)
	{
		throw null;
	}

	private void DoMouse(Vector3 mouse, bool leave, bool force)
	{
		throw null;
	}

	public void HandleMouseMove(bool force)
	{
		throw null;
	}

	private void HandleMouseDown()
	{
		throw null;
	}

	protected EventHandlingGraphic()
	{
		throw null;
	}
}
