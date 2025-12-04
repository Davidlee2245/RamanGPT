using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200001F RID: 31
	internal sealed class FunctionQuery : ExtensionQuery
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00071696 File Offset: 0x00070296
		public FunctionQuery(string prefix, string name, List<Query> args) : base(prefix, name)
		{
			this._args = args;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000716A8 File Offset: 0x000702A8
		private FunctionQuery(FunctionQuery other) : base(other)
		{
			this._function = other._function;
			Query[] array = new Query[other._args.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Query.Clone(other._args[i]);
			}
			this._args = array;
			this._args = array;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0007170C File Offset: 0x0007030C
		public override void SetXsltContext(XsltContext context)
		{
			if (context == null)
			{
				throw XPathException.Create(SR.Xp_NoContext);
			}
			if (this.xsltContext != context)
			{
				this.xsltContext = context;
				foreach (Query query in this._args)
				{
					query.SetXsltContext(context);
				}
				XPathResultType[] array = new XPathResultType[this._args.Count];
				for (int i = 0; i < this._args.Count; i++)
				{
					array[i] = this._args[i].StaticType;
				}
				this._function = this.xsltContext.ResolveFunction(this.prefix, this.name, array);
				if (this._function == null)
				{
					throw XPathException.Create(SR.Xp_UndefFunc, base.QName);
				}
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000717EC File Offset: 0x000703EC
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			if (this.xsltContext == null)
			{
				throw XPathException.Create(SR.Xp_NoContext);
			}
			object[] array = new object[this._args.Count];
			for (int i = 0; i < this._args.Count; i++)
			{
				array[i] = this._args[i].Evaluate(nodeIterator);
				if (array[i] is XPathNodeIterator)
				{
					array[i] = new XPathSelectionIterator(nodeIterator.Current, this._args[i]);
				}
			}
			object result;
			try
			{
				object obj = base.ProcessResult(this._function.Invoke(this.xsltContext, array, nodeIterator.Current));
				result = obj;
			}
			catch (Exception innerException)
			{
				throw XPathException.Create(SR.Xp_FunctionFailed, base.QName, innerException);
			}
			return result;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000718B8 File Offset: 0x000704B8
		public override XPathNavigator MatchNode(XPathNavigator navigator)
		{
			if (this.name != "key" && this.prefix.Length != 0)
			{
				throw XPathException.Create(SR.Xp_InvalidPattern);
			}
			this.Evaluate(new XPathSingletonIterator(navigator, true));
			XPathNavigator xpathNavigator;
			while ((xpathNavigator = this.Advance()) != null)
			{
				if (xpathNavigator.IsSamePosition(navigator))
				{
					return xpathNavigator;
				}
			}
			return xpathNavigator;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00071918 File Offset: 0x00070518
		public override XPathResultType StaticType
		{
			get
			{
				XPathResultType xpathResultType = (this._function != null) ? this._function.ReturnType : XPathResultType.Any;
				if (xpathResultType == XPathResultType.Error)
				{
					xpathResultType = XPathResultType.Any;
				}
				return xpathResultType;
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00071943 File Offset: 0x00070543
		public override XPathNodeIterator Clone()
		{
			return new FunctionQuery(this);
		}

		// Token: 0x0400004B RID: 75
		private readonly IList<Query> _args;

		// Token: 0x0400004C RID: 76
		private IXsltContextFunction _function;
	}
}
