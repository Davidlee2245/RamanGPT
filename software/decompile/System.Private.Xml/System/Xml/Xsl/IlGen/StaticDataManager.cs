using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x0200055F RID: 1375
	internal class StaticDataManager
	{
		// Token: 0x060037F5 RID: 14325 RVA: 0x0017F5DB File Offset: 0x0017E1DB
		public int DeclareName(string name)
		{
			if (this._uniqueNames == null)
			{
				this._uniqueNames = new UniqueList<string>();
			}
			return this._uniqueNames.Add(name);
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x060037F6 RID: 14326 RVA: 0x0017F5FC File Offset: 0x0017E1FC
		public string[] Names
		{
			get
			{
				if (this._uniqueNames == null)
				{
					return null;
				}
				return this._uniqueNames.ToArray();
			}
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x0017F613 File Offset: 0x0017E213
		public int DeclareNameFilter(string locName, string nsUri)
		{
			if (this._uniqueFilters == null)
			{
				this._uniqueFilters = new UniqueList<Int32Pair>();
			}
			return this._uniqueFilters.Add(new Int32Pair(this.DeclareName(locName), this.DeclareName(nsUri)));
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x060037F8 RID: 14328 RVA: 0x0017F646 File Offset: 0x0017E246
		public Int32Pair[] NameFilters
		{
			get
			{
				if (this._uniqueFilters == null)
				{
					return null;
				}
				return this._uniqueFilters.ToArray();
			}
		}

		// Token: 0x060037F9 RID: 14329 RVA: 0x0017F660 File Offset: 0x0017E260
		public int DeclarePrefixMappings(IList<QilNode> list)
		{
			StringPair[] array = new StringPair[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				QilBinary qilBinary = (QilBinary)list[i];
				array[i] = new StringPair((QilLiteral)qilBinary.Left, (QilLiteral)qilBinary.Right);
			}
			if (this._prefixMappingsList == null)
			{
				this._prefixMappingsList = new List<StringPair[]>();
			}
			this._prefixMappingsList.Add(array);
			return this._prefixMappingsList.Count - 1;
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x060037FA RID: 14330 RVA: 0x0017F6EF File Offset: 0x0017E2EF
		public StringPair[][] PrefixMappingsList
		{
			get
			{
				if (this._prefixMappingsList == null)
				{
					return null;
				}
				return this._prefixMappingsList.ToArray();
			}
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x0017F708 File Offset: 0x0017E308
		public int DeclareGlobalValue(string name)
		{
			if (this._globalNames == null)
			{
				this._globalNames = new List<string>();
			}
			int count = this._globalNames.Count;
			this._globalNames.Add(name);
			return count;
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x060037FC RID: 14332 RVA: 0x0017F741 File Offset: 0x0017E341
		public string[] GlobalNames
		{
			get
			{
				if (this._globalNames == null)
				{
					return null;
				}
				return this._globalNames.ToArray();
			}
		}

		// Token: 0x060037FD RID: 14333 RVA: 0x0017F758 File Offset: 0x0017E358
		public int DeclareEarlyBound(string namespaceUri, Type ebType)
		{
			if (this._earlyInfo == null)
			{
				this._earlyInfo = new UniqueList<EarlyBoundInfo>();
			}
			return this._earlyInfo.Add(new EarlyBoundInfo(namespaceUri, ebType));
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x060037FE RID: 14334 RVA: 0x0017F77F File Offset: 0x0017E37F
		public EarlyBoundInfo[] EarlyBound
		{
			get
			{
				if (this._earlyInfo != null)
				{
					return this._earlyInfo.ToArray();
				}
				return null;
			}
		}

		// Token: 0x060037FF RID: 14335 RVA: 0x0017F796 File Offset: 0x0017E396
		public int DeclareXmlType(XmlQueryType type)
		{
			if (this._uniqueXmlTypes == null)
			{
				this._uniqueXmlTypes = new UniqueList<XmlQueryType>();
			}
			return this._uniqueXmlTypes.Add(type);
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06003800 RID: 14336 RVA: 0x0017F7B7 File Offset: 0x0017E3B7
		public XmlQueryType[] XmlTypes
		{
			get
			{
				if (this._uniqueXmlTypes == null)
				{
					return null;
				}
				return this._uniqueXmlTypes.ToArray();
			}
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x0017F7CE File Offset: 0x0017E3CE
		public int DeclareCollation(string collation)
		{
			if (this._uniqueCollations == null)
			{
				this._uniqueCollations = new UniqueList<XmlCollation>();
			}
			return this._uniqueCollations.Add(XmlCollation.Create(collation));
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06003802 RID: 14338 RVA: 0x0017F7F4 File Offset: 0x0017E3F4
		public XmlCollation[] Collations
		{
			get
			{
				if (this._uniqueCollations == null)
				{
					return null;
				}
				return this._uniqueCollations.ToArray();
			}
		}

		// Token: 0x04001F50 RID: 8016
		private UniqueList<string> _uniqueNames;

		// Token: 0x04001F51 RID: 8017
		private UniqueList<Int32Pair> _uniqueFilters;

		// Token: 0x04001F52 RID: 8018
		private List<StringPair[]> _prefixMappingsList;

		// Token: 0x04001F53 RID: 8019
		private List<string> _globalNames;

		// Token: 0x04001F54 RID: 8020
		private UniqueList<EarlyBoundInfo> _earlyInfo;

		// Token: 0x04001F55 RID: 8021
		private UniqueList<XmlQueryType> _uniqueXmlTypes;

		// Token: 0x04001F56 RID: 8022
		private UniqueList<XmlCollation> _uniqueCollations;
	}
}
