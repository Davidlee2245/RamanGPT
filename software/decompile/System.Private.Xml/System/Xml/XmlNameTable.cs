using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x02000104 RID: 260
	[Nullable(0)]
	[NullableContext(1)]
	public abstract class XmlNameTable
	{
		// Token: 0x06000C6B RID: 3179
		[return: Nullable(2)]
		public abstract string Get(char[] array, int offset, int length);

		// Token: 0x06000C6C RID: 3180
		[return: Nullable(2)]
		public abstract string Get(string array);

		// Token: 0x06000C6D RID: 3181
		public abstract string Add(char[] array, int offset, int length);

		// Token: 0x06000C6E RID: 3182
		public abstract string Add(string array);
	}
}
