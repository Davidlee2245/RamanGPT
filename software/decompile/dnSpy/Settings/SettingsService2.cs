using System;
using dnSpy.Contracts.Settings;

namespace dnSpy.Settings
{
	// Token: 0x020001E4 RID: 484
	internal sealed class SettingsService2 : SettingsService, ISettingsService2, ISettingsService
	{
		// Token: 0x060010B0 RID: 4272 RVA: 0x0004A230 File Offset: 0x00048430
		public void Open(string filename)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			base.Reset();
			new XmlSettingsReader(this, filename).Read();
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0004A260 File Offset: 0x00048460
		public void Save(string filename)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			new XmlSettingsWriter(this, filename).Write();
		}
	}
}
