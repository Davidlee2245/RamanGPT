using System;
using System.Collections;
using System.Diagnostics;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200004C RID: 76
	[DebuggerDisplay("Position={CurrentPosition}, Current={debuggerDisplayProxy, nq}")]
	internal class XPathArrayIterator : ResetableIterator
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x0007552A File Offset: 0x0007412A
		public XPathArrayIterator(IList list)
		{
			this.list = list;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00075539 File Offset: 0x00074139
		public XPathArrayIterator(XPathArrayIterator it)
		{
			this.list = it.list;
			this.index = it.index;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00075559 File Offset: 0x00074159
		public XPathArrayIterator(XPathNodeIterator nodeIterator)
		{
			this.list = new ArrayList();
			while (nodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator = nodeIterator.Current;
				this.list.Add(xpathNavigator.Clone());
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0007558D File Offset: 0x0007418D
		public IList AsList
		{
			get
			{
				return this.list;
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00075595 File Offset: 0x00074195
		public override XPathNodeIterator Clone()
		{
			return new XPathArrayIterator(this);
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0007559D File Offset: 0x0007419D
		public override XPathNavigator Current
		{
			get
			{
				if (this.index < 1)
				{
					throw new InvalidOperationException(SR.Format(SR.Sch_EnumNotStarted, string.Empty));
				}
				return (XPathNavigator)this.list[this.index - 1];
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x000755D5 File Offset: 0x000741D5
		public override int CurrentPosition
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x000755DD File Offset: 0x000741DD
		public override int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000755EA File Offset: 0x000741EA
		public override bool MoveNext()
		{
			if (this.index == this.list.Count)
			{
				return false;
			}
			this.index++;
			return true;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00075610 File Offset: 0x00074210
		public override void Reset()
		{
			this.index = 0;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00075619 File Offset: 0x00074219
		public override IEnumerator GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00075626 File Offset: 0x00074226
		private object debuggerDisplayProxy
		{
			get
			{
				if (this.index >= 1)
				{
					return new XPathNavigator.DebuggerDisplayProxy(this.Current);
				}
				return null;
			}
		}

		// Token: 0x040000D6 RID: 214
		protected IList list;

		// Token: 0x040000D7 RID: 215
		protected int index;
	}
}
