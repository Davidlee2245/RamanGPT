using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200046D RID: 1133
	internal class EndEvent : Event
	{
		// Token: 0x06002E4F RID: 11855 RVA: 0x0015F4BE File Offset: 0x0015E0BE
		internal EndEvent(XPathNodeType nodeType)
		{
			this._nodeType = nodeType;
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x0015F4CD File Offset: 0x0015E0CD
		public override bool Output(Processor processor, ActionFrame frame)
		{
			return processor.EndEvent(this._nodeType);
		}

		// Token: 0x040019CA RID: 6602
		private readonly XPathNodeType _nodeType;
	}
}
