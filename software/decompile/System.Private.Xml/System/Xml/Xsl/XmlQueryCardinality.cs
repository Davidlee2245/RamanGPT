using System;
using System.IO;

namespace System.Xml.Xsl
{
	// Token: 0x020003F2 RID: 1010
	internal struct XmlQueryCardinality
	{
		// Token: 0x06002988 RID: 10632 RVA: 0x001419C6 File Offset: 0x001405C6
		private XmlQueryCardinality(int value)
		{
			this._value = value;
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06002989 RID: 10633 RVA: 0x001419CF File Offset: 0x001405CF
		public static XmlQueryCardinality None
		{
			get
			{
				return new XmlQueryCardinality(0);
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x0600298A RID: 10634 RVA: 0x001419D7 File Offset: 0x001405D7
		public static XmlQueryCardinality Zero
		{
			get
			{
				return new XmlQueryCardinality(1);
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x0600298B RID: 10635 RVA: 0x001419DF File Offset: 0x001405DF
		public static XmlQueryCardinality One
		{
			get
			{
				return new XmlQueryCardinality(2);
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x0600298C RID: 10636 RVA: 0x001419E7 File Offset: 0x001405E7
		public static XmlQueryCardinality ZeroOrOne
		{
			get
			{
				return new XmlQueryCardinality(3);
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x0600298D RID: 10637 RVA: 0x001419EF File Offset: 0x001405EF
		public static XmlQueryCardinality More
		{
			get
			{
				return new XmlQueryCardinality(4);
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x0600298E RID: 10638 RVA: 0x001419F7 File Offset: 0x001405F7
		public static XmlQueryCardinality NotOne
		{
			get
			{
				return new XmlQueryCardinality(5);
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x0600298F RID: 10639 RVA: 0x001419FF File Offset: 0x001405FF
		public static XmlQueryCardinality OneOrMore
		{
			get
			{
				return new XmlQueryCardinality(6);
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06002990 RID: 10640 RVA: 0x00141A07 File Offset: 0x00140607
		public static XmlQueryCardinality ZeroOrMore
		{
			get
			{
				return new XmlQueryCardinality(7);
			}
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x00141A0F File Offset: 0x0014060F
		public bool Equals(XmlQueryCardinality other)
		{
			return this._value == other._value;
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x00141A0F File Offset: 0x0014060F
		public static bool operator ==(XmlQueryCardinality left, XmlQueryCardinality right)
		{
			return left._value == right._value;
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x00141A1F File Offset: 0x0014061F
		public static bool operator !=(XmlQueryCardinality left, XmlQueryCardinality right)
		{
			return left._value != right._value;
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x00141A32 File Offset: 0x00140632
		public override bool Equals(object other)
		{
			return other is XmlQueryCardinality && this.Equals((XmlQueryCardinality)other);
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x00141A4A File Offset: 0x0014064A
		public override int GetHashCode()
		{
			return this._value;
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x00141A52 File Offset: 0x00140652
		public static XmlQueryCardinality operator |(XmlQueryCardinality left, XmlQueryCardinality right)
		{
			return new XmlQueryCardinality(left._value | right._value);
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x00141A66 File Offset: 0x00140666
		public static XmlQueryCardinality operator *(XmlQueryCardinality left, XmlQueryCardinality right)
		{
			return XmlQueryCardinality.s_cardinalityProduct[left._value, right._value];
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x00141A7E File Offset: 0x0014067E
		public static XmlQueryCardinality operator +(XmlQueryCardinality left, XmlQueryCardinality right)
		{
			return XmlQueryCardinality.s_cardinalitySum[left._value, right._value];
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x00141A96 File Offset: 0x00140696
		public static bool operator <=(XmlQueryCardinality left, XmlQueryCardinality right)
		{
			return (left._value & ~right._value) == 0;
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x00141AA9 File Offset: 0x001406A9
		public XmlQueryCardinality AtMost()
		{
			return new XmlQueryCardinality(this._value | this._value >> 1 | this._value >> 2);
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x00141AC8 File Offset: 0x001406C8
		public bool NeverSubset(XmlQueryCardinality other)
		{
			return this._value != 0 && (this._value & other._value) == 0;
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x00141AE4 File Offset: 0x001406E4
		public string ToString(string format)
		{
			if (format == "S")
			{
				return XmlQueryCardinality.s_serialized[this._value];
			}
			return this.ToString();
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x00141B0C File Offset: 0x0014070C
		public override string ToString()
		{
			return XmlQueryCardinality.s_toString[this._value];
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x00141B1A File Offset: 0x0014071A
		public void GetObjectData(BinaryWriter writer)
		{
			writer.Write((byte)this._value);
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x00141B29 File Offset: 0x00140729
		public XmlQueryCardinality(BinaryReader reader)
		{
			this = new XmlQueryCardinality((int)reader.ReadByte());
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x00141B38 File Offset: 0x00140738
		// Note: this type is marked as 'beforefieldinit'.
		static XmlQueryCardinality()
		{
			XmlQueryCardinality[,] array = new XmlQueryCardinality[8, 8];
			array[0, 0] = XmlQueryCardinality.None;
			array[0, 1] = XmlQueryCardinality.Zero;
			array[0, 2] = XmlQueryCardinality.None;
			array[0, 3] = XmlQueryCardinality.Zero;
			array[0, 4] = XmlQueryCardinality.None;
			array[0, 5] = XmlQueryCardinality.Zero;
			array[0, 6] = XmlQueryCardinality.None;
			array[0, 7] = XmlQueryCardinality.Zero;
			array[1, 0] = XmlQueryCardinality.Zero;
			array[1, 1] = XmlQueryCardinality.Zero;
			array[1, 2] = XmlQueryCardinality.Zero;
			array[1, 3] = XmlQueryCardinality.Zero;
			array[1, 4] = XmlQueryCardinality.Zero;
			array[1, 5] = XmlQueryCardinality.Zero;
			array[1, 6] = XmlQueryCardinality.Zero;
			array[1, 7] = XmlQueryCardinality.Zero;
			array[2, 0] = XmlQueryCardinality.None;
			array[2, 1] = XmlQueryCardinality.Zero;
			array[2, 2] = XmlQueryCardinality.One;
			array[2, 3] = XmlQueryCardinality.ZeroOrOne;
			array[2, 4] = XmlQueryCardinality.More;
			array[2, 5] = XmlQueryCardinality.NotOne;
			array[2, 6] = XmlQueryCardinality.OneOrMore;
			array[2, 7] = XmlQueryCardinality.ZeroOrMore;
			array[3, 0] = XmlQueryCardinality.Zero;
			array[3, 1] = XmlQueryCardinality.Zero;
			array[3, 2] = XmlQueryCardinality.ZeroOrOne;
			array[3, 3] = XmlQueryCardinality.ZeroOrOne;
			array[3, 4] = XmlQueryCardinality.NotOne;
			array[3, 5] = XmlQueryCardinality.NotOne;
			array[3, 6] = XmlQueryCardinality.ZeroOrMore;
			array[3, 7] = XmlQueryCardinality.ZeroOrMore;
			array[4, 0] = XmlQueryCardinality.None;
			array[4, 1] = XmlQueryCardinality.Zero;
			array[4, 2] = XmlQueryCardinality.More;
			array[4, 3] = XmlQueryCardinality.NotOne;
			array[4, 4] = XmlQueryCardinality.More;
			array[4, 5] = XmlQueryCardinality.NotOne;
			array[4, 6] = XmlQueryCardinality.More;
			array[4, 7] = XmlQueryCardinality.NotOne;
			array[5, 0] = XmlQueryCardinality.Zero;
			array[5, 1] = XmlQueryCardinality.Zero;
			array[5, 2] = XmlQueryCardinality.NotOne;
			array[5, 3] = XmlQueryCardinality.NotOne;
			array[5, 4] = XmlQueryCardinality.NotOne;
			array[5, 5] = XmlQueryCardinality.NotOne;
			array[5, 6] = XmlQueryCardinality.NotOne;
			array[5, 7] = XmlQueryCardinality.NotOne;
			array[6, 0] = XmlQueryCardinality.None;
			array[6, 1] = XmlQueryCardinality.Zero;
			array[6, 2] = XmlQueryCardinality.OneOrMore;
			array[6, 3] = XmlQueryCardinality.ZeroOrMore;
			array[6, 4] = XmlQueryCardinality.More;
			array[6, 5] = XmlQueryCardinality.NotOne;
			array[6, 6] = XmlQueryCardinality.OneOrMore;
			array[6, 7] = XmlQueryCardinality.ZeroOrMore;
			array[7, 0] = XmlQueryCardinality.Zero;
			array[7, 1] = XmlQueryCardinality.Zero;
			array[7, 2] = XmlQueryCardinality.ZeroOrMore;
			array[7, 3] = XmlQueryCardinality.ZeroOrMore;
			array[7, 4] = XmlQueryCardinality.NotOne;
			array[7, 5] = XmlQueryCardinality.NotOne;
			array[7, 6] = XmlQueryCardinality.ZeroOrMore;
			array[7, 7] = XmlQueryCardinality.ZeroOrMore;
			XmlQueryCardinality.s_cardinalityProduct = array;
			XmlQueryCardinality[,] array2 = new XmlQueryCardinality[8, 8];
			array2[0, 0] = XmlQueryCardinality.None;
			array2[0, 1] = XmlQueryCardinality.Zero;
			array2[0, 2] = XmlQueryCardinality.One;
			array2[0, 3] = XmlQueryCardinality.ZeroOrOne;
			array2[0, 4] = XmlQueryCardinality.More;
			array2[0, 5] = XmlQueryCardinality.NotOne;
			array2[0, 6] = XmlQueryCardinality.OneOrMore;
			array2[0, 7] = XmlQueryCardinality.ZeroOrMore;
			array2[1, 0] = XmlQueryCardinality.Zero;
			array2[1, 1] = XmlQueryCardinality.Zero;
			array2[1, 2] = XmlQueryCardinality.One;
			array2[1, 3] = XmlQueryCardinality.ZeroOrOne;
			array2[1, 4] = XmlQueryCardinality.More;
			array2[1, 5] = XmlQueryCardinality.NotOne;
			array2[1, 6] = XmlQueryCardinality.OneOrMore;
			array2[1, 7] = XmlQueryCardinality.ZeroOrMore;
			array2[2, 0] = XmlQueryCardinality.One;
			array2[2, 1] = XmlQueryCardinality.One;
			array2[2, 2] = XmlQueryCardinality.More;
			array2[2, 3] = XmlQueryCardinality.OneOrMore;
			array2[2, 4] = XmlQueryCardinality.More;
			array2[2, 5] = XmlQueryCardinality.OneOrMore;
			array2[2, 6] = XmlQueryCardinality.More;
			array2[2, 7] = XmlQueryCardinality.OneOrMore;
			array2[3, 0] = XmlQueryCardinality.ZeroOrOne;
			array2[3, 1] = XmlQueryCardinality.ZeroOrOne;
			array2[3, 2] = XmlQueryCardinality.OneOrMore;
			array2[3, 3] = XmlQueryCardinality.ZeroOrMore;
			array2[3, 4] = XmlQueryCardinality.More;
			array2[3, 5] = XmlQueryCardinality.ZeroOrMore;
			array2[3, 6] = XmlQueryCardinality.OneOrMore;
			array2[3, 7] = XmlQueryCardinality.ZeroOrMore;
			array2[4, 0] = XmlQueryCardinality.More;
			array2[4, 1] = XmlQueryCardinality.More;
			array2[4, 2] = XmlQueryCardinality.More;
			array2[4, 3] = XmlQueryCardinality.More;
			array2[4, 4] = XmlQueryCardinality.More;
			array2[4, 5] = XmlQueryCardinality.More;
			array2[4, 6] = XmlQueryCardinality.More;
			array2[4, 7] = XmlQueryCardinality.More;
			array2[5, 0] = XmlQueryCardinality.NotOne;
			array2[5, 1] = XmlQueryCardinality.NotOne;
			array2[5, 2] = XmlQueryCardinality.OneOrMore;
			array2[5, 3] = XmlQueryCardinality.ZeroOrMore;
			array2[5, 4] = XmlQueryCardinality.More;
			array2[5, 5] = XmlQueryCardinality.NotOne;
			array2[5, 6] = XmlQueryCardinality.OneOrMore;
			array2[5, 7] = XmlQueryCardinality.ZeroOrMore;
			array2[6, 0] = XmlQueryCardinality.OneOrMore;
			array2[6, 1] = XmlQueryCardinality.OneOrMore;
			array2[6, 2] = XmlQueryCardinality.More;
			array2[6, 3] = XmlQueryCardinality.OneOrMore;
			array2[6, 4] = XmlQueryCardinality.More;
			array2[6, 5] = XmlQueryCardinality.OneOrMore;
			array2[6, 6] = XmlQueryCardinality.More;
			array2[6, 7] = XmlQueryCardinality.OneOrMore;
			array2[7, 0] = XmlQueryCardinality.ZeroOrMore;
			array2[7, 1] = XmlQueryCardinality.ZeroOrMore;
			array2[7, 2] = XmlQueryCardinality.OneOrMore;
			array2[7, 3] = XmlQueryCardinality.ZeroOrMore;
			array2[7, 4] = XmlQueryCardinality.More;
			array2[7, 5] = XmlQueryCardinality.ZeroOrMore;
			array2[7, 6] = XmlQueryCardinality.OneOrMore;
			array2[7, 7] = XmlQueryCardinality.ZeroOrMore;
			XmlQueryCardinality.s_cardinalitySum = array2;
			XmlQueryCardinality.s_toString = new string[]
			{
				"",
				"?",
				"",
				"?",
				"+",
				"*",
				"+",
				"*"
			};
			XmlQueryCardinality.s_serialized = new string[]
			{
				"None",
				"Zero",
				"One",
				"ZeroOrOne",
				"More",
				"NotOne",
				"OneOrMore",
				"ZeroOrMore"
			};
		}

		// Token: 0x040016BE RID: 5822
		private readonly int _value;

		// Token: 0x040016BF RID: 5823
		private static readonly XmlQueryCardinality[,] s_cardinalityProduct;

		// Token: 0x040016C0 RID: 5824
		private static readonly XmlQueryCardinality[,] s_cardinalitySum;

		// Token: 0x040016C1 RID: 5825
		private static readonly string[] s_toString;

		// Token: 0x040016C2 RID: 5826
		private static readonly string[] s_serialized;
	}
}
