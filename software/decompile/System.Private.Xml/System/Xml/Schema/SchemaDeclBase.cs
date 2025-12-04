using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Schema
{
	// Token: 0x0200033B RID: 827
	internal abstract class SchemaDeclBase
	{
		// Token: 0x0600214D RID: 8525 RVA: 0x0011DA10 File Offset: 0x0011C610
		protected SchemaDeclBase(XmlQualifiedName name, string prefix)
		{
			this.name = name;
			this.prefix = prefix;
			this.maxLength = -1L;
			this.minLength = -1L;
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x0011DA41 File Offset: 0x0011C641
		protected SchemaDeclBase()
		{
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x0011DA54 File Offset: 0x0011C654
		// (set) Token: 0x06002150 RID: 8528 RVA: 0x0011DA5C File Offset: 0x0011C65C
		internal XmlQualifiedName Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x0011DA65 File Offset: 0x0011C665
		// (set) Token: 0x06002152 RID: 8530 RVA: 0x0011DA7B File Offset: 0x0011C67B
		internal string Prefix
		{
			get
			{
				if (this.prefix != null)
				{
					return this.prefix;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this.prefix = value;
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x0011DA84 File Offset: 0x0011C684
		// (set) Token: 0x06002154 RID: 8532 RVA: 0x0011DA8C File Offset: 0x0011C68C
		internal bool IsDeclaredInExternal
		{
			get
			{
				return this.isDeclaredInExternal;
			}
			set
			{
				this.isDeclaredInExternal = value;
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x0011DA95 File Offset: 0x0011C695
		// (set) Token: 0x06002156 RID: 8534 RVA: 0x0011DA9D File Offset: 0x0011C69D
		internal SchemaDeclBase.Use Presence
		{
			get
			{
				return this.presence;
			}
			set
			{
				this.presence = value;
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x0011DAA6 File Offset: 0x0011C6A6
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x0011DAAE File Offset: 0x0011C6AE
		internal long MaxLength
		{
			get
			{
				return this.maxLength;
			}
			set
			{
				this.maxLength = value;
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x0011DAB7 File Offset: 0x0011C6B7
		// (set) Token: 0x0600215A RID: 8538 RVA: 0x0011DABF File Offset: 0x0011C6BF
		internal long MinLength
		{
			get
			{
				return this.minLength;
			}
			set
			{
				this.minLength = value;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x0011DAC8 File Offset: 0x0011C6C8
		// (set) Token: 0x0600215C RID: 8540 RVA: 0x0011DAD0 File Offset: 0x0011C6D0
		internal XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
			set
			{
				this.schemaType = value;
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0011DAD9 File Offset: 0x0011C6D9
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x0011DAE1 File Offset: 0x0011C6E1
		internal XmlSchemaDatatype Datatype
		{
			get
			{
				return this.datatype;
			}
			set
			{
				this.datatype = value;
			}
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x0011DAEA File Offset: 0x0011C6EA
		internal void AddValue(string value)
		{
			if (this.values == null)
			{
				this.values = new List<string>();
			}
			this.values.Add(value);
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x0011DB0B File Offset: 0x0011C70B
		// (set) Token: 0x06002161 RID: 8545 RVA: 0x0011DB13 File Offset: 0x0011C713
		internal List<string> Values
		{
			get
			{
				return this.values;
			}
			set
			{
				this.values = value;
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x0011DB1C File Offset: 0x0011C71C
		// (set) Token: 0x06002163 RID: 8547 RVA: 0x0011DB32 File Offset: 0x0011C732
		internal string DefaultValueRaw
		{
			get
			{
				if (this.defaultValueRaw == null)
				{
					return string.Empty;
				}
				return this.defaultValueRaw;
			}
			set
			{
				this.defaultValueRaw = value;
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x0011DB3B File Offset: 0x0011C73B
		// (set) Token: 0x06002165 RID: 8549 RVA: 0x0011DB43 File Offset: 0x0011C743
		internal object DefaultValueTyped
		{
			get
			{
				return this.defaultValueTyped;
			}
			set
			{
				this.defaultValueTyped = value;
			}
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x0011DB4C File Offset: 0x0011C74C
		internal bool CheckEnumeration(object pVal)
		{
			return (this.datatype.TokenizedType != XmlTokenizedType.NOTATION && this.datatype.TokenizedType != XmlTokenizedType.ENUMERATION) || this.values.Contains(pVal.ToString());
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x0011DB7E File Offset: 0x0011C77E
		internal bool CheckValue(object pVal)
		{
			return (this.presence != SchemaDeclBase.Use.Fixed && this.presence != SchemaDeclBase.Use.RequiredFixed) || (this.defaultValueTyped != null && this.datatype.IsEqual(pVal, this.defaultValueTyped));
		}

		// Token: 0x0400115B RID: 4443
		protected XmlQualifiedName name = XmlQualifiedName.Empty;

		// Token: 0x0400115C RID: 4444
		protected string prefix;

		// Token: 0x0400115D RID: 4445
		protected bool isDeclaredInExternal;

		// Token: 0x0400115E RID: 4446
		protected SchemaDeclBase.Use presence;

		// Token: 0x0400115F RID: 4447
		protected XmlSchemaType schemaType;

		// Token: 0x04001160 RID: 4448
		protected XmlSchemaDatatype datatype;

		// Token: 0x04001161 RID: 4449
		protected string defaultValueRaw;

		// Token: 0x04001162 RID: 4450
		protected object defaultValueTyped;

		// Token: 0x04001163 RID: 4451
		protected long maxLength;

		// Token: 0x04001164 RID: 4452
		protected long minLength;

		// Token: 0x04001165 RID: 4453
		protected List<string> values;

		// Token: 0x0200033C RID: 828
		internal enum Use
		{
			// Token: 0x04001167 RID: 4455
			Default,
			// Token: 0x04001168 RID: 4456
			Required,
			// Token: 0x04001169 RID: 4457
			Implied,
			// Token: 0x0400116A RID: 4458
			Fixed,
			// Token: 0x0400116B RID: 4459
			RequiredFixed
		}
	}
}
