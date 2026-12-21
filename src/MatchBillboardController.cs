using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class MatchBillboardController : MonoBehaviour
{
	public class BillboardAdvert
	{
		public Texture advertTexture;

		public bool downloadSuccess;

		public BillboardAdvert(Texture tex, bool success = true)
		{
			throw null;
		}
	}

	private sealed class _003CGetAdImage_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string adImageURL;

		public MatchBillboardController _003C_003E4__this;

		private UnityWebRequest _003CwebRequest_003E5__2;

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

		public _003CGetAdImage_003Ed__51(int _003C_003E1__state)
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

	private sealed class _003CStartBidStackSession_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MatchBillboardController _003C_003E4__this;

		private UnityWebRequest _003CwebRequest_003E5__2;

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

		public _003CStartBidStackSession_003Ed__53(int _003C_003E1__state)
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

	private sealed class _003CEndBidStackSession_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MatchBillboardController _003C_003E4__this;

		private UnityWebRequest _003CwebRequest_003E5__2;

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

		public _003CEndBidStackSession_003Ed__55(int _003C_003E1__state)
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

	private float deltaTime;

	public static MatchBillboardController instance;

	private bool transitioning;

	private float progress;

	private float timeToAnimate;

	private bool scrolling;

	private Vector2 currentOffset;

	private float offsetProgress;

	private float timeToScrollOnce;

	public List<AnimationCurve> scrollingAnimCurves;

	private int randomCurveIndex;

	public int totalAdsToRequest;

	private Material billboardMat;

	private Texture currentAdDisplayed;

	public List<BillboardAdvert> advertQueue;

	private float[] advertTimes;

	private int[] advertViews;

	private bool nextAdRequested;

	private bool defaultImageShown;

	private bool loop;

	private float secondsAdvertShownFor;

	public float timeBetweenAds;

	private int currentAdvertType;

	private int currentAdIndex;

	private int nextAdIndex;

	private string[] adImageURLs;

	private int chanceToShowOurAd;

	private bool initialDelayHappened;

	private System.Random rng;

	private BidStackResonse bidStackResponse;

	private bool matchAdRequestFiredOff;

	private Texture fallbackImage;

	private MeshRenderer hoardings;

	private const string TEXTURE_1_ID = "Texture2D_D6A3D20F";

	private const string TEXTURE_2_ID = "Texture2D_5F565E95";

	private const string TRANSITION_X_ID = "Vector1_AECB0D4A";

	private const string OFFSET_X_ID = "Vector1_BA1D7BE4";

	private Material goalBillboardMaterial;

	public bool Scrolling
	{
		set
		{
			throw null;
		}
	}

	public void SetupBillboards()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	public void RequestAdverts()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void StartTransition()
	{
		throw null;
	}

	private void FinishTransition()
	{
		throw null;
	}

	public void ResetTransition()
	{
		throw null;
	}

	private void GetAdvertsToDisplay()
	{
		throw null;
	}

	private void ShuffleArray(System.Random rng, string[] array)
	{
		throw null;
	}

	private void DisplayNextAd()
	{
		throw null;
	}

	private IEnumerator GetAdImage(string adImageURL)
	{
		throw null;
	}

	private void ShowAdImage()
	{
		throw null;
	}

	private IEnumerator StartBidStackSession()
	{
		throw null;
	}

	private void ProcessBidstackStartResponse(DownloadHandler download)
	{
		throw null;
	}

	private IEnumerator EndBidStackSession()
	{
		throw null;
	}

	private void ProcessBidstackEndResponse(DownloadHandler download)
	{
		throw null;
	}

	private byte[] Decompress(byte[] gzip)
	{
		throw null;
	}

	public void MatchEnded()
	{
		throw null;
	}

	private int Years(DateTime start, DateTime end)
	{
		throw null;
	}

	public MatchBillboardController()
	{
		throw null;
	}
}
