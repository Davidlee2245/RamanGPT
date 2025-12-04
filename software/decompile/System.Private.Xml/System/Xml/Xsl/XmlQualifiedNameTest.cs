using System;

namespace System.Xml.Xsl
{
	// Token: 0x020003F1 RID: 1009
	internal class XmlQualifiedNameTest : XmlQualifiedName
	{
		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x00141805 File Offset: 0x00140405
		public static XmlQualifiedNameTest Wildcard
		{
			get
			{
				return XmlQualifiedNameTest.s_wc;
			}
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x0014180C File Offset: 0x0014040C
		private XmlQualifiedNameTest(string name, string ns, bool exclude) : base(name, ns)
		{
			this._exclude = exclude;
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x0014181D File Offset: 0x0014041D
		public static XmlQualifiedNameTest New(string name, string ns)
		{
			if (ns == null && name == null)
			{
				return XmlQualifiedNameTest.Wildcard;
			}
			return new XmlQualifiedNameTest((name == null) ? "*" : name, (ns == null) ? "*" : ns, false);
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x0600297F RID: 10623 RVA: 0x00141847 File Offset: 0x00140447
		public bool IsWildcard
		{
			get
			{
				return this == XmlQualifiedNameTest.Wildcard;
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06002980 RID: 10624 RVA: 0x00141851 File Offset: 0x00140451
		public bool IsNameWildcard
		{
			get
			{
				return base.Name == "*";
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x00141860 File Offset: 0x00140460
		public bool IsNamespaceWildcard
		{
			get
			{
				return base.Namespace == "*";
			}
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x0014186F File Offset: 0x0014046F
		private bool IsNameSubsetOf(XmlQualifiedNameTest other)
		{
			return other.IsNameWildcard || base.Name == other.Name;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x0014188C File Offset: 0x0014048C
		private bool IsNamespaceSubsetOf(XmlQualifiedNameTest other)
		{
			return other.IsNamespaceWildcard || (this._exclude == other._exclude && base.Namespace == other.Namespace) || (other._exclude && !this._exclude && base.Namespace != other.Namespace);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x001418E7 File Offset: 0x001404E7
		public bool IsSubsetOf(XmlQualifiedNameTest other)
		{
			return this.IsNameSubsetOf(other) && this.IsNamespaceSubsetOf(other);
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x001418FB File Offset: 0x001404FB
		public bool HasIntersection(XmlQualifiedNameTest other)
		{
			return (this.IsNamespaceSubsetOf(other) || other.IsNamespaceSubsetOf(this)) && (this.IsNameSubsetOf(other) || other.IsNameSubsetOf(this));
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x00141924 File Offset: 0x00140524
		public override string ToString()
		{
			if (this == XmlQualifiedNameTest.Wildcard)
			{
				return "*";
			}
			if (base.Namespace.Length == 0)
			{
				return base.Name;
			}
			if (base.Namespace == "*")
			{
				return "*:" + base.Name;
			}
			if (this._exclude)
			{
				return "{~" + base.Namespace + "}:" + base.Name;
			}
			return "{" + base.Namespace + "}:" + base.Name;
		}

		// Token: 0x040016BC RID: 5820
		private readonly bool _exclude;

		// Token: 0x040016BD RID: 5821
		private static readonly XmlQualifiedNameTest s_wc = XmlQualifiedNameTest.New("*", "*");
	}
}
