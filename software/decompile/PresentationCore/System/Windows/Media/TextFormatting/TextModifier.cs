using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002B2 RID: 690
	public abstract class TextModifier : TextRun
	{
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x000E0C38 File Offset: 0x000DF238
		public sealed override CharacterBufferReference CharacterBufferReference
		{
			get
			{
				return default(CharacterBufferReference);
			}
		}

		// Token: 0x06001DAC RID: 7596
		public abstract TextRunProperties ModifyProperties(TextRunProperties properties);

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001DAD RID: 7597
		public abstract bool HasDirectionalEmbedding { get; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001DAE RID: 7598
		public abstract FlowDirection FlowDirection { get; }
	}
}
