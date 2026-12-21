using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Tutorial : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public bool isFacilities;

		public _003C_003Ec__DisplayClass1_0()
		{
			throw null;
		}

		internal void _003CInitTutorialModal_003Eb__1()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__1_0;

		public static UnityAction _003C_003E9__1_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CInitTutorialModal_003Eb__1_0()
		{
			throw null;
		}

		internal void _003CInitTutorialModal_003Eb__1_2()
		{
			throw null;
		}
	}

	private sealed class _003CDisplayText_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<GameObject> textObjs;

		public bool firstTime;

		public Tutorial _003C_003E4__this;

		private int _003Ci_003E5__2;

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

		public _003CDisplayText_003Ed__2(int _003C_003E1__state)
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

	public void PlayClickSound()
	{
		throw null;
	}

	public void InitTutorialModal(List<string> toolTipLines, bool firstTime = true)
	{
		throw null;
	}

	private IEnumerator DisplayText(List<GameObject> textObjs, bool firstTime)
	{
		throw null;
	}

	public Tutorial()
	{
		throw null;
	}
}
