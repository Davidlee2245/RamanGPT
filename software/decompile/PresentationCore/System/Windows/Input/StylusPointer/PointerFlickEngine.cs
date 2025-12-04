using System;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x02000538 RID: 1336
	internal class PointerFlickEngine
	{
		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x0600365E RID: 13918 RVA: 0x0014378C File Offset: 0x00141D8C
		// (set) Token: 0x0600365F RID: 13919 RVA: 0x00143794 File Offset: 0x00141D94
		internal PointerFlickEngine.FlickResult Result { get; private set; } = new PointerFlickEngine.FlickResult();

		// Token: 0x06003660 RID: 13920 RVA: 0x001437A0 File Offset: 0x00141DA0
		internal PointerFlickEngine(PointerStylusDevice stylusDevice)
		{
			this._stylusDevice = stylusDevice;
			this._timePeriod = 8.0;
			this._timePeriodAlpha = 0.001;
			this._collectingData = false;
			this._analyzingData = false;
			this._previousFlickDataValid = false;
			this._allowPressFlicks = true;
			this.Reset();
			this.SetTolerance(0.5);
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x00143818 File Offset: 0x00141E18
		internal void Reset()
		{
			this.ResetResult();
			this._collectingData = false;
			this._analyzingData = false;
			this._movedEnoughFromPenDown = !this._allowPressFlicks;
			this._canDetectFlick = true;
			this._lastPhysicalPointValid = false;
			this._distance = 0.0;
			this._drag = default(Rect);
			this._flickStartPhysical = default(Point);
			this._flickStartTablet = default(Point);
			this._elapsedTime = 0.0;
			this._flickLength = 0.0;
			this._flickDirectionRadians = 0.0;
			this._flickPathDistance = 0.0;
			this._flickTime = 0.0;
			this._flickTimeLowVelocity = 0.0;
			this._previousFlickDataValid = false;
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x001438EC File Offset: 0x00141EEC
		internal void ResetResult()
		{
			this.Result.CanBeFlick = true;
			this.Result.IsLengthOk = false;
			this.Result.IsSpeedOk = false;
			this.Result.IsCurvatureOk = false;
			this.Result.IsLiftOk = false;
			this.Result.DirectionDeg = 0;
			this.Result.PhysicalLength = 0;
			this.Result.TabletLength = 0;
			this.Result.PhysicalStart = default(Point);
			this.Result.TabletStart = default(Point);
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x00143984 File Offset: 0x00141F84
		internal void Update(RawStylusInputReport rsir, bool initial = false)
		{
			if (this._stylusDevice.TabletDevice.Type != TabletDeviceType.Stylus)
			{
				return;
			}
			RawStylusActions actions = rsir.Actions;
			if (actions != RawStylusActions.Down)
			{
				if (actions == RawStylusActions.Up)
				{
					if (this._canDetectFlick)
					{
						this.ProcessPacket(rsir, false);
						if (this._analyzingData)
						{
							this.Analyze(true);
						}
					}
					this._collectingData = false;
					this._analyzingData = false;
					return;
				}
				if (actions != RawStylusActions.Move)
				{
					return;
				}
				if (this._canDetectFlick)
				{
					this.ProcessPacket(rsir, initial);
					if (this._analyzingData)
					{
						this.Analyze(false);
					}
				}
			}
			else
			{
				this.Reset();
				this._collectingData = true;
				this.ProcessPacket(rsir, true);
				if (this._analyzingData)
				{
					this.Analyze(false);
					return;
				}
			}
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x00143A2C File Offset: 0x0014202C
		private void UpdateTimePeriod(int tickCount, bool initial)
		{
			if (!this._collectingData)
			{
				return;
			}
			if (!initial)
			{
				double num = (double)(tickCount - this._previousTickCount);
				if (num >= 0.0 && num <= 1000.0)
				{
					this._timePeriod = (1.0 - this._timePeriodAlpha) * this._timePeriod + this._timePeriodAlpha * num;
				}
			}
			this._previousTickCount = tickCount;
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x00143A94 File Offset: 0x00142094
		private void ProcessPacket(RawStylusInputReport rsir, bool initial)
		{
			this.UpdateTimePeriod(rsir.Timestamp, initial);
			if (!this._collectingData)
			{
				return;
			}
			Point lastTabletPoint = rsir.GetLastTabletPoint();
			Point physicalCoordinates = this.GetPhysicalCoordinates(lastTabletPoint);
			if (initial)
			{
				this._flickStartPhysical = physicalCoordinates;
				this._flickStartTablet = lastTabletPoint;
				this._elapsedTime = 0.0;
				this.SetStableRect();
			}
			else
			{
				this._elapsedTime += this._timePeriod;
			}
			if (!this._movedEnoughFromPenDown)
			{
				if (this._lastPhysicalPointValid)
				{
					double num = this.Distance(this._lastPhysicalPoint, physicalCoordinates);
					this._distance += num;
					if (num > 19.0 || num >= this._flickMaximumStationaryDisplacementX)
					{
						this._movedEnoughFromPenDown = true;
					}
				}
				if (!this._movedEnoughFromPenDown && (!this._drag.Contains(physicalCoordinates) || this._elapsedTime > 3000.0))
				{
					this._movedEnoughFromPenDown = true;
				}
				this._lastPhysicalPoint = physicalCoordinates;
				this._lastPhysicalPointValid = true;
			}
			if (this._movedEnoughFromPenDown && !this._analyzingData)
			{
				this.CheckWithThreshold(physicalCoordinates);
			}
			if (this._analyzingData)
			{
				this.AddPoint(physicalCoordinates, lastTabletPoint);
			}
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x00143BAC File Offset: 0x001421AC
		private void Analyze(bool decide)
		{
			this.Result.CanBeFlick = true;
			this.Result.IsLengthOk = true;
			this.Result.IsSpeedOk = true;
			this.Result.IsCurvatureOk = true;
			this.Result.IsLiftOk = true;
			this.Result.DirectionDeg = Convert.ToInt32(this.RadiansToDegrees(this._flickDirectionRadians));
			this.Result.PhysicalStart = this._flickStartPhysical;
			this.Result.TabletStart = this._flickStartTablet;
			this.Result.PhysicalLength = Convert.ToInt32(0.5 + this.Distance(this.Result.PhysicalStart, this._previousFlickData.PhysicalPoint));
			this.Result.TabletLength = Convert.ToInt32(0.5 + this.Distance(this.Result.TabletStart, this._previousFlickData.TabletPoint));
			double num = this._flickPathDistance - this._flickLength;
			double num2 = 1.0;
			if (this._flickLength > 0.0)
			{
				num2 = this._flickPathDistance / this._flickLength;
			}
			if (this._flickTimeLowVelocity > this._flickMaximumStationaryTime)
			{
				this.Result.CanBeFlick = false;
				this.Result.IsLiftOk = false;
			}
			if (this._flickTime > this._flickMaximumTime)
			{
				this.Result.CanBeFlick = false;
				this.Result.IsSpeedOk = false;
			}
			if ((num2 > this._flickMaximumLengthRatio && this._flickLength > 500.0 && num > 200.0) || num > 300.0)
			{
				this.Result.CanBeFlick = false;
				this.Result.IsCurvatureOk = false;
			}
			if (this._flickLength < this._flickMinimumLength && decide)
			{
				this.Result.CanBeFlick = false;
				this.Result.IsLengthOk = false;
			}
			if (!this.Result.CanBeFlick || decide)
			{
				this._collectingData = false;
				this._analyzingData = false;
			}
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x00143DB8 File Offset: 0x001423B8
		private void AddPoint(Point physicalPoint, Point tabletPoint)
		{
			PointerFlickEngine.FlickRecognitionData flickRecognitionData = new PointerFlickEngine.FlickRecognitionData
			{
				PhysicalPoint = physicalPoint,
				TabletPoint = tabletPoint,
				Time = 0.0,
				Displacement = 0.0,
				Velocity = 0.0
			};
			if (this._previousFlickDataValid)
			{
				flickRecognitionData.Time = this._previousFlickData.Time + this._timePeriod;
				flickRecognitionData.Displacement = this.Distance(physicalPoint, this._previousFlickData.PhysicalPoint);
				flickRecognitionData.Velocity = flickRecognitionData.Displacement / this._timePeriod;
			}
			else
			{
				this._flickPathDistance = this.Distance(physicalPoint, this._flickStartPhysical);
			}
			this._flickLength = this.Distance(physicalPoint, this._flickStartPhysical);
			this._flickDirectionRadians = Math.Atan2(flickRecognitionData.PhysicalPoint.Y - this._flickStartPhysical.Y, flickRecognitionData.PhysicalPoint.X - this._flickStartPhysical.X);
			this._flickPathDistance += flickRecognitionData.Displacement;
			this._flickTime += this._timePeriod;
			this._flickTimeLowVelocity += ((flickRecognitionData.Velocity < this._flickMinimumVelocity) ? this._timePeriod : 0.0);
			this._previousFlickDataValid = true;
			this._previousFlickData = flickRecognitionData;
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x00143F18 File Offset: 0x00142518
		private void CheckWithThreshold(Point physicalPoint)
		{
			this._analyzingData = (this.Distance(physicalPoint, this._flickStartPhysical) > 100.0 || this._elapsedTime > 150.0);
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x00143F4C File Offset: 0x0014254C
		private void SetStableRect()
		{
			if (this._collectingData)
			{
				this._drag = new Rect(this._flickStartPhysical, new Size(this._flickMaximumStationaryDisplacementX, this._flickMaximumStationaryDisplacementY));
			}
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x00143F78 File Offset: 0x00142578
		private double RadiansToDegrees(double radians)
		{
			return (180.0 * radians / 3.141592653589793 + 360.0) % 360.0;
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x00143FA4 File Offset: 0x001425A4
		private double Distance(Point p1, Point p2)
		{
			return Math.Sqrt(Math.Pow(p1.X - p2.X, 2.0) + Math.Pow(p1.Y - p2.Y, 2.0));
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x00143FF4 File Offset: 0x001425F4
		private Point GetPhysicalCoordinates(Point tabletPoint)
		{
			double num = (double)(this._stylusDevice.PointerTabletDevice.DeviceInfo.DeviceRect.right - this._stylusDevice.PointerTabletDevice.DeviceInfo.DeviceRect.left);
			double num2 = (double)(this._stylusDevice.PointerTabletDevice.DeviceInfo.DeviceRect.top - this._stylusDevice.PointerTabletDevice.DeviceInfo.DeviceRect.bottom);
			double width = this._stylusDevice.PointerTabletDevice.DeviceInfo.SizeInfo.TabletSize.Width;
			double height = this._stylusDevice.PointerTabletDevice.DeviceInfo.SizeInfo.TabletSize.Height;
			return new Point(tabletPoint.X * num / width, tabletPoint.Y * num2 / height);
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x001440CC File Offset: 0x001426CC
		private bool SetTolerance(double tolerance)
		{
			bool flag = tolerance > 0.0 && tolerance < 1.0;
			if (flag)
			{
				this._flickMinimumLength = tolerance * 800.0 + (1.0 - tolerance) * 400.0;
				this._flickMaximumLengthRatio = tolerance * 1.01 + (1.0 - tolerance) * 1.1;
				this._flickMinimumVelocity = tolerance * 19.0 + (1.0 - tolerance) * 8.0;
				this._flickMaximumTime = tolerance * 200.0 + (1.0 - tolerance) * 300.0;
				this._flickMaximumStationaryTime = tolerance * 45.0 + (1.0 - tolerance) * 45.0;
				this._flickMaximumStationaryDisplacementX = tolerance * 0.0 + (1.0 - tolerance) * 150.0;
				this._flickMaximumStationaryDisplacementY = tolerance * 0.0 + (1.0 - tolerance) * 150.0;
				this._tolerance = tolerance;
			}
			return flag;
		}

		// Token: 0x0400236E RID: 9070
		private const double ThresholdTime = 150.0;

		// Token: 0x0400236F RID: 9071
		private const double ThresholdLength = 100.0;

		// Token: 0x04002370 RID: 9072
		private const double RelaxedFlickMinimumLength = 400.0;

		// Token: 0x04002371 RID: 9073
		private const double RelaxedFlickMaximumLengthRatio = 1.1;

		// Token: 0x04002372 RID: 9074
		private const double RelaxedFlickMinimumVelocity = 8.0;

		// Token: 0x04002373 RID: 9075
		private const double RelaxedFlickMaximumTime = 300.0;

		// Token: 0x04002374 RID: 9076
		private const double RelaxedFlickMaximumStationaryTime = 45.0;

		// Token: 0x04002375 RID: 9077
		private const double RelaxedFlickMaxStationaryDispX = 150.0;

		// Token: 0x04002376 RID: 9078
		private const double RelaxedFlickMaxStationaryDispY = 150.0;

		// Token: 0x04002377 RID: 9079
		private const double PreciseFlickMinimumLength = 800.0;

		// Token: 0x04002378 RID: 9080
		private const double PreciseFlickMaximumLengthRatio = 1.01;

		// Token: 0x04002379 RID: 9081
		private const double PreciseFlickMinimumVelocity = 19.0;

		// Token: 0x0400237A RID: 9082
		private const double PreciseFlickMaximumTime = 200.0;

		// Token: 0x0400237B RID: 9083
		private const double PreciseFlickMaximumStationaryTime = 45.0;

		// Token: 0x0400237C RID: 9084
		private const double PreciseFlickMaxStationaryDispX = 0.0;

		// Token: 0x0400237D RID: 9085
		private const double PreciseFlickMaxStationaryDispY = 0.0;

		// Token: 0x0400237E RID: 9086
		private bool _collectingData;

		// Token: 0x0400237F RID: 9087
		private bool _analyzingData;

		// Token: 0x04002380 RID: 9088
		private bool _lastPhysicalPointValid;

		// Token: 0x04002381 RID: 9089
		private bool _movedEnoughFromPenDown;

		// Token: 0x04002382 RID: 9090
		private bool _canDetectFlick;

		// Token: 0x04002383 RID: 9091
		private bool _allowPressFlicks;

		// Token: 0x04002384 RID: 9092
		private bool _previousFlickDataValid;

		// Token: 0x04002385 RID: 9093
		private Point _flickStartPhysical;

		// Token: 0x04002386 RID: 9094
		private Point _flickStartTablet;

		// Token: 0x04002387 RID: 9095
		private Point _lastPhysicalPoint;

		// Token: 0x04002388 RID: 9096
		private PointerStylusDevice _stylusDevice;

		// Token: 0x04002389 RID: 9097
		private double _distance;

		// Token: 0x0400238A RID: 9098
		private double _flickDirectionRadians;

		// Token: 0x0400238B RID: 9099
		private double _flickPathDistance;

		// Token: 0x0400238C RID: 9100
		private double _flickLength;

		// Token: 0x0400238D RID: 9101
		private double _flickTimeLowVelocity;

		// Token: 0x0400238E RID: 9102
		private double _flickMaximumStationaryTime;

		// Token: 0x0400238F RID: 9103
		private double _flickMaximumLengthRatio;

		// Token: 0x04002390 RID: 9104
		private double _flickMinimumLength;

		// Token: 0x04002391 RID: 9105
		private double _flickMinimumVelocity;

		// Token: 0x04002392 RID: 9106
		private double _flickMaximumStationaryDisplacementX;

		// Token: 0x04002393 RID: 9107
		private double _flickMaximumStationaryDisplacementY;

		// Token: 0x04002394 RID: 9108
		private double _tolerance;

		// Token: 0x04002395 RID: 9109
		private PointerFlickEngine.FlickRecognitionData _previousFlickData;

		// Token: 0x04002396 RID: 9110
		private Rect _drag;

		// Token: 0x04002397 RID: 9111
		private double _timePeriod;

		// Token: 0x04002398 RID: 9112
		private double _timePeriodAlpha;

		// Token: 0x04002399 RID: 9113
		private int _previousTickCount;

		// Token: 0x0400239A RID: 9114
		private double _elapsedTime;

		// Token: 0x0400239B RID: 9115
		private double _flickTime;

		// Token: 0x0400239C RID: 9116
		private double _flickMaximumTime;

		// Token: 0x02000539 RID: 1337
		internal class FlickResult
		{
			// Token: 0x17000B32 RID: 2866
			// (get) Token: 0x0600366E RID: 13934 RVA: 0x00144212 File Offset: 0x00142812
			// (set) Token: 0x0600366F RID: 13935 RVA: 0x0014421A File Offset: 0x0014281A
			internal Point PhysicalStart { get; set; }

			// Token: 0x17000B33 RID: 2867
			// (get) Token: 0x06003670 RID: 13936 RVA: 0x00144223 File Offset: 0x00142823
			// (set) Token: 0x06003671 RID: 13937 RVA: 0x0014422B File Offset: 0x0014282B
			internal Point TabletStart { get; set; }

			// Token: 0x17000B34 RID: 2868
			// (get) Token: 0x06003672 RID: 13938 RVA: 0x00144234 File Offset: 0x00142834
			// (set) Token: 0x06003673 RID: 13939 RVA: 0x0014423C File Offset: 0x0014283C
			internal int PhysicalLength { get; set; }

			// Token: 0x17000B35 RID: 2869
			// (get) Token: 0x06003674 RID: 13940 RVA: 0x00144245 File Offset: 0x00142845
			// (set) Token: 0x06003675 RID: 13941 RVA: 0x0014424D File Offset: 0x0014284D
			internal int TabletLength { get; set; }

			// Token: 0x17000B36 RID: 2870
			// (get) Token: 0x06003676 RID: 13942 RVA: 0x00144256 File Offset: 0x00142856
			// (set) Token: 0x06003677 RID: 13943 RVA: 0x0014425E File Offset: 0x0014285E
			internal int DirectionDeg { get; set; }

			// Token: 0x17000B37 RID: 2871
			// (get) Token: 0x06003678 RID: 13944 RVA: 0x00144267 File Offset: 0x00142867
			// (set) Token: 0x06003679 RID: 13945 RVA: 0x0014426F File Offset: 0x0014286F
			internal bool CanBeFlick { get; set; }

			// Token: 0x17000B38 RID: 2872
			// (get) Token: 0x0600367A RID: 13946 RVA: 0x00144278 File Offset: 0x00142878
			// (set) Token: 0x0600367B RID: 13947 RVA: 0x00144280 File Offset: 0x00142880
			internal bool IsLengthOk { get; set; }

			// Token: 0x17000B39 RID: 2873
			// (get) Token: 0x0600367C RID: 13948 RVA: 0x00144289 File Offset: 0x00142889
			// (set) Token: 0x0600367D RID: 13949 RVA: 0x00144291 File Offset: 0x00142891
			internal bool IsSpeedOk { get; set; }

			// Token: 0x17000B3A RID: 2874
			// (get) Token: 0x0600367E RID: 13950 RVA: 0x0014429A File Offset: 0x0014289A
			// (set) Token: 0x0600367F RID: 13951 RVA: 0x001442A2 File Offset: 0x001428A2
			internal bool IsCurvatureOk { get; set; }

			// Token: 0x17000B3B RID: 2875
			// (get) Token: 0x06003680 RID: 13952 RVA: 0x001442AB File Offset: 0x001428AB
			// (set) Token: 0x06003681 RID: 13953 RVA: 0x001442B3 File Offset: 0x001428B3
			internal bool IsLiftOk { get; set; }
		}

		// Token: 0x0200053A RID: 1338
		private class FlickRecognitionData
		{
			// Token: 0x17000B3C RID: 2876
			// (get) Token: 0x06003683 RID: 13955 RVA: 0x001442BC File Offset: 0x001428BC
			// (set) Token: 0x06003684 RID: 13956 RVA: 0x001442C4 File Offset: 0x001428C4
			internal Point PhysicalPoint { get; set; }

			// Token: 0x17000B3D RID: 2877
			// (get) Token: 0x06003685 RID: 13957 RVA: 0x001442CD File Offset: 0x001428CD
			// (set) Token: 0x06003686 RID: 13958 RVA: 0x001442D5 File Offset: 0x001428D5
			internal double Time { get; set; }

			// Token: 0x17000B3E RID: 2878
			// (get) Token: 0x06003687 RID: 13959 RVA: 0x001442DE File Offset: 0x001428DE
			// (set) Token: 0x06003688 RID: 13960 RVA: 0x001442E6 File Offset: 0x001428E6
			internal double Displacement { get; set; }

			// Token: 0x17000B3F RID: 2879
			// (get) Token: 0x06003689 RID: 13961 RVA: 0x001442EF File Offset: 0x001428EF
			// (set) Token: 0x0600368A RID: 13962 RVA: 0x001442F7 File Offset: 0x001428F7
			internal double Velocity { get; set; }

			// Token: 0x17000B40 RID: 2880
			// (get) Token: 0x0600368B RID: 13963 RVA: 0x00144300 File Offset: 0x00142900
			// (set) Token: 0x0600368C RID: 13964 RVA: 0x00144308 File Offset: 0x00142908
			internal Point TabletPoint { get; set; }
		}

		// Token: 0x0200053B RID: 1339
		[Flags]
		private enum FlickState
		{

		}
	}
}
