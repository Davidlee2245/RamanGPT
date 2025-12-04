using System;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000488 RID: 1160
	internal sealed class DataKindVM : ViewModelBase
	{
		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x000A31C8 File Offset: 0x000A13C8
		public HexDataKind DataKind { get; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x000A31D0 File Offset: 0x000A13D0
		public string DisplayName { get; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x000A31D8 File Offset: 0x000A13D8
		public string InputGestureText { get; }

		// Token: 0x060026C7 RID: 9927 RVA: 0x000A31E0 File Offset: 0x000A13E0
		public DataKindVM(HexDataKind dataKind, string displayName, string inputGestureText = null)
		{
			this.DataKind = dataKind;
			this.DisplayName = displayName;
			this.InputGestureText = ((inputGestureText == null) ? string.Empty : ("(" + inputGestureText + ")"));
		}
	}
}
