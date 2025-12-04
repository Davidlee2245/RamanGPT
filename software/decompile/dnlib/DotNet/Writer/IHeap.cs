using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000177 RID: 375
	public interface IHeap : IChunk
	{
		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060013F0 RID: 5104
		string Name { get; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060013F1 RID: 5105
		bool IsEmpty { get; }

		// Token: 0x060013F2 RID: 5106
		void SetReadOnly();
	}
}
