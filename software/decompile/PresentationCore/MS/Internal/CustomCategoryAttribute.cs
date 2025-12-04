using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000D8 RID: 216
	internal sealed class CustomCategoryAttribute : CategoryAttribute
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x00090966 File Offset: 0x0008EF66
		internal CustomCategoryAttribute()
		{
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0009096E File Offset: 0x0008EF6E
		internal CustomCategoryAttribute(string category) : base(category)
		{
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00090978 File Offset: 0x0008EF78
		protected override string GetLocalizedString(string value)
		{
			string text = SR.Get(value);
			if (text != null)
			{
				return text;
			}
			return value;
		}
	}
}
