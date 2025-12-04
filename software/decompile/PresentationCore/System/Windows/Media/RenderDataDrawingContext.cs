using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Effects;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000630 RID: 1584
	internal class RenderDataDrawingContext : DrawingContext, IDisposable
	{
		// Token: 0x06003F3D RID: 16189 RVA: 0x0011D3A6 File Offset: 0x0011B9A6
		internal RenderDataDrawingContext()
		{
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x0015E602 File Offset: 0x0015CC02
		internal RenderData GetRenderData()
		{
			return this._renderData;
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x0015E60A File Offset: 0x0015CC0A
		public override void Close()
		{
			this.VerifyApiNonstructuralChange();
			((IDisposable)this).Dispose();
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x0015E618 File Offset: 0x0015CC18
		protected override void DisposeCore()
		{
			if (!this._disposed)
			{
				this.EnsureCorrectNesting();
				this.CloseCore(this._renderData);
				this._disposed = true;
			}
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void CloseCore(RenderData renderData)
		{
		}

		// Token: 0x06003F42 RID: 16194 RVA: 0x0015E63B File Offset: 0x0015CC3B
		private void EnsureRenderData()
		{
			if (this._renderData == null)
			{
				this._renderData = new RenderData();
			}
		}

		// Token: 0x06003F43 RID: 16195 RVA: 0x0015E650 File Offset: 0x0015CC50
		protected override void VerifyApiNonstructuralChange()
		{
			base.VerifyApiNonstructuralChange();
			if (this._disposed)
			{
				throw new ObjectDisposedException("RenderDataDrawingContext");
			}
		}

		// Token: 0x06003F44 RID: 16196 RVA: 0x0015E66C File Offset: 0x0015CC6C
		private void EnsureCorrectNesting()
		{
			if (this._renderData != null && this._stackDepth > 0)
			{
				int stackDepth = this._stackDepth;
				for (int i = 0; i < stackDepth; i++)
				{
					this.Pop();
				}
			}
			this._stackDepth = 0;
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x0015E6AC File Offset: 0x0015CCAC
		public unsafe override void DrawLine(Pen pen, Point point0, Point point1)
		{
			this.VerifyApiNonstructuralChange();
			if (pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_LINE milcmd_DRAW_LINE = new MILCMD_DRAW_LINE(this._renderData.AddDependentResource(pen), point0, point1);
			this._renderData.WriteDataRecord(MILCMD.MilDrawLine, (byte*)(&milcmd_DRAW_LINE), 40);
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x0015E6F0 File Offset: 0x0015CCF0
		public unsafe override void DrawLine(Pen pen, Point point0, AnimationClock point0Animations, Point point1, AnimationClock point1Animations)
		{
			this.VerifyApiNonstructuralChange();
			if (pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			uint hPoint0Animations = this.UseAnimations(point0, point0Animations);
			uint hPoint1Animations = this.UseAnimations(point1, point1Animations);
			MILCMD_DRAW_LINE_ANIMATE milcmd_DRAW_LINE_ANIMATE = new MILCMD_DRAW_LINE_ANIMATE(this._renderData.AddDependentResource(pen), point0, hPoint0Animations, point1, hPoint1Animations);
			this._renderData.WriteDataRecord(MILCMD.MilDrawLineAnimate, (byte*)(&milcmd_DRAW_LINE_ANIMATE), 48);
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x0015E750 File Offset: 0x0015CD50
		public unsafe override void DrawRectangle(Brush brush, Pen pen, Rect rectangle)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_RECTANGLE milcmd_DRAW_RECTANGLE = new MILCMD_DRAW_RECTANGLE(this._renderData.AddDependentResource(brush), this._renderData.AddDependentResource(pen), rectangle);
			this._renderData.WriteDataRecord(MILCMD.MilDrawRectangle, (byte*)(&milcmd_DRAW_RECTANGLE), 40);
		}

		// Token: 0x06003F48 RID: 16200 RVA: 0x0015E7A4 File Offset: 0x0015CDA4
		public unsafe override void DrawRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			uint hRectangleAnimations = this.UseAnimations(rectangle, rectangleAnimations);
			MILCMD_DRAW_RECTANGLE_ANIMATE milcmd_DRAW_RECTANGLE_ANIMATE = new MILCMD_DRAW_RECTANGLE_ANIMATE(this._renderData.AddDependentResource(brush), this._renderData.AddDependentResource(pen), rectangle, hRectangleAnimations);
			this._renderData.WriteDataRecord(MILCMD.MilDrawRectangleAnimate, (byte*)(&milcmd_DRAW_RECTANGLE_ANIMATE), 48);
		}

		// Token: 0x06003F49 RID: 16201 RVA: 0x0015E804 File Offset: 0x0015CE04
		public unsafe override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, double radiusX, double radiusY)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_ROUNDED_RECTANGLE milcmd_DRAW_ROUNDED_RECTANGLE = new MILCMD_DRAW_ROUNDED_RECTANGLE(this._renderData.AddDependentResource(brush), this._renderData.AddDependentResource(pen), rectangle, radiusX, radiusY);
			this._renderData.WriteDataRecord(MILCMD.MilDrawRoundedRectangle, (byte*)(&milcmd_DRAW_ROUNDED_RECTANGLE), 56);
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x0015E85C File Offset: 0x0015CE5C
		public unsafe override void DrawRoundedRectangle(Brush brush, Pen pen, Rect rectangle, AnimationClock rectangleAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			uint hRectangleAnimations = this.UseAnimations(rectangle, rectangleAnimations);
			uint hRadiusXAnimations = this.UseAnimations(radiusX, radiusXAnimations);
			uint hRadiusYAnimations = this.UseAnimations(radiusY, radiusYAnimations);
			MILCMD_DRAW_ROUNDED_RECTANGLE_ANIMATE milcmd_DRAW_ROUNDED_RECTANGLE_ANIMATE = new MILCMD_DRAW_ROUNDED_RECTANGLE_ANIMATE(this._renderData.AddDependentResource(brush), this._renderData.AddDependentResource(pen), rectangle, hRectangleAnimations, radiusX, hRadiusXAnimations, radiusY, hRadiusYAnimations);
			this._renderData.WriteDataRecord(MILCMD.MilDrawRoundedRectangleAnimate, (byte*)(&milcmd_DRAW_ROUNDED_RECTANGLE_ANIMATE), 72);
		}

		// Token: 0x06003F4B RID: 16203 RVA: 0x0015E8DC File Offset: 0x0015CEDC
		public unsafe override void DrawEllipse(Brush brush, Pen pen, Point center, double radiusX, double radiusY)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_ELLIPSE milcmd_DRAW_ELLIPSE = new MILCMD_DRAW_ELLIPSE(this._renderData.AddDependentResource(brush), this._renderData.AddDependentResource(pen), center, radiusX, radiusY);
			this._renderData.WriteDataRecord(MILCMD.MilDrawEllipse, (byte*)(&milcmd_DRAW_ELLIPSE), 40);
		}

		// Token: 0x06003F4C RID: 16204 RVA: 0x0015E934 File Offset: 0x0015CF34
		public unsafe override void DrawEllipse(Brush brush, Pen pen, Point center, AnimationClock centerAnimations, double radiusX, AnimationClock radiusXAnimations, double radiusY, AnimationClock radiusYAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (brush == null && pen == null)
			{
				return;
			}
			this.EnsureRenderData();
			uint hCenterAnimations = this.UseAnimations(center, centerAnimations);
			uint hRadiusXAnimations = this.UseAnimations(radiusX, radiusXAnimations);
			uint hRadiusYAnimations = this.UseAnimations(radiusY, radiusYAnimations);
			MILCMD_DRAW_ELLIPSE_ANIMATE milcmd_DRAW_ELLIPSE_ANIMATE = new MILCMD_DRAW_ELLIPSE_ANIMATE(this._renderData.AddDependentResource(brush), this._renderData.AddDependentResource(pen), center, hCenterAnimations, radiusX, hRadiusXAnimations, radiusY, hRadiusYAnimations);
			this._renderData.WriteDataRecord(MILCMD.MilDrawEllipseAnimate, (byte*)(&milcmd_DRAW_ELLIPSE_ANIMATE), 56);
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x0015E9B4 File Offset: 0x0015CFB4
		public unsafe override void DrawGeometry(Brush brush, Pen pen, Geometry geometry)
		{
			this.VerifyApiNonstructuralChange();
			if ((brush == null && pen == null) || geometry == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_GEOMETRY milcmd_DRAW_GEOMETRY = new MILCMD_DRAW_GEOMETRY(this._renderData.AddDependentResource(brush), this._renderData.AddDependentResource(pen), this._renderData.AddDependentResource(geometry));
			this._renderData.WriteDataRecord(MILCMD.MilDrawGeometry, (byte*)(&milcmd_DRAW_GEOMETRY), 16);
		}

		// Token: 0x06003F4E RID: 16206 RVA: 0x0015EA14 File Offset: 0x0015D014
		public unsafe override void DrawImage(ImageSource imageSource, Rect rectangle)
		{
			this.VerifyApiNonstructuralChange();
			if (imageSource == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_IMAGE milcmd_DRAW_IMAGE = new MILCMD_DRAW_IMAGE(this._renderData.AddDependentResource(imageSource), rectangle);
			this._renderData.WriteDataRecord(MILCMD.MilDrawImage, (byte*)(&milcmd_DRAW_IMAGE), 40);
		}

		// Token: 0x06003F4F RID: 16207 RVA: 0x0015EA58 File Offset: 0x0015D058
		public unsafe override void DrawImage(ImageSource imageSource, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (imageSource == null)
			{
				return;
			}
			this.EnsureRenderData();
			uint hRectangleAnimations = this.UseAnimations(rectangle, rectangleAnimations);
			MILCMD_DRAW_IMAGE_ANIMATE milcmd_DRAW_IMAGE_ANIMATE = new MILCMD_DRAW_IMAGE_ANIMATE(this._renderData.AddDependentResource(imageSource), rectangle, hRectangleAnimations);
			this._renderData.WriteDataRecord(MILCMD.MilDrawImageAnimate, (byte*)(&milcmd_DRAW_IMAGE_ANIMATE), 40);
		}

		// Token: 0x06003F50 RID: 16208 RVA: 0x0015EAA8 File Offset: 0x0015D0A8
		public unsafe override void DrawGlyphRun(Brush foregroundBrush, GlyphRun glyphRun)
		{
			this.VerifyApiNonstructuralChange();
			if (foregroundBrush == null || glyphRun == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_GLYPH_RUN milcmd_DRAW_GLYPH_RUN = new MILCMD_DRAW_GLYPH_RUN(this._renderData.AddDependentResource(foregroundBrush), this._renderData.AddDependentResource(glyphRun));
			this._renderData.WriteDataRecord(MILCMD.MilDrawGlyphRun, (byte*)(&milcmd_DRAW_GLYPH_RUN), 8);
		}

		// Token: 0x06003F51 RID: 16209 RVA: 0x0015EAF8 File Offset: 0x0015D0F8
		public unsafe override void DrawDrawing(Drawing drawing)
		{
			this.VerifyApiNonstructuralChange();
			if (drawing == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_DRAWING milcmd_DRAW_DRAWING = new MILCMD_DRAW_DRAWING(this._renderData.AddDependentResource(drawing));
			this._renderData.WriteDataRecord(MILCMD.MilDrawDrawing, (byte*)(&milcmd_DRAW_DRAWING), 8);
		}

		// Token: 0x06003F52 RID: 16210 RVA: 0x0015EB3C File Offset: 0x0015D13C
		public unsafe override void DrawVideo(MediaPlayer player, Rect rectangle)
		{
			this.VerifyApiNonstructuralChange();
			if (player == null)
			{
				return;
			}
			this.EnsureRenderData();
			MILCMD_DRAW_VIDEO milcmd_DRAW_VIDEO = new MILCMD_DRAW_VIDEO(this._renderData.AddDependentResource(player), rectangle);
			this._renderData.WriteDataRecord(MILCMD.MilDrawVideo, (byte*)(&milcmd_DRAW_VIDEO), 40);
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x0015EB80 File Offset: 0x0015D180
		public unsafe override void DrawVideo(MediaPlayer player, Rect rectangle, AnimationClock rectangleAnimations)
		{
			this.VerifyApiNonstructuralChange();
			if (player == null)
			{
				return;
			}
			this.EnsureRenderData();
			uint hRectangleAnimations = this.UseAnimations(rectangle, rectangleAnimations);
			MILCMD_DRAW_VIDEO_ANIMATE milcmd_DRAW_VIDEO_ANIMATE = new MILCMD_DRAW_VIDEO_ANIMATE(this._renderData.AddDependentResource(player), rectangle, hRectangleAnimations);
			this._renderData.WriteDataRecord(MILCMD.MilDrawVideoAnimate, (byte*)(&milcmd_DRAW_VIDEO_ANIMATE), 40);
		}

		// Token: 0x06003F54 RID: 16212 RVA: 0x0015EBD0 File Offset: 0x0015D1D0
		public unsafe override void PushClip(Geometry clipGeometry)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			MILCMD_PUSH_CLIP milcmd_PUSH_CLIP = new MILCMD_PUSH_CLIP(this._renderData.AddDependentResource(clipGeometry));
			this._renderData.WriteDataRecord(MILCMD.MilPushClip, (byte*)(&milcmd_PUSH_CLIP), 8);
			this._stackDepth++;
		}

		// Token: 0x06003F55 RID: 16213 RVA: 0x0015EC1C File Offset: 0x0015D21C
		public unsafe override void PushOpacityMask(Brush opacityMask)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			MILCMD_PUSH_OPACITY_MASK milcmd_PUSH_OPACITY_MASK = new MILCMD_PUSH_OPACITY_MASK(this._renderData.AddDependentResource(opacityMask));
			this._renderData.WriteDataRecord(MILCMD.MilPushOpacityMask, (byte*)(&milcmd_PUSH_OPACITY_MASK), 24);
			this._stackDepth++;
		}

		// Token: 0x06003F56 RID: 16214 RVA: 0x0015EC68 File Offset: 0x0015D268
		public unsafe override void PushOpacity(double opacity)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			MILCMD_PUSH_OPACITY milcmd_PUSH_OPACITY = new MILCMD_PUSH_OPACITY(opacity);
			this._renderData.WriteDataRecord(MILCMD.MilPushOpacity, (byte*)(&milcmd_PUSH_OPACITY), 8);
			this._stackDepth++;
		}

		// Token: 0x06003F57 RID: 16215 RVA: 0x0015ECA8 File Offset: 0x0015D2A8
		public unsafe override void PushOpacity(double opacity, AnimationClock opacityAnimations)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			uint hOpacityAnimations = this.UseAnimations(opacity, opacityAnimations);
			MILCMD_PUSH_OPACITY_ANIMATE milcmd_PUSH_OPACITY_ANIMATE = new MILCMD_PUSH_OPACITY_ANIMATE(opacity, hOpacityAnimations);
			this._renderData.WriteDataRecord(MILCMD.MilPushOpacityAnimate, (byte*)(&milcmd_PUSH_OPACITY_ANIMATE), 16);
			this._stackDepth++;
		}

		// Token: 0x06003F58 RID: 16216 RVA: 0x0015ECF8 File Offset: 0x0015D2F8
		public unsafe override void PushTransform(Transform transform)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			MILCMD_PUSH_TRANSFORM milcmd_PUSH_TRANSFORM = new MILCMD_PUSH_TRANSFORM(this._renderData.AddDependentResource(transform));
			this._renderData.WriteDataRecord(MILCMD.MilPushTransform, (byte*)(&milcmd_PUSH_TRANSFORM), 8);
			this._stackDepth++;
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x0015ED44 File Offset: 0x0015D344
		public unsafe override void PushGuidelineSet(GuidelineSet guidelines)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			if (guidelines != null && guidelines.IsFrozen && guidelines.IsDynamic)
			{
				DoubleCollection guidelinesX = guidelines.GuidelinesX;
				DoubleCollection guidelinesY = guidelines.GuidelinesY;
				bool flag = guidelinesX != null && guidelinesX.Count != 0;
				int num = (guidelinesY == null) ? 0 : guidelinesY.Count;
				if (!flag && (num == 1 || num == 2))
				{
					if (num == 1)
					{
						MILCMD_PUSH_GUIDELINE_Y1 milcmd_PUSH_GUIDELINE_Y = new MILCMD_PUSH_GUIDELINE_Y1(guidelinesY[0]);
						this._renderData.WriteDataRecord(MILCMD.MilPushGuidelineY1, (byte*)(&milcmd_PUSH_GUIDELINE_Y), sizeof(MILCMD_PUSH_GUIDELINE_Y1));
					}
					else
					{
						MILCMD_PUSH_GUIDELINE_Y2 milcmd_PUSH_GUIDELINE_Y2 = new MILCMD_PUSH_GUIDELINE_Y2(guidelinesY[0], guidelinesY[1] - guidelinesY[0]);
						this._renderData.WriteDataRecord(MILCMD.MilPushGuidelineY2, (byte*)(&milcmd_PUSH_GUIDELINE_Y2), sizeof(MILCMD_PUSH_GUIDELINE_Y2));
					}
				}
			}
			else
			{
				MILCMD_PUSH_GUIDELINE_SET milcmd_PUSH_GUIDELINE_SET = new MILCMD_PUSH_GUIDELINE_SET(this._renderData.AddDependentResource(guidelines));
				this._renderData.WriteDataRecord(MILCMD.MilPushGuidelineSet, (byte*)(&milcmd_PUSH_GUIDELINE_SET), 8);
			}
			this._stackDepth++;
		}

		// Token: 0x06003F5A RID: 16218 RVA: 0x0015EE44 File Offset: 0x0015D444
		internal unsafe override void PushGuidelineY1(double coordinate)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			MILCMD_PUSH_GUIDELINE_Y1 milcmd_PUSH_GUIDELINE_Y = new MILCMD_PUSH_GUIDELINE_Y1(coordinate);
			this._renderData.WriteDataRecord(MILCMD.MilPushGuidelineY1, (byte*)(&milcmd_PUSH_GUIDELINE_Y), 8);
			this._stackDepth++;
		}

		// Token: 0x06003F5B RID: 16219 RVA: 0x0015EE84 File Offset: 0x0015D484
		internal unsafe override void PushGuidelineY2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			MILCMD_PUSH_GUIDELINE_Y2 milcmd_PUSH_GUIDELINE_Y = new MILCMD_PUSH_GUIDELINE_Y2(leadingCoordinate, offsetToDrivenCoordinate);
			this._renderData.WriteDataRecord(MILCMD.MilPushGuidelineY2, (byte*)(&milcmd_PUSH_GUIDELINE_Y), 16);
			this._stackDepth++;
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x0015EEC8 File Offset: 0x0015D4C8
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public unsafe override void PushEffect(BitmapEffect effect, BitmapEffectInput effectInput)
		{
			this.VerifyApiNonstructuralChange();
			this.EnsureRenderData();
			MILCMD_PUSH_EFFECT milcmd_PUSH_EFFECT = new MILCMD_PUSH_EFFECT(this._renderData.AddDependentResource(effect), this._renderData.AddDependentResource(effectInput));
			this._renderData.WriteDataRecord(MILCMD.MilPushEffect, (byte*)(&milcmd_PUSH_EFFECT), 8);
			this._stackDepth++;
			if (this._renderData.BitmapEffectStackDepth == 0)
			{
				this._renderData.BeginTopLevelBitmapEffect(this._stackDepth);
			}
		}

		// Token: 0x06003F5D RID: 16221 RVA: 0x0015EF40 File Offset: 0x0015D540
		public unsafe override void Pop()
		{
			this.VerifyApiNonstructuralChange();
			if (this._stackDepth <= 0)
			{
				throw new InvalidOperationException(SR.Get("DrawingContext_TooManyPops"));
			}
			this.EnsureRenderData();
			MILCMD_POP milcmd_POP = default(MILCMD_POP);
			this._renderData.WriteDataRecord(MILCMD.MilPop, (byte*)(&milcmd_POP), 0);
			this._stackDepth--;
			if (this._renderData.BitmapEffectStackDepth == this._stackDepth + 1)
			{
				this._renderData.EndTopLevelBitmapEffect();
			}
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x0015EFB9 File Offset: 0x0015D5B9
		private uint UseAnimations(double baseValue, AnimationClock animations)
		{
			if (animations == null)
			{
				return 0U;
			}
			return this._renderData.AddDependentResource(new DoubleAnimationClockResource(baseValue, animations));
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x0015EFD2 File Offset: 0x0015D5D2
		private uint UseAnimations(Point baseValue, AnimationClock animations)
		{
			if (animations == null)
			{
				return 0U;
			}
			return this._renderData.AddDependentResource(new PointAnimationClockResource(baseValue, animations));
		}

		// Token: 0x06003F60 RID: 16224 RVA: 0x0015EFEB File Offset: 0x0015D5EB
		private uint UseAnimations(Size baseValue, AnimationClock animations)
		{
			if (animations == null)
			{
				return 0U;
			}
			return this._renderData.AddDependentResource(new SizeAnimationClockResource(baseValue, animations));
		}

		// Token: 0x06003F61 RID: 16225 RVA: 0x0015F004 File Offset: 0x0015D604
		private uint UseAnimations(Rect baseValue, AnimationClock animations)
		{
			if (animations == null)
			{
				return 0U;
			}
			return this._renderData.AddDependentResource(new RectAnimationClockResource(baseValue, animations));
		}

		// Token: 0x0400288D RID: 10381
		private RenderData _renderData;

		// Token: 0x0400288E RID: 10382
		private bool _disposed;

		// Token: 0x0400288F RID: 10383
		private int _stackDepth;
	}
}
