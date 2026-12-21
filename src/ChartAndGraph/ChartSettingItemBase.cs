using System;
using UnityEngine;

namespace ChartAndGraph;

public abstract class ChartSettingItemBase : MonoBehaviour, IInternalSettings
{
	private AnyChart mChart;

	protected abstract Action<IInternalUse, bool> Assign { get; }

	private AnyChart SafeChart
	{
		get
		{
			throw null;
		}
	}

	private event EventHandler OnDataUpdate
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

	private event EventHandler OnDataChanged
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

	event EventHandler IInternalSettings.InternalOnDataUpdate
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

	event EventHandler IInternalSettings.InternalOnDataChanged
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

	protected void AddInnerItem(IInternalSettings item)
	{
		throw null;
	}

	private void Item_InternalOnDataUpdate(object sender, EventArgs e)
	{
		throw null;
	}

	private void Item_InternalOnDataChanged(object sender, EventArgs e)
	{
		throw null;
	}

	protected virtual void RaiseOnChanged()
	{
		throw null;
	}

	protected virtual void RaiseOnUpdate()
	{
		throw null;
	}

	private void SafeAssign(bool clear)
	{
		throw null;
	}

	protected virtual void OnEnable()
	{
		throw null;
	}

	protected virtual void OnDisable()
	{
		throw null;
	}

	protected virtual void OnDestory()
	{
		throw null;
	}

	protected virtual void OnValidate()
	{
		throw null;
	}

	protected virtual void Start()
	{
		throw null;
	}

	protected ChartSettingItemBase()
	{
		throw null;
	}
}
