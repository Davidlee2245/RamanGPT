using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000049 RID: 73
	internal sealed class VariableQuery : ExtensionQuery
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x000752D4 File Offset: 0x00073ED4
		public VariableQuery(string name, string prefix) : base(prefix, name)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000752DE File Offset: 0x00073EDE
		private VariableQuery(VariableQuery other) : base(other)
		{
			this._variable = other._variable;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000752F4 File Offset: 0x00073EF4
		public override void SetXsltContext(XsltContext context)
		{
			if (context == null)
			{
				throw XPathException.Create(SR.Xp_NoContext);
			}
			if (this.xsltContext != context)
			{
				this.xsltContext = context;
				this._variable = this.xsltContext.ResolveVariable(this.prefix, this.name);
				if (this._variable == null)
				{
					throw XPathException.Create(SR.Xp_UndefVar, base.QName);
				}
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00075358 File Offset: 0x00073F58
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			if (this.xsltContext == null)
			{
				throw XPathException.Create(SR.Xp_NoContext);
			}
			return base.ProcessResult(this._variable.Evaluate(this.xsltContext));
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00075394 File Offset: 0x00073F94
		public override XPathResultType StaticType
		{
			get
			{
				if (this._variable != null)
				{
					return base.GetXPathType(this.Evaluate(null));
				}
				XPathResultType xpathResultType = (this._variable != null) ? this._variable.VariableType : XPathResultType.Any;
				if (xpathResultType == XPathResultType.Error)
				{
					xpathResultType = XPathResultType.Any;
				}
				return xpathResultType;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000753D5 File Offset: 0x00073FD5
		public override XPathNodeIterator Clone()
		{
			return new VariableQuery(this);
		}

		// Token: 0x040000D4 RID: 212
		private IXsltContextVariable _variable;
	}
}
