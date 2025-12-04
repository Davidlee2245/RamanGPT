using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200053C RID: 1340
	internal class QilName : QilLiteral
	{
		// Token: 0x0600352B RID: 13611 RVA: 0x00178C0E File Offset: 0x0017780E
		public QilName(QilNodeType nodeType, string local, string uri, string prefix) : base(nodeType, null)
		{
			this.LocalName = local;
			this.NamespaceUri = uri;
			this.Prefix = prefix;
			base.Value = this;
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x0600352C RID: 13612 RVA: 0x00178C35 File Offset: 0x00177835
		// (set) Token: 0x0600352D RID: 13613 RVA: 0x00178C3D File Offset: 0x0017783D
		public string LocalName
		{
			get
			{
				return this._local;
			}
			[MemberNotNull("_local")]
			set
			{
				this._local = value;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x0600352E RID: 13614 RVA: 0x00178C46 File Offset: 0x00177846
		// (set) Token: 0x0600352F RID: 13615 RVA: 0x00178C4E File Offset: 0x0017784E
		public string NamespaceUri
		{
			get
			{
				return this._uri;
			}
			[MemberNotNull("_uri")]
			set
			{
				this._uri = value;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003530 RID: 13616 RVA: 0x00178C57 File Offset: 0x00177857
		// (set) Token: 0x06003531 RID: 13617 RVA: 0x00178C5F File Offset: 0x0017785F
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
			[MemberNotNull("_prefix")]
			set
			{
				this._prefix = value;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003532 RID: 13618 RVA: 0x00178C68 File Offset: 0x00177868
		public string QualifiedName
		{
			get
			{
				if (this._prefix.Length == 0)
				{
					return this._local;
				}
				return this._prefix + ":" + this._local;
			}
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x00178C94 File Offset: 0x00177894
		public override int GetHashCode()
		{
			return this._local.GetHashCode();
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x00178CA4 File Offset: 0x001778A4
		public override bool Equals(object other)
		{
			QilName qilName = other as QilName;
			return !(qilName == null) && this._local == qilName._local && this._uri == qilName._uri;
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x00178CE9 File Offset: 0x001778E9
		public static bool operator ==(QilName a, QilName b)
		{
			return a == b || (a != null && b != null && a._local == b._local && a._uri == b._uri);
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x00178D1F File Offset: 0x0017791F
		public static bool operator !=(QilName a, QilName b)
		{
			return !(a == b);
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x00178D2C File Offset: 0x0017792C
		public override string ToString()
		{
			if (this._prefix.Length != 0)
			{
				return string.Concat(new string[]
				{
					"{",
					this._uri,
					"}",
					this._prefix,
					":",
					this._local
				});
			}
			if (this._uri.Length == 0)
			{
				return this._local;
			}
			return "{" + this._uri + "}" + this._local;
		}

		// Token: 0x04001D87 RID: 7559
		private string _local;

		// Token: 0x04001D88 RID: 7560
		private string _uri;

		// Token: 0x04001D89 RID: 7561
		private string _prefix;
	}
}
