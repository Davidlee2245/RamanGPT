using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000045 RID: 69
	internal sealed class XPathSortComparer : IComparer<SortKey>
	{
		// Token: 0x060001BB RID: 443 RVA: 0x000749C0 File Offset: 0x000735C0
		public XPathSortComparer(int size)
		{
			if (size <= 0)
			{
				size = 3;
			}
			this._expressions = new Query[size];
			this._comparers = new IComparer[size];
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000749E7 File Offset: 0x000735E7
		public XPathSortComparer() : this(3)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000749F0 File Offset: 0x000735F0
		public void AddSort(Query evalQuery, IComparer comparer)
		{
			if (this._numSorts == this._expressions.Length)
			{
				Query[] array = new Query[this._numSorts * 2];
				IComparer[] array2 = new IComparer[this._numSorts * 2];
				for (int i = 0; i < this._numSorts; i++)
				{
					array[i] = this._expressions[i];
					array2[i] = this._comparers[i];
				}
				this._expressions = array;
				this._comparers = array2;
			}
			if (evalQuery.StaticType == XPathResultType.NodeSet || evalQuery.StaticType == XPathResultType.Any)
			{
				evalQuery = new StringFunctions(Function.FunctionType.FuncString, new Query[]
				{
					evalQuery
				});
			}
			this._expressions[this._numSorts] = evalQuery;
			this._comparers[this._numSorts] = comparer;
			this._numSorts++;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00074AAC File Offset: 0x000736AC
		public int NumSorts
		{
			get
			{
				return this._numSorts;
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00074AB4 File Offset: 0x000736B4
		public Query Expression(int i)
		{
			return this._expressions[i];
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00074AC0 File Offset: 0x000736C0
		int IComparer<SortKey>.Compare(SortKey x, SortKey y)
		{
			for (int i = 0; i < x.NumKeys; i++)
			{
				int num = this._comparers[i].Compare(x[i], y[i]);
				if (num != 0)
				{
					return num;
				}
			}
			return x.OriginalPosition - y.OriginalPosition;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00074B10 File Offset: 0x00073710
		internal XPathSortComparer Clone()
		{
			XPathSortComparer xpathSortComparer = new XPathSortComparer(this._numSorts);
			for (int i = 0; i < this._numSorts; i++)
			{
				xpathSortComparer._comparers[i] = this._comparers[i];
				xpathSortComparer._expressions[i] = (Query)this._expressions[i].Clone();
			}
			xpathSortComparer._numSorts = this._numSorts;
			return xpathSortComparer;
		}

		// Token: 0x040000CC RID: 204
		private Query[] _expressions;

		// Token: 0x040000CD RID: 205
		private IComparer[] _comparers;

		// Token: 0x040000CE RID: 206
		private int _numSorts;
	}
}
