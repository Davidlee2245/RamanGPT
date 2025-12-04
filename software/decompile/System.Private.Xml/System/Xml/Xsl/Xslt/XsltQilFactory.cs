using System;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200044E RID: 1102
	internal class XsltQilFactory : XPathQilFactory
	{
		// Token: 0x06002CF3 RID: 11507 RVA: 0x0015A57E File Offset: 0x0015917E
		public XsltQilFactory(QilFactory f, bool debug) : base(f, debug)
		{
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x0015A588 File Offset: 0x00159188
		public QilNode DefaultValueMarker()
		{
			return base.QName("default-value", "urn:schemas-microsoft-com:xslt-debug");
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x0015A59A File Offset: 0x0015919A
		public QilNode InvokeIsSameNodeSort(QilNode n1, QilNode n2)
		{
			return base.XsltInvokeEarlyBound(base.QName("is-same-node-sort"), XsltMethods.IsSameNodeSort, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				n1,
				n2
			});
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x0015A5C5 File Offset: 0x001591C5
		public QilNode InvokeSystemProperty(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("system-property"), XsltMethods.SystemProperty, XmlQueryTypeFactory.Choice(XmlQueryTypeFactory.DoubleX, XmlQueryTypeFactory.StringX), new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x0015A5F6 File Offset: 0x001591F6
		public QilNode InvokeElementAvailable(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("element-available"), XsltMethods.ElementAvailable, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x0015A620 File Offset: 0x00159220
		public QilNode InvokeCheckScriptNamespace(string nsUri)
		{
			return base.XsltInvokeEarlyBound(base.QName("register-script-namespace"), XsltMethods.CheckScriptNamespace, XmlQueryTypeFactory.IntX, new QilNode[]
			{
				base.String(nsUri)
			});
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x0015A658 File Offset: 0x00159258
		public QilNode InvokeFunctionAvailable(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("function-available"), XsltMethods.FunctionAvailable, XmlQueryTypeFactory.BooleanX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x0015A67F File Offset: 0x0015927F
		public QilNode InvokeBaseUri(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("base-uri"), XsltMethods.BaseUri, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x0015A6A6 File Offset: 0x001592A6
		public QilNode InvokeOnCurrentNodeChanged(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("on-current-node-changed"), XsltMethods.OnCurrentNodeChanged, XmlQueryTypeFactory.IntX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x0015A6D0 File Offset: 0x001592D0
		public QilNode InvokeLangToLcid(QilNode n, bool fwdCompat)
		{
			return base.XsltInvokeEarlyBound(base.QName("lang-to-lcid"), XsltMethods.LangToLcid, XmlQueryTypeFactory.IntX, new QilNode[]
			{
				n,
				base.Boolean(fwdCompat)
			});
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x0015A70C File Offset: 0x0015930C
		public QilNode InvokeNumberFormat(QilNode value, QilNode format, QilNode lang, QilNode letterValue, QilNode groupingSeparator, QilNode groupingSize)
		{
			return base.XsltInvokeEarlyBound(base.QName("number-format"), XsltMethods.NumberFormat, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				value,
				format,
				lang,
				letterValue,
				groupingSeparator,
				groupingSize
			});
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x0015A74C File Offset: 0x0015934C
		public QilNode InvokeRegisterDecimalFormat(DecimalFormatDecl format)
		{
			return base.XsltInvokeEarlyBound(base.QName("register-decimal-format"), XsltMethods.RegisterDecimalFormat, XmlQueryTypeFactory.IntX, new QilNode[]
			{
				base.QName(format.Name.Name, format.Name.Namespace),
				base.String(format.InfinitySymbol),
				base.String(format.NanSymbol),
				base.String(new string(format.Characters))
			});
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x0015A7CC File Offset: 0x001593CC
		public QilNode InvokeRegisterDecimalFormatter(QilNode formatPicture, DecimalFormatDecl format)
		{
			return base.XsltInvokeEarlyBound(base.QName("register-decimal-formatter"), XsltMethods.RegisterDecimalFormatter, XmlQueryTypeFactory.DoubleX, new QilNode[]
			{
				formatPicture,
				base.String(format.InfinitySymbol),
				base.String(format.NanSymbol),
				base.String(new string(format.Characters))
			});
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x0015A830 File Offset: 0x00159430
		public QilNode InvokeFormatNumberStatic(QilNode value, QilNode decimalFormatIndex)
		{
			return base.XsltInvokeEarlyBound(base.QName("format-number-static"), XsltMethods.FormatNumberStatic, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				value,
				decimalFormatIndex
			});
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x0015A85B File Offset: 0x0015945B
		public QilNode InvokeFormatNumberDynamic(QilNode value, QilNode formatPicture, QilNode decimalFormatName, QilNode errorMessageName)
		{
			return base.XsltInvokeEarlyBound(base.QName("format-number-dynamic"), XsltMethods.FormatNumberDynamic, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				value,
				formatPicture,
				decimalFormatName,
				errorMessageName
			});
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x0015A88F File Offset: 0x0015948F
		public QilNode InvokeOuterXml(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("outer-xml"), XsltMethods.OuterXml, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x0015A8B6 File Offset: 0x001594B6
		public QilNode InvokeMsFormatDateTime(QilNode datetime, QilNode format, QilNode lang, QilNode isDate)
		{
			return base.XsltInvokeEarlyBound(base.QName("ms:format-date-time"), XsltMethods.MSFormatDateTime, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				datetime,
				format,
				lang,
				isDate
			});
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x0015A8EA File Offset: 0x001594EA
		public QilNode InvokeMsStringCompare(QilNode x, QilNode y, QilNode lang, QilNode options)
		{
			return base.XsltInvokeEarlyBound(base.QName("ms:string-compare"), XsltMethods.MSStringCompare, XmlQueryTypeFactory.DoubleX, new QilNode[]
			{
				x,
				y,
				lang,
				options
			});
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x0015A91E File Offset: 0x0015951E
		public QilNode InvokeMsUtc(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("ms:utc"), XsltMethods.MSUtc, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x0015A945 File Offset: 0x00159545
		public QilNode InvokeMsNumber(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("ms:number"), XsltMethods.MSNumber, XmlQueryTypeFactory.DoubleX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x0015A96C File Offset: 0x0015956C
		public QilNode InvokeMsLocalName(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("ms:local-name"), XsltMethods.MSLocalName, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				n
			});
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x0015A993 File Offset: 0x00159593
		public QilNode InvokeMsNamespaceUri(QilNode n, QilNode currentNode)
		{
			return base.XsltInvokeEarlyBound(base.QName("ms:namespace-uri"), XsltMethods.MSNamespaceUri, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				n,
				currentNode
			});
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x0015A9BE File Offset: 0x001595BE
		public QilNode InvokeEXslObjectType(QilNode n)
		{
			return base.XsltInvokeEarlyBound(base.QName("exsl:object-type"), XsltMethods.EXslObjectType, XmlQueryTypeFactory.StringX, new QilNode[]
			{
				n
			});
		}
	}
}
