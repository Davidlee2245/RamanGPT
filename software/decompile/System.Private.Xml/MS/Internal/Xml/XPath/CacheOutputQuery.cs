using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000012 RID: 18
	internal abstract class CacheOutputQuery : Query
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00070AAC File Offset: 0x0006F6AC
		public CacheOutputQuery(Query input)
		{
			this.input = input;
			this.outputBuffer = new List<XPathNavigator>();
			this.count = 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00070ACD File Offset: 0x0006F6CD
		protected CacheOutputQuery(CacheOutputQuery other) : base(other)
		{
			this.input = Query.Clone(other.input);
			this.outputBuffer = new List<XPathNavigator>(other.outputBuffer);
			this.count = other.count;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000707DC File Offset: 0x0006F3DC
		public override void Reset()
		{
			this.count = 0;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00070B04 File Offset: 0x0006F704
		public override void SetXsltContext(XsltContext context)
		{
			this.input.SetXsltContext(context);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00070B12 File Offset: 0x0006F712
		public override object Evaluate(XPathNodeIterator context)
		{
			this.outputBuffer.Clear();
			this.count = 0;
			return this.input.Evaluate(context);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00070B34 File Offset: 0x0006F734
		public override XPathNavigator Advance()
		{
			if (this.count < this.outputBuffer.Count)
			{
				List<XPathNavigator> list = this.outputBuffer;
				int count = this.count;
				this.count = count + 1;
				return list[count];
			}
			return null;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00070B72 File Offset: 0x0006F772
		public override XPathNavigator Current
		{
			get
			{
				if (this.count == 0)
				{
					return null;
				}
				return this.outputBuffer[this.count - 1];
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00070859 File Offset: 0x0006F459
		public override int CurrentPosition
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00070B91 File Offset: 0x0006F791
		public override int Count
		{
			get
			{
				return this.outputBuffer.Count;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0007086E File Offset: 0x0006F46E
		public override QueryProps Properties
		{
			get
			{
				return (QueryProps)23;
			}
		}

		// Token: 0x04000037 RID: 55
		internal Query input;

		// Token: 0x04000038 RID: 56
		protected List<XPathNavigator> outputBuffer;
	}
}
