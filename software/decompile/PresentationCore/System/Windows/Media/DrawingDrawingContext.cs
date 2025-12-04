using System;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000624 RID: 1572
	internal class DrawingDrawingContext : DrawingContext
	{
		// Token: 0x06003E88 RID: 16008 RVA: 0x0015C6AA File Offset: 0x0015ACAA
		internal DrawingDrawingContext()
		{
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x0015C6B9 File Offset: 0x0015ACB9
		public override void DrawLine(Pen pen, Point point0, Point point1)
		{
			this.DrawLine(pen, point0, null, point1, null);
		}

		// Token: 0x06003E8A RID: 16010 RVA: 0x0015C6C8 File Offset: 0x0015ACC8
		public override void DrawLine(Pen pen, Point point0, AnimationClock point0Animations, Point point1, AnimationClock point1Animations)
		{
			this.VerifyApiNonstructuralChange();
			if (pen == null)
			{
				return;
			}
			LineGeometry lineGeometry = new LineGeometry(point0, point1);
			lineGeometry.CanBeInheritanceContext = this.CanBeInheritanceContext;
			this.SetupNewFreezable(lineGeometry, point0Animations == null && point1Animations == null);
			if (point0Animations != null)
			{
				lineGeometry.ApplyAnimationClock(LineGeometry.StartPointProperty, point0Animations);
			}
			if (point1Animations != null)
			{
				lineGeometry.ApplyAnimationClock(LineGeometry.EndPointProperty, point1Animations);
			}
			this.AddNewGeometryDrawing(null, pen, lineGeometry);
		}

		// Token: 0x06003E8B RID: 16011 RVA: 0x0015C730 File Offset: 0x0015AD30
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle)
		{
			this.DrawRectangle(brush, pen, rectangle, null);
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x0015C73C File Offset: 0x0015AD3C
		public override void DrawRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			RectangleGeometry rectangleGeometry = new RectangleGeometry(rectangle);
			rectangleGeometry.CanBeInheritanceContext = this.CanBeInheritanceContext;
			this.SetupNewFreezable(rectangleGeometry, rectangleAnimations == null);
			if (rectangleAnimations != null)
			{
				rectangleGeometry.ApplyAnimationClock(RectangleGeometry.RectProperty, rectangleAnimations);
			}
			this.AddNewGeometryDrawing(brush, pen, rectangleGeometry);
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x0015C790 File Offset: 0x0015AD90
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, double radiusX, double radiusY)
		{
			this.DrawRoundedRectangle(brush, pen, rectangle, null, radiusX, null, radiusY, null);
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x0015C7B0 File Offset: 0x0015ADB0
		public override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			RectangleGeometry rectangleGeometry = new RectangleGeometry(rectangle, radiusX, radiusY);
			rectangleGeometry.CanBeInheritanceContext = this.CanBeInheritanceContext;
			this.SetupNewFreezable(rectangleGeometry, rectangleAnimations == null && radiusXAnimations == null && radiusYAnimations == null);
			if (rectangleAnimations != null)
			{
				rectangleGeometry.ApplyAnimationClock(RectangleGeometry.RectProperty, rectangleAnimations);
			}
			if (radiusXAnimations != null)
			{
				rectangleGeometry.ApplyAnimationClock(RectangleGeometry.RadiusXProperty, radiusXAnimations);
			}
			if (radiusYAnimations != null)
			{
				rectangleGeometry.ApplyAnimationClock(RectangleGeometry.RadiusYProperty, radiusYAnimations);
			}
			this.AddNewGeometryDrawing(brush, pen, rectangleGeometry);
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x0015C838 File Offset: 0x0015AE38
		public override void DrawEllipse(Brush brush, Pen pen, Point center, double radiusX, double radiusY)
		{
			this.DrawEllipse(brush, pen, center, null, radiusX, null, radiusY, null);
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x0015C858 File Offset: 0x0015AE58
		public override void DrawEllipse(Brush brush, Pen pen, Point center, AnimationClock centerAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			EllipseGeometry ellipseGeometry = new EllipseGeometry(center, radiusX, radiusY);
			ellipseGeometry.CanBeInheritanceContext = this.CanBeInheritanceContext;
			this.SetupNewFreezable(ellipseGeometry, centerAnimations == null && radiusXAnimations == null && radiusYAnimations == null);
			if (centerAnimations != null)
			{
				ellipseGeometry.ApplyAnimationClock(EllipseGeometry.CenterProperty, centerAnimations);
			}
			if (radiusXAnimations != null)
			{
				ellipseGeometry.ApplyAnimationClock(EllipseGeometry.RadiusXProperty, radiusXAnimations);
			}
			if (radiusYAnimations != null)
			{
				ellipseGeometry.ApplyAnimationClock(EllipseGeometry.RadiusYProperty, radiusYAnimations);
			}
			this.AddNewGeometryDrawing(brush, pen, ellipseGeometry);
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x0015C8DD File Offset: 0x0015AEDD
		public override void DrawGeometry(Brush brush, Pen pen, Geometry geometry)
		{
			this.VerifyApiNonstructuralChange();
			if ((brush == null && pen == null) || geometry == null)
			{
				return;
			}
			this.AddNewGeometryDrawing(brush, pen, geometry);
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x0015C8F8 File Offset: 0x0015AEF8
		public override void DrawImage(ImageSource imageSource, Rect rectangle)
		{
			this.DrawImage(imageSource, rectangle, null);
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x0015C904 File Offset: 0x0015AF04
		public override void DrawImage(ImageSource imageSource, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (imageSource == null)
			{
				return;
			}
			ImageDrawing imageDrawing = new ImageDrawing();
			imageDrawing.CanBeInheritanceContext = this.CanBeInheritanceContext;
			imageDrawing.ImageSource = imageSource;
			imageDrawing.Rect = rectangle;
			this.SetupNewFreezable(imageDrawing, rectangleAnimations == null && imageSource.IsFrozen);
			if (rectangleAnimations != null)
			{
				imageDrawing.ApplyAnimationClock(ImageDrawing.RectProperty, rectangleAnimations);
			}
			this.AddDrawing(imageDrawing);
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x0015C965 File Offset: 0x0015AF65
		public override void DrawDrawing(Drawing drawing)
		{
			this.VerifyApiNonstructuralChange();
			if (drawing == null)
			{
				return;
			}
			this.AddDrawing(drawing);
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x0015C978 File Offset: 0x0015AF78
		public override void DrawVideo(MediaPlayer player, Rect rectangle)
		{
			this.DrawVideo(player, rectangle, null);
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x0015C984 File Offset: 0x0015AF84
		public override void DrawVideo(MediaPlayer player, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (player == null)
			{
				return;
			}
			VideoDrawing videoDrawing = new VideoDrawing();
			videoDrawing.CanBeInheritanceContext = this.CanBeInheritanceContext;
			videoDrawing.Player = player;
			videoDrawing.Rect = rectangle;
			this.SetupNewFreezable(videoDrawing, false);
			if (rectangleAnimations != null)
			{
				videoDrawing.ApplyAnimationClock(VideoDrawing.RectProperty, rectangleAnimations);
			}
			this.AddDrawing(videoDrawing);
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x0015C9DA File Offset: 0x0015AFDA
		public override void PushClip(Geometry clipGeometry)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			this._currentDrawingGroup.ClipGeometry = clipGeometry;
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x0015C9F4 File Offset: 0x0015AFF4
		public override void PushOpacityMask(Brush brush)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			this._currentDrawingGroup.OpacityMask = brush;
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x0015CA0E File Offset: 0x0015B00E
		public override void PushOpacity(double opacity)
		{
			this.PushOpacity(opacity, null);
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x0015CA18 File Offset: 0x0015B018
		public override void PushOpacity(double opacity, AnimationClock opacityAnimations)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			this._currentDrawingGroup.Opacity = opacity;
			if (opacityAnimations != null)
			{
				this._currentDrawingGroup.ApplyAnimationClock(DrawingGroup.OpacityProperty, opacityAnimations);
			}
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x0015CA46 File Offset: 0x0015B046
		public override void PushTransform(Transform transform)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			this._currentDrawingGroup.Transform = transform;
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x0015CA60 File Offset: 0x0015B060
		public override void PushGuidelineSet(GuidelineSet guidelines)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			this._currentDrawingGroup.GuidelineSet = guidelines;
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x0015CA7C File Offset: 0x0015B07C
		internal override void PushGuidelineY1(double coordinate)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			double[] guidelinesX = null;
			double[] array = new double[2];
			array[0] = coordinate;
			GuidelineSet guidelineSet = new GuidelineSet(guidelinesX, array, true);
			guidelineSet.Freeze();
			this._currentDrawingGroup.GuidelineSet = guidelineSet;
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x0015CABC File Offset: 0x0015B0BC
		internal override void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			GuidelineSet guidelineSet = new GuidelineSet(null, new double[]
			{
				leadingCoordinate,
				offsetToDrivenCoordinate
			}, true);
			guidelineSet.Freeze();
			this._currentDrawingGroup.GuidelineSet = guidelineSet;
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x0015CAFD File Offset: 0x0015B0FD
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public override void PushEffect(BitmapEffect effect, BitmapEffectInput effectInput)
		{
			this.VerifyApiNonstructuralChange();
			this.PushNewDrawingGroup();
			this._currentDrawingGroup.BitmapEffect = effect;
			this._currentDrawingGroup.BitmapEffectInput = ((effectInput != null) ? effectInput : new BitmapEffectInput());
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x0015CB2D File Offset: 0x0015B12D
		public override void Pop()
		{
			this.VerifyApiNonstructuralChange();
			if (this._previousDrawingGroupStack == null || this._previousDrawingGroupStack.Count == 0)
			{
				throw new InvalidOperationException(SR.Get("DrawingContext_TooManyPops"));
			}
			this._currentDrawingGroup = this._previousDrawingGroupStack.Pop();
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x0015CB6C File Offset: 0x0015B16C
		public override void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun)
		{
			this.VerifyApiNonstructuralChange();
			if (foregroundBrush == null || glyphRun == null)
			{
				return;
			}
			GlyphRunDrawing glyphRunDrawing = new GlyphRunDrawing();
			glyphRunDrawing.CanBeInheritanceContext = this.CanBeInheritanceContext;
			glyphRunDrawing.ForegroundBrush = foregroundBrush;
			glyphRunDrawing.GlyphRun = glyphRun;
			this.SetupNewFreezable(glyphRunDrawing, foregroundBrush.IsFrozen);
			this.AddDrawing(glyphRunDrawing);
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x0015CBBB File Offset: 0x0015B1BB
		public override void Close()
		{
			this.VerifyNotDisposed();
			((IDisposable)this).Dispose();
		}

		// Token: 0x06003EA3 RID: 16035 RVA: 0x0015CBCC File Offset: 0x0015B1CC
		protected override void DisposeCore()
		{
			if (!this._disposed)
			{
				if (this._previousDrawingGroupStack != null)
				{
					int count = this._previousDrawingGroupStack.Count;
					for (int i = 0; i < count; i++)
					{
						this.Pop();
					}
				}
				DrawingCollection drawingCollection;
				if (this._currentDrawingGroup != null)
				{
					drawingCollection = this._currentDrawingGroup.Children;
				}
				else
				{
					drawingCollection = new DrawingCollection();
					drawingCollection.CanBeInheritanceContext = this.CanBeInheritanceContext;
					if (this._rootDrawing != null)
					{
						drawingCollection.Add(this._rootDrawing);
					}
				}
				this.CloseCore(drawingCollection);
				this._disposed = true;
			}
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void CloseCore(DrawingCollection rootDrawingGroupChildren)
		{
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x0015CC51 File Offset: 0x0015B251
		protected override void VerifyApiNonstructuralChange()
		{
			base.VerifyApiNonstructuralChange();
			this.VerifyNotDisposed();
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x0015CC5F File Offset: 0x0015B25F
		// (set) Token: 0x06003EA7 RID: 16039 RVA: 0x0015CC67 File Offset: 0x0015B267
		internal bool CanBeInheritanceContext
		{
			get
			{
				return this._canBeInheritanceContext;
			}
			set
			{
				this._canBeInheritanceContext = value;
			}
		}

		// Token: 0x06003EA8 RID: 16040 RVA: 0x0015CC70 File Offset: 0x0015B270
		private void VerifyNotDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DrawingDrawingContext");
			}
		}

		// Token: 0x06003EA9 RID: 16041 RVA: 0x0015CC85 File Offset: 0x0015B285
		private Freezable SetupNewFreezable(Freezable newFreezable, bool fFreeze)
		{
			if (fFreeze)
			{
				newFreezable.Freeze();
			}
			return newFreezable;
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x0015CC94 File Offset: 0x0015B294
		private void AddNewGeometryDrawing(Brush brush, Pen pen, Geometry geometry)
		{
			GeometryDrawing geometryDrawing = new GeometryDrawing();
			geometryDrawing.CanBeInheritanceContext = this.CanBeInheritanceContext;
			geometryDrawing.Brush = brush;
			geometryDrawing.Pen = pen;
			geometryDrawing.Geometry = geometry;
			this.SetupNewFreezable(geometryDrawing, (brush == null || brush.IsFrozen) && (pen == null || pen.IsFrozen) && geometry.IsFrozen);
			this.AddDrawing(geometryDrawing);
		}

		// Token: 0x06003EAB RID: 16043 RVA: 0x0015CCF8 File Offset: 0x0015B2F8
		private void PushNewDrawingGroup()
		{
			DrawingGroup drawingGroup = new DrawingGroup();
			drawingGroup.CanBeInheritanceContext = this.CanBeInheritanceContext;
			this.SetupNewFreezable(drawingGroup, false);
			this.AddDrawing(drawingGroup);
			if (this._previousDrawingGroupStack == null)
			{
				this._previousDrawingGroupStack = new Stack<DrawingGroup>(2);
			}
			this._previousDrawingGroupStack.Push(this._currentDrawingGroup);
			this._currentDrawingGroup = drawingGroup;
		}

		// Token: 0x06003EAC RID: 16044 RVA: 0x0015CD54 File Offset: 0x0015B354
		private void AddDrawing(Drawing newDrawing)
		{
			if (this._rootDrawing == null)
			{
				this._rootDrawing = newDrawing;
				return;
			}
			if (this._currentDrawingGroup == null)
			{
				this._currentDrawingGroup = new DrawingGroup();
				this._currentDrawingGroup.CanBeInheritanceContext = this.CanBeInheritanceContext;
				this.SetupNewFreezable(this._currentDrawingGroup, false);
				this._currentDrawingGroup.Children.Add(this._rootDrawing);
				this._currentDrawingGroup.Children.Add(newDrawing);
				this._rootDrawing = this._currentDrawingGroup;
				return;
			}
			this._currentDrawingGroup.Children.Add(newDrawing);
		}

		// Token: 0x0400285D RID: 10333
		protected Drawing _rootDrawing;

		// Token: 0x0400285E RID: 10334
		protected DrawingGroup _currentDrawingGroup;

		// Token: 0x0400285F RID: 10335
		private Stack<DrawingGroup> _previousDrawingGroupStack;

		// Token: 0x04002860 RID: 10336
		private bool _disposed;

		// Token: 0x04002861 RID: 10337
		private bool _canBeInheritanceContext = true;
	}
}
