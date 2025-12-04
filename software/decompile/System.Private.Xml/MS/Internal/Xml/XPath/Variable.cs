using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000048 RID: 72
	internal class Variable : AstNode
	{
		// Token: 0x060001DC RID: 476 RVA: 0x000752AE File Offset: 0x00073EAE
		public Variable(string name, string prefix)
		{
			this._localname = name;
			this._prefix = prefix;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00074967 File Offset: 0x00073567
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Variable;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00071693 File Offset: 0x00070293
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.Any;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001DF RID: 479 RVA: 0x000752C4 File Offset: 0x00073EC4
		public string Localname
		{
			get
			{
				return this._localname;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000752CC File Offset: 0x00073ECC
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x040000D2 RID: 210
		private readonly string _localname;

		// Token: 0x040000D3 RID: 211
		private readonly string _prefix;
	}
}
