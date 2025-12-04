using System;

namespace dnlib.DotNet
{
	// Token: 0x0200007B RID: 123
	public class EventDefUser : EventDef
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x0000E924 File Offset: 0x0000CB24
		public EventDefUser()
		{
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0000E92C File Offset: 0x0000CB2C
		public EventDefUser(UTF8String name) : this(name, null, (EventAttributes)0)
		{
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0000E937 File Offset: 0x0000CB37
		public EventDefUser(UTF8String name, ITypeDefOrRef type) : this(name, type, (EventAttributes)0)
		{
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0000E942 File Offset: 0x0000CB42
		public EventDefUser(UTF8String name, ITypeDefOrRef type, EventAttributes flags)
		{
			this.name = name;
			this.eventType = type;
			this.attributes = (int)flags;
		}
	}
}
