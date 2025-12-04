using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000041 RID: 65
	internal sealed class ReversePositionQuery : ForwardPositionQuery
	{
		// Token: 0x0600019F RID: 415 RVA: 0x00074733 File Offset: 0x00073333
		public ReversePositionQuery(Query input) : base(input)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0007473C File Offset: 0x0007333C
		private ReversePositionQuery(ReversePositionQuery other) : base(other)
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00074745 File Offset: 0x00073345
		public override XPathNodeIterator Clone()
		{
			return new ReversePositionQuery(this);
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0007474D File Offset: 0x0007334D
		public override int CurrentPosition
		{
			get
			{
				return this.outputBuffer.Count - this.count + 1;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00074763 File Offset: 0x00073363
		public override QueryProps Properties
		{
			get
			{
				return base.Properties | QueryProps.Reverse;
			}
		}
	}
}
