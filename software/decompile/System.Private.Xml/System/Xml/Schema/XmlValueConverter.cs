using System;

namespace System.Xml.Schema
{
	// Token: 0x020003B8 RID: 952
	internal abstract class XmlValueConverter
	{
		// Token: 0x0600262A RID: 9770
		public abstract bool ToBoolean(long value);

		// Token: 0x0600262B RID: 9771
		public abstract bool ToBoolean(int value);

		// Token: 0x0600262C RID: 9772
		public abstract bool ToBoolean(double value);

		// Token: 0x0600262D RID: 9773
		public abstract bool ToBoolean(DateTime value);

		// Token: 0x0600262E RID: 9774
		public abstract bool ToBoolean(string value);

		// Token: 0x0600262F RID: 9775
		public abstract bool ToBoolean(object value);

		// Token: 0x06002630 RID: 9776
		public abstract int ToInt32(bool value);

		// Token: 0x06002631 RID: 9777
		public abstract int ToInt32(long value);

		// Token: 0x06002632 RID: 9778
		public abstract int ToInt32(double value);

		// Token: 0x06002633 RID: 9779
		public abstract int ToInt32(DateTime value);

		// Token: 0x06002634 RID: 9780
		public abstract int ToInt32(string value);

		// Token: 0x06002635 RID: 9781
		public abstract int ToInt32(object value);

		// Token: 0x06002636 RID: 9782
		public abstract long ToInt64(bool value);

		// Token: 0x06002637 RID: 9783
		public abstract long ToInt64(int value);

		// Token: 0x06002638 RID: 9784
		public abstract long ToInt64(double value);

		// Token: 0x06002639 RID: 9785
		public abstract long ToInt64(DateTime value);

		// Token: 0x0600263A RID: 9786
		public abstract long ToInt64(string value);

		// Token: 0x0600263B RID: 9787
		public abstract long ToInt64(object value);

		// Token: 0x0600263C RID: 9788
		public abstract decimal ToDecimal(string value);

		// Token: 0x0600263D RID: 9789
		public abstract decimal ToDecimal(object value);

		// Token: 0x0600263E RID: 9790
		public abstract double ToDouble(bool value);

		// Token: 0x0600263F RID: 9791
		public abstract double ToDouble(int value);

		// Token: 0x06002640 RID: 9792
		public abstract double ToDouble(long value);

		// Token: 0x06002641 RID: 9793
		public abstract double ToDouble(DateTime value);

		// Token: 0x06002642 RID: 9794
		public abstract double ToDouble(string value);

		// Token: 0x06002643 RID: 9795
		public abstract double ToDouble(object value);

		// Token: 0x06002644 RID: 9796
		public abstract float ToSingle(double value);

		// Token: 0x06002645 RID: 9797
		public abstract float ToSingle(string value);

		// Token: 0x06002646 RID: 9798
		public abstract float ToSingle(object value);

		// Token: 0x06002647 RID: 9799
		public abstract DateTime ToDateTime(bool value);

		// Token: 0x06002648 RID: 9800
		public abstract DateTime ToDateTime(int value);

		// Token: 0x06002649 RID: 9801
		public abstract DateTime ToDateTime(long value);

		// Token: 0x0600264A RID: 9802
		public abstract DateTime ToDateTime(double value);

		// Token: 0x0600264B RID: 9803
		public abstract DateTime ToDateTime(DateTimeOffset value);

		// Token: 0x0600264C RID: 9804
		public abstract DateTime ToDateTime(string value);

		// Token: 0x0600264D RID: 9805
		public abstract DateTime ToDateTime(object value);

		// Token: 0x0600264E RID: 9806
		public abstract DateTimeOffset ToDateTimeOffset(DateTime value);

		// Token: 0x0600264F RID: 9807
		public abstract DateTimeOffset ToDateTimeOffset(string value);

		// Token: 0x06002650 RID: 9808
		public abstract DateTimeOffset ToDateTimeOffset(object value);

		// Token: 0x06002651 RID: 9809
		public abstract string ToString(bool value);

		// Token: 0x06002652 RID: 9810
		public abstract string ToString(int value);

		// Token: 0x06002653 RID: 9811
		public abstract string ToString(long value);

		// Token: 0x06002654 RID: 9812
		public abstract string ToString(decimal value);

		// Token: 0x06002655 RID: 9813
		public abstract string ToString(float value);

		// Token: 0x06002656 RID: 9814
		public abstract string ToString(double value);

		// Token: 0x06002657 RID: 9815
		public abstract string ToString(DateTime value);

		// Token: 0x06002658 RID: 9816
		public abstract string ToString(DateTimeOffset value);

		// Token: 0x06002659 RID: 9817
		public abstract string ToString(object value);

		// Token: 0x0600265A RID: 9818
		public abstract string ToString(object value, IXmlNamespaceResolver nsResolver);

		// Token: 0x0600265B RID: 9819
		public abstract object ChangeType(bool value, Type destinationType);

		// Token: 0x0600265C RID: 9820
		public abstract object ChangeType(int value, Type destinationType);

		// Token: 0x0600265D RID: 9821
		public abstract object ChangeType(long value, Type destinationType);

		// Token: 0x0600265E RID: 9822
		public abstract object ChangeType(decimal value, Type destinationType);

		// Token: 0x0600265F RID: 9823
		public abstract object ChangeType(double value, Type destinationType);

		// Token: 0x06002660 RID: 9824
		public abstract object ChangeType(DateTime value, Type destinationType);

		// Token: 0x06002661 RID: 9825
		public abstract object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver);

		// Token: 0x06002662 RID: 9826
		public abstract object ChangeType(object value, Type destinationType);

		// Token: 0x06002663 RID: 9827
		public abstract object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver);
	}
}
