using System;
using System.ComponentModel;

namespace System.Windows
{
	// Token: 0x0200013D RID: 317
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public sealed class AttachedPropertyBrowsableWhenAttributePresentAttribute : AttachedPropertyBrowsableAttribute
	{
		// Token: 0x06000B13 RID: 2835 RVA: 0x0004A7C4 File Offset: 0x00048DC4
		public AttachedPropertyBrowsableWhenAttributePresentAttribute(Type attributeType)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			this._attributeType = attributeType;
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x0004A7E7 File Offset: 0x00048DE7
		public Type AttributeType
		{
			get
			{
				return this._attributeType;
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0004A7F0 File Offset: 0x00048DF0
		public override bool Equals(object obj)
		{
			AttachedPropertyBrowsableWhenAttributePresentAttribute attachedPropertyBrowsableWhenAttributePresentAttribute = obj as AttachedPropertyBrowsableWhenAttributePresentAttribute;
			return attachedPropertyBrowsableWhenAttributePresentAttribute != null && this._attributeType == attachedPropertyBrowsableWhenAttributePresentAttribute._attributeType;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0004A81A File Offset: 0x00048E1A
		public override int GetHashCode()
		{
			return this._attributeType.GetHashCode();
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0004A828 File Offset: 0x00048E28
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
			Attribute attribute = TypeDescriptor.GetAttributes(d)[this._attributeType];
			return attribute != null && !attribute.IsDefaultAttribute();
		}

		// Token: 0x04001170 RID: 4464
		private Type _attributeType;
	}
}
