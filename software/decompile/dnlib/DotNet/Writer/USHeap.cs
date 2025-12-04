using System;
using System.Collections.Generic;
using System.IO;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B6 RID: 438
	public sealed class USHeap : HeapBase, IOffsetHeap<string>
	{
		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x0004B185 File Offset: 0x00049385
		public override string Name
		{
			get
			{
				return "#US";
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0004B18C File Offset: 0x0004938C
		public void Populate(USStream usStream)
		{
			if (this.originalData != null)
			{
				throw new InvalidOperationException("Can't call method twice");
			}
			if (this.nextOffset != 1U)
			{
				throw new InvalidOperationException("Add() has already been called");
			}
			if (usStream == null || usStream.StreamLength == 0U)
			{
				return;
			}
			DataReader dataReader = usStream.CreateReader();
			this.originalData = dataReader.ToArray();
			this.nextOffset = (uint)this.originalData.Length;
			this.Populate(ref dataReader);
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0004B1F8 File Offset: 0x000493F8
		private void Populate(ref DataReader reader)
		{
			reader.Position = 1U;
			while (reader.Position < reader.Length)
			{
				uint position = reader.Position;
				uint num;
				if (!reader.TryReadCompressedUInt32(out num))
				{
					if (position == reader.Position)
					{
						uint position2 = reader.Position;
						reader.Position = position2 + 1U;
					}
				}
				else if (num != 0U && (ulong)reader.Position + (ulong)num <= (ulong)reader.Length)
				{
					int chars = (int)(num / 2U);
					string key = reader.ReadUtf16String(chars);
					if ((num & 1U) != 0U)
					{
						reader.ReadByte();
					}
					if (!this.cachedDict.ContainsKey(key))
					{
						this.cachedDict[key] = position;
					}
				}
			}
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0004B298 File Offset: 0x00049498
		public uint Add(string s)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #US when it's read-only");
			}
			if (s == null)
			{
				s = string.Empty;
			}
			uint result;
			if (this.cachedDict.TryGetValue(s, out result))
			{
				return result;
			}
			return this.AddToCache(s);
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0004B2DB File Offset: 0x000494DB
		public uint Create(string s)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #US when it's read-only");
			}
			return this.AddToCache(s ?? string.Empty);
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0004B300 File Offset: 0x00049500
		private uint AddToCache(string s)
		{
			this.cached.Add(s);
			uint num = this.cachedDict[s] = this.nextOffset;
			this.nextOffset += (uint)this.GetRawDataSize(s);
			if (num > 16777215U)
			{
				throw new ModuleWriterException("#US heap is too big");
			}
			return num;
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0004B355 File Offset: 0x00049555
		public override uint GetRawLength()
		{
			return this.nextOffset;
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0004B360 File Offset: 0x00049560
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
			foreach (string text in this.cached)
			{
				int rawDataSize = this.GetRawDataSize(text);
				byte[] array;
				if (this.userRawData != null && this.userRawData.TryGetValue(num, out array))
				{
					if (array.Length != rawDataSize)
					{
						throw new InvalidOperationException("Invalid length of raw data");
					}
					writer.WriteBytes(array);
				}
				else
				{
					this.WriteString(writer, text);
				}
				num += (uint)rawDataSize;
			}
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x0004B428 File Offset: 0x00049628
		private void WriteString(DataWriter writer, string s)
		{
			writer.WriteCompressedUInt32((uint)(s.Length * 2 + 1));
			byte value = 0;
			foreach (ushort num in s)
			{
				writer.WriteUInt16(num);
				if (num > 255 || (1 <= num && num <= 8) || (14 <= num && num <= 31) || num == 39 || num == 45 || num == 127)
				{
					value = 1;
				}
			}
			writer.WriteByte(value);
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x0004B499 File Offset: 0x00049699
		public int GetRawDataSize(string data)
		{
			return DataWriter.GetCompressedUInt32Length((uint)(data.Length * 2 + 1)) + data.Length * 2 + 1;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x0004B4B5 File Offset: 0x000496B5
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

		// Token: 0x060017EC RID: 6124 RVA: 0x0004B4E6 File Offset: 0x000496E6
		public IEnumerable<KeyValuePair<uint, byte[]>> GetAllRawData()
		{
			MemoryStream memStream = new MemoryStream();
			DataWriter writer = new DataWriter(memStream);
			uint offset = (uint)((this.originalData != null) ? this.originalData.Length : 1);
			foreach (string s in this.cached)
			{
				memStream.Position = 0L;
				memStream.SetLength(0L);
				this.WriteString(writer, s);
				yield return new KeyValuePair<uint, byte[]>(offset, memStream.ToArray());
				offset += (uint)memStream.Length;
			}
			List<string>.Enumerator enumerator = default(List<string>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x04000864 RID: 2148
		private readonly Dictionary<string, uint> cachedDict = new Dictionary<string, uint>(StringComparer.Ordinal);

		// Token: 0x04000865 RID: 2149
		private readonly List<string> cached = new List<string>();

		// Token: 0x04000866 RID: 2150
		private uint nextOffset = 1U;

		// Token: 0x04000867 RID: 2151
		private byte[] originalData;

		// Token: 0x04000868 RID: 2152
		private Dictionary<uint, byte[]> userRawData;
	}
}
