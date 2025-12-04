using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000010 RID: 16
	internal abstract class CacheAxisQuery : BaseAxisQuery
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00070797 File Offset: 0x0006F397
		public CacheAxisQuery(Query qyInput, string name, string prefix, XPathNodeType typeTest) : base(qyInput, name, prefix, typeTest)
		{
			this.outputBuffer = new List<XPathNavigator>();
			this.count = 0;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000707B6 File Offset: 0x0006F3B6
		protected CacheAxisQuery(CacheAxisQuery other) : base(other)
		{
			this.outputBuffer = new List<XPathNavigator>(other.outputBuffer);
			this.count = other.count;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000707DC File Offset: 0x0006F3DC
		public override void Reset()
		{
			this.count = 0;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000707E5 File Offset: 0x0006F3E5
		public override object Evaluate(XPathNodeIterator context)
		{
			base.Evaluate(context);
			this.outputBuffer.Clear();
			return this;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000707FC File Offset: 0x0006F3FC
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0007083A File Offset: 0x0006F43A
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00070859 File Offset: 0x0006F459
		public override int CurrentPosition
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00070861 File Offset: 0x0006F461
		public override int Count
		{
			get
			{
				return this.outputBuffer.Count;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0007086E File Offset: 0x0006F46E
		public override QueryProps Properties
		{
			get
			{
				return (QueryProps)23;
			}
		}

		// Token: 0x04000032 RID: 50
		protected List<XPathNavigator> outputBuffer;
	}
}
