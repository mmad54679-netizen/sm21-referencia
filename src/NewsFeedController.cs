using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Serialization;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class NewsFeedController : MonoBehaviour
{
	[Serializable]
	public class InfoData
	{
		public long Date;

		public string Title;

		public string ImageURL;

		public string LinkURL;

		public int BoxType;

		public string Category;

		public InfoData()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public bool ErrorOccured;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CGetNewsFeedDataCallBack_003Eb__1(object sender, ErrorEventArgs args)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<InfoData> _003C_003E9__12_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CGetNewsFeedDataCallBack_003Eb__12_0(InfoData p1, InfoData p2)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public NewsFeedController _003C_003E4__this;

		public DateTime dateTime;

		public GameObject modal;

		public _003C_003Ec__DisplayClass19_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_1
	{
		public string getLinkUrl;

		public string getUrl;

		public _003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass19_1()
		{
			throw null;
		}

		internal void _003CgenerateNewsFeed_003Eb__0()
		{
			throw null;
		}

		internal void _003CgenerateNewsFeed_003Eb__1()
		{
			throw null;
		}

		internal void _003CgenerateNewsFeed_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_2
	{
		public GameObject rowPanel2;

		public _003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass19_2()
		{
			throw null;
		}

		internal void _003CgenerateNewsFeed_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003CgetImage_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string getUrl;

		public Image setImage;

		public Image loaderImage;

		private UnityWebRequest _003Cuwr_003E5__2;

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

		public _003CgetImage_003Ed__21(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
			throw null;
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private DateTime dateTime;

	public GameObject LoadingPanel;

	public GameObject LoadingPanelSpinners;

	public Text LoadingPanelText;

	public Button LoadingPanelRetryButton;

	public GameObject NewsFeedContainer;

	public GameObject NewsFeedViewPort;

	public GameObject newsFeedMessageContent;

	private string infoRowText;

	private string infoRowTextUpdate;

	private string infoRowVideo;

	private string loadMoreButton;

	public void SetUpReferences(GameObject modal)
	{
		throw null;
	}

	public void ToggleLoadingScreen(bool toggle)
	{
		throw null;
	}

	public void GetNewsFeedData()
	{
		throw null;
	}

	public void GetNewsFeedDataCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public void ShowRetryPanel()
	{
		throw null;
	}

	public void HideRetryPanel()
	{
		throw null;
	}

	public void generateNewsFeed(DateTime dateTime, GameObject modal)
	{
		throw null;
	}

	public void OpenPage(string VideoUrl)
	{
		throw null;
	}

	private IEnumerator getImage(Image setImage, Image loaderImage, string getUrl = "http://visualise.com/wp-content/uploads/2015/07/news-thumbnail-youtube-1020x620-c-default.jpg")
	{
		throw null;
	}

	public NewsFeedController()
	{
		throw null;
	}

	private void _003CSetUpReferences_003Eb__9_0()
	{
		throw null;
	}
}
