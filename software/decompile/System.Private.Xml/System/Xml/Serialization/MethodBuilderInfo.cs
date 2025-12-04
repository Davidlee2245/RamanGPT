using System;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x02000597 RID: 1431
	internal class MethodBuilderInfo
	{
		// Token: 0x06003B6C RID: 15212 RVA: 0x00194A38 File Offset: 0x00193638
		public MethodBuilderInfo(MethodBuilder methodBuilder, Type[] parameterTypes)
		{
			this.MethodBuilder = methodBuilder;
			this.ParameterTypes = parameterTypes;
		}

		// Token: 0x040020D2 RID: 8402
		public readonly MethodBuilder MethodBuilder;

		// Token: 0x040020D3 RID: 8403
		public readonly Type[] ParameterTypes;
	}
}
