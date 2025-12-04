using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000703 RID: 1795
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class Material : Animatable, IFormattable, DUCE.IResource
	{
		// Token: 0x0600454F RID: 17743 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal Material()
		{
		}

		// Token: 0x06004550 RID: 17744 RVA: 0x0016F982 File Offset: 0x0016DF82
		public new Material Clone()
		{
			return (Material)base.Clone();
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x0016F98F File Offset: 0x0016DF8F
		public new Material CloneCurrentValue()
		{
			return (Material)base.CloneCurrentValue();
		}

		// Token: 0x06004552 RID: 17746
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x06004553 RID: 17747 RVA: 0x0016F99C File Offset: 0x0016DF9C
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06004554 RID: 17748
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x06004555 RID: 17749 RVA: 0x0016F9D8 File Offset: 0x0016DFD8
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06004556 RID: 17750
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06004557 RID: 17751 RVA: 0x0016FA14 File Offset: 0x0016E014
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06004558 RID: 17752
		internal abstract int GetChannelCountCore();

		// Token: 0x06004559 RID: 17753 RVA: 0x0016FA50 File Offset: 0x0016E050
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x0600455A RID: 17754
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x0600455B RID: 17755 RVA: 0x0016FA58 File Offset: 0x0016E058
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x0600455C RID: 17756 RVA: 0x0016FA61 File Offset: 0x0016E061
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x0600455D RID: 17757 RVA: 0x0016FA71 File Offset: 0x0016E071
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x0600455E RID: 17758 RVA: 0x0016FA81 File Offset: 0x0016E081
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600455F RID: 17759 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}
	}
}
