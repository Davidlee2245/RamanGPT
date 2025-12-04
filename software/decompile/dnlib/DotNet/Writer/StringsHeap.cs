using System;
using System.Collections.Generic;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B1 RID: 433
	public sealed class StringsHeap : HeapBase, IOffsetHeap<UTF8String>
	{
		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x00049952 File Offset: 0x00047B52
		public override string Name
		{
			get
			{
				return "#Strings";
			}
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0004995C File Offset: 0x00047B5C
		public void Populate(StringsStream stringsStream)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #Strings when it's read-only");
			}
			if (this.originalData != null)
			{
				throw new InvalidOperationException("Can't call method twice");
			}
			if (this.nextOffset != 1U)
			{
				throw new InvalidOperationException("Add() has already been called");
			}
			if (stringsStream == null || stringsStream.StreamLength == 0U)
			{
				return;
			}
			DataReader dataReader = stringsStream.CreateReader();
			this.originalData = dataReader.ToArray();
			this.nextOffset = (uint)this.originalData.Length;
			this.Populate(ref dataReader);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x000499DC File Offset: 0x00047BDC
		private void Populate(ref DataReader reader)
		{
			reader.Position = 1U;
			while (reader.Position < reader.Length)
			{
				uint position = reader.Position;
				byte[] array = reader.TryReadBytesUntil(0);
				if (array == null)
				{
					break;
				}
				reader.ReadByte();
				if (array.Length != 0)
				{
					UTF8String key = new UTF8String(array);
					if (!this.cachedDict.ContainsKey(key))
					{
						this.cachedDict[key] = position;
					}
				}
			}
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x00049A40 File Offset: 0x00047C40
		internal void AddOptimizedStringsAndSetReadOnly()
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #Strings when it's read-only");
			}
			base.SetReadOnly();
			this.stringsOffsetInfos.Sort(StringsHeap.Comparison_StringsOffsetInfoSorter);
			StringsHeap.StringsOffsetInfo stringsOffsetInfo = null;
			foreach (StringsHeap.StringsOffsetInfo stringsOffsetInfo2 in this.stringsOffsetInfos)
			{
				if (stringsOffsetInfo != null && StringsHeap.EndsWith(stringsOffsetInfo.Value, stringsOffsetInfo2.Value))
				{
					stringsOffsetInfo2.StringsOffset = stringsOffsetInfo.StringsOffset + (uint)(stringsOffsetInfo.Value.Data.Length - stringsOffsetInfo2.Value.Data.Length);
				}
				else
				{
					stringsOffsetInfo2.StringsOffset = this.AddToCache(stringsOffsetInfo2.Value);
				}
				stringsOffsetInfo = stringsOffsetInfo2;
			}
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x00049B0C File Offset: 0x00047D0C
		private static bool EndsWith(UTF8String s, UTF8String value)
		{
			byte[] data = s.Data;
			byte[] data2 = value.Data;
			int num = data.Length - data2.Length;
			if (num < 0)
			{
				return false;
			}
			for (int i = 0; i < data2.Length; i++)
			{
				if (data[num] != data2[i])
				{
					return false;
				}
				num++;
			}
			return true;
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00049B54 File Offset: 0x00047D54
		private static int StringsOffsetInfoSorter(StringsHeap.StringsOffsetInfo a, StringsHeap.StringsOffsetInfo b)
		{
			byte[] data = a.Value.Data;
			byte[] data2 = b.Value.Data;
			int num = data.Length - 1;
			int num2 = data2.Length - 1;
			for (int i = Math.Min(data.Length, data2.Length); i > 0; i--)
			{
				int num3 = (int)(data[num] - data2[num2]);
				if (num3 != 0)
				{
					return num3;
				}
				num--;
				num2--;
			}
			return data2.Length - data.Length;
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x00049BC0 File Offset: 0x00047DC0
		public uint Add(UTF8String s)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #Strings when it's read-only");
			}
			if (UTF8String.IsNullOrEmpty(s))
			{
				return 0U;
			}
			StringsHeap.StringsOffsetInfo stringsOffsetInfo;
			if (this.toStringsOffsetInfo.TryGetValue(s, out stringsOffsetInfo))
			{
				return stringsOffsetInfo.StringsId;
			}
			uint result;
			if (this.cachedDict.TryGetValue(s, out result))
			{
				return result;
			}
			if (Array.IndexOf<byte>(s.Data, 0) >= 0)
			{
				throw new ArgumentException("Strings in the #Strings heap can't contain NUL bytes");
			}
			uint num = this.stringsId;
			this.stringsId = num + 1U;
			stringsOffsetInfo = new StringsHeap.StringsOffsetInfo(s, num);
			this.toStringsOffsetInfo[s] = stringsOffsetInfo;
			this.offsetIdToInfo[stringsOffsetInfo.StringsId] = stringsOffsetInfo;
			this.stringsOffsetInfos.Add(stringsOffsetInfo);
			return stringsOffsetInfo.StringsId;
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x00049C78 File Offset: 0x00047E78
		public uint GetOffset(uint offsetId)
		{
			if (!this.isReadOnly)
			{
				throw new ModuleWriterException("This method can only be called after all strings have been added and this heap is read-only");
			}
			if ((offsetId & 2147483648U) == 0U)
			{
				return offsetId;
			}
			StringsHeap.StringsOffsetInfo stringsOffsetInfo;
			if (this.offsetIdToInfo.TryGetValue(offsetId, out stringsOffsetInfo))
			{
				return stringsOffsetInfo.StringsOffset;
			}
			throw new ArgumentOutOfRangeException("offsetId");
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x00049CC4 File Offset: 0x00047EC4
		public uint Create(UTF8String s)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #Strings when it's read-only");
			}
			if (UTF8String.IsNullOrEmpty(s))
			{
				s = UTF8String.Empty;
			}
			if (Array.IndexOf<byte>(s.Data, 0) >= 0)
			{
				throw new ArgumentException("Strings in the #Strings heap can't contain NUL bytes");
			}
			return this.AddToCache(s);
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x00049D14 File Offset: 0x00047F14
		private uint AddToCache(UTF8String s)
		{
			this.cached.Add(s);
			uint result = this.cachedDict[s] = this.nextOffset;
			this.nextOffset += (uint)(s.Data.Length + 1);
			return result;
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x00049D59 File Offset: 0x00047F59
		public override uint GetRawLength()
		{
			return this.nextOffset;
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x00049D64 File Offset: 0x00047F64
		protected override void WriteToImpl(DataWriter writer)
		{
			if (this.originalData != null)
			{
				writer.WriteBytes(this.originalData);
			}
			else
			{
				writer.WriteByte(0);
			}
			uint num = (uint)((this.originalData != null) ? this.originalData.Length : 1);
			foreach (UTF8String utf8String in this.cached)
			{
				byte[] array;
				if (this.userRawData != null && this.userRawData.TryGetValue(num, out array))
				{
					if (array.Length != utf8String.Data.Length + 1)
					{
						throw new InvalidOperationException("Invalid length of raw data");
					}
					writer.WriteBytes(array);
				}
				else
				{
					writer.WriteBytes(utf8String.Data);
					writer.WriteByte(0);
				}
				num += (uint)(utf8String.Data.Length + 1);
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x00049E3C File Offset: 0x0004803C
		public int GetRawDataSize(UTF8String data)
		{
			return data.Data.Length + 1;
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x00049E48 File Offset: 0x00048048
		public void SetRawData(uint offset, byte[] rawData)
		{
			if (this.userRawData == null)
			{
				this.userRawData = new Dictionary<uint, byte[]>();
			}
			Dictionary<uint, byte[]> dictionary = this.userRawData;
			if (rawData == null)
			{
				throw new ArgumentNullException("rawData");
			}
			dictionary[offset] = rawData;
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x00049E79 File Offset: 0x00048079
		public IEnumerable<KeyValuePair<uint, byte[]>> GetAllRawData()
		{
			uint offset = (uint)((this.originalData != null) ? this.originalData.Length : 1);
			foreach (UTF8String utf8String in this.cached)
			{
				byte[] rawData = new byte[utf8String.Data.Length + 1];
				Array.Copy(utf8String.Data, rawData, utf8String.Data.Length);
				yield return new KeyValuePair<uint, byte[]>(offset, rawData);
				offset += (uint)rawData.Length;
				rawData = null;
			}
			List<UTF8String>.Enumerator enumerator = default(List<UTF8String>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x0400080D RID: 2061
		private readonly Dictionary<UTF8String, uint> cachedDict = new Dictionary<UTF8String, uint>(UTF8StringEqualityComparer.Instance);

		// Token: 0x0400080E RID: 2062
		private readonly List<UTF8String> cached = new List<UTF8String>();

		// Token: 0x0400080F RID: 2063
		private uint nextOffset = 1U;

		// Token: 0x04000810 RID: 2064
		private byte[] originalData;

		// Token: 0x04000811 RID: 2065
		private Dictionary<uint, byte[]> userRawData;

		// Token: 0x04000812 RID: 2066
		private readonly Dictionary<UTF8String, StringsHeap.StringsOffsetInfo> toStringsOffsetInfo = new Dictionary<UTF8String, StringsHeap.StringsOffsetInfo>(UTF8StringEqualityComparer.Instance);

		// Token: 0x04000813 RID: 2067
		private readonly Dictionary<uint, StringsHeap.StringsOffsetInfo> offsetIdToInfo = new Dictionary<uint, StringsHeap.StringsOffsetInfo>();

		// Token: 0x04000814 RID: 2068
		private readonly List<StringsHeap.StringsOffsetInfo> stringsOffsetInfos = new List<StringsHeap.StringsOffsetInfo>();

		// Token: 0x04000815 RID: 2069
		private const uint STRINGS_ID_FLAG = 2147483648U;

		// Token: 0x04000816 RID: 2070
		private uint stringsId = 2147483648U;

		// Token: 0x04000817 RID: 2071
		private static readonly Comparison<StringsHeap.StringsOffsetInfo> Comparison_StringsOffsetInfoSorter = new Comparison<StringsHeap.StringsOffsetInfo>(StringsHeap.StringsOffsetInfoSorter);

		// Token: 0x02000336 RID: 822
		private sealed class StringsOffsetInfo
		{
			// Token: 0x0600233D RID: 9021 RVA: 0x0006D90C File Offset: 0x0006BB0C
			public StringsOffsetInfo(UTF8String value, uint stringsId)
			{
				this.Value = value;
				this.StringsId = stringsId;
			}

			// Token: 0x0600233E RID: 9022 RVA: 0x0006D922 File Offset: 0x0006BB22
			public override string ToString()
			{
				return string.Format("{0:X8} {1:X4} {2}", this.StringsId, this.StringsOffset, this.Value.String);
			}

			// Token: 0x04001190 RID: 4496
			public readonly UTF8String Value;

			// Token: 0x04001191 RID: 4497
			public readonly uint StringsId;

			// Token: 0x04001192 RID: 4498
			public uint StringsOffset;
		}
	}
}
