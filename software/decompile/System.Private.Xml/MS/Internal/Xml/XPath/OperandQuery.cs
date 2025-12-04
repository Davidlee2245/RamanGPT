using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000036 RID: 54
	internal sealed class OperandQuery : ValueQuery
	{
		// Token: 0x06000161 RID: 353 RVA: 0x0007361A File Offset: 0x0007221A
		public OperandQuery(object val)
		{
			this.val = val;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00073629 File Offset: 0x00072229
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			return this.val;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00073631 File Offset: 0x00072231
		public override XPathResultType StaticType
		{
			get
			{
				return base.GetXPathType(this.val);
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0007140D File Offset: 0x0007000D
		public override XPathNodeIterator Clone()
		{
			return this;
		}

		// Token: 0x04000096 RID: 150
		internal object val;
	}
}
