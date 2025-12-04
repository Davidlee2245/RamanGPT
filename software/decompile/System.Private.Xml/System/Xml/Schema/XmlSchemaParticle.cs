using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200039C RID: 924
	[NullableContext(2)]
	[Nullable(0)]
	public abstract class XmlSchemaParticle : XmlSchemaAnnotated
	{
		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x001279B8 File Offset: 0x001265B8
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x001279D4 File Offset: 0x001265D4
		[XmlAttribute("minOccurs")]
		public string MinOccursString
		{
			get
			{
				if ((this._flags & XmlSchemaParticle.Occurs.Min) != XmlSchemaParticle.Occurs.None)
				{
					return XmlConvert.ToString(this._minOccurs);
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this._minOccurs = 1m;
					this._flags &= ~XmlSchemaParticle.Occurs.Min;
					return;
				}
				this._minOccurs = XmlConvert.ToInteger(value);
				if (this._minOccurs < 0m)
				{
					throw new XmlSchemaException(SR.Sch_MinOccursInvalidXsd, string.Empty);
				}
				this._flags |= XmlSchemaParticle.Occurs.Min;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x00127A3B File Offset: 0x0012663B
		// (set) Token: 0x06002502 RID: 9474 RVA: 0x00127A74 File Offset: 0x00126674
		[XmlAttribute("maxOccurs")]
		public string MaxOccursString
		{
			get
			{
				if ((this._flags & XmlSchemaParticle.Occurs.Max) == XmlSchemaParticle.Occurs.None)
				{
					return null;
				}
				if (!(this._maxOccurs == 79228162514264337593543950335m))
				{
					return XmlConvert.ToString(this._maxOccurs);
				}
				return "unbounded";
			}
			set
			{
				if (value == null)
				{
					this._maxOccurs = 1m;
					this._flags &= ~XmlSchemaParticle.Occurs.Max;
					return;
				}
				if (value == "unbounded")
				{
					this._maxOccurs = decimal.MaxValue;
				}
				else
				{
					this._maxOccurs = XmlConvert.ToInteger(value);
					if (this._maxOccurs < 0m)
					{
						throw new XmlSchemaException(SR.Sch_MaxOccursInvalidXsd, string.Empty);
					}
					if (this._maxOccurs == 0m && (this._flags & XmlSchemaParticle.Occurs.Min) == XmlSchemaParticle.Occurs.None)
					{
						this._minOccurs = 0m;
					}
				}
				this._flags |= XmlSchemaParticle.Occurs.Max;
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x00127B22 File Offset: 0x00126722
		// (set) Token: 0x06002504 RID: 9476 RVA: 0x00127B2C File Offset: 0x0012672C
		[XmlIgnore]
		public decimal MinOccurs
		{
			get
			{
				return this._minOccurs;
			}
			set
			{
				if (value < 0m || value != decimal.Truncate(value))
				{
					throw new XmlSchemaException(SR.Sch_MinOccursInvalidXsd, string.Empty);
				}
				this._minOccurs = value;
				this._flags |= XmlSchemaParticle.Occurs.Min;
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x00127B79 File Offset: 0x00126779
		// (set) Token: 0x06002506 RID: 9478 RVA: 0x00127B84 File Offset: 0x00126784
		[XmlIgnore]
		public decimal MaxOccurs
		{
			get
			{
				return this._maxOccurs;
			}
			set
			{
				if (value < 0m || value != decimal.Truncate(value))
				{
					throw new XmlSchemaException(SR.Sch_MaxOccursInvalidXsd, string.Empty);
				}
				this._maxOccurs = value;
				if (this._maxOccurs == 0m && (this._flags & XmlSchemaParticle.Occurs.Min) == XmlSchemaParticle.Occurs.None)
				{
					this._minOccurs = 0m;
				}
				this._flags |= XmlSchemaParticle.Occurs.Max;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x00127BF9 File Offset: 0x001267F9
		internal virtual bool IsEmpty
		{
			get
			{
				return this._maxOccurs == 0m;
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x00127C0B File Offset: 0x0012680B
		internal bool IsMultipleOccurrence
		{
			get
			{
				return this._maxOccurs > 1m;
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x00070E99 File Offset: 0x0006FA99
		[Nullable(1)]
		internal virtual string NameString
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x00127C20 File Offset: 0x00126820
		internal XmlQualifiedName GetQualifiedName()
		{
			XmlSchemaElement xmlSchemaElement = this as XmlSchemaElement;
			if (xmlSchemaElement != null)
			{
				return xmlSchemaElement.QualifiedName;
			}
			XmlSchemaAny xmlSchemaAny = this as XmlSchemaAny;
			if (xmlSchemaAny != null)
			{
				string text = xmlSchemaAny.Namespace;
				if (text != null)
				{
					text = text.Trim();
				}
				else
				{
					text = string.Empty;
				}
				return new XmlQualifiedName("*", (text.Length == 0) ? "##any" : text);
			}
			return XmlQualifiedName.Empty;
		}

		// Token: 0x0400142F RID: 5167
		private decimal _minOccurs = 1m;

		// Token: 0x04001430 RID: 5168
		private decimal _maxOccurs = 1m;

		// Token: 0x04001431 RID: 5169
		private XmlSchemaParticle.Occurs _flags;

		// Token: 0x04001432 RID: 5170
		internal static readonly XmlSchemaParticle Empty = new XmlSchemaParticle.EmptyParticle();

		// Token: 0x0200039D RID: 925
		[Flags]
		private enum Occurs
		{
			// Token: 0x04001434 RID: 5172
			None = 0,
			// Token: 0x04001435 RID: 5173
			Min = 1,
			// Token: 0x04001436 RID: 5174
			Max = 2
		}

		// Token: 0x0200039E RID: 926
		private class EmptyParticle : XmlSchemaParticle
		{
			// Token: 0x17000B6D RID: 2925
			// (get) Token: 0x0600250D RID: 9485 RVA: 0x0007108E File Offset: 0x0006FC8E
			internal override bool IsEmpty
			{
				get
				{
					return true;
				}
			}
		}
	}
}
