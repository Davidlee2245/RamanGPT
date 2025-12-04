using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200077D RID: 1917
	public interface IKeyFrame
	{
		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x060049D6 RID: 18902
		// (set) Token: 0x060049D7 RID: 18903
		KeyTime KeyTime { get; set; }

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x060049D8 RID: 18904
		// (set) Token: 0x060049D9 RID: 18905
		object Value { get; set; }
	}
}
