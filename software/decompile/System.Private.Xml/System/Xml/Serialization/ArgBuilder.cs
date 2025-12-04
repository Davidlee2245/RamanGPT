using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000592 RID: 1426
	internal class ArgBuilder
	{
		// Token: 0x06003B5B RID: 15195 RVA: 0x001948A1 File Offset: 0x001934A1
		internal ArgBuilder(string name, int index, Type argType)
		{
			this.Name = name;
			this.Index = index;
			this.ArgType = argType;
		}

		// Token: 0x040020C0 RID: 8384
		internal string Name;

		// Token: 0x040020C1 RID: 8385
		internal int Index;

		// Token: 0x040020C2 RID: 8386
		internal Type ArgType;
	}
}
