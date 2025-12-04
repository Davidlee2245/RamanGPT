using System;

namespace System.ComponentModel
{
	// Token: 0x02000135 RID: 309
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
	public sealed class PropertyFilterAttribute : Attribute
	{
		// Token: 0x06000AB8 RID: 2744 RVA: 0x00049C58 File Offset: 0x00048258
		public PropertyFilterAttribute(PropertyFilterOptions filter)
		{
			this._filter = filter;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00049C68 File Offset: 0x00048268
		public override bool Equals(object value)
		{
			PropertyFilterAttribute propertyFilterAttribute = value as PropertyFilterAttribute;
			return propertyFilterAttribute != null && propertyFilterAttribute._filter.Equals(this._filter);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00049CA0 File Offset: 0x000482A0
		public override int GetHashCode()
		{
			return this._filter.GetHashCode();
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00049CB4 File Offset: 0x000482B4
		public override bool Match(object value)
		{
			PropertyFilterAttribute propertyFilterAttribute = value as PropertyFilterAttribute;
			return propertyFilterAttribute != null && (this._filter & propertyFilterAttribute._filter) == this._filter;
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00049CE2 File Offset: 0x000482E2
		public PropertyFilterOptions Filter
		{
			get
			{
				return this._filter;
			}
		}

		// Token: 0x04001156 RID: 4438
		public static readonly PropertyFilterAttribute Default = new PropertyFilterAttribute(PropertyFilterOptions.All);

		// Token: 0x04001157 RID: 4439
		private PropertyFilterOptions _filter;
	}
}
