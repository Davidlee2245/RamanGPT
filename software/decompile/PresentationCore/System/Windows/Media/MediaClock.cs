using System;
using System.IO.Packaging;
using System.Windows.Markup;
using System.Windows.Media.Animation;

namespace System.Windows.Media
{
	// Token: 0x02000676 RID: 1654
	public class MediaClock : Clock
	{
		// Token: 0x0600412C RID: 16684 RVA: 0x0010B0CD File Offset: 0x001096CD
		protected internal MediaClock(MediaTimeline media) : base(media)
		{
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x0600412D RID: 16685 RVA: 0x001641FE File Offset: 0x001627FE
		public new MediaTimeline Timeline
		{
			get
			{
				return (MediaTimeline)base.Timeline;
			}
		}

		// Token: 0x0600412E RID: 16686 RVA: 0x00087B3A File Offset: 0x0008613A
		protected override bool GetCanSlip()
		{
			return true;
		}

		// Token: 0x0600412F RID: 16687 RVA: 0x0016420B File Offset: 0x0016280B
		protected override TimeSpan GetCurrentTimeCore()
		{
			if (this._mediaPlayer != null)
			{
				return this._mediaPlayer.Position;
			}
			return base.GetCurrentTimeCore();
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x00164227 File Offset: 0x00162827
		protected override void Stopped()
		{
			if (this._mediaPlayer != null)
			{
				this._mediaPlayer.SetSpeedRatio(0.0);
				this._mediaPlayer.SetPosition(TimeSpan.FromTicks(0L));
			}
		}

		// Token: 0x06004131 RID: 16689 RVA: 0x00164257 File Offset: 0x00162857
		protected override void SpeedChanged()
		{
			this.Sync();
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x00164257 File Offset: 0x00162857
		protected override void DiscontinuousTimeMovement()
		{
			this.Sync();
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x00164260 File Offset: 0x00162860
		private void Sync()
		{
			if (this._mediaPlayer != null)
			{
				double? currentGlobalSpeed = base.CurrentGlobalSpeed;
				double num = (currentGlobalSpeed != null) ? currentGlobalSpeed.Value : 0.0;
				TimeSpan? currentTime = base.CurrentTime;
				TimeSpan position = (currentTime != null) ? currentTime.Value : TimeSpan.Zero;
				if (num == 0.0)
				{
					this._mediaPlayer.SetSpeedRatio(num);
					this._mediaPlayer.SetPosition(position);
					return;
				}
				this._mediaPlayer.SetPosition(position);
				this._mediaPlayer.SetSpeedRatio(num);
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06004134 RID: 16692 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool NeedsTicksWhenActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06004135 RID: 16693 RVA: 0x001642F4 File Offset: 0x001628F4
		// (set) Token: 0x06004136 RID: 16694 RVA: 0x001642FC File Offset: 0x001628FC
		internal MediaPlayer Player
		{
			get
			{
				return this._mediaPlayer;
			}
			set
			{
				MediaPlayer mediaPlayer = this._mediaPlayer;
				if (value != mediaPlayer)
				{
					this._mediaPlayer = value;
					if (mediaPlayer != null)
					{
						mediaPlayer.Clock = null;
					}
					if (value != null)
					{
						value.Clock = this;
						Uri baseUri = ((IUriContext)this.Timeline).BaseUri;
						Uri source;
						if (baseUri != null && baseUri.Scheme != PackUriHelper.UriSchemePack && !this.Timeline.Source.IsAbsoluteUri)
						{
							source = new Uri(baseUri, this.Timeline.Source);
						}
						else
						{
							source = this.Timeline.Source;
						}
						value.SetSource(source);
						this.SpeedChanged();
					}
				}
			}
		}

		// Token: 0x040029A4 RID: 10660
		private MediaPlayer _mediaPlayer;
	}
}
