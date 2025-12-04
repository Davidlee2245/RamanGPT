using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000678 RID: 1656
	public class MediaTimeline : Timeline, IUriContext
	{
		// Token: 0x060041E4 RID: 16868 RVA: 0x00167570 File Offset: 0x00165B70
		public MediaTimeline(Uri source) : this()
		{
			this.Source = source;
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x0016757F File Offset: 0x00165B7F
		internal MediaTimeline(ITypeDescriptorContext context, Uri source) : this()
		{
			this._context = context;
			this.Source = source;
		}

		// Token: 0x060041E6 RID: 16870 RVA: 0x0010BFA6 File Offset: 0x0010A5A6
		public MediaTimeline()
		{
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x00167595 File Offset: 0x00165B95
		public MediaTimeline(TimeSpan? beginTime) : this()
		{
			base.BeginTime = beginTime;
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x001675A4 File Offset: 0x00165BA4
		public MediaTimeline(TimeSpan? beginTime, Duration duration) : this()
		{
			base.BeginTime = beginTime;
			base.Duration = duration;
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x001675BA File Offset: 0x00165BBA
		public MediaTimeline(TimeSpan? beginTime, Duration duration, RepeatBehavior repeatBehavior) : this()
		{
			base.BeginTime = beginTime;
			base.Duration = duration;
			base.RepeatBehavior = repeatBehavior;
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x060041EA RID: 16874 RVA: 0x001675D7 File Offset: 0x00165BD7
		// (set) Token: 0x060041EB RID: 16875 RVA: 0x001675DF File Offset: 0x00165BDF
		Uri IUriContext.BaseUri
		{
			get
			{
				return this._baseUri;
			}
			set
			{
				this._baseUri = value;
			}
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x001675E8 File Offset: 0x00165BE8
		protected internal override Clock AllocateClock()
		{
			if (this.Source == null)
			{
				throw new InvalidOperationException(SR.Get("Media_UriNotSpecified"));
			}
			return new MediaClock(this);
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x00167610 File Offset: 0x00165C10
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking);
			if (!flag)
			{
				return false;
			}
			if (isChecking)
			{
				flag &= !base.HasExpression(base.LookupEntry(MediaTimeline.SourceProperty.GlobalIndex), MediaTimeline.SourceProperty);
			}
			return flag;
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x00167650 File Offset: 0x00165C50
		protected override void CloneCore(Freezable sourceFreezable)
		{
			MediaTimeline sourceTimeline = (MediaTimeline)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceTimeline);
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x00167674 File Offset: 0x00165C74
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			MediaTimeline sourceTimeline = (MediaTimeline)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceTimeline);
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x00167698 File Offset: 0x00165C98
		protected override void GetAsFrozenCore(Freezable source)
		{
			MediaTimeline sourceTimeline = (MediaTimeline)source;
			base.GetAsFrozenCore(source);
			this.CopyCommon(sourceTimeline);
		}

		// Token: 0x060041F1 RID: 16881 RVA: 0x001676BC File Offset: 0x00165CBC
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			MediaTimeline sourceTimeline = (MediaTimeline)source;
			base.GetCurrentValueAsFrozenCore(source);
			this.CopyCommon(sourceTimeline);
		}

		// Token: 0x060041F2 RID: 16882 RVA: 0x001676DE File Offset: 0x00165CDE
		private void CopyCommon(MediaTimeline sourceTimeline)
		{
			this._context = sourceTimeline._context;
			this._baseUri = sourceTimeline._baseUri;
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x001676F8 File Offset: 0x00165CF8
		public new MediaClock CreateClock()
		{
			return (MediaClock)base.CreateClock();
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x00167708 File Offset: 0x00165D08
		protected override Duration GetNaturalDurationCore(Clock clock)
		{
			MediaClock mediaClock = (MediaClock)clock;
			if (mediaClock.Player == null)
			{
				return Duration.Automatic;
			}
			return mediaClock.Player.NaturalDuration;
		}

		// Token: 0x060041F5 RID: 16885 RVA: 0x00167735 File Offset: 0x00165D35
		public override string ToString()
		{
			if (null == this.Source)
			{
				throw new InvalidOperationException(SR.Get("Media_UriNotSpecified"));
			}
			return this.Source.ToString();
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x00167760 File Offset: 0x00165D60
		public new MediaTimeline Clone()
		{
			return (MediaTimeline)base.Clone();
		}

		// Token: 0x060041F7 RID: 16887 RVA: 0x0016776D File Offset: 0x00165D6D
		public new MediaTimeline CloneCurrentValue()
		{
			return (MediaTimeline)base.CloneCurrentValue();
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x060041F8 RID: 16888 RVA: 0x0016777A File Offset: 0x00165D7A
		// (set) Token: 0x060041F9 RID: 16889 RVA: 0x0016778C File Offset: 0x00165D8C
		public Uri Source
		{
			get
			{
				return (Uri)base.GetValue(MediaTimeline.SourceProperty);
			}
			set
			{
				base.SetValueInternal(MediaTimeline.SourceProperty, value);
			}
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x0016779A File Offset: 0x00165D9A
		protected override Freezable CreateInstanceCore()
		{
			return new MediaTimeline();
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x060041FB RID: 16891 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x001677A4 File Offset: 0x00165DA4
		static MediaTimeline()
		{
			Type typeFromHandle = typeof(MediaTimeline);
			MediaTimeline.SourceProperty = Animatable.RegisterProperty("Source", typeof(Uri), typeFromHandle, null, null, null, false, null);
		}

		// Token: 0x040029BC RID: 10684
		internal const uint LastTimelineFlag = 1U;

		// Token: 0x040029BD RID: 10685
		internal ITypeDescriptorContext _context;

		// Token: 0x040029BE RID: 10686
		private Uri _baseUri;

		// Token: 0x040029BF RID: 10687
		public static readonly DependencyProperty SourceProperty;

		// Token: 0x040029C0 RID: 10688
		internal static Uri s_Source;
	}
}
