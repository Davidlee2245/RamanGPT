using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200001D RID: 29
	internal sealed class EmptyQuery : Query
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0007140A File Offset: 0x0007000A
		public override XPathNavigator Advance()
		{
			return null;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0007140D File Offset: 0x0007000D
		public override XPathNodeIterator Clone()
		{
			return this;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0007140D File Offset: 0x0007000D
		public override object Evaluate(XPathNodeIterator context)
		{
			return this;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int CurrentPosition
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0007086E File Offset: 0x0006F46E
		public override QueryProps Properties
		{
			get
			{
				return (QueryProps)23;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void Reset()
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x0007140A File Offset: 0x0007000A
		public override XPathNavigator Current
		{
			get
			{
				return null;
			}
		}
	}
}
