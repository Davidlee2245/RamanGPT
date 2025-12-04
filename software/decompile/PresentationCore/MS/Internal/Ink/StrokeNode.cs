using System;
using System.Collections.Generic;
using System.Windows;

namespace MS.Internal.Ink
{
	// Token: 0x02000339 RID: 825
	internal struct StrokeNode
	{
		// Token: 0x060022CC RID: 8908 RVA: 0x000F75BE File Offset: 0x000F5BBE
		internal StrokeNode(StrokeNodeOperations operations, int index, StrokeNodeData nodeData, StrokeNodeData lastNodeData, bool isLastNode)
		{
			this._operations = operations;
			this._index = index;
			this._thisNode = nodeData;
			this._lastNode = lastNodeData;
			this._isQuadCached = lastNodeData.IsEmpty;
			this._connectingQuad = Quad.Empty;
			this._isLastNode = isLastNode;
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060022CD RID: 8909 RVA: 0x000F75FD File Offset: 0x000F5BFD
		internal Point Position
		{
			get
			{
				return this._thisNode.Position;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x000F760A File Offset: 0x000F5C0A
		internal Point PreviousPosition
		{
			get
			{
				return this._lastNode.Position;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x000F7617 File Offset: 0x000F5C17
		internal float PressureFactor
		{
			get
			{
				return this._thisNode.PressureFactor;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x000F7624 File Offset: 0x000F5C24
		internal float PreviousPressureFactor
		{
			get
			{
				return this._lastNode.PressureFactor;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060022D1 RID: 8913 RVA: 0x000F7631 File Offset: 0x000F5C31
		internal bool IsEllipse
		{
			get
			{
				return this.IsValid && this._operations.IsNodeShapeEllipse;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x000F7648 File Offset: 0x000F5C48
		internal bool IsLastNode
		{
			get
			{
				return this._isLastNode;
			}
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000F7650 File Offset: 0x000F5C50
		internal Rect GetBounds()
		{
			if (!this.IsValid)
			{
				return Rect.Empty;
			}
			return this._operations.GetNodeBounds(this._thisNode);
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000F7674 File Offset: 0x000F5C74
		internal Rect GetBoundsConnected()
		{
			if (!this.IsValid)
			{
				return Rect.Empty;
			}
			return Rect.Union(this._operations.GetNodeBounds(this._thisNode), this.ConnectingQuad.Bounds);
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x000F76B3 File Offset: 0x000F5CB3
		internal void GetContourPoints(List<Point> pointBuffer)
		{
			if (this.IsValid)
			{
				this._operations.GetNodeContourPoints(this._thisNode, pointBuffer);
			}
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000F76CF File Offset: 0x000F5CCF
		internal void GetPreviousContourPoints(List<Point> pointBuffer)
		{
			if (this.IsValid)
			{
				this._operations.GetNodeContourPoints(this._lastNode, pointBuffer);
			}
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x000F76EB File Offset: 0x000F5CEB
		internal Quad GetConnectingQuad()
		{
			if (this.IsValid)
			{
				return this.ConnectingQuad;
			}
			return Quad.Empty;
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x000F7704 File Offset: 0x000F5D04
		internal void GetPointsAtStartOfSegment(List<Point> abPoints, List<Point> dcPoints)
		{
			if (this.IsValid)
			{
				Quad connectingQuad = this.ConnectingQuad;
				if (this.IsEllipse)
				{
					Rect nodeBounds = this._operations.GetNodeBounds(this._lastNode);
					abPoints.Add(connectingQuad.D);
					abPoints.Add(StrokeRenderer.ArcToMarker);
					abPoints.Add(new Point(nodeBounds.Width, nodeBounds.Height));
					abPoints.Add(connectingQuad.A);
					dcPoints.Add(connectingQuad.D);
					return;
				}
				Rect nodeBounds2 = this._operations.GetNodeBounds(this._thisNode);
				Vector[] vertices = this._operations.GetVertices();
				double scalar = (double)this._lastNode.PressureFactor;
				int num = vertices.Length * 2;
				int i = 0;
				bool flag = true;
				while (i < num)
				{
					if (this._lastNode.Position + vertices[i % vertices.Length] * scalar == connectingQuad.D)
					{
						if (!nodeBounds2.Contains(connectingQuad.D))
						{
							flag = false;
							abPoints.Add(connectingQuad.D);
							dcPoints.Add(connectingQuad.D);
							break;
						}
						break;
					}
					else
					{
						i++;
					}
				}
				if (i == num)
				{
					return;
				}
				i++;
				int num2 = 0;
				while (i < num && num2 < vertices.Length)
				{
					Point point = this._lastNode.Position + vertices[i % vertices.Length] * scalar;
					if (!nodeBounds2.Contains(point))
					{
						abPoints.Add(point);
					}
					if (flag)
					{
						flag = false;
						dcPoints.Add(point);
					}
					if (point == connectingQuad.A)
					{
						break;
					}
					i++;
					num2++;
				}
			}
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x000F78B4 File Offset: 0x000F5EB4
		internal void GetPointsAtEndOfSegment(List<Point> abPoints, List<Point> dcPoints)
		{
			if (this.IsValid)
			{
				Quad connectingQuad = this.ConnectingQuad;
				if (this.IsEllipse)
				{
					Rect bounds = this.GetBounds();
					abPoints.Add(connectingQuad.B);
					abPoints.Add(StrokeRenderer.ArcToMarker);
					abPoints.Add(new Point(bounds.Width, bounds.Height));
					abPoints.Add(connectingQuad.C);
					return;
				}
				double scalar = (double)this._thisNode.PressureFactor;
				Vector[] vertices = this._operations.GetVertices();
				int num = vertices.Length * 2;
				int i;
				for (i = 0; i < num; i++)
				{
					if (this._thisNode.Position + vertices[i % vertices.Length] * scalar == connectingQuad.B)
					{
						abPoints.Add(connectingQuad.B);
						break;
					}
				}
				if (i == num)
				{
					return;
				}
				i++;
				int num2 = 0;
				while (i < num && num2 < vertices.Length)
				{
					Point point = this._thisNode.Position + vertices[i % vertices.Length] * scalar;
					if (point == connectingQuad.C)
					{
						break;
					}
					abPoints.Add(point);
					i++;
					num2++;
				}
				dcPoints.Add(connectingQuad.C);
			}
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x000F7A08 File Offset: 0x000F6008
		internal void GetPointsAtMiddleSegment(StrokeNode previous, double angleBetweenNodes, List<Point> abPoints, List<Point> dcPoints, out bool missingIntersection)
		{
			missingIntersection = false;
			if (this.IsValid && previous.IsValid)
			{
				Quad connectingQuad = previous.ConnectingQuad;
				if (!connectingQuad.IsEmpty)
				{
					Quad connectingQuad2 = this.ConnectingQuad;
					if (!connectingQuad2.IsEmpty)
					{
						if (this.IsEllipse)
						{
							Rect nodeBounds = this._operations.GetNodeBounds(previous._lastNode);
							Rect nodeBounds2 = this._operations.GetNodeBounds(this._lastNode);
							this._operations.GetNodeBounds(this._thisNode);
							if (angleBetweenNodes == 0.0 || (connectingQuad.B == connectingQuad2.A && connectingQuad.C == connectingQuad2.D))
							{
								abPoints.Add(connectingQuad.B);
								dcPoints.Add(connectingQuad.C);
								return;
							}
							if (angleBetweenNodes > 0.0)
							{
								if (connectingQuad.B == connectingQuad2.A)
								{
									abPoints.Add(connectingQuad.B);
								}
								else
								{
									Point intersection = StrokeNode.GetIntersection(connectingQuad.A, connectingQuad.B, connectingQuad2.A, connectingQuad2.B);
									Rect rect = Rect.Union(nodeBounds, nodeBounds2);
									rect.Inflate(1.0, 1.0);
									if (!rect.Contains(intersection))
									{
										missingIntersection = true;
										return;
									}
									abPoints.Add(intersection);
								}
								if (connectingQuad.C == connectingQuad2.D)
								{
									dcPoints.Add(connectingQuad.C);
									return;
								}
								dcPoints.Add(connectingQuad.C);
								dcPoints.Add(new Point(nodeBounds2.Width, nodeBounds2.Height));
								dcPoints.Add(StrokeRenderer.ArcToMarker);
								dcPoints.Add(connectingQuad2.D);
								return;
							}
							else
							{
								if (connectingQuad.C == connectingQuad2.D)
								{
									dcPoints.Add(connectingQuad.C);
								}
								else
								{
									Point intersection2 = StrokeNode.GetIntersection(connectingQuad.D, connectingQuad.C, connectingQuad2.D, connectingQuad2.C);
									Rect rect2 = Rect.Union(nodeBounds, nodeBounds2);
									rect2.Inflate(1.0, 1.0);
									if (!rect2.Contains(intersection2))
									{
										missingIntersection = true;
										return;
									}
									dcPoints.Add(intersection2);
								}
								if (connectingQuad.B == connectingQuad2.A)
								{
									abPoints.Add(connectingQuad.B);
									return;
								}
								abPoints.Add(connectingQuad.B);
								abPoints.Add(StrokeRenderer.ArcToMarker);
								abPoints.Add(new Point(nodeBounds2.Width, nodeBounds2.Height));
								abPoints.Add(connectingQuad2.A);
								return;
							}
						}
						else
						{
							int num = -1;
							int num2 = -1;
							int num3 = -1;
							int num4 = -1;
							Vector[] vertices = this._operations.GetVertices();
							double scalar = (double)this._lastNode.PressureFactor;
							for (int i = 0; i < vertices.Length; i++)
							{
								Point point = this._lastNode.Position + vertices[i % vertices.Length] * scalar;
								if (point == connectingQuad2.A)
								{
									num = i;
								}
								if (point == connectingQuad.B)
								{
									num2 = i;
								}
								if (point == connectingQuad.C)
								{
									num3 = i;
								}
								if (point == connectingQuad2.D)
								{
									num4 = i;
								}
							}
							if (num == -1 || num2 == -1 || num3 == -1 || num4 == -1)
							{
								return;
							}
							Rect nodeBounds3 = this._operations.GetNodeBounds(this._thisNode);
							if (num == num2)
							{
								if (!nodeBounds3.Contains(connectingQuad.B))
								{
									abPoints.Add(connectingQuad.B);
								}
							}
							else if ((num == 0 && num2 == 3) || ((num != 3 || num2 != 0) && num > num2))
							{
								if (!nodeBounds3.Contains(connectingQuad.B))
								{
									abPoints.Add(connectingQuad.B);
								}
								if (!nodeBounds3.Contains(connectingQuad2.A))
								{
									abPoints.Add(connectingQuad2.A);
								}
							}
							else
							{
								Point intersection3 = StrokeNode.GetIntersection(connectingQuad.A, connectingQuad.B, connectingQuad2.A, connectingQuad2.B);
								Rect rect3 = Rect.Union(this._operations.GetNodeBounds(previous._lastNode), this._operations.GetNodeBounds(this._lastNode));
								rect3.Inflate(1.0, 1.0);
								if (!rect3.Contains(intersection3))
								{
									missingIntersection = true;
									return;
								}
								abPoints.Add(intersection3);
							}
							if (num3 == num4)
							{
								if (!nodeBounds3.Contains(connectingQuad.C))
								{
									dcPoints.Add(connectingQuad.C);
									return;
								}
							}
							else if ((num3 == 0 && num4 == 3) || ((num3 != 3 || num4 != 0) && num3 > num4))
							{
								if (!nodeBounds3.Contains(connectingQuad.C))
								{
									dcPoints.Add(connectingQuad.C);
								}
								if (!nodeBounds3.Contains(connectingQuad2.D))
								{
									dcPoints.Add(connectingQuad2.D);
									return;
								}
							}
							else
							{
								Point intersection4 = StrokeNode.GetIntersection(connectingQuad.D, connectingQuad.C, connectingQuad2.D, connectingQuad2.C);
								Rect rect4 = Rect.Union(this._operations.GetNodeBounds(previous._lastNode), this._operations.GetNodeBounds(this._lastNode));
								rect4.Inflate(1.0, 1.0);
								if (rect4.Contains(intersection4))
								{
									dcPoints.Add(intersection4);
									return;
								}
								missingIntersection = true;
								return;
							}
						}
					}
				}
			}
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x000F7F9C File Offset: 0x000F659C
		internal static Point GetIntersection(Point line1Start, Point line1End, Point line2Start, Point line2End)
		{
			double num = line1End.Y - line1Start.Y;
			double num2 = line1Start.X - line1End.X;
			double num3 = line1End.X * line1Start.Y - line1Start.X * line1End.Y;
			double num4 = line2End.Y - line2Start.Y;
			double num5 = line2Start.X - line2End.X;
			double num6 = line2End.X * line2Start.Y - line2Start.X * line2End.Y;
			double num7 = num * num5 - num4 * num2;
			if (num7 != 0.0)
			{
				double num8 = (num2 * num6 - num5 * num3) / num7;
				double num9 = (num4 * num3 - num * num6) / num7;
				double num10;
				double num11;
				if (line1Start.X < line1End.X)
				{
					num10 = Math.Floor(line1Start.X);
					num11 = Math.Ceiling(line1End.X);
				}
				else
				{
					num10 = Math.Floor(line1End.X);
					num11 = Math.Ceiling(line1Start.X);
				}
				double num12;
				double num13;
				if (line2Start.X < line2End.X)
				{
					num12 = Math.Floor(line2Start.X);
					num13 = Math.Ceiling(line2End.X);
				}
				else
				{
					num12 = Math.Floor(line2End.X);
					num13 = Math.Ceiling(line2Start.X);
				}
				double num14;
				double num15;
				if (line1Start.Y < line1End.Y)
				{
					num14 = Math.Floor(line1Start.Y);
					num15 = Math.Ceiling(line1End.Y);
				}
				else
				{
					num14 = Math.Floor(line1End.Y);
					num15 = Math.Ceiling(line1Start.Y);
				}
				double num16;
				double num17;
				if (line2Start.Y < line2End.Y)
				{
					num16 = Math.Floor(line2Start.Y);
					num17 = Math.Ceiling(line2End.Y);
				}
				else
				{
					num16 = Math.Floor(line2End.Y);
					num17 = Math.Ceiling(line2Start.Y);
				}
				if (num10 <= num8 && num8 <= num11 && num14 <= num9 && num9 <= num15 && num12 <= num8 && num8 <= num13 && num16 <= num9 && num9 <= num17)
				{
					return new Point(num8, num9);
				}
			}
			if ((long)line1End.X == (long)line2Start.X && (long)line1End.Y == (long)line2Start.Y)
			{
				return new Point(line1End.X, line1End.Y);
			}
			return new Point(double.NaN, double.NaN);
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000F8214 File Offset: 0x000F6814
		internal bool HitTest(StrokeNode hitNode)
		{
			if (!this.IsValid || !hitNode.IsValid)
			{
				return false;
			}
			IEnumerable<ContourSegment> contourSegments = hitNode.GetContourSegments();
			return this._operations.HitTest(this._lastNode, this._thisNode, this.ConnectingQuad, contourSegments);
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000F825C File Offset: 0x000F685C
		internal StrokeFIndices CutTest(StrokeNode hitNode)
		{
			if (!this.IsValid || !hitNode.IsValid)
			{
				return StrokeFIndices.Empty;
			}
			IEnumerable<ContourSegment> contourSegments = hitNode.GetContourSegments();
			StrokeFIndices strokeFIndices = this._operations.CutTest(this._lastNode, this._thisNode, this.ConnectingQuad, contourSegments);
			if (this._index != 0)
			{
				return this.BindFIndices(strokeFIndices);
			}
			return strokeFIndices;
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000F82B8 File Offset: 0x000F68B8
		internal StrokeFIndices CutTest(Point begin, Point end)
		{
			if (!this.IsValid)
			{
				return StrokeFIndices.Empty;
			}
			StrokeFIndices fragment = this._operations.CutTest(this._lastNode, this._thisNode, this.ConnectingQuad, begin, end);
			return this.BindFIndicesForLassoHitTest(fragment);
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000F82FC File Offset: 0x000F68FC
		private StrokeFIndices BindFIndices(StrokeFIndices fragment)
		{
			if (!fragment.IsEmpty)
			{
				if (!DoubleUtil.AreClose(fragment.BeginFIndex, StrokeFIndices.BeforeFirst))
				{
					fragment.BeginFIndex += (double)(this._index - 1);
				}
				if (!DoubleUtil.AreClose(fragment.EndFIndex, StrokeFIndices.AfterLast))
				{
					fragment.EndFIndex += (double)(this._index - 1);
				}
			}
			return fragment;
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x000F8367 File Offset: 0x000F6967
		internal int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000F8370 File Offset: 0x000F6970
		private StrokeFIndices BindFIndicesForLassoHitTest(StrokeFIndices fragment)
		{
			if (!fragment.IsEmpty)
			{
				if (DoubleUtil.AreClose(fragment.BeginFIndex, StrokeFIndices.BeforeFirst))
				{
					fragment.BeginFIndex = ((this._index == 0) ? StrokeFIndices.BeforeFirst : ((double)(this._index - 1)));
				}
				else
				{
					fragment.BeginFIndex += (double)(this._index - 1);
				}
				if (DoubleUtil.AreClose(fragment.EndFIndex, StrokeFIndices.AfterLast))
				{
					fragment.EndFIndex = (this._isLastNode ? StrokeFIndices.AfterLast : ((double)this._index));
				}
				else
				{
					fragment.EndFIndex += (double)(this._index - 1);
				}
			}
			return fragment;
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060022E2 RID: 8930 RVA: 0x000F841E File Offset: 0x000F6A1E
		internal bool IsValid
		{
			get
			{
				return this._operations != null;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x000F8429 File Offset: 0x000F6A29
		private Quad ConnectingQuad
		{
			get
			{
				if (!this._isQuadCached)
				{
					this._connectingQuad = this._operations.GetConnectingQuad(this._lastNode, this._thisNode);
					this._isQuadCached = true;
				}
				return this._connectingQuad;
			}
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x000F845D File Offset: 0x000F6A5D
		private IEnumerable<ContourSegment> GetContourSegments()
		{
			if (this.IsEllipse)
			{
				return this._operations.GetNonBezierContourSegments(this._lastNode, this._thisNode);
			}
			return this._operations.GetContourSegments(this._thisNode, this.ConnectingQuad);
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x000F8498 File Offset: 0x000F6A98
		internal Point GetPointAt(double findex)
		{
			if (this._lastNode.IsEmpty)
			{
				return this._thisNode.Position;
			}
			if (DoubleUtil.AreClose(findex, (double)this._index))
			{
				return this._thisNode.Position;
			}
			double num = Math.Floor(findex);
			findex -= num;
			double num2 = (this._thisNode.Position.X - this._lastNode.Position.X) * findex;
			double num3 = (this._thisNode.Position.Y - this._lastNode.Position.Y) * findex;
			return new Point(this._lastNode.Position.X + num2, this._lastNode.Position.Y + num3);
		}

		// Token: 0x04001668 RID: 5736
		private StrokeNodeOperations _operations;

		// Token: 0x04001669 RID: 5737
		private int _index;

		// Token: 0x0400166A RID: 5738
		private StrokeNodeData _thisNode;

		// Token: 0x0400166B RID: 5739
		private StrokeNodeData _lastNode;

		// Token: 0x0400166C RID: 5740
		private bool _isQuadCached;

		// Token: 0x0400166D RID: 5741
		private Quad _connectingQuad;

		// Token: 0x0400166E RID: 5742
		private bool _isLastNode;
	}
}
