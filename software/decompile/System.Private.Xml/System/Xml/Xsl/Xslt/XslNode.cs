using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000431 RID: 1073
	internal class XslNode
	{
		// Token: 0x06002BCA RID: 11210 RVA: 0x00151780 File Offset: 0x00150380
		public XslNode(XslNodeType nodeType, QilName name, object arg, XslVersion xslVer)
		{
			this.NodeType = nodeType;
			this.Name = name;
			this.Arg = arg;
			this.XslVersion = xslVer;
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x001517A5 File Offset: 0x001503A5
		public XslNode(XslNodeType nodeType)
		{
			this.NodeType = nodeType;
			this.XslVersion = XslVersion.Version10;
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x001517BB File Offset: 0x001503BB
		public string Select
		{
			get
			{
				return (string)this.Arg;
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x001517C8 File Offset: 0x001503C8
		public bool ForwardsCompatible
		{
			get
			{
				return this.XslVersion == XslVersion.ForwardsCompatible;
			}
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x001517D4 File Offset: 0x001503D4
		public IList<XslNode> Content
		{
			get
			{
				IList<XslNode> content = this._content;
				return content ?? XslNode.s_emptyList;
			}
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x001517F2 File Offset: 0x001503F2
		public void SetContent(List<XslNode> content)
		{
			this._content = content;
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x001517FB File Offset: 0x001503FB
		public void AddContent(XslNode node)
		{
			if (this._content == null)
			{
				this._content = new List<XslNode>();
			}
			this._content.Add(node);
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x0015181C File Offset: 0x0015041C
		public void InsertContent(IEnumerable<XslNode> collection)
		{
			if (this._content == null)
			{
				this._content = new List<XslNode>(collection);
				return;
			}
			this._content.InsertRange(0, collection);
		}

		// Token: 0x040018C9 RID: 6345
		public readonly XslNodeType NodeType;

		// Token: 0x040018CA RID: 6346
		public ISourceLineInfo SourceLine;

		// Token: 0x040018CB RID: 6347
		public NsDecl Namespaces;

		// Token: 0x040018CC RID: 6348
		public readonly QilName Name;

		// Token: 0x040018CD RID: 6349
		public readonly object Arg;

		// Token: 0x040018CE RID: 6350
		public readonly XslVersion XslVersion;

		// Token: 0x040018CF RID: 6351
		public XslFlags Flags;

		// Token: 0x040018D0 RID: 6352
		private List<XslNode> _content;

		// Token: 0x040018D1 RID: 6353
		private static readonly IList<XslNode> s_emptyList = new List<XslNode>().AsReadOnly();
	}
}
