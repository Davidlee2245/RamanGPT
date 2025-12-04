using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200017C RID: 380
	public interface IOffsetHeap<TValue>
	{
		// Token: 0x06001423 RID: 5155
		int GetRawDataSize(TValue data);

		// Token: 0x06001424 RID: 5156
		void SetRawData(uint offset, byte[] rawData);

		// Token: 0x06001425 RID: 5157
		IEnumerable<KeyValuePair<uint, byte[]>> GetAllRawData();
	}
}
