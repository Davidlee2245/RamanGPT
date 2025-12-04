using System;
using System.Collections.Generic;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200034D RID: 845
	internal class HuffModule
	{
		// Token: 0x060023EF RID: 9199 RVA: 0x000FDC48 File Offset: 0x000FC248
		internal HuffModule()
		{
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000FDC6C File Offset: 0x000FC26C
		internal HuffCodec GetDefCodec(uint index)
		{
			if ((uint)AlgoModule.DefaultBAACount > index)
			{
				HuffCodec huffCodec = this._defaultHuffCodecs[(int)index];
				if (huffCodec == null)
				{
					huffCodec = new HuffCodec(index);
					this._defaultHuffCodecs[(int)index] = huffCodec;
				}
				return huffCodec;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000FDCB0 File Offset: 0x000FC2B0
		internal HuffCodec FindCodec(byte algoData)
		{
			byte b = algoData & 31;
			if (b < AlgoModule.DefaultBAACount)
			{
				return this.GetDefCodec((uint)b);
			}
			if ((int)b >= this._huffCodecs.Count + (int)AlgoModule.DefaultBAACount)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("invalid codec computed"));
			}
			return this._huffCodecs[(int)(b - AlgoModule.DefaultBAACount)];
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x000FDD09 File Offset: 0x000FC309
		internal DataXform FindDtXf(byte algoData)
		{
			return this.DefaultDeltaDelta;
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x000FDD11 File Offset: 0x000FC311
		private DeltaDelta DefaultDeltaDelta
		{
			get
			{
				if (this._defaultDtxf == null)
				{
					this._defaultDtxf = new DeltaDelta();
				}
				return this._defaultDtxf;
			}
		}

		// Token: 0x040016D1 RID: 5841
		private DeltaDelta _defaultDtxf;

		// Token: 0x040016D2 RID: 5842
		private List<HuffCodec> _huffCodecs = new List<HuffCodec>();

		// Token: 0x040016D3 RID: 5843
		private HuffCodec[] _defaultHuffCodecs = new HuffCodec[(int)AlgoModule.DefaultBAACount];
	}
}
