using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200043F RID: 1087
	internal static class AstFactory
	{
		// Token: 0x06002BE6 RID: 11238 RVA: 0x00151BA8 File Offset: 0x001507A8
		public static XslNode XslNode(XslNodeType nodeType, QilName name, string arg, XslVersion xslVer)
		{
			return new XslNode(nodeType, name, arg, xslVer);
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x00151BB3 File Offset: 0x001507B3
		public static XslNode ApplyImports(QilName mode, Stylesheet sheet, XslVersion xslVer)
		{
			return new XslNode(XslNodeType.ApplyImports, mode, sheet, xslVer);
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x00151BBE File Offset: 0x001507BE
		public static XslNodeEx ApplyTemplates(QilName mode, string select, XsltInput.ContextInfo ctxInfo, XslVersion xslVer)
		{
			return new XslNodeEx(XslNodeType.ApplyTemplates, mode, select, ctxInfo, xslVer);
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x00151BCA File Offset: 0x001507CA
		public static XslNodeEx ApplyTemplates(QilName mode)
		{
			return new XslNodeEx(XslNodeType.ApplyTemplates, mode, null, XslVersion.Version10);
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x00151BD5 File Offset: 0x001507D5
		public static NodeCtor Attribute(string nameAvt, string nsAvt, XslVersion xslVer)
		{
			return new NodeCtor(XslNodeType.Attribute, nameAvt, nsAvt, xslVer);
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x00151BE0 File Offset: 0x001507E0
		public static AttributeSet AttributeSet(QilName name)
		{
			return new AttributeSet(name, XslVersion.Version10);
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x00151BE9 File Offset: 0x001507E9
		public static XslNodeEx CallTemplate(QilName name, XsltInput.ContextInfo ctxInfo)
		{
			return new XslNodeEx(XslNodeType.CallTemplate, name, null, ctxInfo, XslVersion.Version10);
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x00151BF5 File Offset: 0x001507F5
		public static XslNode Choose()
		{
			return new XslNode(XslNodeType.Choose);
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x00151BFD File Offset: 0x001507FD
		public static XslNode Comment()
		{
			return new XslNode(XslNodeType.Comment);
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x00151C05 File Offset: 0x00150805
		public static XslNode Copy()
		{
			return new XslNode(XslNodeType.Copy);
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x00151C0D File Offset: 0x0015080D
		public static XslNode CopyOf(string select, XslVersion xslVer)
		{
			return new XslNode(XslNodeType.CopyOf, null, select, xslVer);
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x00151C19 File Offset: 0x00150819
		public static NodeCtor Element(string nameAvt, string nsAvt, XslVersion xslVer)
		{
			return new NodeCtor(XslNodeType.Element, nameAvt, nsAvt, xslVer);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x00151C25 File Offset: 0x00150825
		public static XslNode Error(string message)
		{
			return new XslNode(XslNodeType.Error, null, message, XslVersion.Version10);
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x00151C31 File Offset: 0x00150831
		public static XslNodeEx ForEach(string select, XsltInput.ContextInfo ctxInfo, XslVersion xslVer)
		{
			return new XslNodeEx(XslNodeType.ForEach, null, select, ctxInfo, xslVer);
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x00151C3E File Offset: 0x0015083E
		public static XslNode If(string test, XslVersion xslVer)
		{
			return new XslNode(XslNodeType.If, null, test, xslVer);
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x00151C4A File Offset: 0x0015084A
		public static Key Key(QilName name, string match, string use, XslVersion xslVer)
		{
			return new Key(name, match, use, xslVer);
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x00151C55 File Offset: 0x00150855
		public static XslNode List()
		{
			return new XslNode(XslNodeType.List);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x00151C5E File Offset: 0x0015085E
		public static XslNode LiteralAttribute(QilName name, string value, XslVersion xslVer)
		{
			return new XslNode(XslNodeType.LiteralAttribute, name, value, xslVer);
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x00151C6A File Offset: 0x0015086A
		public static XslNode LiteralElement(QilName name)
		{
			return new XslNode(XslNodeType.LiteralElement, name, null, XslVersion.Version10);
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x00151C76 File Offset: 0x00150876
		public static XslNode Message(bool term)
		{
			return new XslNode(XslNodeType.Message, null, term, XslVersion.Version10);
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x00151C87 File Offset: 0x00150887
		public static XslNode Nop()
		{
			return new XslNode(XslNodeType.Nop);
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x00151C90 File Offset: 0x00150890
		public static Number Number(NumberLevel level, string count, string from, string value, string format, string lang, string letterValue, string groupingSeparator, string groupingSize, XslVersion xslVer)
		{
			return new Number(level, count, from, value, format, lang, letterValue, groupingSeparator, groupingSize, xslVer);
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x00151CB2 File Offset: 0x001508B2
		public static XslNode Otherwise()
		{
			return new XslNode(XslNodeType.Otherwise);
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x00151CBB File Offset: 0x001508BB
		public static XslNode PI(string name, XslVersion xslVer)
		{
			return new XslNode(XslNodeType.PI, null, name, xslVer);
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x00151CC7 File Offset: 0x001508C7
		public static Sort Sort(string select, string lang, string dataType, string order, string caseOrder, XslVersion xslVer)
		{
			return new Sort(select, lang, dataType, order, caseOrder, xslVer);
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x00151CD6 File Offset: 0x001508D6
		public static Template Template(QilName name, string match, QilName mode, double priority, XslVersion xslVer)
		{
			return new Template(name, match, mode, priority, xslVer);
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x00151CE3 File Offset: 0x001508E3
		public static XslNode Text(string data)
		{
			return new Text(data, SerializationHints.None, XslVersion.Version10);
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x00151CED File Offset: 0x001508ED
		public static XslNode Text(string data, SerializationHints hints)
		{
			return new Text(data, hints, XslVersion.Version10);
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x00151CF7 File Offset: 0x001508F7
		public static XslNode UseAttributeSet(QilName name)
		{
			return new XslNode(XslNodeType.UseAttributeSet, name, null, XslVersion.Version10);
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x00151D03 File Offset: 0x00150903
		public static VarPar VarPar(XslNodeType nt, QilName name, string select, XslVersion xslVer)
		{
			return new VarPar(nt, name, select, xslVer);
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x00151D0E File Offset: 0x0015090E
		public static VarPar WithParam(QilName name)
		{
			return AstFactory.VarPar(XslNodeType.WithParam, name, null, XslVersion.Version10);
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x00151D1A File Offset: 0x0015091A
		public static QilName QName(string local, string uri, string prefix)
		{
			return AstFactory.s_f.LiteralQName(local, uri, prefix);
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x00151D29 File Offset: 0x00150929
		public static QilName QName(string local)
		{
			return AstFactory.s_f.LiteralQName(local);
		}

		// Token: 0x040018F8 RID: 6392
		private static readonly QilFactory s_f = new QilFactory();
	}
}
