using System;
using System.Xml;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000D6 RID: 214
	internal static class PackageXmlStringTable
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x0003D4CC File Offset: 0x0003BACC
		static PackageXmlStringTable()
		{
			object nameString = PackageXmlStringTable._nameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			PackageXmlStringTable._xmlstringtable[1] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("xsi");
			PackageXmlStringTable._xmlstringtable[2] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("xmlns");
			PackageXmlStringTable._xmlstringtable[3] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
			PackageXmlStringTable._xmlstringtable[4] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("http://purl.org/dc/elements/1.1/");
			PackageXmlStringTable._xmlstringtable[5] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("http://purl.org/dc/terms/");
			PackageXmlStringTable._xmlstringtable[6] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("dc");
			PackageXmlStringTable._xmlstringtable[7] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("dcterms");
			PackageXmlStringTable._xmlstringtable[8] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, null);
			nameString = PackageXmlStringTable._nameTable.Add("coreProperties");
			PackageXmlStringTable._xmlstringtable[9] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "NotSpecified");
			nameString = PackageXmlStringTable._nameTable.Add("type");
			PackageXmlStringTable._xmlstringtable[10] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.NotDefined, "NotSpecified");
			nameString = PackageXmlStringTable._nameTable.Add("creator");
			PackageXmlStringTable._xmlstringtable[11] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("identifier");
			PackageXmlStringTable._xmlstringtable[12] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("title");
			PackageXmlStringTable._xmlstringtable[13] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("subject");
			PackageXmlStringTable._xmlstringtable[14] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("description");
			PackageXmlStringTable._xmlstringtable[15] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("language");
			PackageXmlStringTable._xmlstringtable[16] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("created");
			PackageXmlStringTable._xmlstringtable[17] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCoreTermsNamespace, "DateTime");
			nameString = PackageXmlStringTable._nameTable.Add("modified");
			PackageXmlStringTable._xmlstringtable[18] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.DublinCoreTermsNamespace, "DateTime");
			nameString = PackageXmlStringTable._nameTable.Add("contentType");
			PackageXmlStringTable._xmlstringtable[19] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("keywords");
			PackageXmlStringTable._xmlstringtable[20] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("category");
			PackageXmlStringTable._xmlstringtable[21] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("version");
			PackageXmlStringTable._xmlstringtable[22] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("lastModifiedBy");
			PackageXmlStringTable._xmlstringtable[23] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("contentStatus");
			PackageXmlStringTable._xmlstringtable[24] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("revision");
			PackageXmlStringTable._xmlstringtable[25] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "String");
			nameString = PackageXmlStringTable._nameTable.Add("lastPrinted");
			PackageXmlStringTable._xmlstringtable[26] = new PackageXmlStringTable.XmlStringTableStruct(nameString, PackageXmlEnum.PackageCorePropertiesNamespace, "DateTime");
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0003D8D8 File Offset: 0x0003BED8
		internal static PackageXmlEnum GetEnumOf(object xmlString)
		{
			for (int i = 1; i < PackageXmlStringTable._xmlstringtable.GetLength(0); i++)
			{
				if (PackageXmlStringTable._xmlstringtable[i].Name == xmlString)
				{
					return (PackageXmlEnum)i;
				}
			}
			return PackageXmlEnum.NotDefined;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0003D911 File Offset: 0x0003BF11
		internal static string GetXmlString(PackageXmlEnum id)
		{
			PackageXmlStringTable.CheckIdRange(id);
			return (string)PackageXmlStringTable._xmlstringtable[(int)id].Name;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0003D92E File Offset: 0x0003BF2E
		internal static object GetXmlStringAsObject(PackageXmlEnum id)
		{
			PackageXmlStringTable.CheckIdRange(id);
			return PackageXmlStringTable._xmlstringtable[(int)id].Name;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0003D946 File Offset: 0x0003BF46
		internal static PackageXmlEnum GetXmlNamespace(PackageXmlEnum id)
		{
			PackageXmlStringTable.CheckIdRange(id);
			return PackageXmlStringTable._xmlstringtable[(int)id].Namespace;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0003D95E File Offset: 0x0003BF5E
		internal static string GetValueType(PackageXmlEnum id)
		{
			PackageXmlStringTable.CheckIdRange(id);
			return PackageXmlStringTable._xmlstringtable[(int)id].ValueType;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0003D976 File Offset: 0x0003BF76
		internal static NameTable NameTable
		{
			get
			{
				return PackageXmlStringTable._nameTable;
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0003D97D File Offset: 0x0003BF7D
		private static void CheckIdRange(PackageXmlEnum id)
		{
			if (id <= PackageXmlEnum.NotDefined || id >= (PackageXmlEnum)27)
			{
				throw new ArgumentOutOfRangeException("id");
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0003D994 File Offset: 0x0003BF94
		internal static NameTable CloneNameTable()
		{
			NameTable nameTable = new NameTable();
			for (int i = 1; i < 27; i++)
			{
				nameTable.Add((string)PackageXmlStringTable._xmlstringtable[i].Name);
			}
			return nameTable;
		}

		// Token: 0x04000CF1 RID: 3313
		private static PackageXmlStringTable.XmlStringTableStruct[] _xmlstringtable = new PackageXmlStringTable.XmlStringTableStruct[27];

		// Token: 0x04000CF2 RID: 3314
		private static NameTable _nameTable = new NameTable();

		// Token: 0x020002EB RID: 747
		private struct XmlStringTableStruct
		{
			// Token: 0x060015C3 RID: 5571 RVA: 0x00060747 File Offset: 0x0005ED47
			internal XmlStringTableStruct(object nameString, PackageXmlEnum ns, string valueType)
			{
				this._nameString = nameString;
				this._namespace = ns;
				this._valueType = valueType;
			}

			// Token: 0x17000382 RID: 898
			// (get) Token: 0x060015C4 RID: 5572 RVA: 0x0006075E File Offset: 0x0005ED5E
			internal object Name
			{
				get
				{
					return (string)this._nameString;
				}
			}

			// Token: 0x17000383 RID: 899
			// (get) Token: 0x060015C5 RID: 5573 RVA: 0x0006076B File Offset: 0x0005ED6B
			internal PackageXmlEnum Namespace
			{
				get
				{
					return this._namespace;
				}
			}

			// Token: 0x17000384 RID: 900
			// (get) Token: 0x060015C6 RID: 5574 RVA: 0x00060773 File Offset: 0x0005ED73
			internal string ValueType
			{
				get
				{
					return this._valueType;
				}
			}

			// Token: 0x040019BD RID: 6589
			private object _nameString;

			// Token: 0x040019BE RID: 6590
			private PackageXmlEnum _namespace;

			// Token: 0x040019BF RID: 6591
			private string _valueType;
		}
	}
}
