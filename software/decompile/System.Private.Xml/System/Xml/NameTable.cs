using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Xml
{
	// Token: 0x020000E7 RID: 231
	[NullableContext(1)]
	[Nullable(0)]
	public class NameTable : XmlNameTable
	{
		// Token: 0x06000B37 RID: 2871 RVA: 0x0009AB3D File Offset: 0x0009973D
		public NameTable()
		{
			this._mask = 31;
			this._entries = new NameTable.Entry[this._mask + 1];
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0009AB60 File Offset: 0x00099760
		public override string Add(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (key.Length == 0)
			{
				return string.Empty;
			}
			int num = NameTable.ComputeHash32(key);
			for (NameTable.Entry entry = this._entries[num & this._mask]; entry != null; entry = entry.next)
			{
				if (entry.hashCode == num && entry.str.Equals(key))
				{
					return entry.str;
				}
			}
			return this.AddEntry(key, num);
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0009ABD4 File Offset: 0x000997D4
		public override string Add(char[] key, int start, int len)
		{
			if (len == 0)
			{
				return string.Empty;
			}
			if (start >= key.Length || start < 0 || (long)start + (long)len > (long)key.Length)
			{
				throw new IndexOutOfRangeException();
			}
			if (len < 0)
			{
				throw new ArgumentOutOfRangeException("len");
			}
			int num = NameTable.ComputeHash32(key, start, len);
			for (NameTable.Entry entry = this._entries[num & this._mask]; entry != null; entry = entry.next)
			{
				if (entry.hashCode == num && NameTable.TextEquals(entry.str, key, start, len))
				{
					return entry.str;
				}
			}
			return this.AddEntry(new string(key, start, len), num);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0009AC68 File Offset: 0x00099868
		[return: Nullable(2)]
		public override string Get(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				return string.Empty;
			}
			int num = NameTable.ComputeHash32(value);
			for (NameTable.Entry entry = this._entries[num & this._mask]; entry != null; entry = entry.next)
			{
				if (entry.hashCode == num && entry.str.Equals(value))
				{
					return entry.str;
				}
			}
			return null;
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0009ACD4 File Offset: 0x000998D4
		[return: Nullable(2)]
		public override string Get(char[] key, int start, int len)
		{
			if (len == 0)
			{
				return string.Empty;
			}
			if (start >= key.Length || start < 0 || (long)start + (long)len > (long)key.Length)
			{
				throw new IndexOutOfRangeException();
			}
			if (len < 0)
			{
				return null;
			}
			int num = NameTable.ComputeHash32(key, start, len);
			for (NameTable.Entry entry = this._entries[num & this._mask]; entry != null; entry = entry.next)
			{
				if (entry.hashCode == num && NameTable.TextEquals(entry.str, key, start, len))
				{
					return entry.str;
				}
			}
			return null;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0009AD54 File Offset: 0x00099954
		internal string GetOrAddEntry(string str, int hashCode)
		{
			for (NameTable.Entry entry = this._entries[hashCode & this._mask]; entry != null; entry = entry.next)
			{
				if (entry.hashCode == hashCode && entry.str.Equals(str))
				{
					return entry.str;
				}
			}
			return this.AddEntry(str, hashCode);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0009ADA4 File Offset: 0x000999A4
		internal static int ComputeHash32(string key)
		{
			ReadOnlySpan<byte> data = MemoryMarshal.AsBytes<char>(key.AsSpan());
			return Marvin.ComputeHash32(data, Marvin.DefaultSeed);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0009ADC8 File Offset: 0x000999C8
		private string AddEntry(string str, int hashCode)
		{
			int num = hashCode & this._mask;
			NameTable.Entry entry = new NameTable.Entry(str, hashCode, this._entries[num]);
			this._entries[num] = entry;
			int count = this._count;
			this._count = count + 1;
			if (count == this._mask)
			{
				this.Grow();
			}
			return entry.str;
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0009AE1C File Offset: 0x00099A1C
		private void Grow()
		{
			int num = this._mask * 2 + 1;
			NameTable.Entry[] entries = this._entries;
			NameTable.Entry[] array = new NameTable.Entry[num + 1];
			foreach (NameTable.Entry entry in entries)
			{
				while (entry != null)
				{
					int num2 = entry.hashCode & num;
					NameTable.Entry next = entry.next;
					entry.next = array[num2];
					array[num2] = entry;
					entry = next;
				}
			}
			this._entries = array;
			this._mask = num;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0009AE94 File Offset: 0x00099A94
		private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length)
		{
			if (str1.Length != str2Length)
			{
				return false;
			}
			for (int i = 0; i < str1.Length; i++)
			{
				if (str1[i] != str2[str2Start + i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0009AED0 File Offset: 0x00099AD0
		private static int ComputeHash32(char[] key, int start, int len)
		{
			ReadOnlySpan<byte> data = MemoryMarshal.AsBytes<char>(new ReadOnlySpan<char>(key, start, len));
			return Marvin.ComputeHash32(data, Marvin.DefaultSeed);
		}

		// Token: 0x040004B0 RID: 1200
		private NameTable.Entry[] _entries;

		// Token: 0x040004B1 RID: 1201
		private int _count;

		// Token: 0x040004B2 RID: 1202
		private int _mask;

		// Token: 0x020000E8 RID: 232
		private class Entry
		{
			// Token: 0x06000B42 RID: 2882 RVA: 0x0009AEF6 File Offset: 0x00099AF6
			internal Entry(string str, int hashCode, NameTable.Entry next)
			{
				this.str = str;
				this.hashCode = hashCode;
				this.next = next;
			}

			// Token: 0x040004B3 RID: 1203
			internal string str;

			// Token: 0x040004B4 RID: 1204
			internal int hashCode;

			// Token: 0x040004B5 RID: 1205
			internal NameTable.Entry next;
		}
	}
}
