using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MatchPreviewScreen : MonoBehaviour
{
	private enum MatchPreviewTeam
	{
		Home,
		Away
	}

	private sealed class _003CDelayActivateButtons_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float time;

		private GameObject _003CmatchPreviewScreen_003E5__2;

		private Button _003CplayMatchBtn_003E5__3;

		private Button _003CskipMatchBtn_003E5__4;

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

		public _003CDelayActivateButtons_003Ed__15(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public Button playMatchBtn;

		public Button skipMatchBtn;

		public MatchPreviewScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass16_0()
		{
			throw null;
		}

		internal void _003CDrawMatchPreview_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawMatchPreview_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass16_1
	{
		public Button playMatchBtn;

		public Button skipMatchBtn;

		public MatchPreviewScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass16_1()
		{
			throw null;
		}

		internal void _003CDrawMatchPreview_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawMatchPreview_003Eb__3()
		{
			throw null;
		}
	}

	public Image compImage;

	private int[] homeLineup;

	private int[] awayLineup;

	private short homeClubId;

	private short awayClubId;

	private byte homeFormationID;

	private byte awayFormationID;

	private FixtureKitHelper fixtureKitHelper;

	private bool ShowAd;

	public Sprite StarOn;

	public Sprite StarOff;

	public Sprite StarHalf;

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private IEnumerator DelayActivateButtons(float time = 3f)
	{
		throw null;
	}

	public void DrawMatchPreview()
	{
		throw null;
	}

	private int SwitchPosXFormationData(int posX)
	{
		throw null;
	}

	private void DrawTeam(int[] lineup, MatchPreviewTeam homeAway)
	{
		throw null;
	}

	private void ShowMatchOrAd(Button playMatchBtn, Button skipMatchBtn)
	{
		throw null;
	}

	public MatchPreviewScreen()
	{
		throw null;
	}
}
