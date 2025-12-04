using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace dnlib.DotNet
{
	// Token: 0x02000159 RID: 345
	[DebuggerDisplay("{String}")]
	public sealed class UTF8String : IEquatable<UTF8String>, IComparable<UTF8String>
	{
		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x000314E0 File Offset: 0x0002F6E0
		public string String
		{
			get
			{
				if (this.asString == null)
				{
					this.asString = UTF8String.ConvertFromUTF8(this.data);
				}
				return this.asString;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x00031501 File Offset: 0x0002F701
		public byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x00031509 File Offset: 0x0002F709
		public int Length
		{
			get
			{
				return this.String.Length;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060012AF RID: 4783 RVA: 0x00031516 File Offset: 0x0002F716
		public int DataLength
		{
			get
			{
				if (this.data != null)
				{
					return this.data.Length;
				}
				return 0;
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x0003152A File Offset: 0x0002F72A
		public static bool IsNull(UTF8String utf8)
		{
			return utf8 == null || utf8.data == null;
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x0003153A File Offset: 0x0002F73A
		public static bool IsNullOrEmpty(UTF8String utf8)
		{
			return utf8 == null || utf8.data == null || utf8.data.Length == 0;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00031553 File Offset: 0x0002F753
		public static implicit operator string(UTF8String s)
		{
			return UTF8String.ToSystemString(s);
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x0003155B File Offset: 0x0002F75B
		public static implicit operator UTF8String(string s)
		{
			if (s != null)
			{
				return new UTF8String(s);
			}
			return null;
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00031568 File Offset: 0x0002F768
		public static string ToSystemString(UTF8String utf8)
		{
			if (utf8 == null || utf8.data == null)
			{
				return null;
			}
			if (utf8.data.Length == 0)
			{
				return string.Empty;
			}
			return utf8.String;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0003158C File Offset: 0x0002F78C
		public static string ToSystemStringOrEmpty(UTF8String utf8)
		{
			return UTF8String.ToSystemString(utf8) ?? string.Empty;
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0003159D File Offset: 0x0002F79D
		public static int GetHashCode(UTF8String utf8)
		{
			if (UTF8String.IsNullOrEmpty(utf8))
			{
				return 0;
			}
			return Utils.GetHashCode(utf8.data);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000315B4 File Offset: 0x0002F7B4
		public int CompareTo(UTF8String other)
		{
			return UTF8String.CompareTo(this, other);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x000315BD File Offset: 0x0002F7BD
		public static int CompareTo(UTF8String a, UTF8String b)
		{
			return Utils.CompareTo((a != null) ? a.data : null, (b != null) ? b.data : null);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000315DC File Offset: 0x0002F7DC
		public static int CaseInsensitiveCompareTo(UTF8String a, UTF8String b)
		{
			if (a == b)
			{
				return 0;
			}
			string text = UTF8String.ToSystemString(a);
			string text2 = UTF8String.ToSystemString(b);
			if (text == text2)
			{
				return 0;
			}
			if (text == null)
			{
				return -1;
			}
			if (text2 == null)
			{
				return 1;
			}
			return StringComparer.OrdinalIgnoreCase.Compare(text, text2);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00031619 File Offset: 0x0002F819
		public static bool CaseInsensitiveEquals(UTF8String a, UTF8String b)
		{
			return UTF8String.CaseInsensitiveCompareTo(a, b) == 0;
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00031625 File Offset: 0x0002F825
		public static bool operator ==(UTF8String left, UTF8String right)
		{
			return UTF8String.CompareTo(left, right) == 0;
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00031631 File Offset: 0x0002F831
		public static bool operator ==(UTF8String left, string right)
		{
			return UTF8String.ToSystemString(left) == right;
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0003163F File Offset: 0x0002F83F
		public static bool operator ==(string left, UTF8String right)
		{
			return left == UTF8String.ToSystemString(right);
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0003164D File Offset: 0x0002F84D
		public static bool operator !=(UTF8String left, UTF8String right)
		{
			return UTF8String.CompareTo(left, right) != 0;
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00031659 File Offset: 0x0002F859
		public static bool operator !=(UTF8String left, string right)
		{
			return UTF8String.ToSystemString(left) != right;
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00031667 File Offset: 0x0002F867
		public static bool operator !=(string left, UTF8String right)
		{
			return left != UTF8String.ToSystemString(right);
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00031675 File Offset: 0x0002F875
		public static bool operator >(UTF8String left, UTF8String right)
		{
			return UTF8String.CompareTo(left, right) > 0;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00031681 File Offset: 0x0002F881
		public static bool operator <(UTF8String left, UTF8String right)
		{
			return UTF8String.CompareTo(left, right) < 0;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0003168D File Offset: 0x0002F88D
		public static bool operator >=(UTF8String left, UTF8String right)
		{
			return UTF8String.CompareTo(left, right) >= 0;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0003169C File Offset: 0x0002F89C
		public static bool operator <=(UTF8String left, UTF8String right)
		{
			return UTF8String.CompareTo(left, right) <= 0;
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x000316AB File Offset: 0x0002F8AB
		public UTF8String(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x000316BA File Offset: 0x0002F8BA
		public UTF8String(string s) : this((s == null) ? null : Encoding.UTF8.GetBytes(s))
		{
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x000316D4 File Offset: 0x0002F8D4
		private static string ConvertFromUTF8(byte[] data)
		{
			if (data == null)
			{
				return null;
			}
			try
			{
				return Encoding.UTF8.GetString(data);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x0003170C File Offset: 0x0002F90C
		public static bool Equals(UTF8String a, UTF8String b)
		{
			return UTF8String.CompareTo(a, b) == 0;
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00031718 File Offset: 0x0002F918
		public bool Equals(UTF8String other)
		{
			return UTF8String.CompareTo(this, other) == 0;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00031724 File Offset: 0x0002F924
		public override bool Equals(object obj)
		{
			UTF8String utf8String = obj as UTF8String;
			return utf8String != null && UTF8String.CompareTo(this, utf8String) == 0;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00031747 File Offset: 0x0002F947
		public bool Contains(string value)
		{
			return this.String.Contains(value);
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00031755 File Offset: 0x0002F955
		public bool EndsWith(string value)
		{
			return this.String.EndsWith(value);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00031763 File Offset: 0x0002F963
		public bool EndsWith(string value, bool ignoreCase, CultureInfo culture)
		{
			return this.String.EndsWith(value, ignoreCase, culture);
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00031773 File Offset: 0x0002F973
		public bool EndsWith(string value, StringComparison comparisonType)
		{
			return this.String.EndsWith(value, comparisonType);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00031782 File Offset: 0x0002F982
		public bool StartsWith(string value)
		{
			return this.String.StartsWith(value);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00031790 File Offset: 0x0002F990
		public bool StartsWith(string value, bool ignoreCase, CultureInfo culture)
		{
			return this.String.StartsWith(value, ignoreCase, culture);
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000317A0 File Offset: 0x0002F9A0
		public bool StartsWith(string value, StringComparison comparisonType)
		{
			return this.String.StartsWith(value, comparisonType);
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x000317AF File Offset: 0x0002F9AF
		public int CompareTo(string strB)
		{
			return this.String.CompareTo(strB);
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000317BD File Offset: 0x0002F9BD
		public int IndexOf(char value)
		{
			return this.String.IndexOf(value);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x000317CB File Offset: 0x0002F9CB
		public int IndexOf(char value, int startIndex)
		{
			return this.String.IndexOf(value, startIndex);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x000317DA File Offset: 0x0002F9DA
		public int IndexOf(char value, int startIndex, int count)
		{
			return this.String.IndexOf(value, startIndex, count);
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x000317EA File Offset: 0x0002F9EA
		public int IndexOf(string value)
		{
			return this.String.IndexOf(value);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x000317F8 File Offset: 0x0002F9F8
		public int IndexOf(string value, int startIndex)
		{
			return this.String.IndexOf(value, startIndex);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00031807 File Offset: 0x0002FA07
		public int IndexOf(string value, int startIndex, int count)
		{
			return this.String.IndexOf(value, startIndex, count);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x00031817 File Offset: 0x0002FA17
		public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
		{
			return this.String.IndexOf(value, startIndex, count, comparisonType);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x00031829 File Offset: 0x0002FA29
		public int IndexOf(string value, int startIndex, StringComparison comparisonType)
		{
			return this.String.IndexOf(value, startIndex, comparisonType);
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00031839 File Offset: 0x0002FA39
		public int IndexOf(string value, StringComparison comparisonType)
		{
			return this.String.IndexOf(value, comparisonType);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00031848 File Offset: 0x0002FA48
		public int LastIndexOf(char value)
		{
			return this.String.LastIndexOf(value);
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x00031856 File Offset: 0x0002FA56
		public int LastIndexOf(char value, int startIndex)
		{
			return this.String.LastIndexOf(value, startIndex);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00031865 File Offset: 0x0002FA65
		public int LastIndexOf(char value, int startIndex, int count)
		{
			return this.String.LastIndexOf(value, startIndex, count);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00031875 File Offset: 0x0002FA75
		public int LastIndexOf(string value)
		{
			return this.String.LastIndexOf(value);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00031883 File Offset: 0x0002FA83
		public int LastIndexOf(string value, int startIndex)
		{
			return this.String.LastIndexOf(value, startIndex);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00031892 File Offset: 0x0002FA92
		public int LastIndexOf(string value, int startIndex, int count)
		{
			return this.String.LastIndexOf(value, startIndex, count);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x000318A2 File Offset: 0x0002FAA2
		public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
		{
			return this.String.LastIndexOf(value, startIndex, count, comparisonType);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x000318B4 File Offset: 0x0002FAB4
		public int LastIndexOf(string value, int startIndex, StringComparison comparisonType)
		{
			return this.String.LastIndexOf(value, startIndex, comparisonType);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000318C4 File Offset: 0x0002FAC4
		public int LastIndexOf(string value, StringComparison comparisonType)
		{
			return this.String.LastIndexOf(value, comparisonType);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x000318D3 File Offset: 0x0002FAD3
		public UTF8String Insert(int startIndex, string value)
		{
			return new UTF8String(this.String.Insert(startIndex, value));
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000318E7 File Offset: 0x0002FAE7
		public UTF8String Remove(int startIndex)
		{
			return new UTF8String(this.String.Remove(startIndex));
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x000318FA File Offset: 0x0002FAFA
		public UTF8String Remove(int startIndex, int count)
		{
			return new UTF8String(this.String.Remove(startIndex, count));
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0003190E File Offset: 0x0002FB0E
		public UTF8String Replace(char oldChar, char newChar)
		{
			return new UTF8String(this.String.Replace(oldChar, newChar));
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x00031922 File Offset: 0x0002FB22
		public UTF8String Replace(string oldValue, string newValue)
		{
			return new UTF8String(this.String.Replace(oldValue, newValue));
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x00031936 File Offset: 0x0002FB36
		public UTF8String Substring(int startIndex)
		{
			return new UTF8String(this.String.Substring(startIndex));
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00031949 File Offset: 0x0002FB49
		public UTF8String Substring(int startIndex, int length)
		{
			return new UTF8String(this.String.Substring(startIndex, length));
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0003195D File Offset: 0x0002FB5D
		public UTF8String ToLower()
		{
			return new UTF8String(this.String.ToLower());
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0003196F File Offset: 0x0002FB6F
		public UTF8String ToLower(CultureInfo culture)
		{
			return new UTF8String(this.String.ToLower(culture));
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00031982 File Offset: 0x0002FB82
		public UTF8String ToLowerInvariant()
		{
			return new UTF8String(this.String.ToLowerInvariant());
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00031994 File Offset: 0x0002FB94
		public UTF8String ToUpper()
		{
			return new UTF8String(this.String.ToUpper());
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x000319A6 File Offset: 0x0002FBA6
		public UTF8String ToUpper(CultureInfo culture)
		{
			return new UTF8String(this.String.ToUpper(culture));
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x000319B9 File Offset: 0x0002FBB9
		public UTF8String ToUpperInvariant()
		{
			return new UTF8String(this.String.ToUpperInvariant());
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x000319CB File Offset: 0x0002FBCB
		public UTF8String Trim()
		{
			return new UTF8String(this.String.Trim());
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000319DD File Offset: 0x0002FBDD
		public override int GetHashCode()
		{
			return UTF8String.GetHashCode(this);
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x000319E5 File Offset: 0x0002FBE5
		public override string ToString()
		{
			return this.String;
		}

		// Token: 0x0400057E RID: 1406
		public static readonly UTF8String Empty = new UTF8String(string.Empty);

		// Token: 0x0400057F RID: 1407
		private readonly byte[] data;

		// Token: 0x04000580 RID: 1408
		private string asString;
	}
}
