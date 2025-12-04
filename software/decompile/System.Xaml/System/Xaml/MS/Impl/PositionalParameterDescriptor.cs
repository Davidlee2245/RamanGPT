using System;

namespace System.Xaml.MS.Impl
{
	// Token: 0x02000067 RID: 103
	internal class PositionalParameterDescriptor
	{
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0002AC1D File Offset: 0x00029A1D
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0002AC25 File Offset: 0x00029A25
		public object Value { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0002AC2E File Offset: 0x00029A2E
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x0002AC36 File Offset: 0x00029A36
		public bool WasText { get; set; }

		// Token: 0x060004D8 RID: 1240 RVA: 0x0002AC3F File Offset: 0x00029A3F
		public PositionalParameterDescriptor(object value, bool wasText)
		{
			this.Value = value;
			this.WasText = wasText;
		}
	}
}
