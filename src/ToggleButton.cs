using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class ToggleButton : ToggleSelectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
	[Serializable]
	public class ButtonClickedEvent : UnityEvent<bool>
	{
		public ButtonClickedEvent()
		{
			throw null;
		}
	}

	private sealed class _003COnFinishSubmit_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ToggleButton _003C_003E4__this;

		private float _003CfadeTime_003E5__2;

		private float _003CelapsedTime_003E5__3;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003COnFinishSubmit_003Ed__8(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private ButtonClickedEvent m_OnClick;

	public ButtonClickedEvent onClick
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

	private void Press()
	{
		throw null;
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		throw null;
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		throw null;
	}

	private IEnumerator OnFinishSubmit()
	{
		throw null;
	}

	public ToggleButton()
	{
		throw null;
	}
}
