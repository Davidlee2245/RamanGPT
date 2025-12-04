using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200050D RID: 1293
	internal class XmlNavNeverFilter : XmlNavigatorFilter
	{
		// Token: 0x060032AB RID: 12971 RVA: 0x00170FFF File Offset: 0x0016FBFF
		public static XmlNavigatorFilter Create()
		{
			return XmlNavNeverFilter.s_singleton;
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x00170FBD File Offset: 0x0016FBBD
		private XmlNavNeverFilter()
		{
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x00171006 File Offset: 0x0016FC06
		public override bool MoveToContent(XPathNavigator navigator)
		{
			return XmlNavNeverFilter.MoveToFirstAttributeContent(navigator);
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x0017100E File Offset: 0x0016FC0E
		public override bool MoveToNextContent(XPathNavigator navigator)
		{
			return XmlNavNeverFilter.MoveToNextAttributeContent(navigator);
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x00170FCD File Offset: 0x0016FBCD
		public override bool MoveToFollowingSibling(XPathNavigator navigator)
		{
			return navigator.MoveToNext();
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x00170FD5 File Offset: 0x0016FBD5
		public override bool MoveToPreviousSibling(XPathNavigator navigator)
		{
			return navigator.MoveToPrevious();
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x00170FDD File Offset: 0x0016FBDD
		public override bool MoveToFollowing(XPathNavigator navigator, XPathNavigator navEnd)
		{
			return navigator.MoveToFollowing(XPathNodeType.All, navEnd);
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsFiltered(XPathNavigator navigator)
		{
			return false;
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x00171016 File Offset: 0x0016FC16
		public static bool MoveToFirstAttributeContent(XPathNavigator navigator)
		{
			return navigator.MoveToFirstAttribute() || navigator.MoveToFirstChild();
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x00171028 File Offset: 0x0016FC28
		public static bool MoveToNextAttributeContent(XPathNavigator navigator)
		{
			if (navigator.NodeType == XPathNodeType.Attribute)
			{
				if (!navigator.MoveToNextAttribute())
				{
					navigator.MoveToParent();
					if (!navigator.MoveToFirstChild())
					{
						navigator.MoveToFirstAttribute();
						while (navigator.MoveToNextAttribute())
						{
						}
						return false;
					}
				}
				return true;
			}
			return navigator.MoveToNext();
		}

		// Token: 0x04001CC3 RID: 7363
		private static readonly XmlNavigatorFilter s_singleton = new XmlNavNeverFilter();
	}
}
