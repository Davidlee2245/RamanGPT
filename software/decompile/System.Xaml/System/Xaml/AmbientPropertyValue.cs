using System;

namespace System.Xaml
{
	// Token: 0x0200000E RID: 14
	public class AmbientPropertyValue
	{
		// Token: 0x0600004E RID: 78 RVA: 0x0001A4E4 File Offset: 0x000192E4
		public AmbientPropertyValue(XamlMember property, object value)
		{
			this._property = property;
			this._value = value;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004F RID: 79 RVA: 0x0001A4FA File Offset: 0x000192FA
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0001A502 File Offset: 0x00019302
		public XamlMember RetrievedProperty
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x0400015F RID: 351
		private XamlMember _property;

		// Token: 0x04000160 RID: 352
		private object _value;
	}
}
