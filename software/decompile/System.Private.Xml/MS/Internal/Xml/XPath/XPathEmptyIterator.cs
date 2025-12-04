using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000050 RID: 80
	internal sealed class XPathEmptyIterator : ResetableIterator
	{
		// Token: 0x0600020F RID: 527 RVA: 0x00072396 File Offset: 0x00070F96
		private XPathEmptyIterator()
		{
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0007140D File Offset: 0x0007000D
		public override XPathNodeIterator Clone()
		{
			return this;
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0007140A File Offset: 0x0007000A
		public override XPathNavigator Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int CurrentPosition
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveNext()
		{
			return false;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void Reset()
		{
		}

		// Token: 0x040000E0 RID: 224
		public static XPathEmptyIterator Instance = new XPathEmptyIterator();
	}
}
