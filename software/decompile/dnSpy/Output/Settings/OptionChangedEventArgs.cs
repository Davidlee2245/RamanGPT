using System;

namespace dnSpy.Output.Settings
{
	// Token: 0x0200025B RID: 603
	internal sealed class OptionChangedEventArgs : EventArgs
	{
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x00058D10 File Offset: 0x00056F10
		public string ContentType { get; }

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x00058D18 File Offset: 0x00056F18
		public string OptionId { get; }

		// Token: 0x0600163B RID: 5691 RVA: 0x00058D20 File Offset: 0x00056F20
		public OptionChangedEventArgs(string contentType, string optionId)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.ContentType = contentType;
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			this.OptionId = optionId;
		}
	}
}
