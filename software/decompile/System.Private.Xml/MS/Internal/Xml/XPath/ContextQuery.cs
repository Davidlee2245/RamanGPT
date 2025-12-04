using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000018 RID: 24
	internal class ContextQuery : Query
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00071028 File Offset: 0x0006FC28
		public ContextQuery()
		{
			this.count = 0;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00071037 File Offset: 0x0006FC37
		protected ContextQuery(ContextQuery other) : base(other)
		{
			this.contextNode = other.contextNode;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000707DC File Offset: 0x0006F3DC
		public override void Reset()
		{
			this.count = 0;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0007104C File Offset: 0x0006FC4C
		public override XPathNavigator Current
		{
			get
			{
				return this.contextNode;
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00071054 File Offset: 0x0006FC54
		public override object Evaluate(XPathNodeIterator context)
		{
			this.contextNode = context.Current;
			this.count = 0;
			return this;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0007106A File Offset: 0x0006FC6A
		public override XPathNavigator Advance()
		{
			if (this.count == 0)
			{
				this.count = 1;
				return this.contextNode;
			}
			return null;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00071083 File Offset: 0x0006FC83
		public override XPathNavigator MatchNode(XPathNavigator current)
		{
			return current;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00071086 File Offset: 0x0006FC86
		public override XPathNodeIterator Clone()
		{
			return new ContextQuery(this);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00070859 File Offset: 0x0006F459
		public override int CurrentPosition
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0007086E File Offset: 0x0006F46E
		public override QueryProps Properties
		{
			get
			{
				return (QueryProps)23;
			}
		}

		// Token: 0x04000042 RID: 66
		protected XPathNavigator contextNode;
	}
}
