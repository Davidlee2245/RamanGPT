using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200050B RID: 1291
	internal class XmlNavTypeFilter : XmlNavigatorFilter
	{
		// Token: 0x06003298 RID: 12952 RVA: 0x00170EFC File Offset: 0x0016FAFC
		private static XmlNavigatorFilter[] CreateTypeFilters()
		{
			return new XmlNavigatorFilter[]
			{
				null,
				new XmlNavTypeFilter(XPathNodeType.Element),
				null,
				null,
				new XmlNavTypeFilter(XPathNodeType.Text),
				null,
				null,
				new XmlNavTypeFilter(XPathNodeType.ProcessingInstruction),
				new XmlNavTypeFilter(XPathNodeType.Comment)
			};
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x00170F36 File Offset: 0x0016FB36
		public static XmlNavigatorFilter Create(XPathNodeType nodeType)
		{
			return XmlNavTypeFilter.s_typeFilters[(int)nodeType];
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x00170F3F File Offset: 0x0016FB3F
		private XmlNavTypeFilter(XPathNodeType nodeType)
		{
			this._nodeType = nodeType;
			this._mask = XPathNavigator.GetContentKindMask(nodeType);
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x00170F5A File Offset: 0x0016FB5A
		public override bool MoveToContent(XPathNavigator navigator)
		{
			return navigator.MoveToChild(this._nodeType);
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x00170F68 File Offset: 0x0016FB68
		public override bool MoveToNextContent(XPathNavigator navigator)
		{
			return navigator.MoveToNext(this._nodeType);
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x00170F68 File Offset: 0x0016FB68
		public override bool MoveToFollowingSibling(XPathNavigator navigator)
		{
			return navigator.MoveToNext(this._nodeType);
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x00170F76 File Offset: 0x0016FB76
		public override bool MoveToPreviousSibling(XPathNavigator navigator)
		{
			return navigator.MoveToPrevious(this._nodeType);
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x00170F84 File Offset: 0x0016FB84
		public override bool MoveToFollowing(XPathNavigator navigator, XPathNavigator navEnd)
		{
			return navigator.MoveToFollowing(this._nodeType, navEnd);
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x00170F93 File Offset: 0x0016FB93
		public override bool IsFiltered(XPathNavigator navigator)
		{
			return (1 << (int)navigator.NodeType & this._mask) == 0;
		}

		// Token: 0x04001CBF RID: 7359
		private static readonly XmlNavigatorFilter[] s_typeFilters = XmlNavTypeFilter.CreateTypeFilters();

		// Token: 0x04001CC0 RID: 7360
		private readonly XPathNodeType _nodeType;

		// Token: 0x04001CC1 RID: 7361
		private readonly int _mask;
	}
}
