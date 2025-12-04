using System;

namespace dnSpy.Output.Settings
{
	// Token: 0x0200025D RID: 605
	internal interface IOutputWindowOptionsService
	{
		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001641 RID: 5697
		IOutputWindowOptions Default { get; }

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06001642 RID: 5698
		// (remove) Token: 0x06001643 RID: 5699
		event EventHandler<OptionChangedEventArgs> OptionChanged;
	}
}
