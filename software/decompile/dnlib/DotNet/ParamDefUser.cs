using System;

namespace dnlib.DotNet
{
	// Token: 0x020000FF RID: 255
	public class ParamDefUser : ParamDef
	{
		// Token: 0x06000D6F RID: 3439 RVA: 0x00022018 File Offset: 0x00020218
		public ParamDefUser()
		{
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00022020 File Offset: 0x00020220
		public ParamDefUser(UTF8String name) : this(name, 0)
		{
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0002202A File Offset: 0x0002022A
		public ParamDefUser(UTF8String name, ushort sequence) : this(name, sequence, (ParamAttributes)0)
		{
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00022035 File Offset: 0x00020235
		public ParamDefUser(UTF8String name, ushort sequence, ParamAttributes flags)
		{
			this.name = name;
			this.sequence = sequence;
			this.attributes = (int)flags;
		}
	}
}
