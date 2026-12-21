using System;
using System.Collections;
using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;
using UnityEngine.Networking;

public class GraphDataFiller : MonoBehaviour
{
	[Serializable]
	public enum DataType
	{
		VectorArray,
		ArrayForEachElement,
		ObjectArray
	}

	public enum DocumentFormat
	{
		XML,
		JSON
	}

	public enum VectorFormat
	{
		X_Y,
		Y_X,
		X_Y_SIZE,
		Y_X_SIZE,
		SIZE_X_Y,
		SIZE_Y_X,
		X_Y_GAP_SIZE,
		Y_X_GAP_SIZE
	}

	private class VectorFormatData
	{
		public int X;

		public int Y;

		public int Size;

		public int Length;

		public VectorFormatData(int x, int y, int size, int length)
		{
			throw null;
		}
	}

	[Serializable]
	public class CategoryData
	{
		public bool Enabled;

		public string Name;

		public DataType DataType;

		public VectorFormat DataFormat;

		public int Skip;

		public string ParentObjectName;

		public string DataObjectName;

		public string XDataObjectName;

		public string YDataObjectName;

		public string SizeDataObjectName;

		public string XDateFormat;

		public string YDateFormat;

		public CategoryData()
		{
			throw null;
		}
	}

	private delegate void CategoryLoader(CategoryData data);

	private sealed class _003CGetData_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GraphDataFiller _003C_003E4__this;

		public WWWForm postData;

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

		public _003CGetData_003Ed__30(int _003C_003E1__state)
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

	public GraphChartBase GraphObject;

	public GraphChartBase CategoryPrefab;

	public DocumentFormat Format;

	public string RemoteUrl;

	public string ParentObject;

	public bool FillOnStart;

	public CategoryData[] Categories;

	private object[] mCategoryVisualStyle;

	private Dictionary<DataType, CategoryLoader> mLoaders;

	private static Dictionary<VectorFormat, VectorFormatData> mVectorFormats;

	private ChartParser mParser;

	static GraphDataFiller()
	{
		throw null;
	}

	private void EnsureCreateDataTypes()
	{
		throw null;
	}

	private static void CreateVectorFormats()
	{
		throw null;
	}

	private double ParseItem(string item, string format)
	{
		throw null;
	}

	private void LoadArrayForEachElement(CategoryData data)
	{
		throw null;
	}

	private void LoadObjectArray(CategoryData data)
	{
		throw null;
	}

	private void LoadVectorArray(CategoryData data)
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	public void Fill()
	{
		throw null;
	}

	public void Fill(WWWForm postData)
	{
		throw null;
	}

	private void LoadCategoryVisualStyle(GraphChartBase graph)
	{
		throw null;
	}

	private void ApplyData(string text)
	{
		throw null;
	}

	private UnityWebRequest CreateRequest(WWWForm postData)
	{
		throw null;
	}

	private IEnumerator GetData(WWWForm postData)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public GraphDataFiller()
	{
		throw null;
	}
}
