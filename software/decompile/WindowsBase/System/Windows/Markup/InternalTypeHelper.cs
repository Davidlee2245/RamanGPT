using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Markup
{
	// Token: 0x020001AD RID: 429
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class InternalTypeHelper
	{
		// Token: 0x0600108E RID: 4238
		protected internal abstract object CreateInstance(Type type, CultureInfo culture);

		// Token: 0x0600108F RID: 4239
		protected internal abstract object GetPropertyValue(PropertyInfo propertyInfo, object target, CultureInfo culture);

		// Token: 0x06001090 RID: 4240
		protected internal abstract void SetPropertyValue(PropertyInfo propertyInfo, object target, object value, CultureInfo culture);

		// Token: 0x06001091 RID: 4241
		protected internal abstract Delegate CreateDelegate(Type delegateType, object target, string handler);

		// Token: 0x06001092 RID: 4242
		protected internal abstract void AddEventHandler(EventInfo eventInfo, object target, Delegate handler);
	}
}
