using System;

namespace System.Windows.Ink
{
	// Token: 0x020005B3 RID: 1459
	internal class ExtendedPropertiesChangedEventArgs : EventArgs
	{
		// Token: 0x06003A63 RID: 14947 RVA: 0x00150F53 File Offset: 0x0014F553
		internal ExtendedPropertiesChangedEventArgs(ExtendedProperty oldProperty, ExtendedProperty newProperty)
		{
			if (oldProperty == null && newProperty == null)
			{
				throw new ArgumentNullException("oldProperty");
			}
			this._oldProperty = oldProperty;
			this._newProperty = newProperty;
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x00150F86 File Offset: 0x0014F586
		internal ExtendedProperty OldProperty
		{
			get
			{
				return this._oldProperty;
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06003A65 RID: 14949 RVA: 0x00150F8E File Offset: 0x0014F58E
		internal ExtendedProperty NewProperty
		{
			get
			{
				return this._newProperty;
			}
		}

		// Token: 0x04002660 RID: 9824
		private ExtendedProperty _oldProperty;

		// Token: 0x04002661 RID: 9825
		private ExtendedProperty _newProperty;
	}
}
