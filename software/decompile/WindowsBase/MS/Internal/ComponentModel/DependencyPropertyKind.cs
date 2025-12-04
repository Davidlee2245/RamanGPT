using System;
using System.Windows;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000AB RID: 171
	internal class DependencyPropertyKind
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x000376DF File Offset: 0x00035CDF
		internal DependencyPropertyKind(DependencyProperty dp, Type targetType)
		{
			this._dp = dp;
			this._targetType = targetType;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x000376F8 File Offset: 0x00035CF8
		internal bool IsInternal
		{
			get
			{
				if (!this._isInternalChecked)
				{
					if (!this._isAttached && !this._isDirect && DependencyObjectPropertyDescriptor.GetAttachedPropertyMethod(this._dp) == null && this._dp.OwnerType.GetProperty(this._dp.Name, this._dp.PropertyType) == null)
					{
						this._isInternal = true;
					}
					this._isInternalChecked = true;
				}
				return this._isInternal;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00037774 File Offset: 0x00035D74
		internal bool IsAttached
		{
			get
			{
				if (!this._isAttachedChecked)
				{
					if (!this.IsDirect && (this._dp.OwnerType == this._targetType || this._dp.OwnerType.IsAssignableFrom(this._targetType) || DependencyProperty.FromName(this._dp.Name, this._targetType) != this._dp) && DependencyObjectPropertyDescriptor.GetAttachedPropertyMethod(this._dp) != null)
					{
						this._isAttached = true;
					}
					this._isAttachedChecked = true;
				}
				return this._isAttached;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00037808 File Offset: 0x00035E08
		internal bool IsDirect
		{
			get
			{
				if (!this._isDirectChecked)
				{
					if (!this._isAttached && DependencyProperty.FromName(this._dp.Name, this._targetType) == this._dp && this._targetType.GetProperty(this._dp.Name, this._dp.PropertyType) != null)
					{
						this._isDirect = true;
						this._isAttachedChecked = true;
					}
					this._isDirectChecked = true;
				}
				return this._isDirect;
			}
		}

		// Token: 0x04000BFE RID: 3070
		private readonly DependencyProperty _dp;

		// Token: 0x04000BFF RID: 3071
		private readonly Type _targetType;

		// Token: 0x04000C00 RID: 3072
		private bool _isAttached;

		// Token: 0x04000C01 RID: 3073
		private bool _isAttachedChecked;

		// Token: 0x04000C02 RID: 3074
		private bool _isInternal;

		// Token: 0x04000C03 RID: 3075
		private bool _isInternalChecked;

		// Token: 0x04000C04 RID: 3076
		private bool _isDirect;

		// Token: 0x04000C05 RID: 3077
		private bool _isDirectChecked;
	}
}
