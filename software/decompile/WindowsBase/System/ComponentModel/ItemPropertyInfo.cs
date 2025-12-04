using System;

namespace System.ComponentModel
{
	// Token: 0x02000131 RID: 305
	public class ItemPropertyInfo
	{
		// Token: 0x06000A90 RID: 2704 RVA: 0x00049225 File Offset: 0x00047825
		public ItemPropertyInfo(string name, Type type, object descriptor)
		{
			this._name = name;
			this._type = type;
			this._descriptor = descriptor;
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00049242 File Offset: 0x00047842
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x0004924A File Offset: 0x0004784A
		public Type PropertyType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00049252 File Offset: 0x00047852
		public object Descriptor
		{
			get
			{
				return this._descriptor;
			}
		}

		// Token: 0x04001145 RID: 4421
		private string _name;

		// Token: 0x04001146 RID: 4422
		private Type _type;

		// Token: 0x04001147 RID: 4423
		private object _descriptor;
	}
}
