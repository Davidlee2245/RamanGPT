using System;

namespace System.Windows
{
	// Token: 0x0200013C RID: 316
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class AttachedPropertyBrowsableForTypeAttribute : AttachedPropertyBrowsableAttribute
	{
		// Token: 0x06000B0C RID: 2828 RVA: 0x0004A6E3 File Offset: 0x00048CE3
		public AttachedPropertyBrowsableForTypeAttribute(Type targetType)
		{
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			this._targetType = targetType;
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0004A706 File Offset: 0x00048D06
		public Type TargetType
		{
			get
			{
				return this._targetType;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x0004A70E File Offset: 0x00048D0E
		public override object TypeId
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0004A714 File Offset: 0x00048D14
		public override bool Equals(object obj)
		{
			AttachedPropertyBrowsableForTypeAttribute attachedPropertyBrowsableForTypeAttribute = obj as AttachedPropertyBrowsableForTypeAttribute;
			return attachedPropertyBrowsableForTypeAttribute != null && this._targetType == attachedPropertyBrowsableForTypeAttribute._targetType;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0004A73E File Offset: 0x00048D3E
		public override int GetHashCode()
		{
			return this._targetType.GetHashCode();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0004A74C File Offset: 0x00048D4C
		internal override bool IsBrowsable(DependencyObject d, DependencyProperty dp)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!this._dTargetTypeChecked)
			{
				try
				{
					this._dTargetType = DependencyObjectType.FromSystemType(this._targetType);
				}
				catch (ArgumentException)
				{
				}
				this._dTargetTypeChecked = true;
			}
			return this._dTargetType != null && this._dTargetType.IsInstanceOfType(d);
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x0002537C File Offset: 0x0002397C
		internal override bool UnionResults
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400116D RID: 4461
		private Type _targetType;

		// Token: 0x0400116E RID: 4462
		private DependencyObjectType _dTargetType;

		// Token: 0x0400116F RID: 4463
		private bool _dTargetTypeChecked;
	}
}
