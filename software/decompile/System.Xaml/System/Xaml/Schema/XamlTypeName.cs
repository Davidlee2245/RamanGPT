using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using MS.Internal.Xaml.Parser;

namespace System.Xaml.Schema
{
	// Token: 0x02000082 RID: 130
	[DebuggerDisplay("{ToString()}")]
	public class XamlTypeName
	{
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00031B03 File Offset: 0x00030903
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x00031B0B File Offset: 0x0003090B
		public string Name { get; set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00031B14 File Offset: 0x00030914
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x00031B1C File Offset: 0x0003091C
		public string Namespace { get; set; }

		// Token: 0x0600069F RID: 1695 RVA: 0x0001A070 File Offset: 0x00018E70
		public XamlTypeName()
		{
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00031B25 File Offset: 0x00030925
		public XamlTypeName(string xamlNamespace, string name) : this(xamlNamespace, name, null)
		{
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00031B30 File Offset: 0x00030930
		public XamlTypeName(string xamlNamespace, string name, IEnumerable<XamlTypeName> typeArguments)
		{
			this.Name = name;
			this.Namespace = xamlNamespace;
			if (typeArguments != null)
			{
				List<XamlTypeName> typeArguments2 = new List<XamlTypeName>(typeArguments);
				this._typeArguments = typeArguments2;
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00031B64 File Offset: 0x00030964
		public XamlTypeName(XamlType xamlType)
		{
			if (xamlType == null)
			{
				throw new ArgumentNullException("xamlType");
			}
			this.Name = xamlType.Name;
			this.Namespace = xamlType.GetXamlNamespaces()[0];
			if (xamlType.TypeArguments != null)
			{
				foreach (XamlType xamlType2 in xamlType.TypeArguments)
				{
					this.TypeArguments.Add(new XamlTypeName(xamlType2));
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00031BFC File Offset: 0x000309FC
		public IList<XamlTypeName> TypeArguments
		{
			get
			{
				if (this._typeArguments == null)
				{
					this._typeArguments = new List<XamlTypeName>();
				}
				return this._typeArguments;
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00031C17 File Offset: 0x00030A17
		public override string ToString()
		{
			return this.ToString(null);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00031C20 File Offset: 0x00030A20
		public string ToString(INamespacePrefixLookup prefixLookup)
		{
			if (prefixLookup == null)
			{
				return this.ConvertToStringInternal(null);
			}
			return this.ConvertToStringInternal(new Func<string, string>(prefixLookup.LookupPrefix));
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00031C40 File Offset: 0x00030A40
		public static string ToString(IList<XamlTypeName> typeNameList, INamespacePrefixLookup prefixLookup)
		{
			if (typeNameList == null)
			{
				throw new ArgumentNullException("typeNameList");
			}
			if (prefixLookup == null)
			{
				throw new ArgumentNullException("prefixLookup");
			}
			return XamlTypeName.ConvertListToStringInternal(typeNameList, new Func<string, string>(prefixLookup.LookupPrefix));
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00031C74 File Offset: 0x00030A74
		public static XamlTypeName Parse(string typeName, IXamlNamespaceResolver namespaceResolver)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (namespaceResolver == null)
			{
				throw new ArgumentNullException("namespaceResolver");
			}
			string message;
			XamlTypeName xamlTypeName = XamlTypeName.ParseInternal(typeName, new Func<string, string>(namespaceResolver.GetNamespace), out message);
			if (xamlTypeName == null)
			{
				throw new FormatException(message);
			}
			return xamlTypeName;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00031CBC File Offset: 0x00030ABC
		public static IList<XamlTypeName> ParseList(string typeNameList, IXamlNamespaceResolver namespaceResolver)
		{
			if (typeNameList == null)
			{
				throw new ArgumentNullException("typeNameList");
			}
			if (namespaceResolver == null)
			{
				throw new ArgumentNullException("namespaceResolver");
			}
			string message;
			IList<XamlTypeName> list = XamlTypeName.ParseListInternal(typeNameList, new Func<string, string>(namespaceResolver.GetNamespace), out message);
			if (list == null)
			{
				throw new FormatException(message);
			}
			return list;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00031D04 File Offset: 0x00030B04
		public static bool TryParse(string typeName, IXamlNamespaceResolver namespaceResolver, out XamlTypeName result)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (namespaceResolver == null)
			{
				throw new ArgumentNullException("namespaceResolver");
			}
			string text;
			result = XamlTypeName.ParseInternal(typeName, new Func<string, string>(namespaceResolver.GetNamespace), out text);
			return result != null;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00031D4C File Offset: 0x00030B4C
		public static bool TryParseList(string typeNameList, IXamlNamespaceResolver namespaceResolver, out IList<XamlTypeName> result)
		{
			if (typeNameList == null)
			{
				throw new ArgumentNullException("typeNameList");
			}
			if (namespaceResolver == null)
			{
				throw new ArgumentNullException("namespaceResolver");
			}
			string text;
			result = XamlTypeName.ParseListInternal(typeNameList, new Func<string, string>(namespaceResolver.GetNamespace), out text);
			return result != null;
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00031D91 File Offset: 0x00030B91
		internal bool HasTypeArgs
		{
			get
			{
				return this._typeArguments != null && this._typeArguments.Count > 0;
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00031DAB File Offset: 0x00030BAB
		internal static string ConvertListToStringInternal(IList<XamlTypeName> typeNameList, Func<string, string> prefixGenerator)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XamlTypeName.ConvertListToStringInternal(stringBuilder, typeNameList, prefixGenerator);
			return stringBuilder.ToString();
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00031DC0 File Offset: 0x00030BC0
		internal static void ConvertListToStringInternal(StringBuilder result, IList<XamlTypeName> typeNameList, Func<string, string> prefixGenerator)
		{
			bool flag = true;
			foreach (XamlTypeName xamlTypeName in typeNameList)
			{
				if (!flag)
				{
					result.Append(", ");
				}
				else
				{
					flag = false;
				}
				xamlTypeName.ConvertToStringInternal(result, prefixGenerator);
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00031E1C File Offset: 0x00030C1C
		internal static XamlTypeName ParseInternal(string typeName, Func<string, string> prefixResolver, out string error)
		{
			XamlTypeName xamlTypeName = GenericTypeNameParser.ParseIfTrivalName(typeName, prefixResolver, out error);
			if (xamlTypeName != null)
			{
				return xamlTypeName;
			}
			return new GenericTypeNameParser(prefixResolver).ParseName(typeName, out error);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00031E46 File Offset: 0x00030C46
		internal static IList<XamlTypeName> ParseListInternal(string typeNameList, Func<string, string> prefixResolver, out string error)
		{
			return new GenericTypeNameParser(prefixResolver).ParseList(typeNameList, out error);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00031E58 File Offset: 0x00030C58
		internal string ConvertToStringInternal(Func<string, string> prefixGenerator)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.ConvertToStringInternal(stringBuilder, prefixGenerator);
			return stringBuilder.ToString();
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00031E7C File Offset: 0x00030C7C
		internal void ConvertToStringInternal(StringBuilder result, Func<string, string> prefixGenerator)
		{
			if (this.Namespace == null)
			{
				throw new InvalidOperationException(SR.Get("XamlTypeNameNamespaceIsNull"));
			}
			if (string.IsNullOrEmpty(this.Name))
			{
				throw new InvalidOperationException(SR.Get("XamlTypeNameNameIsNullOrEmpty"));
			}
			if (prefixGenerator == null)
			{
				result.Append("{");
				result.Append(this.Namespace);
				result.Append("}");
			}
			else
			{
				string text = prefixGenerator(this.Namespace);
				if (text == null)
				{
					throw new InvalidOperationException(SR.Get("XamlTypeNameCannotGetPrefix", new object[]
					{
						this.Namespace
					}));
				}
				if (text.Length != 0)
				{
					result.Append(text);
					result.Append(":");
				}
			}
			if (this.HasTypeArgs)
			{
				string value2;
				string value = GenericTypeNameScanner.StripSubscript(this.Name, out value2);
				result.Append(value);
				result.Append("(");
				XamlTypeName.ConvertListToStringInternal(result, this.TypeArguments, prefixGenerator);
				result.Append(")");
				result.Append(value2);
				return;
			}
			result.Append(this.Name);
		}

		// Token: 0x0400038E RID: 910
		private List<XamlTypeName> _typeArguments;
	}
}
