using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D8 RID: 1240
	internal abstract class RtfNavigator : XPathNavigator
	{
		// Token: 0x06003185 RID: 12677
		public abstract void CopyToWriter(XmlWriter writer);

		// Token: 0x06003186 RID: 12678
		public abstract XPathNavigator ToNavigator();

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06003187 RID: 12679 RVA: 0x00070238 File Offset: 0x0006EE38
		public override XPathNodeType NodeType
		{
			get
			{
				return XPathNodeType.Root;
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06003188 RID: 12680 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string LocalName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06003189 RID: 12681 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string NamespaceURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string Name
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string Prefix
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsEmptyElement
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x0600318D RID: 12685 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override XmlNameTable NameTable
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToFirstAttribute()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToNextAttribute()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToNext()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToPrevious()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToFirstChild()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToParent()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003196 RID: 12694 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool MoveToId(string id)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x0007F49A File Offset: 0x0007E09A
		public override bool IsSamePosition(XPathNavigator other)
		{
			throw new NotSupportedException();
		}
	}
}
