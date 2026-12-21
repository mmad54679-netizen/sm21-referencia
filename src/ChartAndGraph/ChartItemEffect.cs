using System;
using UnityEngine;

namespace ChartAndGraph;

public abstract class ChartItemEffect : MonoBehaviour
{
	private int _003CItemIndex_003Ek__BackingField;

	private int _003CItemType_003Ek__BackingField;

	private object _003CItemData_003Ek__BackingField;

	private CharItemEffectController mController;

	internal int ItemIndex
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

	internal int ItemType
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

	internal object ItemData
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

	protected CharItemEffectController Controller
	{
		get
		{
			throw null;
		}
	}

	internal abstract Vector3 ScaleMultiplier { get; }

	internal abstract Quaternion Rotation { get; }

	internal abstract Vector3 Translation { get; }

	public event Action<ChartItemEffect> Deactivate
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

	protected void RaiseDeactivated()
	{
		throw null;
	}

	private void Register()
	{
		throw null;
	}

	private void Unregister()
	{
		throw null;
	}

	protected virtual void OnDisable()
	{
		throw null;
	}

	protected virtual void OnEnable()
	{
		throw null;
	}

	protected virtual void Start()
	{
		throw null;
	}

	protected virtual void Destroy()
	{
		throw null;
	}

	public abstract void TriggerIn(bool deactivateOnEnd);

	public abstract void TriggerOut(bool deactivateOnEnd);

	protected ChartItemEffect()
	{
		throw null;
	}
}
