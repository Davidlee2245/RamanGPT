using System;
using System.ComponentModel;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Effects
{
	// Token: 0x020003EA RID: 1002
	public abstract class Effect : Animatable, DUCE.IResource
	{
		// Token: 0x060029B3 RID: 10675 RVA: 0x00116B7B File Offset: 0x0011517B
		static Effect()
		{
			Effect.ImplicitInput.Freeze();
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060029B4 RID: 10676 RVA: 0x00116B91 File Offset: 0x00115191
		// (set) Token: 0x060029B5 RID: 10677 RVA: 0x00116B98 File Offset: 0x00115198
		[Browsable(false)]
		public static Brush ImplicitInput { get; private set; } = new ImplicitInputBrush();

		// Token: 0x060029B7 RID: 10679
		internal abstract Rect GetRenderBounds(Rect contentBounds);

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060029B8 RID: 10680 RVA: 0x00116BB3 File Offset: 0x001151B3
		protected internal virtual GeneralTransform EffectMapping
		{
			get
			{
				return Transform.Identity;
			}
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x00116BBC File Offset: 0x001151BC
		internal GeneralTransform CoerceToUnitSpaceGeneralTransform(GeneralTransform gt, Rect worldBounds)
		{
			GeneralTransform result;
			if (gt == Transform.Identity)
			{
				result = Transform.Identity;
			}
			else
			{
				if (this._mruWorldBounds != worldBounds || this._mruInnerGeneralTransform != gt)
				{
					this._mruWorldBounds = worldBounds;
					this._mruInnerGeneralTransform = gt;
					this._mruWorldSpaceGeneralTransform = new Effect.UnitSpaceCoercingGeneralTransform(worldBounds, gt);
				}
				result = this._mruWorldSpaceGeneralTransform;
			}
			return result;
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x00116C13 File Offset: 0x00115213
		private static Point UnitToWorldUnsafe(Point unitPoint, Rect worldBounds)
		{
			return new Point(worldBounds.Left + unitPoint.X * worldBounds.Width, worldBounds.Top + unitPoint.Y * worldBounds.Height);
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x00116C48 File Offset: 0x00115248
		internal static Point? UnitToWorld(Point unitPoint, Rect worldBounds)
		{
			if (!worldBounds.IsEmpty)
			{
				return new Point?(Effect.UnitToWorldUnsafe(unitPoint, worldBounds));
			}
			return null;
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x00116C74 File Offset: 0x00115274
		internal static Point? WorldToUnit(Point worldPoint, Rect worldBounds)
		{
			if (worldBounds.Width == 0.0 || worldBounds.Height == 0.0)
			{
				return null;
			}
			return new Point?(new Point((worldPoint.X - worldBounds.Left) / worldBounds.Width, (worldPoint.Y - worldBounds.Top) / worldBounds.Height));
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x00116CE7 File Offset: 0x001152E7
		internal static Rect UnitToWorld(Rect unitRect, Rect worldBounds)
		{
			if (!worldBounds.IsEmpty)
			{
				return new Rect(Effect.UnitToWorldUnsafe(unitRect.TopLeft, worldBounds), Effect.UnitToWorldUnsafe(unitRect.BottomRight, worldBounds));
			}
			return Rect.Empty;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x00116D18 File Offset: 0x00115318
		internal static Rect? WorldToUnit(Rect worldRect, Rect worldBounds)
		{
			Point? point = Effect.WorldToUnit(worldRect.TopLeft, worldBounds);
			Point? point2 = Effect.WorldToUnit(worldRect.BottomRight, worldBounds);
			if (point == null || point2 == null)
			{
				return null;
			}
			return new Rect?(new Rect(point.Value, point2.Value));
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x00116D75 File Offset: 0x00115375
		public new Effect Clone()
		{
			return (Effect)base.Clone();
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x00116D82 File Offset: 0x00115382
		public new Effect CloneCurrentValue()
		{
			return (Effect)base.CloneCurrentValue();
		}

		// Token: 0x060029C1 RID: 10689
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x060029C2 RID: 10690 RVA: 0x00116D90 File Offset: 0x00115390
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x060029C3 RID: 10691
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x060029C4 RID: 10692 RVA: 0x00116DCC File Offset: 0x001153CC
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x060029C5 RID: 10693
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x060029C6 RID: 10694 RVA: 0x00116E08 File Offset: 0x00115408
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x060029C7 RID: 10695
		internal abstract int GetChannelCountCore();

		// Token: 0x060029C8 RID: 10696 RVA: 0x00116E44 File Offset: 0x00115444
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x060029C9 RID: 10697
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x060029CA RID: 10698 RVA: 0x00116E4C File Offset: 0x0011544C
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x04001D36 RID: 7478
		private Rect _mruWorldBounds = Rect.Empty;

		// Token: 0x04001D37 RID: 7479
		private GeneralTransform _mruInnerGeneralTransform;

		// Token: 0x04001D38 RID: 7480
		private GeneralTransform _mruWorldSpaceGeneralTransform;

		// Token: 0x020008AE RID: 2222
		private class UnitSpaceCoercingGeneralTransform : GeneralTransform
		{
			// Token: 0x060057CB RID: 22475 RVA: 0x001A73DF File Offset: 0x001A59DF
			public UnitSpaceCoercingGeneralTransform(Rect worldBounds, GeneralTransform innerTransform)
			{
				this._worldBounds = worldBounds;
				this._innerTransform = innerTransform;
				this._isInverse = false;
			}

			// Token: 0x17001276 RID: 4726
			// (get) Token: 0x060057CC RID: 22476 RVA: 0x001A73FC File Offset: 0x001A59FC
			public override GeneralTransform Inverse
			{
				get
				{
					if (this._inverseTransform == null)
					{
						this._inverseTransform = (Effect.UnitSpaceCoercingGeneralTransform)base.Clone();
						this._inverseTransform._isInverse = !this._isInverse;
					}
					return this._inverseTransform;
				}
			}

			// Token: 0x060057CD RID: 22477 RVA: 0x001A7434 File Offset: 0x001A5A34
			public override Rect TransformBounds(Rect rect)
			{
				Point point = default(Point);
				Point point2 = default(Point);
				if (!this.TryTransform(rect.TopLeft, out point) || !this.TryTransform(rect.BottomRight, out point2))
				{
					return Rect.Empty;
				}
				return new Rect(point, point2);
			}

			// Token: 0x060057CE RID: 22478 RVA: 0x001A7484 File Offset: 0x001A5A84
			public override bool TryTransform(Point inPoint, out Point result)
			{
				bool result2 = false;
				result = default(Point);
				Point? point = Effect.WorldToUnit(inPoint, this._worldBounds);
				Point unitPoint;
				if (point != null && this.GetCorrectInnerTransform().TryTransform(point.Value, out unitPoint))
				{
					Point? point2 = Effect.UnitToWorld(unitPoint, this._worldBounds);
					if (point2 != null)
					{
						result = point2.Value;
						result2 = true;
					}
				}
				return result2;
			}

			// Token: 0x060057CF RID: 22479 RVA: 0x001A74EC File Offset: 0x001A5AEC
			protected override Freezable CreateInstanceCore()
			{
				return new Effect.UnitSpaceCoercingGeneralTransform(this._worldBounds, this._innerTransform)
				{
					_isInverse = this._isInverse
				};
			}

			// Token: 0x060057D0 RID: 22480 RVA: 0x001A750C File Offset: 0x001A5B0C
			private GeneralTransform GetCorrectInnerTransform()
			{
				GeneralTransform result;
				if (this._isInverse)
				{
					if (this._innerTransformInverse == null)
					{
						this._innerTransformInverse = this._innerTransform.Inverse;
					}
					result = this._innerTransformInverse;
				}
				else
				{
					result = this._innerTransform;
				}
				return result;
			}

			// Token: 0x040030A9 RID: 12457
			private readonly Rect _worldBounds;

			// Token: 0x040030AA RID: 12458
			private readonly GeneralTransform _innerTransform;

			// Token: 0x040030AB RID: 12459
			private GeneralTransform _innerTransformInverse;

			// Token: 0x040030AC RID: 12460
			private bool _isInverse;

			// Token: 0x040030AD RID: 12461
			private Effect.UnitSpaceCoercingGeneralTransform _inverseTransform;
		}
	}
}
