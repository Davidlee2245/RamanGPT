using System;

namespace System.Windows.Input
{
	// Token: 0x020004CE RID: 1230
	internal class RawAppCommandInputReport : InputReport
	{
		// Token: 0x060032AF RID: 12975 RVA: 0x00134114 File Offset: 0x00132714
		internal RawAppCommandInputReport(PresentationSource inputSource, InputMode mode, int timestamp, int appCommand, InputType device, InputType inputType) : base(inputSource, inputType, mode, timestamp)
		{
			this._appCommand = appCommand;
			this._device = device;
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060032B0 RID: 12976 RVA: 0x00134131 File Offset: 0x00132731
		internal int AppCommand
		{
			get
			{
				return this._appCommand;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x00134139 File Offset: 0x00132739
		internal InputType Device
		{
			get
			{
				return this._device;
			}
		}

		// Token: 0x040020DE RID: 8414
		private int _appCommand;

		// Token: 0x040020DF RID: 8415
		private InputType _device;
	}
}
