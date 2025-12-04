using System;
using System.Windows;
using System.Windows.Media;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000200 RID: 512
	internal sealed class DrawingState : IDisposable
	{
		// Token: 0x06001861 RID: 6241 RVA: 0x000CD2D0 File Offset: 0x000CB8D0
		internal DrawingState(DrawingContext drawingContext, Point lineOrigin, MatrixTransform antiInversion, TextMetrics.FullTextLine currentLine)
		{
			this._drawingContext = drawingContext;
			this._antiInversion = antiInversion;
			this._currentLine = currentLine;
			if (antiInversion == null)
			{
				this._lineOrigin = lineOrigin;
			}
			else
			{
				this._vectorToLineOrigin = lineOrigin;
			}
			if (this._drawingContext != null)
			{
				this._baseGuidelineY = lineOrigin.Y + currentLine.Baseline;
				this._drawingContext.PushGuidelineY1(this._baseGuidelineY);
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000CD33A File Offset: 0x000CB93A
		internal void SetGuidelineY(double runGuidelineY)
		{
			if (this._drawingContext == null)
			{
				return;
			}
			Invariant.Assert(!this._overrideBaseGuidelineY);
			if (runGuidelineY != this._baseGuidelineY)
			{
				this._drawingContext.PushGuidelineY1(runGuidelineY);
				this._overrideBaseGuidelineY = true;
			}
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000CD36F File Offset: 0x000CB96F
		internal void UnsetGuidelineY()
		{
			if (this._overrideBaseGuidelineY)
			{
				this._drawingContext.Pop();
				this._overrideBaseGuidelineY = false;
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x000CD38B File Offset: 0x000CB98B
		public void Dispose()
		{
			if (this._drawingContext != null)
			{
				this._drawingContext.Pop();
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x000CD3A0 File Offset: 0x000CB9A0
		internal DrawingContext DrawingContext
		{
			get
			{
				return this._drawingContext;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x000CD3A8 File Offset: 0x000CB9A8
		internal MatrixTransform AntiInversion
		{
			get
			{
				return this._antiInversion;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001867 RID: 6247 RVA: 0x000CD3B0 File Offset: 0x000CB9B0
		internal Point LineOrigin
		{
			get
			{
				return this._lineOrigin;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x000CD3B8 File Offset: 0x000CB9B8
		internal Point VectorToLineOrigin
		{
			get
			{
				return this._vectorToLineOrigin;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x000CD3C0 File Offset: 0x000CB9C0
		internal TextMetrics.FullTextLine CurrentLine
		{
			get
			{
				return this._currentLine;
			}
		}

		// Token: 0x04000F50 RID: 3920
		private TextMetrics.FullTextLine _currentLine;

		// Token: 0x04000F51 RID: 3921
		private DrawingContext _drawingContext;

		// Token: 0x04000F52 RID: 3922
		private Point _lineOrigin;

		// Token: 0x04000F53 RID: 3923
		private Point _vectorToLineOrigin;

		// Token: 0x04000F54 RID: 3924
		private MatrixTransform _antiInversion;

		// Token: 0x04000F55 RID: 3925
		private bool _overrideBaseGuidelineY;

		// Token: 0x04000F56 RID: 3926
		private double _baseGuidelineY;
	}
}
