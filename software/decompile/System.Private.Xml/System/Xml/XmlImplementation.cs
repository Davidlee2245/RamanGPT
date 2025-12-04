using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x0200025F RID: 607
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlImplementation
	{
		// Token: 0x06001A73 RID: 6771 RVA: 0x000ED1A2 File Offset: 0x000EBDA2
		public XmlImplementation() : this(new NameTable())
		{
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x000ED1AF File Offset: 0x000EBDAF
		public XmlImplementation(XmlNameTable nt)
		{
			this._nameTable = nt;
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x000ED1BE File Offset: 0x000EBDBE
		public bool HasFeature(string strFeature, string strVersion)
		{
			return string.Equals("XML", strFeature, StringComparison.OrdinalIgnoreCase) && (strVersion == null || strVersion == "1.0" || strVersion == "2.0");
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x000ED1EE File Offset: 0x000EBDEE
		public virtual XmlDocument CreateDocument()
		{
			return new XmlDocument(this);
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x000ED1F6 File Offset: 0x000EBDF6
		internal XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x04000DB3 RID: 3507
		private readonly XmlNameTable _nameTable;
	}
}
