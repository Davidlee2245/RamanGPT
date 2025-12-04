using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000172 RID: 370
	public sealed class GuidHeap : HeapBase, IOffsetHeap<Guid>
	{
		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x00035AB5 File Offset: 0x00033CB5
		public override string Name
		{
			get
			{
				return "#GUID";
			}
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00035ABC File Offset: 0x00033CBC
		public uint Add(Guid? guid)
		{
			if (this.isReadOnly)
			{
				throw new ModuleWriterException("Trying to modify #GUID when it's read-only");
			}
			if (guid == null)
			{
				return 0U;
			}
			uint num;
			if (this.guids.TryGetValue(guid.Value, out num))
			{
				return num;
			}
			num = (uint)(this.guids.Count + 1);
			this.guids.Add(guid.Value, num);
			return num;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00035B21 File Offset: 0x00033D21
		public override uint GetRawLength()
		{
			return (uint)(this.guids.Count * 16);
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00035B34 File Offset: 0x00033D34
		protected override void WriteToImpl(DataWriter writer)
		{
			uint num = 0U;
			foreach (KeyValuePair<Guid, uint> keyValuePair in this.guids)
			{
				byte[] source;
				if (this.userRawData == null || !this.userRawData.TryGetValue(num, out source))
				{
					source = keyValuePair.Key.ToByteArray();
				}
				writer.WriteBytes(source);
				num += 16U;
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00035BB8 File Offset: 0x00033DB8
		public int GetRawDataSize(Guid data)
		{
			return 16;
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00035BBC File Offset: 0x00033DBC
		public void SetRawData(uint offset, byte[] rawData)
		{
			if (rawData == null || rawData.Length != 16)
			{
				throw new ArgumentException("Invalid size of GUID raw data");
			}
			if (this.userRawData == null)
			{
				this.userRawData = new Dictionary<uint, byte[]>();
			}
			this.userRawData[offset] = rawData;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x00035BF3 File Offset: 0x00033DF3
		public IEnumerable<KeyValuePair<uint, byte[]>> GetAllRawData()
		{
			uint offset = 0U;
			foreach (KeyValuePair<Guid, uint> keyValuePair in this.guids)
			{
				yield return new KeyValuePair<uint, byte[]>(offset, keyValuePair.Key.ToByteArray());
				offset += 16U;
			}
			Dictionary<Guid, uint>.Enumerator enumerator = default(Dictionary<Guid, uint>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x04000614 RID: 1556
		private readonly Dictionary<Guid, uint> guids = new Dictionary<Guid, uint>();

		// Token: 0x04000615 RID: 1557
		private Dictionary<uint, byte[]> userRawData;
	}
}
