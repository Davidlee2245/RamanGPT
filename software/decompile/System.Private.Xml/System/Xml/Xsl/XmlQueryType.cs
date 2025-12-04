using System;
using System.IO;
using System.Text;
using System.Xml.Schema;

namespace System.Xml.Xsl
{
	// Token: 0x020003F3 RID: 1011
	internal abstract class XmlQueryType : ListBase<XmlQueryType>
	{
		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060029A1 RID: 10657
		public abstract XmlTypeCode TypeCode { get; }

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060029A2 RID: 10658
		public abstract XmlQualifiedNameTest NameTest { get; }

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060029A3 RID: 10659
		public abstract XmlSchemaType SchemaType { get; }

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060029A4 RID: 10660
		public abstract bool IsNillable { get; }

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060029A5 RID: 10661
		public abstract XmlNodeKindFlags NodeKinds { get; }

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060029A6 RID: 10662
		public abstract bool IsStrict { get; }

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060029A7 RID: 10663
		public abstract XmlQueryCardinality Cardinality { get; }

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060029A8 RID: 10664
		public abstract XmlQueryType Prime { get; }

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x060029A9 RID: 10665
		public abstract bool IsNotRtf { get; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x060029AA RID: 10666
		public abstract bool IsDod { get; }

		// Token: 0x060029AB RID: 10667 RVA: 0x00142274 File Offset: 0x00140E74
		public bool IsSubtypeOf(XmlQueryType baseType)
		{
			if (!(this.Cardinality <= baseType.Cardinality) || (!this.IsDod && baseType.IsDod))
			{
				return false;
			}
			if (!this.IsDod && baseType.IsDod)
			{
				return false;
			}
			XmlQueryType prime = this.Prime;
			XmlQueryType prime2 = baseType.Prime;
			if (prime == prime2)
			{
				return true;
			}
			if (prime.Count == 1 && prime2.Count == 1)
			{
				return prime.IsSubtypeOfItemType(prime2);
			}
			foreach (XmlQueryType xmlQueryType in prime)
			{
				bool flag = false;
				foreach (XmlQueryType baseType2 in prime2)
				{
					if (xmlQueryType.IsSubtypeOfItemType(baseType2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x00142378 File Offset: 0x00140F78
		public bool NeverSubtypeOf(XmlQueryType baseType)
		{
			if (this.Cardinality.NeverSubset(baseType.Cardinality))
			{
				return true;
			}
			if (this.MaybeEmpty && baseType.MaybeEmpty)
			{
				return false;
			}
			if (this.Count == 0)
			{
				return false;
			}
			foreach (XmlQueryType xmlQueryType in this)
			{
				foreach (XmlQueryType other in baseType)
				{
					if (xmlQueryType.HasIntersectionItemType(other))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x00142440 File Offset: 0x00141040
		public bool Equals(XmlQueryType that)
		{
			if (that == null)
			{
				return false;
			}
			if (this.Cardinality != that.Cardinality || this.IsDod != that.IsDod)
			{
				return false;
			}
			XmlQueryType prime = this.Prime;
			XmlQueryType prime2 = that.Prime;
			if (prime == prime2)
			{
				return true;
			}
			if (prime.Count != prime2.Count)
			{
				return false;
			}
			if (prime.Count == 1)
			{
				return prime.TypeCode == prime2.TypeCode && prime.NameTest == prime2.NameTest && prime.SchemaType == prime2.SchemaType && prime.IsStrict == prime2.IsStrict && prime.IsNotRtf == prime2.IsNotRtf;
			}
			foreach (XmlQueryType xmlQueryType in this)
			{
				bool flag = false;
				foreach (XmlQueryType xmlQueryType2 in that)
				{
					if (xmlQueryType.TypeCode == xmlQueryType2.TypeCode && xmlQueryType.NameTest == xmlQueryType2.NameTest && xmlQueryType.SchemaType == xmlQueryType2.SchemaType && xmlQueryType.IsStrict == xmlQueryType2.IsStrict && xmlQueryType.IsNotRtf == xmlQueryType2.IsNotRtf)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x001425D4 File Offset: 0x001411D4
		public static bool operator ==(XmlQueryType left, XmlQueryType right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x001425E5 File Offset: 0x001411E5
		public static bool operator !=(XmlQueryType left, XmlQueryType right)
		{
			if (left == null)
			{
				return right != null;
			}
			return !left.Equals(right);
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x060029B0 RID: 10672 RVA: 0x001425F9 File Offset: 0x001411F9
		public bool IsEmpty
		{
			get
			{
				return this.Cardinality <= XmlQueryCardinality.Zero;
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x060029B1 RID: 10673 RVA: 0x0014260B File Offset: 0x0014120B
		public bool IsSingleton
		{
			get
			{
				return this.Cardinality <= XmlQueryCardinality.One;
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x060029B2 RID: 10674 RVA: 0x0014261D File Offset: 0x0014121D
		public bool MaybeEmpty
		{
			get
			{
				return XmlQueryCardinality.Zero <= this.Cardinality;
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x0014262F File Offset: 0x0014122F
		public bool MaybeMany
		{
			get
			{
				return XmlQueryCardinality.More <= this.Cardinality;
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060029B4 RID: 10676 RVA: 0x00142641 File Offset: 0x00141241
		public bool IsNode
		{
			get
			{
				return (XmlQueryType.s_typeCodeToFlags[(int)this.TypeCode] & XmlQueryType.TypeFlags.IsNode) > XmlQueryType.TypeFlags.None;
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x00142654 File Offset: 0x00141254
		public bool IsAtomicValue
		{
			get
			{
				return (XmlQueryType.s_typeCodeToFlags[(int)this.TypeCode] & XmlQueryType.TypeFlags.IsAtomicValue) > XmlQueryType.TypeFlags.None;
			}
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x00142668 File Offset: 0x00141268
		public override bool Equals(object obj)
		{
			XmlQueryType xmlQueryType = obj as XmlQueryType;
			return !(xmlQueryType == null) && this.Equals(xmlQueryType);
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x00142690 File Offset: 0x00141290
		public override int GetHashCode()
		{
			if (this._hashCode == 0)
			{
				int num = (int)this.TypeCode;
				XmlSchemaType schemaType = this.SchemaType;
				if (schemaType != null)
				{
					num += (num << 7 ^ schemaType.GetHashCode());
				}
				num += (num << 7 ^ (int)this.NodeKinds);
				num += (num << 7 ^ this.Cardinality.GetHashCode());
				num += (num << 7 ^ (this.IsStrict ? 1 : 0));
				num -= num >> 17;
				num -= num >> 11;
				num -= num >> 5;
				this._hashCode = ((num == 0) ? 1 : num);
			}
			return this._hashCode;
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x00142725 File Offset: 0x00141325
		public override string ToString()
		{
			return this.ToString("G");
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x00142734 File Offset: 0x00141334
		public string ToString(string format)
		{
			StringBuilder stringBuilder;
			if (format == "S")
			{
				stringBuilder = new StringBuilder();
				stringBuilder.Append(this.Cardinality.ToString(format));
				stringBuilder.Append(';');
				for (int i = 0; i < this.Count; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append('|');
					}
					stringBuilder.Append(this[i].TypeCode.ToString());
				}
				stringBuilder.Append(';');
				stringBuilder.Append(this.IsStrict);
				return stringBuilder.ToString();
			}
			bool flag = format == "X";
			if (this.Cardinality == XmlQueryCardinality.None)
			{
				return "none";
			}
			if (this.Cardinality == XmlQueryCardinality.Zero)
			{
				return "empty";
			}
			stringBuilder = new StringBuilder();
			int count = this.Count;
			if (count != 0)
			{
				if (count != 1)
				{
					string[] array = new string[this.Count];
					for (int j = 0; j < this.Count; j++)
					{
						array[j] = this[j].ItemTypeToString(flag);
					}
					Array.Sort<string>(array);
					stringBuilder = new StringBuilder();
					stringBuilder.Append('(');
					stringBuilder.Append(array[0]);
					for (int k = 1; k < array.Length; k++)
					{
						stringBuilder.Append(" | ");
						stringBuilder.Append(array[k]);
					}
					stringBuilder.Append(')');
				}
				else
				{
					stringBuilder.Append(this[0].ItemTypeToString(flag));
				}
			}
			else
			{
				stringBuilder.Append("none");
			}
			stringBuilder.Append(this.Cardinality.ToString());
			if (!flag && this.IsDod)
			{
				stringBuilder.Append('#');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060029BA RID: 10682
		public abstract void GetObjectData(BinaryWriter writer);

		// Token: 0x060029BB RID: 10683 RVA: 0x00142910 File Offset: 0x00141510
		private bool IsSubtypeOfItemType(XmlQueryType baseType)
		{
			XmlSchemaType schemaType = baseType.SchemaType;
			if (this.TypeCode != baseType.TypeCode)
			{
				if (baseType.IsStrict)
				{
					return false;
				}
				XmlSchemaType builtInSimpleType = XmlSchemaType.GetBuiltInSimpleType(baseType.TypeCode);
				return (builtInSimpleType == null || schemaType == builtInSimpleType) && XmlQueryType.s_typeCodeDerivation[this.TypeCode, baseType.TypeCode];
			}
			else
			{
				if (baseType.IsStrict)
				{
					return this.IsStrict && this.SchemaType == schemaType;
				}
				return (this.IsNotRtf || !baseType.IsNotRtf) && this.NameTest.IsSubsetOf(baseType.NameTest) && (schemaType == XmlSchemaComplexType.AnyType || XmlSchemaType.IsDerivedFrom(this.SchemaType, schemaType, XmlSchemaDerivationMethod.Empty)) && (!this.IsNillable || baseType.IsNillable);
			}
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x001429D0 File Offset: 0x001415D0
		private bool HasIntersectionItemType(XmlQueryType other)
		{
			if (this.TypeCode == other.TypeCode && (this.NodeKinds & (XmlNodeKindFlags.Document | XmlNodeKindFlags.Element | XmlNodeKindFlags.Attribute)) != XmlNodeKindFlags.None)
			{
				return this.TypeCode == XmlTypeCode.Node || (this.NameTest.HasIntersection(other.NameTest) && (XmlSchemaType.IsDerivedFrom(this.SchemaType, other.SchemaType, XmlSchemaDerivationMethod.Empty) || XmlSchemaType.IsDerivedFrom(other.SchemaType, this.SchemaType, XmlSchemaDerivationMethod.Empty)));
			}
			return this.IsSubtypeOf(other) || other.IsSubtypeOf(this);
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x00142A58 File Offset: 0x00141658
		private string ItemTypeToString(bool isXQ)
		{
			string text;
			if (this.IsNode)
			{
				text = XmlQueryType.s_typeNames[(int)this.TypeCode];
				XmlTypeCode typeCode = this.TypeCode;
				if (typeCode != XmlTypeCode.Document)
				{
					if (typeCode - XmlTypeCode.Element > 1)
					{
						goto IL_B0;
					}
				}
				else if (isXQ)
				{
					text = text + "{(element" + this.NameAndType(true) + "?&text?&comment?&processing-instruction?)*}";
					goto IL_B0;
				}
				text += this.NameAndType(isXQ);
			}
			else if (this.SchemaType != XmlSchemaComplexType.AnyType)
			{
				if (this.SchemaType.QualifiedName.IsEmpty)
				{
					text = "<:" + XmlQueryType.s_typeNames[(int)this.TypeCode];
				}
				else
				{
					text = XmlQueryType.QNameToString(this.SchemaType.QualifiedName);
				}
			}
			else
			{
				text = XmlQueryType.s_typeNames[(int)this.TypeCode];
			}
			IL_B0:
			if (!isXQ && this.IsStrict)
			{
				text += "=";
			}
			return text;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x00142B30 File Offset: 0x00141730
		private string NameAndType(bool isXQ)
		{
			string text = this.NameTest.ToString();
			string text2 = "*";
			if (this.SchemaType.QualifiedName.IsEmpty)
			{
				text2 = "typeof(" + text + ")";
			}
			else if (isXQ || (this.SchemaType != XmlSchemaComplexType.AnyType && this.SchemaType != DatatypeImplementation.AnySimpleType))
			{
				text2 = XmlQueryType.QNameToString(this.SchemaType.QualifiedName);
			}
			if (this.IsNillable)
			{
				text2 += " nillable";
			}
			if (text == "*" && text2 == "*")
			{
				return "";
			}
			return string.Concat(new string[]
			{
				"(",
				text,
				", ",
				text2,
				")"
			});
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x00142C04 File Offset: 0x00141804
		private static string QNameToString(XmlQualifiedName name)
		{
			if (name.IsEmpty)
			{
				return "*";
			}
			if (name.Namespace.Length == 0)
			{
				return name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return "xs:" + name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2003/11/xpath-datatypes")
			{
				return "xdt:" + name.Name;
			}
			return "{" + name.Namespace + "}" + name.Name;
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x00142C94 File Offset: 0x00141894
		private static XmlQueryType.BitMatrix CreateTypeCodeDerivation()
		{
			XmlQueryType.BitMatrix bitMatrix = new XmlQueryType.BitMatrix(XmlQueryType.s_baseTypeCodes.Length);
			for (int i = 0; i < XmlQueryType.s_baseTypeCodes.Length; i++)
			{
				int num = i;
				for (;;)
				{
					bitMatrix[i, num] = true;
					if (XmlQueryType.s_baseTypeCodes[num] == (XmlTypeCode)num)
					{
						break;
					}
					num = (int)XmlQueryType.s_baseTypeCodes[num];
				}
			}
			return bitMatrix;
		}

		// Token: 0x040016C3 RID: 5827
		private int _hashCode;

		// Token: 0x040016C4 RID: 5828
		private static readonly XmlQueryType.TypeFlags[] s_typeCodeToFlags = new XmlQueryType.TypeFlags[]
		{
			(XmlQueryType.TypeFlags)7,
			XmlQueryType.TypeFlags.None,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsNode,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			(XmlQueryType.TypeFlags)6,
			XmlQueryType.TypeFlags.IsAtomicValue,
			XmlQueryType.TypeFlags.IsAtomicValue
		};

		// Token: 0x040016C5 RID: 5829
		private static readonly XmlTypeCode[] s_baseTypeCodes = new XmlTypeCode[]
		{
			XmlTypeCode.None,
			XmlTypeCode.Item,
			XmlTypeCode.Item,
			XmlTypeCode.Node,
			XmlTypeCode.Node,
			XmlTypeCode.Node,
			XmlTypeCode.Node,
			XmlTypeCode.Node,
			XmlTypeCode.Node,
			XmlTypeCode.Node,
			XmlTypeCode.Item,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.AnyAtomicType,
			XmlTypeCode.String,
			XmlTypeCode.NormalizedString,
			XmlTypeCode.Token,
			XmlTypeCode.Token,
			XmlTypeCode.Token,
			XmlTypeCode.Name,
			XmlTypeCode.NCName,
			XmlTypeCode.NCName,
			XmlTypeCode.NCName,
			XmlTypeCode.Decimal,
			XmlTypeCode.Integer,
			XmlTypeCode.NonPositiveInteger,
			XmlTypeCode.Integer,
			XmlTypeCode.Long,
			XmlTypeCode.Int,
			XmlTypeCode.Short,
			XmlTypeCode.Integer,
			XmlTypeCode.NonNegativeInteger,
			XmlTypeCode.UnsignedLong,
			XmlTypeCode.UnsignedInt,
			XmlTypeCode.UnsignedShort,
			XmlTypeCode.NonNegativeInteger,
			XmlTypeCode.Duration,
			XmlTypeCode.Duration
		};

		// Token: 0x040016C6 RID: 5830
		private static readonly string[] s_typeNames = new string[]
		{
			"none",
			"item",
			"node",
			"document",
			"element",
			"attribute",
			"namespace",
			"processing-instruction",
			"comment",
			"text",
			"xdt:anyAtomicType",
			"xdt:untypedAtomic",
			"xs:string",
			"xs:boolean",
			"xs:decimal",
			"xs:float",
			"xs:double",
			"xs:duration",
			"xs:dateTime",
			"xs:time",
			"xs:date",
			"xs:gYearMonth",
			"xs:gYear",
			"xs:gMonthDay",
			"xs:gDay",
			"xs:gMonth",
			"xs:hexBinary",
			"xs:base64Binary",
			"xs:anyUri",
			"xs:QName",
			"xs:NOTATION",
			"xs:normalizedString",
			"xs:token",
			"xs:language",
			"xs:NMTOKEN",
			"xs:Name",
			"xs:NCName",
			"xs:ID",
			"xs:IDREF",
			"xs:ENTITY",
			"xs:integer",
			"xs:nonPositiveInteger",
			"xs:negativeInteger",
			"xs:long",
			"xs:int",
			"xs:short",
			"xs:byte",
			"xs:nonNegativeInteger",
			"xs:unsignedLong",
			"xs:unsignedInt",
			"xs:unsignedShort",
			"xs:unsignedByte",
			"xs:positiveInteger",
			"xdt:yearMonthDuration",
			"xdt:dayTimeDuration"
		};

		// Token: 0x040016C7 RID: 5831
		private static readonly XmlQueryType.BitMatrix s_typeCodeDerivation = XmlQueryType.CreateTypeCodeDerivation();

		// Token: 0x020003F4 RID: 1012
		private enum TypeFlags
		{
			// Token: 0x040016C9 RID: 5833
			None,
			// Token: 0x040016CA RID: 5834
			IsNode,
			// Token: 0x040016CB RID: 5835
			IsAtomicValue,
			// Token: 0x040016CC RID: 5836
			IsNumeric = 4
		}

		// Token: 0x020003F5 RID: 1013
		private sealed class BitMatrix
		{
			// Token: 0x060029C3 RID: 10691 RVA: 0x00142F1F File Offset: 0x00141B1F
			public BitMatrix(int count)
			{
				this._bits = new ulong[count];
			}

			// Token: 0x17000C29 RID: 3113
			public bool this[int index1, int index2]
			{
				get
				{
					return (this._bits[index1] & 1UL << index2) > 0UL;
				}
				set
				{
					if (value)
					{
						this._bits[index1] |= 1UL << index2;
						return;
					}
					this._bits[index1] &= ~(1UL << index2);
				}
			}

			// Token: 0x17000C2A RID: 3114
			public bool this[XmlTypeCode index1, XmlTypeCode index2]
			{
				get
				{
					return this[(int)index1, (int)index2];
				}
			}

			// Token: 0x040016CD RID: 5837
			private readonly ulong[] _bits;
		}
	}
}
