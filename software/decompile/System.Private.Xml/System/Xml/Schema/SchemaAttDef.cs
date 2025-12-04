using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Schema
{
	// Token: 0x02000335 RID: 821
	internal sealed class SchemaAttDef : SchemaDeclBase, IDtdDefaultAttributeInfo, IDtdAttributeInfo
	{
		// Token: 0x060020C1 RID: 8385 RVA: 0x001164F8 File Offset: 0x001150F8
		public SchemaAttDef(XmlQualifiedName name, string prefix) : base(name, prefix)
		{
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x00116502 File Offset: 0x00115102
		public SchemaAttDef(XmlQualifiedName name) : base(name, null)
		{
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x0011650C File Offset: 0x0011510C
		private SchemaAttDef()
		{
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x00116514 File Offset: 0x00115114
		string IDtdAttributeInfo.Prefix
		{
			get
			{
				return this.Prefix;
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x0011651C File Offset: 0x0011511C
		string IDtdAttributeInfo.LocalName
		{
			get
			{
				return this.Name.Name;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x00116529 File Offset: 0x00115129
		int IDtdAttributeInfo.LineNumber
		{
			get
			{
				return this.LineNumber;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x00116531 File Offset: 0x00115131
		int IDtdAttributeInfo.LinePosition
		{
			get
			{
				return this.LinePosition;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x00116539 File Offset: 0x00115139
		bool IDtdAttributeInfo.IsNonCDataType
		{
			get
			{
				return this.TokenizedType > XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x00116544 File Offset: 0x00115144
		bool IDtdAttributeInfo.IsDeclaredInExternal
		{
			get
			{
				return this.IsDeclaredInExternal;
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x0011654C File Offset: 0x0011514C
		bool IDtdAttributeInfo.IsXmlAttribute
		{
			get
			{
				return this.Reserved > SchemaAttDef.Reserve.None;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060020CB RID: 8395 RVA: 0x00116557 File Offset: 0x00115157
		string IDtdDefaultAttributeInfo.DefaultValueExpanded
		{
			get
			{
				return this.DefaultValueExpanded;
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x0011655F File Offset: 0x0011515F
		object IDtdDefaultAttributeInfo.DefaultValueTyped
		{
			get
			{
				return this.DefaultValueTyped;
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x00116567 File Offset: 0x00115167
		int IDtdDefaultAttributeInfo.ValueLineNumber
		{
			get
			{
				return this.ValueLineNumber;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x0011656F File Offset: 0x0011516F
		int IDtdDefaultAttributeInfo.ValueLinePosition
		{
			get
			{
				return this.ValueLinePosition;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x00116577 File Offset: 0x00115177
		// (set) Token: 0x060020D0 RID: 8400 RVA: 0x0011657F File Offset: 0x0011517F
		internal int LinePosition
		{
			get
			{
				return this._linePos;
			}
			set
			{
				this._linePos = value;
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x00116588 File Offset: 0x00115188
		// (set) Token: 0x060020D2 RID: 8402 RVA: 0x00116590 File Offset: 0x00115190
		internal int LineNumber
		{
			get
			{
				return this._lineNum;
			}
			set
			{
				this._lineNum = value;
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x00116599 File Offset: 0x00115199
		// (set) Token: 0x060020D4 RID: 8404 RVA: 0x001165A1 File Offset: 0x001151A1
		internal int ValueLinePosition
		{
			get
			{
				return this._valueLinePos;
			}
			set
			{
				this._valueLinePos = value;
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x001165AA File Offset: 0x001151AA
		// (set) Token: 0x060020D6 RID: 8406 RVA: 0x001165B2 File Offset: 0x001151B2
		internal int ValueLineNumber
		{
			get
			{
				return this._valueLineNum;
			}
			set
			{
				this._valueLineNum = value;
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x001165BB File Offset: 0x001151BB
		// (set) Token: 0x060020D8 RID: 8408 RVA: 0x001165D1 File Offset: 0x001151D1
		internal string DefaultValueExpanded
		{
			get
			{
				if (this._defExpanded == null)
				{
					return string.Empty;
				}
				return this._defExpanded;
			}
			[param: AllowNull]
			set
			{
				this._defExpanded = value;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x001165DA File Offset: 0x001151DA
		// (set) Token: 0x060020DA RID: 8410 RVA: 0x001165E7 File Offset: 0x001151E7
		internal XmlTokenizedType TokenizedType
		{
			get
			{
				return base.Datatype.TokenizedType;
			}
			set
			{
				base.Datatype = XmlSchemaDatatype.FromXmlTokenizedType(value);
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x001165F5 File Offset: 0x001151F5
		// (set) Token: 0x060020DC RID: 8412 RVA: 0x001165FD File Offset: 0x001151FD
		internal SchemaAttDef.Reserve Reserved
		{
			get
			{
				return this._reserved;
			}
			set
			{
				this._reserved = value;
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x060020DD RID: 8413 RVA: 0x00116606 File Offset: 0x00115206
		// (set) Token: 0x060020DE RID: 8414 RVA: 0x0011660E File Offset: 0x0011520E
		internal XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this._schemaAttribute;
			}
			set
			{
				this._schemaAttribute = value;
			}
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x00116618 File Offset: 0x00115218
		internal void CheckXmlSpace(IValidationEventHandling validationEventHandling)
		{
			if (this.datatype.TokenizedType == XmlTokenizedType.ENUMERATION && this.values != null && this.values.Count <= 2)
			{
				string a = this.values[0].ToString();
				if (this.values.Count == 2)
				{
					string a2 = this.values[1].ToString();
					if ((a == "default" || a2 == "default") && (a == "preserve" || a2 == "preserve"))
					{
						return;
					}
				}
				else if (a == "default" || a == "preserve")
				{
					return;
				}
			}
			validationEventHandling.SendEvent(new XmlSchemaException(SR.Sch_XmlSpace, string.Empty), XmlSeverityType.Error);
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x001166EB File Offset: 0x001152EB
		internal SchemaAttDef Clone()
		{
			return (SchemaAttDef)base.MemberwiseClone();
		}

		// Token: 0x0400113C RID: 4412
		private string _defExpanded;

		// Token: 0x0400113D RID: 4413
		private int _lineNum;

		// Token: 0x0400113E RID: 4414
		private int _linePos;

		// Token: 0x0400113F RID: 4415
		private int _valueLineNum;

		// Token: 0x04001140 RID: 4416
		private int _valueLinePos;

		// Token: 0x04001141 RID: 4417
		private SchemaAttDef.Reserve _reserved;

		// Token: 0x04001142 RID: 4418
		private XmlSchemaAttribute _schemaAttribute;

		// Token: 0x04001143 RID: 4419
		public static readonly SchemaAttDef Empty = new SchemaAttDef();

		// Token: 0x02000336 RID: 822
		internal enum Reserve
		{
			// Token: 0x04001145 RID: 4421
			None,
			// Token: 0x04001146 RID: 4422
			XmlSpace,
			// Token: 0x04001147 RID: 4423
			XmlLang
		}
	}
}
