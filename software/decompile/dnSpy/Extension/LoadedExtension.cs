using System;
using System.Reflection;

namespace dnSpy.Extension
{
	// Token: 0x020004FC RID: 1276
	internal sealed class LoadedExtension
	{
		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600293E RID: 10558 RVA: 0x000AA840 File Offset: 0x000A8A40
		public Assembly Assembly { get; }

		// Token: 0x0600293F RID: 10559 RVA: 0x000AA848 File Offset: 0x000A8A48
		public LoadedExtension(Assembly asm)
		{
			this.Assembly = asm;
		}
	}
}
