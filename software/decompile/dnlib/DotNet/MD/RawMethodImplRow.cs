using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200028A RID: 650
	public readonly struct RawMethodImplRow
	{
		// Token: 0x06001EEF RID: 7919 RVA: 0x0005F183 File Offset: 0x0005D383
		public RawMethodImplRow(uint Class, uint MethodBody, uint MethodDeclaration)
		{
			this.Class = Class;
			this.MethodBody = MethodBody;
			this.MethodDeclaration = MethodDeclaration;
		}

		// Token: 0x17000914 RID: 2324
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Class;
					break;
				case 1:
					result = this.MethodBody;
					break;
				case 2:
					result = this.MethodDeclaration;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C32 RID: 3122
		public readonly uint Class;

		// Token: 0x04000C33 RID: 3123
		public readonly uint MethodBody;

		// Token: 0x04000C34 RID: 3124
		public readonly uint MethodDeclaration;
	}
}
