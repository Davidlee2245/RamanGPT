using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000043 RID: 67
	internal sealed class SortQuery : Query
	{
		// Token: 0x060001A7 RID: 423 RVA: 0x00074778 File Offset: 0x00073378
		public SortQuery(Query qyInput)
		{
			this._results = new List<SortKey>();
			this._comparer = new XPathSortComparer();
			this._qyInput = qyInput;
			this.count = 0;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000747A4 File Offset: 0x000733A4
		private SortQuery(SortQuery other) : base(other)
		{
			this._results = new List<SortKey>(other._results);
			this._comparer = other._comparer.Clone();
			this._qyInput = Query.Clone(other._qyInput);
			this.count = 0;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000707DC File Offset: 0x0006F3DC
		public override void Reset()
		{
			this.count = 0;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000747F2 File Offset: 0x000733F2
		public override void SetXsltContext(XsltContext xsltContext)
		{
			this._qyInput.SetXsltContext(xsltContext);
			if (this._qyInput.StaticType != XPathResultType.NodeSet && this._qyInput.StaticType != XPathResultType.Any)
			{
				throw XPathException.Create(SR.Xp_NodeSetExpected);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00074828 File Offset: 0x00073428
		private void BuildResultsList()
		{
			int numSorts = this._comparer.NumSorts;
			XPathNavigator xpathNavigator;
			while ((xpathNavigator = this._qyInput.Advance()) != null)
			{
				SortKey sortKey = new SortKey(numSorts, this._results.Count, xpathNavigator.Clone());
				for (int i = 0; i < numSorts; i++)
				{
					sortKey[i] = this._comparer.Expression(i).Evaluate(this._qyInput);
				}
				this._results.Add(sortKey);
			}
			this._results.Sort(this._comparer);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000748B1 File Offset: 0x000734B1
		public override object Evaluate(XPathNodeIterator context)
		{
			this._qyInput.Evaluate(context);
			this._results.Clear();
			this.BuildResultsList();
			this.count = 0;
			return this;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000748DC File Offset: 0x000734DC
		public override XPathNavigator Advance()
		{
			if (this.count < this._results.Count)
			{
				List<SortKey> results = this._results;
				int count = this.count;
				this.count = count + 1;
				return results[count].Node;
			}
			return null;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0007491F File Offset: 0x0007351F
		public override XPathNavigator Current
		{
			get
			{
				if (this.count == 0)
				{
					return null;
				}
				return this._results[this.count - 1].Node;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00074943 File Offset: 0x00073543
		internal void AddSort(Query evalQuery, IComparer comparer)
		{
			this._comparer.AddSort(evalQuery, comparer);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00074952 File Offset: 0x00073552
		public override XPathNodeIterator Clone()
		{
			return new SortQuery(this);
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00070859 File Offset: 0x0006F459
		public override int CurrentPosition
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0007495A File Offset: 0x0007355A
		public override int Count
		{
			get
			{
				return this._results.Count;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00074967 File Offset: 0x00073567
		public override QueryProps Properties
		{
			get
			{
				return (QueryProps)7;
			}
		}

		// Token: 0x040000C5 RID: 197
		private readonly List<SortKey> _results;

		// Token: 0x040000C6 RID: 198
		private readonly XPathSortComparer _comparer;

		// Token: 0x040000C7 RID: 199
		private readonly Query _qyInput;
	}
}
