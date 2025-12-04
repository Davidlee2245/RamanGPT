using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000271 RID: 625
	public readonly struct RawModuleRow
	{
		// Token: 0x06001EBD RID: 7869 RVA: 0x0005E9F2 File Offset: 0x0005CBF2
		public RawModuleRow(ushort Generation, uint Name, uint Mvid, uint EncId, uint EncBaseId)
		{
			this.Generation = Generation;
			this.Name = Name;
			this.Mvid = Mvid;
			this.EncId = EncId;
			this.EncBaseId = EncBaseId;
		}

		// Token: 0x170008FB RID: 2299
		public uint this[int index]
		{
			get
			{
				uint result;
				switch (index)
				{
				case 0:
					result = (uint)this.Generation;
					break;
				case 1:
					result = this.Name;
					break;
				case 2:
					result = this.Mvid;
					break;
				case 3:
					result = this.EncId;
					break;
				case 4:
					result = this.EncBaseId;
					break;
				default:
					result = 0U;
					break;
				}
				return result;
			}
		}

		// Token: 0x04000BEF RID: 3055
		public readonly ushort Generation;

		// Token: 0x04000BF0 RID: 3056
		public readonly uint Name;

		// Token: 0x04000BF1 RID: 3057
		public readonly uint Mvid;

		// Token: 0x04000BF2 RID: 3058
		public readonly uint EncId;

		// Token: 0x04000BF3 RID: 3059
		public readonly uint EncBaseId;
	}
}
