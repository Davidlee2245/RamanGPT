using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200052B RID: 1323
	internal static class XsltMethods
	{
		// Token: 0x06003440 RID: 13376 RVA: 0x0017643C File Offset: 0x0017503C
		public static MethodInfo GetMethod(Type className, string methName)
		{
			return className.GetMethod(methName);
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x00176454 File Offset: 0x00175054
		public static MethodInfo GetMethod(Type className, string methName, params Type[] args)
		{
			return className.GetMethod(methName, args);
		}

		// Token: 0x04001D42 RID: 7490
		public static readonly MethodInfo FormatMessage = XsltMethods.GetMethod(typeof(XsltLibrary), "FormatMessage");

		// Token: 0x04001D43 RID: 7491
		public static readonly MethodInfo EnsureNodeSet = XsltMethods.GetMethod(typeof(XsltConvert), "EnsureNodeSet", new Type[]
		{
			typeof(IList<XPathItem>)
		});

		// Token: 0x04001D44 RID: 7492
		public static readonly MethodInfo EqualityOperator = XsltMethods.GetMethod(typeof(XsltLibrary), "EqualityOperator");

		// Token: 0x04001D45 RID: 7493
		public static readonly MethodInfo RelationalOperator = XsltMethods.GetMethod(typeof(XsltLibrary), "RelationalOperator");

		// Token: 0x04001D46 RID: 7494
		public static readonly MethodInfo StartsWith = XsltMethods.GetMethod(typeof(XsltFunctions), "StartsWith");

		// Token: 0x04001D47 RID: 7495
		public static readonly MethodInfo Contains = XsltMethods.GetMethod(typeof(XsltFunctions), "Contains");

		// Token: 0x04001D48 RID: 7496
		public static readonly MethodInfo SubstringBefore = XsltMethods.GetMethod(typeof(XsltFunctions), "SubstringBefore");

		// Token: 0x04001D49 RID: 7497
		public static readonly MethodInfo SubstringAfter = XsltMethods.GetMethod(typeof(XsltFunctions), "SubstringAfter");

		// Token: 0x04001D4A RID: 7498
		public static readonly MethodInfo Substring2 = XsltMethods.GetMethod(typeof(XsltFunctions), "Substring", new Type[]
		{
			typeof(string),
			typeof(double)
		});

		// Token: 0x04001D4B RID: 7499
		public static readonly MethodInfo Substring3 = XsltMethods.GetMethod(typeof(XsltFunctions), "Substring", new Type[]
		{
			typeof(string),
			typeof(double),
			typeof(double)
		});

		// Token: 0x04001D4C RID: 7500
		public static readonly MethodInfo NormalizeSpace = XsltMethods.GetMethod(typeof(XsltFunctions), "NormalizeSpace");

		// Token: 0x04001D4D RID: 7501
		public static readonly MethodInfo Translate = XsltMethods.GetMethod(typeof(XsltFunctions), "Translate");

		// Token: 0x04001D4E RID: 7502
		public static readonly MethodInfo Lang = XsltMethods.GetMethod(typeof(XsltFunctions), "Lang");

		// Token: 0x04001D4F RID: 7503
		public static readonly MethodInfo Floor = XsltMethods.GetMethod(typeof(Math), "Floor", new Type[]
		{
			typeof(double)
		});

		// Token: 0x04001D50 RID: 7504
		public static readonly MethodInfo Ceiling = XsltMethods.GetMethod(typeof(Math), "Ceiling", new Type[]
		{
			typeof(double)
		});

		// Token: 0x04001D51 RID: 7505
		public static readonly MethodInfo Round = XsltMethods.GetMethod(typeof(XsltFunctions), "Round");

		// Token: 0x04001D52 RID: 7506
		public static readonly MethodInfo SystemProperty = XsltMethods.GetMethod(typeof(XsltFunctions), "SystemProperty");

		// Token: 0x04001D53 RID: 7507
		public static readonly MethodInfo BaseUri = XsltMethods.GetMethod(typeof(XsltFunctions), "BaseUri");

		// Token: 0x04001D54 RID: 7508
		public static readonly MethodInfo OuterXml = XsltMethods.GetMethod(typeof(XsltFunctions), "OuterXml");

		// Token: 0x04001D55 RID: 7509
		public static readonly MethodInfo OnCurrentNodeChanged = XsltMethods.GetMethod(typeof(XmlQueryRuntime), "OnCurrentNodeChanged");

		// Token: 0x04001D56 RID: 7510
		public static readonly MethodInfo MSFormatDateTime = XsltMethods.GetMethod(typeof(XsltFunctions), "MSFormatDateTime");

		// Token: 0x04001D57 RID: 7511
		public static readonly MethodInfo MSStringCompare = XsltMethods.GetMethod(typeof(XsltFunctions), "MSStringCompare");

		// Token: 0x04001D58 RID: 7512
		public static readonly MethodInfo MSUtc = XsltMethods.GetMethod(typeof(XsltFunctions), "MSUtc");

		// Token: 0x04001D59 RID: 7513
		public static readonly MethodInfo MSNumber = XsltMethods.GetMethod(typeof(XsltFunctions), "MSNumber");

		// Token: 0x04001D5A RID: 7514
		public static readonly MethodInfo MSLocalName = XsltMethods.GetMethod(typeof(XsltFunctions), "MSLocalName");

		// Token: 0x04001D5B RID: 7515
		public static readonly MethodInfo MSNamespaceUri = XsltMethods.GetMethod(typeof(XsltFunctions), "MSNamespaceUri");

		// Token: 0x04001D5C RID: 7516
		public static readonly MethodInfo EXslObjectType = XsltMethods.GetMethod(typeof(XsltFunctions), "EXslObjectType");

		// Token: 0x04001D5D RID: 7517
		public static readonly MethodInfo CheckScriptNamespace = XsltMethods.GetMethod(typeof(XsltLibrary), "CheckScriptNamespace");

		// Token: 0x04001D5E RID: 7518
		public static readonly MethodInfo FunctionAvailable = XsltMethods.GetMethod(typeof(XsltLibrary), "FunctionAvailable");

		// Token: 0x04001D5F RID: 7519
		public static readonly MethodInfo ElementAvailable = XsltMethods.GetMethod(typeof(XsltLibrary), "ElementAvailable");

		// Token: 0x04001D60 RID: 7520
		public static readonly MethodInfo RegisterDecimalFormat = XsltMethods.GetMethod(typeof(XsltLibrary), "RegisterDecimalFormat");

		// Token: 0x04001D61 RID: 7521
		public static readonly MethodInfo RegisterDecimalFormatter = XsltMethods.GetMethod(typeof(XsltLibrary), "RegisterDecimalFormatter");

		// Token: 0x04001D62 RID: 7522
		public static readonly MethodInfo FormatNumberStatic = XsltMethods.GetMethod(typeof(XsltLibrary), "FormatNumberStatic");

		// Token: 0x04001D63 RID: 7523
		public static readonly MethodInfo FormatNumberDynamic = XsltMethods.GetMethod(typeof(XsltLibrary), "FormatNumberDynamic");

		// Token: 0x04001D64 RID: 7524
		public static readonly MethodInfo IsSameNodeSort = XsltMethods.GetMethod(typeof(XsltLibrary), "IsSameNodeSort");

		// Token: 0x04001D65 RID: 7525
		public static readonly MethodInfo LangToLcid = XsltMethods.GetMethod(typeof(XsltLibrary), "LangToLcid");

		// Token: 0x04001D66 RID: 7526
		public static readonly MethodInfo NumberFormat = XsltMethods.GetMethod(typeof(XsltLibrary), "NumberFormat");
	}
}
