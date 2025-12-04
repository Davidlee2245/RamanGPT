using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000273 RID: 627
	public readonly struct RawTypeDefRow
	{
		// Token: 0x06001EC1 RID: 7873 RVA: 0x0005EACB File Offset: 0x0005CCCB
		public RawTypeDefRow(uint Flags, uint Name, uint Namespace, uint Extends, uint FieldList, uint MethodList)
		{
			this.Flags = Flags;
			this.Name = Name;
			this.Namespace = Namespace;
			this.Extends = Extends;
			this.FieldList = FieldList;
			this.MethodList = MethodList;
		}

		// Token: 0x170008FD RID: 2301
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Flags;
					break;
				case 1:
					result = this.Name;
					break;
				case 2:
					result = this.Namespace;
					break;
				case 3:
					result = this.Extends;
					break;
				case 4:
					result = this.FieldList;
					break;
				case 5:
					result = this.MethodList;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000BF7 RID: 3063
		public readonly uint Flags;

		// Token: 0x04000BF8 RID: 3064
		public readonly uint Name;

		// Token: 0x04000BF9 RID: 3065
		public readonly uint Namespace;

		// Token: 0x04000BFA RID: 3066
		public readonly uint Extends;

		// Token: 0x04000BFB RID: 3067
		public readonly uint FieldList;

		// Token: 0x04000BFC RID: 3068
		public readonly uint MethodList;
	}
}
