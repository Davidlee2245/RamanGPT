using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Converters;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020003EC RID: 1004
	[ValueSerializer(typeof(CacheModeValueSerializer))]
	[TypeConverter(typeof(CacheModeConverter))]
	public abstract class CacheMode : Animatable, DUCE.IResource
	{
		// Token: 0x060029DA RID: 10714 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal CacheMode()
		{
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x00116FE8 File Offset: 0x001155E8
		internal static CacheMode Parse(string value)
		{
			if (value == "BitmapCache")
			{
				return new BitmapCache();
			}
			throw new FormatException(SR.Get("Parsers_IllegalToken"));
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool CanSerializeToString()
		{
			return false;
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x0011701D File Offset: 0x0011561D
		public new CacheMode Clone()
		{
			return (CacheMode)base.Clone();
		}

		// Token: 0x060029DF RID: 10719 RVA: 0x0011702A File Offset: 0x0011562A
		public new CacheMode CloneCurrentValue()
		{
			return (CacheMode)base.CloneCurrentValue();
		}

		// Token: 0x060029E0 RID: 10720
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x060029E1 RID: 10721 RVA: 0x00117038 File Offset: 0x00115638
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x060029E2 RID: 10722
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x060029E3 RID: 10723 RVA: 0x00117074 File Offset: 0x00115674
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x060029E4 RID: 10724
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x060029E5 RID: 10725 RVA: 0x001170B0 File Offset: 0x001156B0
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x060029E6 RID: 10726
		internal abstract int GetChannelCountCore();

		// Token: 0x060029E7 RID: 10727 RVA: 0x001170EC File Offset: 0x001156EC
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x060029E8 RID: 10728
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x060029E9 RID: 10729 RVA: 0x001170F4 File Offset: 0x001156F4
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}
	}
}
