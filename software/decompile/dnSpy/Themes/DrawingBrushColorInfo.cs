using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x02000022 RID: 34
	internal sealed class DrawingBrushColorInfo : ColorInfo
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00004C45 File Offset: 0x00002E45
		public DrawingBrushColorInfo(ColorType colorType, string description) : base(colorType, description)
		{
			this.ForegroundResourceKey = null;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00004C56 File Offset: 0x00002E56
		public override IEnumerable<ValueTuple<object, object>> GetResourceKeyValues(ThemeColor hlColor)
		{
			if (this.ForegroundResourceKey != null)
			{
				Brush brush = hlColor.Foreground;
				yield return new ValueTuple<object, object>(this.ForegroundResourceKey, this.CreateDrawingBrush(brush));
			}
			if (this.BackgroundResourceKey != null)
			{
				Brush brush2 = hlColor.Background;
				yield return new ValueTuple<object, object>(this.BackgroundResourceKey, this.CreateDrawingBrush(brush2));
			}
			yield break;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00004C70 File Offset: 0x00002E70
		private DrawingBrush CreateDrawingBrush(Brush brush)
		{
			DrawingBrush db = new DrawingBrush
			{
				TileMode = TileMode.Tile,
				ViewboxUnits = BrushMappingMode.Absolute,
				ViewportUnits = BrushMappingMode.Absolute
			};
			if (this.IsHorizontal)
			{
				db.Viewbox = new Rect(0.0, 0.0, 4.0, 5.0);
				db.Viewport = new Rect(0.0, 0.0, 4.0, 5.0);
				db.Drawing = new GeometryDrawing
				{
					Brush = brush,
					Geometry = new GeometryGroup
					{
						Children = 
						{
							new RectangleGeometry(new Rect(0.0, 0.0, 1.0, 1.0)),
							new RectangleGeometry(new Rect(0.0, 4.0, 1.0, 1.0)),
							new RectangleGeometry(new Rect(2.0, 2.0, 1.0, 1.0))
						}
					}
				};
			}
			else
			{
				db.Viewbox = new Rect(0.0, 0.0, 5.0, 4.0);
				db.Viewport = new Rect(0.0, 0.0, 5.0, 4.0);
				db.Drawing = new GeometryDrawing
				{
					Brush = brush,
					Geometry = new GeometryGroup
					{
						Children = 
						{
							new RectangleGeometry(new Rect(0.0, 0.0, 1.0, 1.0)),
							new RectangleGeometry(new Rect(4.0, 0.0, 1.0, 1.0)),
							new RectangleGeometry(new Rect(2.0, 2.0, 1.0, 1.0))
						}
					}
				};
			}
			db.Freeze();
			return db;
		}

		// Token: 0x0400004D RID: 77
		public object BackgroundResourceKey;

		// Token: 0x0400004E RID: 78
		public object ForegroundResourceKey;

		// Token: 0x0400004F RID: 79
		public bool IsHorizontal;
	}
}
