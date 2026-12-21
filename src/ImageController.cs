using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ImageController : MonoBehaviour
{
	private sealed class _003CLoadSaveSlotClubImageRoutine_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string imageURL;

		public ImageController _003C_003E4__this;

		public Image imageToChange;

		public short clubID;

		private UnityWebRequest _003Cwww_003E5__2;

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

		public _003CLoadSaveSlotClubImageRoutine_003Ed__20(int _003C_003E1__state)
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

	private sealed class _003CLoadClubBadgeTexture_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public short clubID;

		public Texture2D targetTexture;

		private UnityWebRequest _003Cwww_003E5__2;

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

		public _003CLoadClubBadgeTexture_003Ed__21(int _003C_003E1__state)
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

	private sealed class _003CLoadLeagueBadgeTexture_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ImageType type;

		public int leagueID;

		public Texture2D targetTexture;

		private UnityWebRequest _003Cwww_003E5__2;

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

		public _003CLoadLeagueBadgeTexture_003Ed__22(int _003C_003E1__state)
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

	private sealed class _003CLoadImageRoutine_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ImageType type;

		public int id;

		public string imageName;

		public ImageController _003C_003E4__this;

		public Image imageToChange;

		private string _003CimageUrl_003E5__2;

		private Dictionary<string, Cache> _003CimageCache_003E5__3;

		private UnityWebRequest _003Cwww_003E5__4;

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

		public _003CLoadImageRoutine_003Ed__24(int _003C_003E1__state)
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

	private sealed class _003CGetClubImages_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HashSet<string> imageInfo;

		public ImageController _003C_003E4__this;

		private Dictionary<string, Sprite> _003CspritesToCache_003E5__2;

		private List<Coroutine> _003CimageRequests_003E5__3;

		private int _003Cx_003E5__4;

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

		public _003CGetClubImages_003Ed__33(int _003C_003E1__state)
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

	private sealed class _003CFireOffImageRequest_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Dictionary<string, Cache> clubImageCache;

		public string url;

		public Dictionary<string, Sprite> spritesToCache;

		private UnityWebRequest _003Cwww_003E5__2;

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

		public _003CFireOffImageRequest_003Ed__34(int _003C_003E1__state)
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

	private sealed class _003CLoadSpriteAsync_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string imageName;

		public ImageController _003C_003E4__this;

		public ImageType type;

		public SpriteRenderer spriteRenderer;

		private string _003CimageUrl_003E5__2;

		private Dictionary<string, Cache> _003CimageCache_003E5__3;

		private bool _003CrefreshCache_003E5__4;

		private UnityWebRequest _003Cwww_003E5__5;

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

		public _003CLoadSpriteAsync_003Ed__36(int _003C_003E1__state)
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

	private const string PlayerImageUrl = "https://cdn.soccerwiki.org/images/player/";

	private const string ClubImageUrl = "https://smimgs.com/images/logos/clubs/";

	private const string LeagueImageUrl = "https://smimgs.com/images/logos/leagues/";

	private const string CupImageUrl = "https://smimgs.com/images/logos/cups/";

	private static ImageController instance;

	private Dictionary<string, Cache> cachedPlayerImages;

	private Dictionary<string, Cache> cachedClubImages;

	private Dictionary<string, Cache> cachedCupImages;

	private Dictionary<string, Cache> cachedLeagueImages;

	private Sprite missingPlayerImage;

	private Sprite missingClubImage;

	private string ImageDirectory;

	private string ClubImageDirectory;

	private string PlayerImageDirectory;

	private string CupImageDirectory;

	private string LeagueImageDirectory;

	private string ContiCompImageDirectory;

	public static ImageController GetInstance()
	{
		throw null;
	}

	public void LoadImage(string imageName, Image imageToChange, ImageType type, int id = -1)
	{
		throw null;
	}

	public void LoadSaveSlotClubImage(Image imageToChange, SaveMetadata saveMetaData)
	{
		throw null;
	}

	private IEnumerator LoadSaveSlotClubImageRoutine(string imageURL, short clubID, Image imageToChange)
	{
		throw null;
	}

	public IEnumerator LoadClubBadgeTexture(short clubID, Texture2D targetTexture)
	{
		throw null;
	}

	public IEnumerator LoadLeagueBadgeTexture(int leagueID, Texture2D targetTexture, ImageType type)
	{
		throw null;
	}

	public void LoadImage(int id, Image imageToChange, ImageType type)
	{
		throw null;
	}

	private IEnumerator LoadImageRoutine(string imageName, Image imageToChange, ImageType type, int id = -1)
	{
		throw null;
	}

	private string GetImageFilePath(ImageType type, string imageURL, int id)
	{
		throw null;
	}

	private string GetImageDirectory(ImageType type)
	{
		throw null;
	}

	private string TransformImageURLToChinaS3(string image, ImageType type)
	{
		throw null;
	}

	private Dictionary<string, Cache> GetImageCache(ImageType type)
	{
		throw null;
	}

	private string GetDefaultURL(ImageType type)
	{
		throw null;
	}

	public void LoadDefaultImage(ImageType imageType, Image imageToChange)
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	public static void ChangeGameLogoImage(Transform logo)
	{
		throw null;
	}

	public IEnumerator GetClubImages(HashSet<string> imageInfo)
	{
		throw null;
	}

	private IEnumerator FireOffImageRequest(string url, Dictionary<string, Cache> clubImageCache, Dictionary<string, Sprite> spritesToCache)
	{
		throw null;
	}

	public void LoadSprite(string imageName, SpriteRenderer spriteRenderer, ImageType type)
	{
		throw null;
	}

	private IEnumerator LoadSpriteAsync(string imageName, SpriteRenderer spriteRenderer, ImageType type)
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	public void SetupImageCacheDirectories(int dataPackId)
	{
		throw null;
	}

	public void DeleteImageCacheDirectories()
	{
		throw null;
	}

	private void SetImageTypeDefaults()
	{
		throw null;
	}

	private void InitialiseImageCaches()
	{
		throw null;
	}

	public ImageController()
	{
		throw null;
	}

	static ImageController()
	{
		throw null;
	}
}
