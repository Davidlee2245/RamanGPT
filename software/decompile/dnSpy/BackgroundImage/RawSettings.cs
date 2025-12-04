using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.Settings;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000757 RID: 1879
	internal sealed class RawSettings : IEquatable<RawSettings>
	{
		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x060038B4 RID: 14516 RVA: 0x000DC41D File Offset: 0x000DA61D
		public bool IsValid
		{
			get
			{
				return this.Id != null;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x060038B5 RID: 14517 RVA: 0x000DC428 File Offset: 0x000DA628
		// (set) Token: 0x060038B6 RID: 14518 RVA: 0x000DC430 File Offset: 0x000DA630
		public string Id { get; private set; }

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x060038B7 RID: 14519 RVA: 0x000DC439 File Offset: 0x000DA639
		// (set) Token: 0x060038B8 RID: 14520 RVA: 0x000DC441 File Offset: 0x000DA641
		public Stretch Stretch { get; set; }

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x060038B9 RID: 14521 RVA: 0x000DC44A File Offset: 0x000DA64A
		// (set) Token: 0x060038BA RID: 14522 RVA: 0x000DC452 File Offset: 0x000DA652
		public StretchDirection StretchDirection { get; set; }

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x060038BB RID: 14523 RVA: 0x000DC45B File Offset: 0x000DA65B
		// (set) Token: 0x060038BC RID: 14524 RVA: 0x000DC463 File Offset: 0x000DA663
		public double Opacity { get; set; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x060038BD RID: 14525 RVA: 0x000DC46C File Offset: 0x000DA66C
		// (set) Token: 0x060038BE RID: 14526 RVA: 0x000DC474 File Offset: 0x000DA674
		public double HorizontalOffset { get; set; }

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x060038BF RID: 14527 RVA: 0x000DC47D File Offset: 0x000DA67D
		// (set) Token: 0x060038C0 RID: 14528 RVA: 0x000DC485 File Offset: 0x000DA685
		public double VerticalOffset { get; set; }

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x000DC48E File Offset: 0x000DA68E
		// (set) Token: 0x060038C2 RID: 14530 RVA: 0x000DC496 File Offset: 0x000DA696
		public double LeftMarginWidthPercent { get; set; }

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x060038C3 RID: 14531 RVA: 0x000DC49F File Offset: 0x000DA69F
		// (set) Token: 0x060038C4 RID: 14532 RVA: 0x000DC4A7 File Offset: 0x000DA6A7
		public double RightMarginWidthPercent { get; set; }

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x060038C5 RID: 14533 RVA: 0x000DC4B0 File Offset: 0x000DA6B0
		// (set) Token: 0x060038C6 RID: 14534 RVA: 0x000DC4B8 File Offset: 0x000DA6B8
		public double TopMarginHeightPercent { get; set; }

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x060038C7 RID: 14535 RVA: 0x000DC4C1 File Offset: 0x000DA6C1
		// (set) Token: 0x060038C8 RID: 14536 RVA: 0x000DC4C9 File Offset: 0x000DA6C9
		public double BottomMarginHeightPercent { get; set; }

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x060038C9 RID: 14537 RVA: 0x000DC4D2 File Offset: 0x000DA6D2
		// (set) Token: 0x060038CA RID: 14538 RVA: 0x000DC4DA File Offset: 0x000DA6DA
		public double MaxHeight { get; set; }

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x060038CB RID: 14539 RVA: 0x000DC4E3 File Offset: 0x000DA6E3
		// (set) Token: 0x060038CC RID: 14540 RVA: 0x000DC4EB File Offset: 0x000DA6EB
		public double MaxWidth { get; set; }

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x060038CD RID: 14541 RVA: 0x000DC4F4 File Offset: 0x000DA6F4
		// (set) Token: 0x060038CE RID: 14542 RVA: 0x000DC4FC File Offset: 0x000DA6FC
		public double Zoom { get; set; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x060038CF RID: 14543 RVA: 0x000DC505 File Offset: 0x000DA705
		// (set) Token: 0x060038D0 RID: 14544 RVA: 0x000DC50D File Offset: 0x000DA70D
		public ImagePlacement ImagePlacement { get; set; }

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x060038D1 RID: 14545 RVA: 0x000DC516 File Offset: 0x000DA716
		// (set) Token: 0x060038D2 RID: 14546 RVA: 0x000DC51E File Offset: 0x000DA71E
		public bool IsRandom { get; set; }

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x060038D3 RID: 14547 RVA: 0x000DC527 File Offset: 0x000DA727
		// (set) Token: 0x060038D4 RID: 14548 RVA: 0x000DC52F File Offset: 0x000DA72F
		public bool IsEnabled { get; set; }

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x060038D5 RID: 14549 RVA: 0x000DC538 File Offset: 0x000DA738
		// (set) Token: 0x060038D6 RID: 14550 RVA: 0x000DC540 File Offset: 0x000DA740
		public TimeSpan Interval { get; set; }

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x060038D7 RID: 14551 RVA: 0x000DC549 File Offset: 0x000DA749
		// (set) Token: 0x060038D8 RID: 14552 RVA: 0x000DC551 File Offset: 0x000DA751
		public string[] Images
		{
			get
			{
				return this.images;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.images = value;
			}
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x000DC56C File Offset: 0x000DA76C
		private RawSettings()
		{
			this.Id = null;
			this.images = Array.Empty<string>();
			this.Stretch = Stretch.None;
			this.StretchDirection = StretchDirection.Both;
			this.Opacity = 0.35;
			this.HorizontalOffset = 0.0;
			this.VerticalOffset = 0.0;
			this.LeftMarginWidthPercent = 0.0;
			this.RightMarginWidthPercent = 0.0;
			this.TopMarginHeightPercent = 0.0;
			this.BottomMarginHeightPercent = 0.0;
			this.MaxHeight = 0.0;
			this.MaxWidth = 0.0;
			this.Zoom = 100.0;
			this.ImagePlacement = ImagePlacement.BottomRight;
			this.IsRandom = false;
			this.IsEnabled = true;
			this.Interval = DefaultRawSettings.Interval;
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x000DC655 File Offset: 0x000DA855
		public RawSettings(RawSettings other)
		{
			this.Id = other.Id;
			this.CopyFrom(other);
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x000DC670 File Offset: 0x000DA870
		public RawSettings(string id, DefaultImageSettings defaultSettings)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this.Id = id;
			this.images = (defaultSettings.Images ?? Array.Empty<string>());
			this.Stretch = defaultSettings.Stretch.GetValueOrDefault();
			this.StretchDirection = (defaultSettings.StretchDirection ?? StretchDirection.Both);
			this.Opacity = (defaultSettings.Opacity ?? 0.35);
			this.HorizontalOffset = defaultSettings.HorizontalOffset.GetValueOrDefault();
			this.VerticalOffset = defaultSettings.VerticalOffset.GetValueOrDefault();
			this.LeftMarginWidthPercent = defaultSettings.LeftMarginWidthPercent.GetValueOrDefault();
			this.RightMarginWidthPercent = defaultSettings.RightMarginWidthPercent.GetValueOrDefault();
			this.TopMarginHeightPercent = defaultSettings.TopMarginHeightPercent.GetValueOrDefault();
			this.BottomMarginHeightPercent = defaultSettings.BottomMarginHeightPercent.GetValueOrDefault();
			this.MaxHeight = defaultSettings.MaxHeight.GetValueOrDefault();
			this.MaxWidth = defaultSettings.MaxWidth.GetValueOrDefault();
			this.Zoom = (defaultSettings.Zoom ?? 100.0);
			this.ImagePlacement = (defaultSettings.ImagePlacement ?? ImagePlacement.BottomRight);
			this.IsRandom = defaultSettings.IsRandom.GetValueOrDefault();
			this.IsEnabled = (defaultSettings.IsEnabled ?? true);
			this.Interval = (defaultSettings.Interval ?? DefaultRawSettings.Interval);
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x000DC84D File Offset: 0x000DAA4D
		public RawSettings(string id) : this()
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this.Id = id;
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x000DC86B File Offset: 0x000DAA6B
		public RawSettings(ISettingsSection section)
		{
			this.ReadSettings(section);
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x000DC87C File Offset: 0x000DAA7C
		private void ReadSettings(ISettingsSection section)
		{
			this.Id = section.Attribute<string>("Id");
			this.Images = RawSettings.FilterOutImages(RawSettings.DeserializeImages(section.Attribute<string>("Images")) ?? Array.Empty<string>()).ToArray<string>();
			this.Stretch = section.Attribute<Stretch?>("Stretch").GetValueOrDefault();
			this.StretchDirection = (section.Attribute<StretchDirection?>("StretchDirection") ?? StretchDirection.Both);
			this.Opacity = (section.Attribute<double?>("Opacity") ?? 0.35);
			this.HorizontalOffset = section.Attribute<double?>("HorizontalOffset").GetValueOrDefault();
			this.VerticalOffset = section.Attribute<double?>("VerticalOffset").GetValueOrDefault();
			this.LeftMarginWidthPercent = section.Attribute<double?>("LeftMarginWidthPercent").GetValueOrDefault();
			this.RightMarginWidthPercent = section.Attribute<double?>("RightMarginWidthPercent").GetValueOrDefault();
			this.TopMarginHeightPercent = section.Attribute<double?>("TopMarginHeightPercent").GetValueOrDefault();
			this.BottomMarginHeightPercent = section.Attribute<double?>("BottomMarginHeightPercent").GetValueOrDefault();
			this.MaxHeight = section.Attribute<double?>("MaxHeight").GetValueOrDefault();
			this.MaxWidth = section.Attribute<double?>("MaxWidth").GetValueOrDefault();
			this.Zoom = (section.Attribute<double?>("Zoom") ?? 100.0);
			this.ImagePlacement = (section.Attribute<ImagePlacement?>("ImagePlacement") ?? ImagePlacement.BottomRight);
			this.IsRandom = section.Attribute<bool?>("IsRandom").GetValueOrDefault();
			this.IsEnabled = (section.Attribute<bool?>("IsEnabled") ?? true);
			this.Interval = (section.Attribute<TimeSpan?>("Interval") ?? DefaultRawSettings.Interval);
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x000DCAB2 File Offset: 0x000DACB2
		private static IEnumerable<string> FilterOutImages(string[] images)
		{
			return from a in images
			where !RawSettings.IsBetaImage(a)
			select a;
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x000DCAD9 File Offset: 0x000DACD9
		private static bool IsBetaImage(string image)
		{
			return image.EndsWith("pack://application:,,,/dnSpy;component/Images/DefaultWatermarkLight.png", StringComparison.CurrentCultureIgnoreCase) || image.EndsWith("pack://application:,,,/dnSpy;component/Images/DefaultWatermarkDark.png", StringComparison.CurrentCultureIgnoreCase);
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x000DCAF7 File Offset: 0x000DACF7
		private static string SerializeImages(string[] s)
		{
			return string.Join("<{[]}>", s);
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x000DCB04 File Offset: 0x000DAD04
		private static string[] DeserializeImages(string s)
		{
			if (s == null)
			{
				return Array.Empty<string>();
			}
			return (from a in s.Split(new string[]
			{
				"<{[]}>"
			}, StringSplitOptions.None)
			where !string.IsNullOrEmpty(a)
			select a.Trim()).ToArray<string>();
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x000DCB7C File Offset: 0x000DAD7C
		public void SaveSettings(ISettingsSection section)
		{
			section.Attribute<string>("Id", this.Id);
			section.Attribute<string>("Images", RawSettings.SerializeImages(this.Images));
			section.Attribute<Stretch>("Stretch", this.Stretch);
			section.Attribute<StretchDirection>("StretchDirection", this.StretchDirection);
			section.Attribute<double>("Opacity", this.Opacity);
			section.Attribute<double>("HorizontalOffset", this.HorizontalOffset);
			section.Attribute<double>("VerticalOffset", this.VerticalOffset);
			section.Attribute<double>("LeftMarginWidthPercent", this.LeftMarginWidthPercent);
			section.Attribute<double>("RightMarginWidthPercent", this.RightMarginWidthPercent);
			section.Attribute<double>("TopMarginHeightPercent", this.TopMarginHeightPercent);
			section.Attribute<double>("BottomMarginHeightPercent", this.BottomMarginHeightPercent);
			section.Attribute<double>("MaxHeight", this.MaxHeight);
			section.Attribute<double>("MaxWidth", this.MaxWidth);
			section.Attribute<double>("Zoom", this.Zoom);
			section.Attribute<ImagePlacement>("ImagePlacement", this.ImagePlacement);
			section.Attribute<bool>("IsRandom", this.IsRandom);
			section.Attribute<bool>("IsEnabled", this.IsEnabled);
			section.Attribute<TimeSpan>("Interval", this.Interval);
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x000DCCC0 File Offset: 0x000DAEC0
		public void CopyFrom(RawSettings other)
		{
			this.Images = other.Images;
			this.Stretch = other.Stretch;
			this.StretchDirection = other.StretchDirection;
			this.Opacity = other.Opacity;
			this.HorizontalOffset = other.HorizontalOffset;
			this.VerticalOffset = other.VerticalOffset;
			this.LeftMarginWidthPercent = other.LeftMarginWidthPercent;
			this.RightMarginWidthPercent = other.RightMarginWidthPercent;
			this.TopMarginHeightPercent = other.TopMarginHeightPercent;
			this.BottomMarginHeightPercent = other.BottomMarginHeightPercent;
			this.MaxHeight = other.MaxHeight;
			this.MaxWidth = other.MaxWidth;
			this.Zoom = other.Zoom;
			this.ImagePlacement = other.ImagePlacement;
			this.IsRandom = other.IsRandom;
			this.IsEnabled = other.IsEnabled;
			this.Interval = other.Interval;
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x000DCD99 File Offset: 0x000DAF99
		public RawSettings Clone()
		{
			return new RawSettings(this);
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x000DCDA1 File Offset: 0x000DAFA1
		public bool EqualsImages(RawSettings other)
		{
			return this.EqualsImagesInternal(this.Images, (other != null) ? other.Images : null);
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x000DCDBC File Offset: 0x000DAFBC
		public bool EqualsSettingsNoImages(RawSettings other)
		{
			return other != null && StringComparer.Ordinal.Equals(this.Id, other.Id) && this.Stretch == other.Stretch && this.StretchDirection == other.StretchDirection && this.Opacity == other.Opacity && this.HorizontalOffset == other.HorizontalOffset && this.VerticalOffset == other.VerticalOffset && this.LeftMarginWidthPercent == other.LeftMarginWidthPercent && this.RightMarginWidthPercent == other.RightMarginWidthPercent && this.TopMarginHeightPercent == other.TopMarginHeightPercent && this.BottomMarginHeightPercent == other.BottomMarginHeightPercent && this.MaxHeight == other.MaxHeight && this.MaxWidth == other.MaxWidth && this.Zoom == other.Zoom && this.ImagePlacement == other.ImagePlacement && this.IsRandom == other.IsRandom && this.IsEnabled == other.IsEnabled && !(this.Interval != other.Interval);
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x000DCEEE File Offset: 0x000DB0EE
		public bool Equals(RawSettings other)
		{
			return this.EqualsSettingsNoImages(other) && this.EqualsImages(other);
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x000DCF04 File Offset: 0x000DB104
		private bool EqualsImagesInternal(string[] a, string[] b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (!StringComparer.InvariantCultureIgnoreCase.Equals(a[i], b[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000DCF4C File Offset: 0x000DB14C
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RawSettings);
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x000DCF5C File Offset: 0x000DB15C
		public override int GetHashCode()
		{
			string id = this.Id;
			int hc = (id != null) ? id.GetHashCode() : 0;
			foreach (string i in this.Images)
			{
				hc ^= i.GetHashCode();
			}
			hc ^= (int)((int)this.Stretch << 14);
			hc ^= (int)((int)this.StretchDirection << 17);
			hc ^= this.Opacity.GetHashCode();
			hc ^= this.HorizontalOffset.GetHashCode();
			hc ^= this.VerticalOffset.GetHashCode();
			hc ^= this.LeftMarginWidthPercent.GetHashCode();
			hc ^= this.RightMarginWidthPercent.GetHashCode();
			hc ^= this.TopMarginHeightPercent.GetHashCode();
			hc ^= this.BottomMarginHeightPercent.GetHashCode();
			hc ^= this.MaxHeight.GetHashCode();
			hc ^= this.MaxWidth.GetHashCode();
			hc ^= this.Zoom.GetHashCode();
			hc ^= (int)this.ImagePlacement;
			hc ^= (this.IsRandom ? int.MinValue : 0);
			hc ^= (this.IsEnabled ? 1073741824 : 0);
			return hc ^ this.Interval.GetHashCode();
		}

		// Token: 0x040015B6 RID: 5558
		private string[] images;

		// Token: 0x040015B7 RID: 5559
		private const string SEP_STRING = "<{[]}>";
	}
}
