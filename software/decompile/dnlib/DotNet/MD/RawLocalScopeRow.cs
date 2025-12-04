using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A0 RID: 672
	public readonly struct RawLocalScopeRow
	{
		// Token: 0x06001F1C RID: 7964 RVA: 0x0005F963 File Offset: 0x0005DB63
		public RawLocalScopeRow(uint Method, uint ImportScope, uint VariableList, uint ConstantList, uint StartOffset, uint Length)
		{
			this.Method = Method;
			this.ImportScope = ImportScope;
			this.VariableList = VariableList;
			this.ConstantList = ConstantList;
			this.StartOffset = StartOffset;
			this.Length = Length;
		}

		// Token: 0x1700092A RID: 2346
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = this.Method;
					break;
				case 1:
					result = this.ImportScope;
					break;
				case 2:
					result = this.VariableList;
					break;
				case 3:
					result = this.ConstantList;
					break;
				case 4:
					result = this.StartOffset;
					break;
				case 5:
					result = this.Length;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000C79 RID: 3193
		public readonly uint Method;

		// Token: 0x04000C7A RID: 3194
		public readonly uint ImportScope;

		// Token: 0x04000C7B RID: 3195
		public readonly uint VariableList;

		// Token: 0x04000C7C RID: 3196
		public readonly uint ConstantList;

		// Token: 0x04000C7D RID: 3197
		public readonly uint StartOffset;

		// Token: 0x04000C7E RID: 3198
		public readonly uint Length;
	}
}
