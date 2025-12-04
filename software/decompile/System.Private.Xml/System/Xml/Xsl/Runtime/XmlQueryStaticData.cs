using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Xsl.IlGen;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000517 RID: 1303
	internal class XmlQueryStaticData
	{
		// Token: 0x060033A0 RID: 13216 RVA: 0x00173BB0 File Offset: 0x001727B0
		public XmlQueryStaticData(XmlWriterSettings defaultWriterSettings, IList<WhitespaceRule> whitespaceRules, StaticDataManager staticData)
		{
			this._defaultWriterSettings = defaultWriterSettings;
			this._whitespaceRules = whitespaceRules;
			this._names = staticData.Names;
			this._prefixMappingsList = staticData.PrefixMappingsList;
			this._filters = staticData.NameFilters;
			this._types = staticData.XmlTypes;
			this._collations = staticData.Collations;
			this._globalNames = staticData.GlobalNames;
			this._earlyBound = staticData.EarlyBound;
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x00173C28 File Offset: 0x00172828
		public XmlQueryStaticData(byte[] data, Type[] ebTypes)
		{
			MemoryStream input = new MemoryStream(data, false);
			XmlQueryDataReader xmlQueryDataReader = new XmlQueryDataReader(input);
			int num = xmlQueryDataReader.Read7BitEncodedInt();
			if ((num & -256) > 0)
			{
				throw new NotSupportedException();
			}
			this._defaultWriterSettings = new XmlWriterSettings(xmlQueryDataReader);
			int num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._whitespaceRules = new WhitespaceRule[num2];
				for (int i = 0; i < num2; i++)
				{
					this._whitespaceRules[i] = new WhitespaceRule(xmlQueryDataReader);
				}
			}
			num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._names = new string[num2];
				for (int j = 0; j < num2; j++)
				{
					this._names[j] = xmlQueryDataReader.ReadString();
				}
			}
			num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._prefixMappingsList = new StringPair[num2][];
				for (int k = 0; k < num2; k++)
				{
					int num3 = xmlQueryDataReader.ReadInt32();
					this._prefixMappingsList[k] = new StringPair[num3];
					for (int l = 0; l < num3; l++)
					{
						this._prefixMappingsList[k][l] = new StringPair(xmlQueryDataReader.ReadString(), xmlQueryDataReader.ReadString());
					}
				}
			}
			num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._filters = new Int32Pair[num2];
				for (int m = 0; m < num2; m++)
				{
					this._filters[m] = new Int32Pair(xmlQueryDataReader.Read7BitEncodedInt(), xmlQueryDataReader.Read7BitEncodedInt());
				}
			}
			num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._types = new XmlQueryType[num2];
				for (int n = 0; n < num2; n++)
				{
					this._types[n] = XmlQueryTypeFactory.Deserialize(xmlQueryDataReader);
				}
			}
			num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._collations = new XmlCollation[num2];
				for (int num4 = 0; num4 < num2; num4++)
				{
					this._collations[num4] = new XmlCollation(xmlQueryDataReader);
				}
			}
			num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._globalNames = new string[num2];
				for (int num5 = 0; num5 < num2; num5++)
				{
					this._globalNames[num5] = xmlQueryDataReader.ReadString();
				}
			}
			num2 = xmlQueryDataReader.ReadInt32();
			if (num2 != 0)
			{
				this._earlyBound = new EarlyBoundInfo[num2];
				for (int num6 = 0; num6 < num2; num6++)
				{
					this._earlyBound[num6] = new EarlyBoundInfo(xmlQueryDataReader.ReadString(), ebTypes[num6]);
				}
			}
			xmlQueryDataReader.Dispose();
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x00173E74 File Offset: 0x00172A74
		public void GetObjectData(out byte[] data, out Type[] ebTypes)
		{
			MemoryStream memoryStream = new MemoryStream(4096);
			XmlQueryDataWriter xmlQueryDataWriter = new XmlQueryDataWriter(memoryStream);
			xmlQueryDataWriter.Write7BitEncodedInt(0);
			this._defaultWriterSettings.GetObjectData(xmlQueryDataWriter);
			if (this._whitespaceRules == null)
			{
				xmlQueryDataWriter.Write(0);
			}
			else
			{
				xmlQueryDataWriter.Write(this._whitespaceRules.Count);
				foreach (WhitespaceRule whitespaceRule in this._whitespaceRules)
				{
					whitespaceRule.GetObjectData(xmlQueryDataWriter);
				}
			}
			if (this._names == null)
			{
				xmlQueryDataWriter.Write(0);
			}
			else
			{
				xmlQueryDataWriter.Write(this._names.Length);
				foreach (string value in this._names)
				{
					xmlQueryDataWriter.Write(value);
				}
			}
			if (this._prefixMappingsList == null)
			{
				xmlQueryDataWriter.Write(0);
			}
			else
			{
				xmlQueryDataWriter.Write(this._prefixMappingsList.Length);
				foreach (StringPair[] array in this._prefixMappingsList)
				{
					xmlQueryDataWriter.Write(array.Length);
					foreach (StringPair stringPair in array)
					{
						xmlQueryDataWriter.Write(stringPair.Left);
						xmlQueryDataWriter.Write(stringPair.Right);
					}
				}
			}
			if (this._filters == null)
			{
				xmlQueryDataWriter.Write(0);
			}
			else
			{
				xmlQueryDataWriter.Write(this._filters.Length);
				foreach (Int32Pair int32Pair in this._filters)
				{
					xmlQueryDataWriter.Write7BitEncodedInt(int32Pair.Left);
					xmlQueryDataWriter.Write7BitEncodedInt(int32Pair.Right);
				}
			}
			if (this._types == null)
			{
				xmlQueryDataWriter.Write(0);
			}
			else
			{
				xmlQueryDataWriter.Write(this._types.Length);
				foreach (XmlQueryType type in this._types)
				{
					XmlQueryTypeFactory.Serialize(xmlQueryDataWriter, type);
				}
			}
			if (this._collations == null)
			{
				xmlQueryDataWriter.Write(0);
			}
			else
			{
				xmlQueryDataWriter.Write(this._collations.Length);
				foreach (XmlCollation xmlCollation in this._collations)
				{
					xmlCollation.GetObjectData(xmlQueryDataWriter);
				}
			}
			if (this._globalNames == null)
			{
				xmlQueryDataWriter.Write(0);
			}
			else
			{
				xmlQueryDataWriter.Write(this._globalNames.Length);
				foreach (string value2 in this._globalNames)
				{
					xmlQueryDataWriter.Write(value2);
				}
			}
			if (this._earlyBound == null)
			{
				xmlQueryDataWriter.Write(0);
				ebTypes = null;
			}
			else
			{
				xmlQueryDataWriter.Write(this._earlyBound.Length);
				ebTypes = new Type[this._earlyBound.Length];
				int num2 = 0;
				foreach (EarlyBoundInfo earlyBoundInfo in this._earlyBound)
				{
					xmlQueryDataWriter.Write(earlyBoundInfo.NamespaceUri);
					ebTypes[num2++] = earlyBoundInfo.EarlyBoundType;
				}
			}
			xmlQueryDataWriter.Dispose();
			data = memoryStream.ToArray();
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x060033A3 RID: 13219 RVA: 0x00174194 File Offset: 0x00172D94
		public XmlWriterSettings DefaultWriterSettings
		{
			get
			{
				return this._defaultWriterSettings;
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x060033A4 RID: 13220 RVA: 0x0017419C File Offset: 0x00172D9C
		public IList<WhitespaceRule> WhitespaceRules
		{
			get
			{
				return this._whitespaceRules;
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x060033A5 RID: 13221 RVA: 0x001741A4 File Offset: 0x00172DA4
		public string[] Names
		{
			get
			{
				return this._names;
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x060033A6 RID: 13222 RVA: 0x001741AC File Offset: 0x00172DAC
		public StringPair[][] PrefixMappingsList
		{
			get
			{
				return this._prefixMappingsList;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x060033A7 RID: 13223 RVA: 0x001741B4 File Offset: 0x00172DB4
		public Int32Pair[] Filters
		{
			get
			{
				return this._filters;
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x060033A8 RID: 13224 RVA: 0x001741BC File Offset: 0x00172DBC
		public XmlQueryType[] Types
		{
			get
			{
				return this._types;
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x060033A9 RID: 13225 RVA: 0x001741C4 File Offset: 0x00172DC4
		public XmlCollation[] Collations
		{
			get
			{
				return this._collations;
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x060033AA RID: 13226 RVA: 0x001741CC File Offset: 0x00172DCC
		public string[] GlobalNames
		{
			get
			{
				return this._globalNames;
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x060033AB RID: 13227 RVA: 0x001741D4 File Offset: 0x00172DD4
		public EarlyBoundInfo[] EarlyBound
		{
			get
			{
				return this._earlyBound;
			}
		}

		// Token: 0x04001CFC RID: 7420
		private readonly XmlWriterSettings _defaultWriterSettings;

		// Token: 0x04001CFD RID: 7421
		private readonly IList<WhitespaceRule> _whitespaceRules;

		// Token: 0x04001CFE RID: 7422
		private readonly string[] _names;

		// Token: 0x04001CFF RID: 7423
		private readonly StringPair[][] _prefixMappingsList;

		// Token: 0x04001D00 RID: 7424
		private readonly Int32Pair[] _filters;

		// Token: 0x04001D01 RID: 7425
		private readonly XmlQueryType[] _types;

		// Token: 0x04001D02 RID: 7426
		private readonly XmlCollation[] _collations;

		// Token: 0x04001D03 RID: 7427
		private readonly string[] _globalNames;

		// Token: 0x04001D04 RID: 7428
		private readonly EarlyBoundInfo[] _earlyBound;
	}
}
