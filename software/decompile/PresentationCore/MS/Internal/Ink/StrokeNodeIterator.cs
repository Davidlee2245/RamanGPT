using System;
using System.Windows;
using System.Windows.Ink;
using System.Windows.Input;

namespace MS.Internal.Ink
{
	// Token: 0x02000338 RID: 824
	internal class StrokeNodeIterator
	{
		// Token: 0x060022C1 RID: 8897 RVA: 0x000F72A7 File Offset: 0x000F58A7
		internal static StrokeNodeIterator GetIterator(Stroke stroke, DrawingAttributes drawingAttributes)
		{
			if (stroke == null)
			{
				throw new ArgumentNullException("stroke");
			}
			if (drawingAttributes == null)
			{
				throw new ArgumentNullException("drawingAttributes");
			}
			return StrokeNodeIterator.GetIterator(drawingAttributes.FitToCurve ? stroke.GetBezierStylusPoints() : stroke.StylusPoints, drawingAttributes);
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x000F72E8 File Offset: 0x000F58E8
		internal static StrokeNodeIterator GetIterator(StylusPointCollection stylusPoints, DrawingAttributes drawingAttributes)
		{
			if (stylusPoints == null)
			{
				throw new ArgumentNullException("stylusPoints");
			}
			if (drawingAttributes == null)
			{
				throw new ArgumentNullException("drawingAttributes");
			}
			StrokeNodeOperations operations = StrokeNodeOperations.CreateInstance(drawingAttributes.StylusShape);
			bool usePressure = !drawingAttributes.IgnorePressure;
			return new StrokeNodeIterator(stylusPoints, operations, usePressure);
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000F7335 File Offset: 0x000F5935
		private static float GetNormalizedPressureFactor(float stylusPointPressureFactor)
		{
			return 1.5f * stylusPointPressureFactor + 0.25f;
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000F7344 File Offset: 0x000F5944
		internal StrokeNodeIterator(StylusShape nodeShape) : this(null, StrokeNodeOperations.CreateInstance(nodeShape), false)
		{
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000F7354 File Offset: 0x000F5954
		internal StrokeNodeIterator(DrawingAttributes drawingAttributes) : this(null, StrokeNodeOperations.CreateInstance((drawingAttributes == null) ? null : drawingAttributes.StylusShape), !(drawingAttributes == null) && !drawingAttributes.IgnorePressure)
		{
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000F7389 File Offset: 0x000F5989
		internal StrokeNodeIterator(StylusPointCollection stylusPoints, StrokeNodeOperations operations, bool usePressure)
		{
			this._stylusPoints = stylusPoints;
			if (operations == null)
			{
				throw new ArgumentNullException("operations");
			}
			this._operations = operations;
			this._usePressure = usePressure;
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000F73B4 File Offset: 0x000F59B4
		internal StrokeNodeIterator GetIteratorForNextSegment(StylusPointCollection stylusPoints)
		{
			if (stylusPoints == null)
			{
				throw new ArgumentNullException("stylusPoints");
			}
			if (this._stylusPoints != null && this._stylusPoints.Count > 0 && stylusPoints.Count > 0)
			{
				StylusPoint item = stylusPoints[0];
				StylusPoint stylusPoint = this._stylusPoints[this._stylusPoints.Count - 1];
				item.X = stylusPoint.X;
				item.Y = stylusPoint.Y;
				item.PressureFactor = stylusPoint.PressureFactor;
				stylusPoints.Insert(0, item);
			}
			return new StrokeNodeIterator(stylusPoints, this._operations, this._usePressure);
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000F7454 File Offset: 0x000F5A54
		internal StrokeNodeIterator GetIteratorForNextSegment(Point[] points)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			StylusPointCollection stylusPointCollection = new StylusPointCollection(points);
			if (this._stylusPoints != null && this._stylusPoints.Count > 0)
			{
				stylusPointCollection.Insert(0, this._stylusPoints[this._stylusPoints.Count - 1]);
			}
			return new StrokeNodeIterator(stylusPointCollection, this._operations, this._usePressure);
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060022C9 RID: 8905 RVA: 0x000F74BD File Offset: 0x000F5ABD
		internal int Count
		{
			get
			{
				if (this._stylusPoints == null)
				{
					return 0;
				}
				return this._stylusPoints.Count;
			}
		}

		// Token: 0x170006D7 RID: 1751
		internal StrokeNode this[int index]
		{
			get
			{
				return this[index, (index == 0) ? -1 : (index - 1)];
			}
		}

		// Token: 0x170006D8 RID: 1752
		internal StrokeNode this[int index, int previousIndex]
		{
			get
			{
				if (this._stylusPoints == null || index < 0 || index >= this._stylusPoints.Count || previousIndex < -1 || previousIndex >= index)
				{
					throw new IndexOutOfRangeException();
				}
				StylusPoint stylusPoint = this._stylusPoints[index];
				StylusPoint stylusPoint2 = (previousIndex == -1) ? default(StylusPoint) : this._stylusPoints[previousIndex];
				float pressure = 1f;
				float pressure2 = 1f;
				if (this._usePressure)
				{
					pressure = StrokeNodeIterator.GetNormalizedPressureFactor(stylusPoint.PressureFactor);
					pressure2 = StrokeNodeIterator.GetNormalizedPressureFactor(stylusPoint2.PressureFactor);
				}
				StrokeNodeData nodeData = new StrokeNodeData((Point)stylusPoint, pressure);
				StrokeNodeData empty = StrokeNodeData.Empty;
				if (previousIndex != -1)
				{
					empty = new StrokeNodeData((Point)stylusPoint2, pressure2);
				}
				return new StrokeNode(this._operations, previousIndex + 1, nodeData, empty, index == this._stylusPoints.Count - 1);
			}
		}

		// Token: 0x04001665 RID: 5733
		private bool _usePressure;

		// Token: 0x04001666 RID: 5734
		private StrokeNodeOperations _operations;

		// Token: 0x04001667 RID: 5735
		private StylusPointCollection _stylusPoints;
	}
}
