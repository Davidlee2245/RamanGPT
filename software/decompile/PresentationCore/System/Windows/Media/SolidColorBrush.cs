using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200011E RID: 286
	public sealed class SolidColorBrush : Brush
	{
		// Token: 0x06000E53 RID: 3667 RVA: 0x000A9AC3 File Offset: 0x000A80C3
		public SolidColorBrush()
		{
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000A9ACB File Offset: 0x000A80CB
		public SolidColorBrush(Color color)
		{
			this.Color = color;
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x000A9ADC File Offset: 0x000A80DC
		[FriendAccessAllowed]
		internal static bool SerializeOn(BinaryWriter writer, string stringValue)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			KnownColor knownColor = KnownColors.ColorStringToKnownColor(stringValue);
			SolidColorBrush.TwoWayDictionary<SolidColorBrush, string> obj = SolidColorBrush.s_knownSolidColorBrushStringCache;
			lock (obj)
			{
				if (SolidColorBrush.s_knownSolidColorBrushStringCache.ContainsValue(stringValue))
				{
					knownColor = KnownColors.ArgbStringToKnownColor(stringValue);
				}
			}
			if (knownColor != KnownColor.UnknownColor)
			{
				writer.Write(1);
				writer.Write((uint)knownColor);
				return true;
			}
			stringValue = stringValue.Trim();
			if (stringValue.Length > 3)
			{
				writer.Write(2);
				writer.Write(stringValue);
				return true;
			}
			return false;
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000A9B74 File Offset: 0x000A8174
		public static object DeserializeFrom(BinaryReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			return SolidColorBrush.DeserializeFrom(reader, null);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000A9B8C File Offset: 0x000A818C
		internal static object DeserializeFrom(BinaryReader reader, ITypeDescriptorContext context)
		{
			SolidColorBrush.SerializationBrushType serializationBrushType = (SolidColorBrush.SerializationBrushType)reader.ReadByte();
			if (serializationBrushType == SolidColorBrush.SerializationBrushType.KnownSolidColor)
			{
				SolidColorBrush solidColorBrush = KnownColors.SolidColorBrushFromUint(reader.ReadUInt32());
				SolidColorBrush.TwoWayDictionary<SolidColorBrush, string> obj = SolidColorBrush.s_knownSolidColorBrushStringCache;
				lock (obj)
				{
					if (!SolidColorBrush.s_knownSolidColorBrushStringCache.ContainsKey(solidColorBrush))
					{
						string value = solidColorBrush.Color.ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
						SolidColorBrush.s_knownSolidColorBrushStringCache[solidColorBrush] = value;
					}
				}
				return solidColorBrush;
			}
			if (serializationBrushType == SolidColorBrush.SerializationBrushType.OtherColor)
			{
				string text = reader.ReadString();
				return new BrushConverter().ConvertFromInvariantString(context, text);
			}
			throw new Exception(SR.Get("BrushUnknownBamlType"));
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000A9C38 File Offset: 0x000A8238
		internal override bool CanSerializeToString()
		{
			return !base.HasAnimatedProperties && !base.HasAnyExpression() && base.Transform.IsIdentity && DoubleUtil.AreClose(base.Opacity, 1.0);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x000A9C70 File Offset: 0x000A8270
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			string text = this.Color.ConvertToString(format, provider);
			if (format == null && provider == TypeConverterHelper.InvariantEnglishUS && KnownColors.IsKnownSolidColorBrush(this))
			{
				SolidColorBrush.TwoWayDictionary<SolidColorBrush, string> obj = SolidColorBrush.s_knownSolidColorBrushStringCache;
				lock (obj)
				{
					string text2 = null;
					if (SolidColorBrush.s_knownSolidColorBrushStringCache.TryGetValue(this, out text2))
					{
						text = text2;
					}
					else
					{
						SolidColorBrush.s_knownSolidColorBrushStringCache[this] = text;
					}
				}
			}
			return text;
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x000A9CF4 File Offset: 0x000A82F4
		public new SolidColorBrush Clone()
		{
			return (SolidColorBrush)base.Clone();
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x000A9D01 File Offset: 0x000A8301
		public new SolidColorBrush CloneCurrentValue()
		{
			return (SolidColorBrush)base.CloneCurrentValue();
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000A9D0E File Offset: 0x000A830E
		private static void ColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((SolidColorBrush)d).PropertyChanged(SolidColorBrush.ColorProperty);
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x000A9D20 File Offset: 0x000A8320
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x000A9D32 File Offset: 0x000A8332
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(SolidColorBrush.ColorProperty);
			}
			set
			{
				base.SetValueInternal(SolidColorBrush.ColorProperty, value);
			}
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x000A9D45 File Offset: 0x000A8345
		protected override Freezable CreateInstanceCore()
		{
			return new SolidColorBrush();
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x000A9D4C File Offset: 0x000A834C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hRelativeTransform;
				if (relativeTransform == null || relativeTransform == Transform.Identity)
				{
					hRelativeTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hRelativeTransform = ((DUCE.IResource)relativeTransform).GetHandle(channel);
				}
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Brush.OpacityProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(SolidColorBrush.ColorProperty, channel);
				DUCE.MILCMD_SOLIDCOLORBRUSH milcmd_SOLIDCOLORBRUSH;
				milcmd_SOLIDCOLORBRUSH.Type = MILCMD.MilCmdSolidColorBrush;
				milcmd_SOLIDCOLORBRUSH.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_SOLIDCOLORBRUSH.Opacity = base.Opacity;
				}
				milcmd_SOLIDCOLORBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_SOLIDCOLORBRUSH.hTransform = hTransform;
				milcmd_SOLIDCOLORBRUSH.hRelativeTransform = hRelativeTransform;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_SOLIDCOLORBRUSH.Color = CompositionResourceManager.ColorToMilColorF(this.Color);
				}
				milcmd_SOLIDCOLORBRUSH.hColorAnimations = animationResourceHandle2;
				channel.SendCommand((byte*)(&milcmd_SOLIDCOLORBRUSH), sizeof(DUCE.MILCMD_SOLIDCOLORBRUSH));
			}
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x000A9E54 File Offset: 0x000A8454
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SOLIDCOLORBRUSH))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x000A9EB4 File Offset: 0x000A84B4
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x000A9EF8 File Offset: 0x000A84F8
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x000A9F06 File Offset: 0x000A8506
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x000A9F13 File Offset: 0x000A8513
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x000A9F24 File Offset: 0x000A8524
		static SolidColorBrush()
		{
			Type typeFromHandle = typeof(SolidColorBrush);
			SolidColorBrush.ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeFromHandle, Colors.Transparent, new PropertyChangedCallback(SolidColorBrush.ColorPropertyChanged), null, true, null);
		}

		// Token: 0x04000AFA RID: 2810
		private static SolidColorBrush.TwoWayDictionary<SolidColorBrush, string> s_knownSolidColorBrushStringCache = new SolidColorBrush.TwoWayDictionary<SolidColorBrush, string>(ReferenceEqualityComparer.Instance);

		// Token: 0x04000AFB RID: 2811
		public static readonly DependencyProperty ColorProperty;

		// Token: 0x04000AFC RID: 2812
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04000AFD RID: 2813
		internal static Color s_Color = Colors.Transparent;

		// Token: 0x020006C7 RID: 1735
		internal enum SerializationBrushType : byte
		{
			// Token: 0x04002B2F RID: 11055
			Unknown,
			// Token: 0x04002B30 RID: 11056
			KnownSolidColor,
			// Token: 0x04002B31 RID: 11057
			OtherColor
		}

		// Token: 0x020006C8 RID: 1736
		internal class TwoWayDictionary<TKey, TValue>
		{
			// Token: 0x060043CD RID: 17357 RVA: 0x0016C1E0 File Offset: 0x0016A7E0
			public TwoWayDictionary() : this(null, null)
			{
			}

			// Token: 0x060043CE RID: 17358 RVA: 0x0016C1EA File Offset: 0x0016A7EA
			public TwoWayDictionary(IEqualityComparer<TKey> keyComparer) : this(keyComparer, null)
			{
			}

			// Token: 0x060043CF RID: 17359 RVA: 0x0016C1F4 File Offset: 0x0016A7F4
			public TwoWayDictionary(IEqualityComparer<TValue> valueComparer) : this(null, valueComparer)
			{
			}

			// Token: 0x060043D0 RID: 17360 RVA: 0x0016C1FE File Offset: 0x0016A7FE
			public TwoWayDictionary(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
			{
				this.fwdDictionary = new Dictionary<TKey, TValue>(keyComparer);
				this.revDictionary = new Dictionary<TValue, List<TKey>>(valueComparer);
			}

			// Token: 0x060043D1 RID: 17361 RVA: 0x0016C21E File Offset: 0x0016A81E
			public bool TryGetValue(TKey key, out TValue value)
			{
				return this.fwdDictionary.TryGetValue(key, out value);
			}

			// Token: 0x060043D2 RID: 17362 RVA: 0x0016C22D File Offset: 0x0016A82D
			public bool TryGetKeys(TValue value, out List<TKey> keys)
			{
				return this.revDictionary.TryGetValue(value, out keys);
			}

			// Token: 0x060043D3 RID: 17363 RVA: 0x0016C23C File Offset: 0x0016A83C
			public bool ContainsValue(TValue value)
			{
				return this.revDictionary.ContainsKey(value);
			}

			// Token: 0x060043D4 RID: 17364 RVA: 0x0016C24A File Offset: 0x0016A84A
			public bool ContainsKey(TKey key)
			{
				return this.fwdDictionary.ContainsKey(key);
			}

			// Token: 0x17000EBF RID: 3775
			public TValue this[TKey key]
			{
				get
				{
					return this.fwdDictionary[key];
				}
				set
				{
					this.fwdDictionary[key] = value;
					List<TKey> list;
					if (!this.revDictionary.TryGetValue(value, out list))
					{
						list = new List<TKey>();
						this.revDictionary[value] = list;
					}
					list.Add(key);
				}
			}

			// Token: 0x060043D7 RID: 17367 RVA: 0x0016C2AC File Offset: 0x0016A8AC
			public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
			{
				return this.fwdDictionary.GetEnumerator();
			}

			// Token: 0x04002B32 RID: 11058
			private Dictionary<TKey, TValue> fwdDictionary;

			// Token: 0x04002B33 RID: 11059
			private Dictionary<TValue, List<TKey>> revDictionary;
		}
	}
}
