using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000032 RID: 50
	internal sealed class NodeFunctions : ValueQuery
	{
		// Token: 0x06000142 RID: 322 RVA: 0x000730C2 File Offset: 0x00071CC2
		public NodeFunctions(Function.FunctionType funcType, Query arg)
		{
			this._funcType = funcType;
			this._arg = arg;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000730D8 File Offset: 0x00071CD8
		public override void SetXsltContext(XsltContext context)
		{
			this._xsltContext = (context.Whitespace ? context : null);
			if (this._arg != null)
			{
				this._arg.SetXsltContext(context);
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00073100 File Offset: 0x00071D00
		private XPathNavigator EvaluateArg(XPathNodeIterator context)
		{
			if (this._arg == null)
			{
				return context.Current;
			}
			this._arg.Evaluate(context);
			return this._arg.Advance();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0007312C File Offset: 0x00071D2C
		public override object Evaluate(XPathNodeIterator context)
		{
			switch (this._funcType)
			{
			case Function.FunctionType.FuncLast:
				return (double)context.Count;
			case Function.FunctionType.FuncPosition:
				return (double)context.CurrentPosition;
			case Function.FunctionType.FuncCount:
			{
				this._arg.Evaluate(context);
				int num = 0;
				if (this._xsltContext != null)
				{
					XPathNavigator xpathNavigator;
					while ((xpathNavigator = this._arg.Advance()) != null)
					{
						if (xpathNavigator.NodeType != XPathNodeType.Whitespace || this._xsltContext.PreserveWhitespace(xpathNavigator))
						{
							num++;
						}
					}
				}
				else
				{
					while (this._arg.Advance() != null)
					{
						num++;
					}
				}
				return (double)num;
			}
			case Function.FunctionType.FuncLocalName:
			{
				XPathNavigator xpathNavigator2 = this.EvaluateArg(context);
				if (xpathNavigator2 != null)
				{
					return xpathNavigator2.LocalName;
				}
				break;
			}
			case Function.FunctionType.FuncNameSpaceUri:
			{
				XPathNavigator xpathNavigator2 = this.EvaluateArg(context);
				if (xpathNavigator2 != null)
				{
					return xpathNavigator2.NamespaceURI;
				}
				break;
			}
			case Function.FunctionType.FuncName:
			{
				XPathNavigator xpathNavigator2 = this.EvaluateArg(context);
				if (xpathNavigator2 != null)
				{
					return xpathNavigator2.Name;
				}
				break;
			}
			}
			return string.Empty;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0007321D File Offset: 0x00071E1D
		public override XPathResultType StaticType
		{
			get
			{
				return Function.ReturnTypes[(int)this._funcType];
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0007322C File Offset: 0x00071E2C
		public override XPathNodeIterator Clone()
		{
			return new NodeFunctions(this._funcType, Query.Clone(this._arg))
			{
				_xsltContext = this._xsltContext
			};
		}

		// Token: 0x0400008C RID: 140
		private readonly Query _arg;

		// Token: 0x0400008D RID: 141
		private readonly Function.FunctionType _funcType;

		// Token: 0x0400008E RID: 142
		private XsltContext _xsltContext;
	}
}
