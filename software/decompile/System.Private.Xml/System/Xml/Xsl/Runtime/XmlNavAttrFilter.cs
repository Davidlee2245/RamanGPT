using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200050C RID: 1292
	internal class XmlNavAttrFilter : XmlNavigatorFilter
	{
		// Token: 0x060032A2 RID: 12962 RVA: 0x00170FB6 File Offset: 0x0016FBB6
		public static XmlNavigatorFilter Create()
		{
			return XmlNavAttrFilter.s_singleton;
		}

		// Token: 0x060032A3 RID: 12963 RVA: 0x00170FBD File Offset: 0x0016FBBD
		private XmlNavAttrFilter()
		{
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x00170FC5 File Offset: 0x0016FBC5
		public override bool MoveToContent(XPathNavigator navigator)
		{
			return navigator.MoveToFirstChild();
		}

		// Token: 0x060032A5 RID: 12965 RVA: 0x00170FCD File Offset: 0x0016FBCD
		public override bool MoveToNextContent(XPathNavigator navigator)
		{
			return navigator.MoveToNext();
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x00170FCD File Offset: 0x0016FBCD
		public override bool MoveToFollowingSibling(XPathNavigator navigator)
		{
			return navigator.MoveToNext();
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x00170FD5 File Offset: 0x0016FBD5
		public override bool MoveToPreviousSibling(XPathNavigator navigator)
		{
			return navigator.MoveToPrevious();
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x00170FDD File Offset: 0x0016FBDD
		public override bool MoveToFollowing(XPathNavigator navigator, XPathNavigator navEnd)
		{
			return navigator.MoveToFollowing(XPathNodeType.All, navEnd);
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x00170FE8 File Offset: 0x0016FBE8
		public override bool IsFiltered(XPathNavigator navigator)
		{
			return navigator.NodeType == XPathNodeType.Attribute;
		}

		// Token: 0x04001CC2 RID: 7362
		private static readonly XmlNavigatorFilter s_singleton = new XmlNavAttrFilter();
	}
}
