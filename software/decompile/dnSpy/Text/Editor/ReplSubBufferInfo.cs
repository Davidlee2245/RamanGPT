using System;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000118 RID: 280
	internal readonly struct ReplSubBufferInfo
	{
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x000299C0 File Offset: 0x00027BC0
		public ReplSubBuffer Buffer { get; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x000299C8 File Offset: 0x00027BC8
		public int CodeBufferIndex { get; }

		// Token: 0x06000923 RID: 2339 RVA: 0x000299D0 File Offset: 0x00027BD0
		public ReplSubBufferInfo(ReplSubBuffer buffer, int codeBufferIndex)
		{
			this.Buffer = buffer;
			this.CodeBufferIndex = codeBufferIndex;
		}
	}
}
