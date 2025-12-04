using System;
using System.Collections.Generic;
using System.IO;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000164 RID: 356
	public sealed class BlobHeap : HeapBase, IOffsetHeap<byte[]>
	{
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x000332BA File Offset: 0x000314BA
		public override string Name
		{
			get
			{
				return "#Blob";
			}
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x000332C4 File Offset: 0x000314C4
		public void Populate(BlobStream blobStream)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #Blob when it's read-only");
			}
			if (this.originalData != null)
			{
				throw new InvalidOperationException("Can't call method twice");
			}
			if (this.nextOffset != 1U)
			{
				throw new InvalidOperationException("Add() has already been called");
			}
			if (blobStream == null || blobStream.StreamLength == 0U)
			{
				return;
			}
			DataReader dataReader = blobStream.CreateReader();
			this.originalData = dataReader.ToArray();
			this.nextOffset = (uint)this.originalData.Length;
			this.Populate(ref dataReader);
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x00033344 File Offset: 0x00031544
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
					byte[] key = reader.ReadBytes((int)num);
					if (!this.cachedDict.ContainsKey(key))
					{
						this.cachedDict[key] = position;
					}
				}
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x000333D0 File Offset: 0x000315D0
		public uint Add(byte[] data)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #Blob when it's read-only");
			}
			if (data == null || data.Length == 0)
			{
				return 0U;
			}
			uint result;
			if (this.cachedDict.TryGetValue(data, out result))
			{
				return result;
			}
			return this.AddToCache(data);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00033412 File Offset: 0x00031612
		public uint Create(byte[] data)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #Blob when it's read-only");
			}
			return this.AddToCache(data ?? Array2.Empty<byte>());
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x00033438 File Offset: 0x00031638
		private uint AddToCache(byte[] data)
		{
			this.cached.Add(data);
			uint result = this.cachedDict[data] = this.nextOffset;
			this.nextOffset += (uint)this.GetRawDataSize(data);
			return result;
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0003347A File Offset: 0x0003167A
		public override uint GetRawLength()
		{
			return this.nextOffset;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00033484 File Offset: 0x00031684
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
			foreach (byte[] array in this.cached)
			{
				int rawDataSize = this.GetRawDataSize(array);
				byte[] array2;
				if (this.userRawData != null && this.userRawData.TryGetValue(num, out array2))
				{
					if (array2.Length != rawDataSize)
					{
						throw new InvalidOperationException("Invalid length of raw data");
					}
					writer.WriteBytes(array2);
				}
				else
				{
					writer.WriteCompressedUInt32((uint)array.Length);
					writer.WriteBytes(array);
				}
				num += (uint)rawDataSize;
			}
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00033554 File Offset: 0x00031754
		public int GetRawDataSize(byte[] data)
		{
			return DataWriter.GetCompressedUInt32Length((uint)data.Length) + data.Length;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00033562 File Offset: 0x00031762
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

		// Token: 0x0600134D RID: 4941 RVA: 0x00033593 File Offset: 0x00031793
		public IEnumerable<KeyValuePair<uint, byte[]>> GetAllRawData()
		{
			MemoryStream memStream = new MemoryStream();
			DataWriter writer = new DataWriter(memStream);
			uint offset = (uint)((this.originalData != null) ? this.originalData.Length : 1);
			foreach (byte[] array in this.cached)
			{
				memStream.Position = 0L;
				memStream.SetLength(0L);
				writer.WriteCompressedUInt32((uint)array.Length);
				writer.WriteBytes(array);
				yield return new KeyValuePair<uint, byte[]>(offset, memStream.ToArray());
				offset += (uint)memStream.Length;
			}
			List<byte[]>.Enumerator enumerator = default(List<byte[]>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x040005E3 RID: 1507
		private readonly Dictionary<byte[], uint> cachedDict = new Dictionary<byte[], uint>(ByteArrayEqualityComparer.Instance);

		// Token: 0x040005E4 RID: 1508
		private readonly List<byte[]> cached = new List<byte[]>();

		// Token: 0x040005E5 RID: 1509
		private uint nextOffset = 1U;

		// Token: 0x040005E6 RID: 1510
		private byte[] originalData;

		// Token: 0x040005E7 RID: 1511
		private Dictionary<uint, byte[]> userRawData;
	}
}
