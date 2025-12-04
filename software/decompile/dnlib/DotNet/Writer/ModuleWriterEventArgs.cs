using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000196 RID: 406
	public readonly struct ModuleWriterEventArgs
	{
		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x00040FFE File Offset: 0x0003F1FE
		public ModuleWriterBase Writer { get; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x00041006 File Offset: 0x0003F206
		public ModuleWriterEvent Event { get; }

		// Token: 0x06001625 RID: 5669 RVA: 0x0004100E File Offset: 0x0003F20E
		public ModuleWriterEventArgs(ModuleWriterBase writer, ModuleWriterEvent @event)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.Writer = writer;
			this.Event = @event;
		}
	}
}
