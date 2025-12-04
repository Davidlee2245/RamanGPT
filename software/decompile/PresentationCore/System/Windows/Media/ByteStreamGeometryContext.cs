using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020005E4 RID: 1508
	internal class ByteStreamGeometryContext : CapacityStreamGeometryContext
	{
		// Token: 0x06003CDA RID: 15578 RVA: 0x00157084 File Offset: 0x00155684
		internal unsafe ByteStreamGeometryContext()
		{
			MIL_PATHGEOMETRY mil_PATHGEOMETRY = default(MIL_PATHGEOMETRY);
			this.AppendData((byte*)(&mil_PATHGEOMETRY), sizeof(MIL_PATHGEOMETRY));
			this._currentPathGeometryData.Size = (uint)sizeof(MIL_PATHGEOMETRY);
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x001570CD File Offset: 0x001556CD
		public override void Close()
		{
			this.VerifyApi();
			((IDisposable)this).Dispose();
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x001570DC File Offset: 0x001556DC
		public unsafe override void BeginFigure(Point startPoint, bool isFilled, bool isClosed)
		{
			this.VerifyApi();
			this.FinishFigure();
			int currOffset = this._currOffset;
			MIL_PATHFIGURE mil_PATHFIGURE;
			this.AppendData((byte*)(&mil_PATHFIGURE), sizeof(MIL_PATHFIGURE));
			this._currentPathFigureDataOffset = currOffset;
			this._currentPathFigureData.StartPoint = startPoint;
			this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags | (isFilled ? MilPathFigureFlags.IsFillable : ((MilPathFigureFlags)0)));
			this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags | (isClosed ? MilPathFigureFlags.IsClosed : ((MilPathFigureFlags)0)));
			this._currentPathFigureData.BackSize = this._lastFigureSize;
			this._currentPathFigureData.Size = (uint)(this._currOffset - this._currentPathFigureDataOffset);
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x00157174 File Offset: 0x00155774
		public unsafe override void LineTo(Point point, bool isStroked, bool isSmoothJoin)
		{
			this.VerifyApi();
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(Point))];
			*ptr = point;
			this.GenericPolyTo(ptr, 1, isStroked, isSmoothJoin, false, MIL_SEGMENT_TYPE.MilSegmentPolyLine);
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x001571A8 File Offset: 0x001557A8
		public unsafe override void QuadraticBezierTo(Point point1, Point point2, bool isStroked, bool isSmoothJoin)
		{
			this.VerifyApi();
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(Point))];
			*ptr = point1;
			ptr[1] = point2;
			this.GenericPolyTo(ptr, 2, isStroked, isSmoothJoin, true, MIL_SEGMENT_TYPE.MilSegmentPolyQuadraticBezier);
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x001571EC File Offset: 0x001557EC
		public unsafe override void BezierTo(Point point1, Point point2, Point point3, bool isStroked, bool isSmoothJoin)
		{
			this.VerifyApi();
			Point* ptr = stackalloc Point[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(Point))];
			*ptr = point1;
			ptr[1] = point2;
			ptr[2] = point3;
			this.GenericPolyTo(ptr, 3, isStroked, isSmoothJoin, true, MIL_SEGMENT_TYPE.MilSegmentPolyBezier);
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x0015723F File Offset: 0x0015583F
		public override void PolyLineTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.VerifyApi();
			this.GenericPolyTo(points, isStroked, isSmoothJoin, false, 1, MIL_SEGMENT_TYPE.MilSegmentPolyLine);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x00157253 File Offset: 0x00155853
		public override void PolyQuadraticBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.VerifyApi();
			this.GenericPolyTo(points, isStroked, isSmoothJoin, true, 2, MIL_SEGMENT_TYPE.MilSegmentPolyQuadraticBezier);
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x00157267 File Offset: 0x00155867
		public override void PolyBezierTo(IList<Point> points, bool isStroked, bool isSmoothJoin)
		{
			this.VerifyApi();
			this.GenericPolyTo(points, isStroked, isSmoothJoin, true, 3, MIL_SEGMENT_TYPE.MilSegmentPolyBezier);
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x0015727C File Offset: 0x0015587C
		public unsafe override void ArcTo(Point point, Size size, double rotationAngle, bool isLargeArc, SweepDirection sweepDirection, bool isStroked, bool isSmoothJoin)
		{
			this.VerifyApi();
			if (this._currentPathFigureDataOffset == -1)
			{
				throw new InvalidOperationException(SR.Get("StreamGeometry_NeedBeginFigure"));
			}
			this.FinishSegment();
			MIL_SEGMENT_ARC mil_SEGMENT_ARC = default(MIL_SEGMENT_ARC);
			mil_SEGMENT_ARC.Type = MIL_SEGMENT_TYPE.MilSegmentArc;
			mil_SEGMENT_ARC.Flags |= (isStroked ? ((MILCoreSegFlags)0) : MILCoreSegFlags.SegIsAGap);
			mil_SEGMENT_ARC.Flags |= (isSmoothJoin ? MILCoreSegFlags.SegSmoothJoin : ((MILCoreSegFlags)0));
			mil_SEGMENT_ARC.Flags |= MILCoreSegFlags.SegIsCurved;
			mil_SEGMENT_ARC.BackSize = this._lastSegmentSize;
			mil_SEGMENT_ARC.Point = point;
			mil_SEGMENT_ARC.Size = size;
			mil_SEGMENT_ARC.XRotation = rotationAngle;
			mil_SEGMENT_ARC.LargeArc = (isLargeArc ? 1U : 0U);
			mil_SEGMENT_ARC.Sweep = ((sweepDirection == SweepDirection.Clockwise) ? 1U : 0U);
			int currOffset = this._currOffset;
			this.AppendData((byte*)(&mil_SEGMENT_ARC), sizeof(MIL_SEGMENT_ARC));
			this._lastSegmentSize = (uint)sizeof(MIL_SEGMENT_ARC);
			this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags | (isStroked ? ((MilPathFigureFlags)0) : MilPathFigureFlags.HasGaps));
			this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags | MilPathFigureFlags.HasCurves);
			this._currentPathFigureData.Count = this._currentPathFigureData.Count + 1U;
			this._currentPathFigureData.Size = (uint)(this._currOffset - this._currentPathFigureDataOffset);
			this._currentPathFigureData.OffsetToLastSegment = (uint)(currOffset - this._currentPathFigureDataOffset);
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x001573B9 File Offset: 0x001559B9
		internal byte[] GetData()
		{
			this.ShrinkToFit();
			return this._chunkList[0];
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x001573D0 File Offset: 0x001559D0
		internal override void SetClosedState(bool isClosed)
		{
			if (this._currentPathFigureDataOffset == -1)
			{
				throw new InvalidOperationException(SR.Get("StreamGeometry_NeedBeginFigure"));
			}
			this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags & ~MilPathFigureFlags.IsClosed);
			this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags | (isClosed ? MilPathFigureFlags.IsClosed : ((MilPathFigureFlags)0)));
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x0015741D File Offset: 0x00155A1D
		private void VerifyApi()
		{
			base.VerifyAccess();
			if (this._disposed)
			{
				throw new ObjectDisposedException("ByteStreamGeometryContext");
			}
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void CloseCore(byte[] geometryData)
		{
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x00157438 File Offset: 0x00155A38
		internal unsafe override void DisposeCore()
		{
			if (!this._disposed)
			{
				this.FinishFigure();
				fixed (MIL_PATHGEOMETRY* ptr = &this._currentPathGeometryData)
				{
					MIL_PATHGEOMETRY* pbData = ptr;
					this.OverwriteData((byte*)pbData, 0, sizeof(MIL_PATHGEOMETRY));
				}
				this.ShrinkToFit();
				this.CloseCore(this._chunkList[0]);
				this._disposed = true;
			}
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x0015748D File Offset: 0x00155A8D
		private unsafe void ReadData(byte* pbData, int bufferOffset, int cbDataSize)
		{
			Invariant.Assert(cbDataSize >= 0);
			Invariant.Assert(bufferOffset >= 0);
			Invariant.Assert(this._currOffset >= checked(bufferOffset + cbDataSize));
			this.ReadWriteData(true, pbData, cbDataSize, 0, ref bufferOffset);
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x001574C6 File Offset: 0x00155AC6
		private unsafe void OverwriteData(byte* pbData, int bufferOffset, int cbDataSize)
		{
			Invariant.Assert(cbDataSize >= 0);
			Invariant.Assert(checked(bufferOffset + cbDataSize) <= this._currOffset);
			this.ReadWriteData(false, pbData, cbDataSize, 0, ref bufferOffset);
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x001574F4 File Offset: 0x00155AF4
		private unsafe void AppendData(byte* pbData, int cbDataSize)
		{
			Invariant.Assert(cbDataSize >= 0);
			int currOffset = checked(this._currOffset + cbDataSize);
			if (this._chunkList.Count == 0)
			{
				byte[] value = ByteStreamGeometryContext.AcquireChunkFromPool();
				this._chunkList.Add(value);
			}
			this.ReadWriteData(false, pbData, cbDataSize, this._chunkList.Count - 1, ref this._currChunkOffset);
			this._currOffset = currOffset;
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x0015755C File Offset: 0x00155B5C
		internal unsafe void ShrinkToFit()
		{
			if (this._chunkList.Count > 1 || this._chunkList[0].Length != this._currOffset)
			{
				byte[] array = new byte[this._currOffset];
				byte[] array2;
				byte* pbData;
				if ((array2 = array) == null || array2.Length == 0)
				{
					pbData = null;
				}
				else
				{
					pbData = &array2[0];
				}
				this.ReadData(pbData, 0, this._currOffset);
				array2 = null;
				ByteStreamGeometryContext.ReturnChunkToPool(this._chunkList[0]);
				if (this._chunkList.Count == 1)
				{
					this._chunkList[0] = array;
					return;
				}
				this._chunkList = default(FrugalStructList<byte[]>);
				this._chunkList.Add(array);
			}
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x00157608 File Offset: 0x00155C08
		private unsafe void ReadWriteData(bool reading, byte* pbData, int cbDataSize, int currentChunk, ref int bufferOffset)
		{
			Invariant.Assert(cbDataSize >= 0);
			while (bufferOffset > this._chunkList[currentChunk].Length)
			{
				bufferOffset -= this._chunkList[currentChunk].Length;
				currentChunk++;
			}
			while (cbDataSize > 0)
			{
				int num = Math.Min(cbDataSize, this._chunkList[currentChunk].Length - bufferOffset);
				if (num > 0)
				{
					Invariant.Assert(this._chunkList[currentChunk] != null && this._chunkList[currentChunk].Length >= bufferOffset + num);
					Invariant.Assert(this._chunkList[currentChunk].Length != 0);
					if (reading)
					{
						Marshal.Copy(this._chunkList[currentChunk], bufferOffset, (IntPtr)((void*)pbData), num);
					}
					else
					{
						Marshal.Copy((IntPtr)((void*)pbData), this._chunkList[currentChunk], bufferOffset, num);
					}
					cbDataSize -= num;
					pbData += num;
					bufferOffset += num;
				}
				if (cbDataSize > 0)
				{
					checked
					{
						currentChunk++;
					}
					if (this._chunkList.Count == currentChunk)
					{
						Invariant.Assert(!reading);
						int num2 = Math.Min(2 * this._chunkList[this._chunkList.Count - 1].Length, 1048576);
						this._chunkList.Add(new byte[num2]);
					}
					bufferOffset = 0;
				}
			}
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x00157774 File Offset: 0x00155D74
		private unsafe void FinishFigure()
		{
			if (this._currentPathFigureDataOffset != -1)
			{
				this.FinishSegment();
				fixed (MIL_PATHFIGURE* ptr = &this._currentPathFigureData)
				{
					MIL_PATHFIGURE* pbData = ptr;
					this.OverwriteData((byte*)pbData, this._currentPathFigureDataOffset, sizeof(MIL_PATHFIGURE));
				}
				this._currentPathGeometryData.Flags = (this._currentPathGeometryData.Flags | (((this._currentPathFigureData.Flags & MilPathFigureFlags.HasCurves) != (MilPathFigureFlags)0) ? MilPathGeometryFlags.HasCurves : ((MilPathGeometryFlags)0)));
				this._currentPathGeometryData.Flags = (this._currentPathGeometryData.Flags | (((this._currentPathFigureData.Flags & MilPathFigureFlags.HasGaps) != (MilPathFigureFlags)0) ? MilPathGeometryFlags.HasGaps : ((MilPathGeometryFlags)0)));
				this._currentPathGeometryData.Flags = (this._currentPathGeometryData.Flags | (((this._currentPathFigureData.Flags & MilPathFigureFlags.IsFillable) == (MilPathFigureFlags)0) ? MilPathGeometryFlags.HasHollows : ((MilPathGeometryFlags)0)));
				this._currentPathGeometryData.FigureCount = this._currentPathGeometryData.FigureCount + 1U;
				this._currentPathGeometryData.Size = (uint)this._currOffset;
				this._lastFigureSize = this._currentPathFigureData.Size;
				this._currentPathFigureDataOffset = -1;
				this._currentPathFigureData = default(MIL_PATHFIGURE);
				this._lastSegmentSize = 0U;
			}
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x00157868 File Offset: 0x00155E68
		private unsafe void FinishSegment()
		{
			if (this._currentPolySegmentDataOffset != -1)
			{
				fixed (MIL_SEGMENT_POLY* ptr = &this._currentPolySegmentData)
				{
					MIL_SEGMENT_POLY* pbData = ptr;
					this.OverwriteData((byte*)pbData, this._currentPolySegmentDataOffset, sizeof(MIL_SEGMENT_POLY));
				}
				this._lastSegmentSize = (uint)((long)sizeof(MIL_SEGMENT_POLY) + (long)sizeof(Point) * (long)((ulong)this._currentPolySegmentData.Count));
				if ((this._currentPolySegmentData.Flags & MILCoreSegFlags.SegIsAGap) != (MILCoreSegFlags)0)
				{
					this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags | MilPathFigureFlags.HasGaps);
				}
				if ((this._currentPolySegmentData.Flags & MILCoreSegFlags.SegIsCurved) != (MILCoreSegFlags)0)
				{
					this._currentPathFigureData.Flags = (this._currentPathFigureData.Flags | MilPathFigureFlags.HasCurves);
				}
				this._currentPathFigureData.Count = this._currentPathFigureData.Count + 1U;
				this._currentPathFigureData.Size = (uint)(this._currOffset - this._currentPathFigureDataOffset);
				this._currentPathFigureData.OffsetToLastSegment = (uint)(this._currentPolySegmentDataOffset - this._currentPathFigureDataOffset);
				this._currentPolySegmentDataOffset = -1;
				this._currentPolySegmentData = default(MIL_SEGMENT_POLY);
			}
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x00157958 File Offset: 0x00155F58
		private unsafe void GenericPolyTo(IList<Point> points, bool isStroked, bool isSmoothJoin, bool hasCurves, int pointCountMultiple, MIL_SEGMENT_TYPE segmentType)
		{
			if (this._currentPathFigureDataOffset == -1)
			{
				throw new InvalidOperationException(SR.Get("StreamGeometry_NeedBeginFigure"));
			}
			if (points == null)
			{
				return;
			}
			int num = points.Count;
			num -= num % pointCountMultiple;
			if (num <= 0)
			{
				return;
			}
			this.GenericPolyToHelper(isStroked, isSmoothJoin, hasCurves, segmentType);
			for (int i = 0; i < num; i++)
			{
				Point point = points[i];
				this.AppendData((byte*)(&point), sizeof(Point));
				this._currentPolySegmentData.Count = this._currentPolySegmentData.Count + 1U;
			}
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x001579D4 File Offset: 0x00155FD4
		private unsafe void GenericPolyTo(Point* points, int count, bool isStroked, bool isSmoothJoin, bool hasCurves, MIL_SEGMENT_TYPE segmentType)
		{
			if (this._currentPathFigureDataOffset == -1)
			{
				throw new InvalidOperationException(SR.Get("StreamGeometry_NeedBeginFigure"));
			}
			this.GenericPolyToHelper(isStroked, isSmoothJoin, hasCurves, segmentType);
			this.AppendData((byte*)points, sizeof(Point) * count);
			this._currentPolySegmentData.Count = this._currentPolySegmentData.Count + (uint)count;
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x00157A28 File Offset: 0x00156028
		private unsafe void GenericPolyToHelper(bool isStroked, bool isSmoothJoin, bool hasCurves, MIL_SEGMENT_TYPE segmentType)
		{
			if (this._currentPolySegmentDataOffset != -1 && (this._currentPolySegmentData.Type != segmentType || (this._currentPolySegmentData.Flags & MILCoreSegFlags.SegIsAGap) == (MILCoreSegFlags)0 != isStroked || (this._currentPolySegmentData.Flags & MILCoreSegFlags.SegSmoothJoin) > (MILCoreSegFlags)0 != isSmoothJoin))
			{
				this.FinishSegment();
			}
			if (this._currentPolySegmentDataOffset == -1)
			{
				int currOffset = this._currOffset;
				MIL_SEGMENT_POLY mil_SEGMENT_POLY;
				this.AppendData((byte*)(&mil_SEGMENT_POLY), sizeof(MIL_SEGMENT_POLY));
				this._currentPolySegmentDataOffset = currOffset;
				this._currentPolySegmentData.Type = segmentType;
				this._currentPolySegmentData.Flags = (this._currentPolySegmentData.Flags | (isStroked ? ((MILCoreSegFlags)0) : MILCoreSegFlags.SegIsAGap));
				this._currentPolySegmentData.Flags = (this._currentPolySegmentData.Flags | (hasCurves ? MILCoreSegFlags.SegIsCurved : ((MILCoreSegFlags)0)));
				this._currentPolySegmentData.Flags = (this._currentPolySegmentData.Flags | (isSmoothJoin ? MILCoreSegFlags.SegSmoothJoin : ((MILCoreSegFlags)0)));
				this._currentPolySegmentData.BackSize = this._lastSegmentSize;
			}
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x00157B00 File Offset: 0x00156100
		private static byte[] AcquireChunkFromPool()
		{
			byte[] pooledChunk = ByteStreamGeometryContext._pooledChunk;
			if (pooledChunk == null)
			{
				return new byte[2048];
			}
			ByteStreamGeometryContext._pooledChunk = null;
			return pooledChunk;
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x00157B28 File Offset: 0x00156128
		private static void ReturnChunkToPool(byte[] chunk)
		{
			if (chunk.Length == 2048)
			{
				ByteStreamGeometryContext._pooledChunk = chunk;
			}
		}

		// Token: 0x0400271E RID: 10014
		private bool _disposed;

		// Token: 0x0400271F RID: 10015
		private int _currChunkOffset;

		// Token: 0x04002720 RID: 10016
		private FrugalStructList<byte[]> _chunkList;

		// Token: 0x04002721 RID: 10017
		private int _currOffset;

		// Token: 0x04002722 RID: 10018
		private MIL_PATHGEOMETRY _currentPathGeometryData;

		// Token: 0x04002723 RID: 10019
		private MIL_PATHFIGURE _currentPathFigureData;

		// Token: 0x04002724 RID: 10020
		private int _currentPathFigureDataOffset = -1;

		// Token: 0x04002725 RID: 10021
		private MIL_SEGMENT_POLY _currentPolySegmentData;

		// Token: 0x04002726 RID: 10022
		private int _currentPolySegmentDataOffset = -1;

		// Token: 0x04002727 RID: 10023
		private uint _lastSegmentSize;

		// Token: 0x04002728 RID: 10024
		private uint _lastFigureSize;

		// Token: 0x04002729 RID: 10025
		private const int c_defaultChunkSize = 2048;

		// Token: 0x0400272A RID: 10026
		private const int c_maxChunkSize = 1048576;

		// Token: 0x0400272B RID: 10027
		[ThreadStatic]
		private static byte[] _pooledChunk;
	}
}
