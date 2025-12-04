using System;

namespace System.Xaml.Schema
{
	// Token: 0x02000072 RID: 114
	internal class BuiltInValueConverter<TConverterBase> : XamlValueConverter<TConverterBase> where TConverterBase : class
	{
		// Token: 0x06000570 RID: 1392 RVA: 0x0002D779 File Offset: 0x0002C579
		internal BuiltInValueConverter(Type converterType, Func<TConverterBase> factory) : base(converterType, null)
		{
			this._factory = factory;
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001AAB5 File Offset: 0x000198B5
		internal override bool IsPublic
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0002D78A File Offset: 0x0002C58A
		protected override TConverterBase CreateInstance()
		{
			return this._factory();
		}

		// Token: 0x04000317 RID: 791
		private Func<TConverterBase> _factory;
	}
}
