using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000509 RID: 1289
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class XmlNavigatorFilter
	{
		// Token: 0x06003289 RID: 12937
		public abstract bool MoveToContent(XPathNavigator navigator);

		// Token: 0x0600328A RID: 12938
		public abstract bool MoveToNextContent(XPathNavigator navigator);

		// Token: 0x0600328B RID: 12939
		public abstract bool MoveToFollowingSibling(XPathNavigator navigator);

		// Token: 0x0600328C RID: 12940
		public abstract bool MoveToPreviousSibling(XPathNavigator navigator);

		// Token: 0x0600328D RID: 12941
		public abstract bool MoveToFollowing(XPathNavigator navigator, XPathNavigator navigatorEnd);

		// Token: 0x0600328E RID: 12942
		public abstract bool IsFiltered(XPathNavigator navigator);
	}
}
