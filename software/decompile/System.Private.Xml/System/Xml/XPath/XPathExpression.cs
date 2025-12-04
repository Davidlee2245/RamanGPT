using System;
using System.Collections;
using System.Runtime.CompilerServices;
using MS.Internal.Xml.XPath;

namespace System.Xml.XPath
{
	// Token: 0x0200057A RID: 1402
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class XPathExpression
	{
		// Token: 0x060039AC RID: 14764 RVA: 0x000700C8 File Offset: 0x0006ECC8
		internal XPathExpression()
		{
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x060039AD RID: 14765
		public abstract string Expression { get; }

		// Token: 0x060039AE RID: 14766
		public abstract void AddSort(object expr, IComparer comparer);

		// Token: 0x060039AF RID: 14767
		public abstract void AddSort(object expr, XmlSortOrder order, XmlCaseOrder caseOrder, string lang, XmlDataType dataType);

		// Token: 0x060039B0 RID: 14768
		public abstract XPathExpression Clone();

		// Token: 0x060039B1 RID: 14769
		public abstract void SetContext(XmlNamespaceManager nsManager);

		// Token: 0x060039B2 RID: 14770
		[NullableContext(2)]
		public abstract void SetContext(IXmlNamespaceResolver nsResolver);

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x060039B3 RID: 14771
		public abstract XPathResultType ReturnType { get; }

		// Token: 0x060039B4 RID: 14772 RVA: 0x0018F41F File Offset: 0x0018E01F
		public static XPathExpression Compile(string xpath)
		{
			return XPathExpression.Compile(xpath, null);
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x0018F428 File Offset: 0x0018E028
		public static XPathExpression Compile(string xpath, [Nullable(2)] IXmlNamespaceResolver nsResolver)
		{
			bool needContext;
			Query query = new QueryBuilder().Build(xpath, out needContext);
			CompiledXpathExpr compiledXpathExpr = new CompiledXpathExpr(query, xpath, needContext);
			if (nsResolver != null)
			{
				compiledXpathExpr.SetContext(nsResolver);
			}
			return compiledXpathExpr;
		}
	}
}
