using System;
using System.Windows;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000AF RID: 175
	internal struct PropertyKey : IEquatable<PropertyKey>
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x00037DD3 File Offset: 0x000363D3
		internal PropertyKey(Type attachedType, DependencyProperty prop)
		{
			this.DependencyProperty = prop;
			this.AttachedType = attachedType;
			this._hashCode = (this.AttachedType.GetHashCode() ^ this.DependencyProperty.GetHashCode());
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00037E00 File Offset: 0x00036400
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00037E08 File Offset: 0x00036408
		public override bool Equals(object obj)
		{
			return this.Equals((PropertyKey)obj);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00037E16 File Offset: 0x00036416
		public bool Equals(PropertyKey key)
		{
			return key.AttachedType == this.AttachedType && key.DependencyProperty == this.DependencyProperty;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00037E3B File Offset: 0x0003643B
		public static bool operator ==(PropertyKey key1, PropertyKey key2)
		{
			return key1.AttachedType == key2.AttachedType && key1.DependencyProperty == key2.DependencyProperty;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00037E60 File Offset: 0x00036460
		public static bool operator !=(PropertyKey key1, PropertyKey key2)
		{
			return key1.AttachedType != key2.AttachedType || key1.DependencyProperty != key2.DependencyProperty;
		}

		// Token: 0x04000C10 RID: 3088
		internal DependencyProperty DependencyProperty;

		// Token: 0x04000C11 RID: 3089
		internal Type AttachedType;

		// Token: 0x04000C12 RID: 3090
		private int _hashCode;
	}
}
