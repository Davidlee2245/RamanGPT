using System;

namespace System.Windows
{
	// Token: 0x02000141 RID: 321
	internal class DeferredMutableDefaultReference : DeferredReference
	{
		// Token: 0x06000B32 RID: 2866 RVA: 0x0004AB9C File Offset: 0x0004919C
		internal DeferredMutableDefaultReference(PropertyMetadata metadata, DependencyObject d, DependencyProperty dp)
		{
			this._sourceObject = d;
			this._sourceProperty = dp;
			this._sourceMetadata = metadata;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0004ABB9 File Offset: 0x000491B9
		internal override object GetValue(BaseValueSourceInternal valueSource)
		{
			return this._sourceMetadata.GetDefaultValue(this._sourceObject, this._sourceProperty);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0004ABD2 File Offset: 0x000491D2
		internal override Type GetValueType()
		{
			return this._sourceProperty.PropertyType;
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0004ABDF File Offset: 0x000491DF
		internal PropertyMetadata SourceMetadata
		{
			get
			{
				return this._sourceMetadata;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x0004ABE7 File Offset: 0x000491E7
		protected DependencyObject SourceObject
		{
			get
			{
				return this._sourceObject;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0004ABEF File Offset: 0x000491EF
		protected DependencyProperty SourceProperty
		{
			get
			{
				return this._sourceProperty;
			}
		}

		// Token: 0x0400117B RID: 4475
		private readonly PropertyMetadata _sourceMetadata;

		// Token: 0x0400117C RID: 4476
		private readonly DependencyObject _sourceObject;

		// Token: 0x0400117D RID: 4477
		private readonly DependencyProperty _sourceProperty;
	}
}
