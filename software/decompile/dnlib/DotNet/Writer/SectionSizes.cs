using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001AC RID: 428
	internal readonly struct SectionSizes
	{
		// Token: 0x0600177D RID: 6013 RVA: 0x00048B86 File Offset: 0x00046D86
		public static uint GetSizeOfHeaders(uint fileAlignment, uint headerLen)
		{
			return Utils.AlignUp(headerLen, fileAlignment);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00048B90 File Offset: 0x00046D90
		public SectionSizes(uint fileAlignment, uint sectionAlignment, uint headerLen, Func<IEnumerable<SectionSizeInfo>> getSectionSizeInfos)
		{
			this.SizeOfHeaders = SectionSizes.GetSizeOfHeaders(fileAlignment, headerLen);
			this.SizeOfImage = Utils.AlignUp(this.SizeOfHeaders, sectionAlignment);
			this.BaseOfData = 0U;
			this.BaseOfCode = 0U;
			this.SizeOfCode = 0U;
			this.SizeOfInitdData = 0U;
			this.SizeOfUninitdData = 0U;
			foreach (SectionSizeInfo sectionSizeInfo in getSectionSizeInfos())
			{
				uint num = Utils.AlignUp(sectionSizeInfo.length, sectionAlignment);
				uint num2 = Utils.AlignUp(sectionSizeInfo.length, fileAlignment);
				bool flag = (sectionSizeInfo.characteristics & 32U) > 0U;
				bool flag2 = (sectionSizeInfo.characteristics & 64U) > 0U;
				bool flag3 = (sectionSizeInfo.characteristics & 128U) > 0U;
				if (this.BaseOfCode == 0U && flag)
				{
					this.BaseOfCode = this.SizeOfImage;
				}
				if (this.BaseOfData == 0U && (flag2 || flag3))
				{
					this.BaseOfData = this.SizeOfImage;
				}
				if (flag)
				{
					this.SizeOfCode += num2;
				}
				if (flag2)
				{
					this.SizeOfInitdData += num2;
				}
				if (flag3)
				{
					this.SizeOfUninitdData += num2;
				}
				this.SizeOfImage += num;
			}
		}

		// Token: 0x040007F1 RID: 2033
		public readonly uint SizeOfHeaders;

		// Token: 0x040007F2 RID: 2034
		public readonly uint SizeOfImage;

		// Token: 0x040007F3 RID: 2035
		public readonly uint BaseOfData;

		// Token: 0x040007F4 RID: 2036
		public readonly uint BaseOfCode;

		// Token: 0x040007F5 RID: 2037
		public readonly uint SizeOfCode;

		// Token: 0x040007F6 RID: 2038
		public readonly uint SizeOfInitdData;

		// Token: 0x040007F7 RID: 2039
		public readonly uint SizeOfUninitdData;
	}
}
