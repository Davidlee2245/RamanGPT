using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Windows.Input;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.Ink;
using MS.Internal.Ink.InkSerializedFormat;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x0200036F RID: 879
	[TypeConverter(typeof(StrokeCollectionConverter))]
	public class StrokeCollection : Collection<Stroke>, INotifyPropertyChanged, INotifyCollectionChanged
	{
		// Token: 0x06002478 RID: 9336 RVA: 0x00102DD2 File Offset: 0x001013D2
		public StrokeCollection()
		{
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x00102DDC File Offset: 0x001013DC
		public StrokeCollection(IEnumerable<Stroke> strokes)
		{
			if (strokes == null)
			{
				throw new ArgumentNullException("strokes");
			}
			List<Stroke> list = (List<Stroke>)base.Items;
			foreach (Stroke item in strokes)
			{
				if (list.Contains(item))
				{
					list.Clear();
					throw new ArgumentException(SR.Get("StrokeIsDuplicated"), "strokes");
				}
				list.Add(item);
			}
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x00102E68 File Offset: 0x00101468
		public StrokeCollection(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanRead)
			{
				throw new ArgumentException(SR.Get("Image_StreamRead"), "stream");
			}
			Stream seekableStream = this.GetSeekableStream(stream);
			if (seekableStream == null)
			{
				throw new ArgumentException(SR.Get("Invalid_isfData_Length"), "stream");
			}
			new StrokeCollectionSerializer(this).DecodeISF(seekableStream);
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x00102ED2 File Offset: 0x001014D2
		public virtual void Save(Stream stream, bool compress)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanWrite)
			{
				throw new ArgumentException(SR.Get("Image_StreamWrite"), "stream");
			}
			this.SaveIsf(stream, compress);
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x00102F07 File Offset: 0x00101507
		public void Save(Stream stream)
		{
			this.Save(stream, true);
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x00102F11 File Offset: 0x00101511
		internal void SaveIsf(Stream stream, bool compress)
		{
			new StrokeCollectionSerializer(this)
			{
				CurrentCompressionMode = (compress ? CompressionMode.Compressed : CompressionMode.NoCompression)
			}.EncodeISF(stream);
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x00102F2C File Offset: 0x0010152C
		private Stream GetSeekableStream(Stream stream)
		{
			if (!stream.CanSeek)
			{
				MemoryStream memoryStream = new MemoryStream();
				int num = 4096;
				byte[] buffer = new byte[num];
				int num2 = num;
				while (num2 == num)
				{
					num2 = stream.Read(buffer, 0, 4096);
					memoryStream.Write(buffer, 0, num2);
				}
				memoryStream.Position = 0L;
				return memoryStream;
			}
			if ((int)(stream.Length - stream.Position) < 1)
			{
				return null;
			}
			return stream;
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x00102F94 File Offset: 0x00101594
		public void AddPropertyData(Guid propertyDataId, object propertyData)
		{
			DrawingAttributes.ValidateStylusTipTransform(propertyDataId, propertyData);
			object previousValue = null;
			if (this.ContainsPropertyData(propertyDataId))
			{
				previousValue = this.GetPropertyData(propertyDataId);
				this.ExtendedProperties[propertyDataId] = propertyData;
			}
			else
			{
				this.ExtendedProperties.Add(propertyDataId, propertyData);
			}
			this.OnPropertyDataChanged(new PropertyDataChangedEventArgs(propertyDataId, propertyData, previousValue));
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x00102FE8 File Offset: 0x001015E8
		public void RemovePropertyData(Guid propertyDataId)
		{
			object propertyData = this.GetPropertyData(propertyDataId);
			this.ExtendedProperties.Remove(propertyDataId);
			this.OnPropertyDataChanged(new PropertyDataChangedEventArgs(propertyDataId, null, propertyData));
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x00103017 File Offset: 0x00101617
		public object GetPropertyData(Guid propertyDataId)
		{
			if (propertyDataId == Guid.Empty)
			{
				throw new ArgumentException(SR.Get("InvalidGuid"), "propertyDataId");
			}
			return this.ExtendedProperties[propertyDataId];
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x00103047 File Offset: 0x00101647
		public Guid[] GetPropertyDataIds()
		{
			return this.ExtendedProperties.GetGuidArray();
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x00103054 File Offset: 0x00101654
		public bool ContainsPropertyData(Guid propertyDataId)
		{
			return this.ExtendedProperties.Contains(propertyDataId);
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x00103064 File Offset: 0x00101664
		public void Transform(Matrix transformMatrix, bool applyToStylusTip)
		{
			if (!transformMatrix.HasInverse)
			{
				throw new ArgumentException(SR.Get("MatrixNotInvertible"), "transformMatrix");
			}
			if (transformMatrix.IsIdentity || base.Count == 0)
			{
				return;
			}
			foreach (Stroke stroke in this)
			{
				stroke.Transform(transformMatrix, applyToStylusTip);
			}
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x001030DC File Offset: 0x001016DC
		public virtual StrokeCollection Clone()
		{
			StrokeCollection strokeCollection = new StrokeCollection();
			foreach (Stroke stroke in this)
			{
				strokeCollection.Add(stroke.Clone());
			}
			if (this._extendedProperties != null)
			{
				strokeCollection._extendedProperties = this._extendedProperties.Clone();
			}
			return strokeCollection;
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x00103150 File Offset: 0x00101750
		protected sealed override void ClearItems()
		{
			if (base.Count > 0)
			{
				StrokeCollection strokeCollection = new StrokeCollection();
				for (int i = 0; i < base.Count; i++)
				{
					((List<Stroke>)strokeCollection.Items).Add(base[i]);
				}
				base.ClearItems();
				this.RaiseStrokesChanged(null, strokeCollection, -1);
			}
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x001031A4 File Offset: 0x001017A4
		protected sealed override void RemoveItem(int index)
		{
			Stroke item = base[index];
			base.RemoveItem(index);
			StrokeCollection strokeCollection = new StrokeCollection();
			((List<Stroke>)strokeCollection.Items).Add(item);
			this.RaiseStrokesChanged(null, strokeCollection, index);
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x001031E0 File Offset: 0x001017E0
		protected sealed override void InsertItem(int index, Stroke stroke)
		{
			if (stroke == null)
			{
				throw new ArgumentNullException("stroke");
			}
			if (this.IndexOf(stroke) != -1)
			{
				throw new ArgumentException(SR.Get("StrokeIsDuplicated"), "stroke");
			}
			base.InsertItem(index, stroke);
			StrokeCollection strokeCollection = new StrokeCollection();
			((List<Stroke>)strokeCollection.Items).Add(stroke);
			this.RaiseStrokesChanged(strokeCollection, null, index);
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x00103244 File Offset: 0x00101844
		protected sealed override void SetItem(int index, Stroke stroke)
		{
			if (stroke == null)
			{
				throw new ArgumentNullException("stroke");
			}
			if (this.IndexOf(stroke) != -1)
			{
				throw new ArgumentException(SR.Get("StrokeIsDuplicated"), "stroke");
			}
			Stroke item = base[index];
			base.SetItem(index, stroke);
			StrokeCollection strokeCollection = new StrokeCollection();
			((List<Stroke>)strokeCollection.Items).Add(item);
			StrokeCollection strokeCollection2 = new StrokeCollection();
			((List<Stroke>)strokeCollection2.Items).Add(stroke);
			this.RaiseStrokesChanged(strokeCollection2, strokeCollection, index);
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x001032C8 File Offset: 0x001018C8
		public new int IndexOf(Stroke stroke)
		{
			if (stroke == null)
			{
				return -1;
			}
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i] == stroke)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x001032F8 File Offset: 0x001018F8
		public void Remove(StrokeCollection strokes)
		{
			if (strokes == null)
			{
				throw new ArgumentNullException("strokes");
			}
			if (strokes.Count == 0)
			{
				return;
			}
			int[] strokeIndexes = this.GetStrokeIndexes(strokes);
			if (strokeIndexes == null)
			{
				throw new ArgumentException(SR.Get("InvalidRemovedStroke"), "strokes")
				{
					Data = 
					{
						{
							"System.Windows.Ink.StrokeCollection",
							""
						}
					}
				};
			}
			for (int i = strokeIndexes.Length - 1; i >= 0; i--)
			{
				((List<Stroke>)base.Items).RemoveAt(strokeIndexes[i]);
			}
			this.RaiseStrokesChanged(null, strokes, strokeIndexes[0]);
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x00103380 File Offset: 0x00101980
		public void Add(StrokeCollection strokes)
		{
			if (strokes == null)
			{
				throw new ArgumentNullException("strokes");
			}
			if (strokes.Count == 0)
			{
				return;
			}
			int count = base.Count;
			for (int i = 0; i < strokes.Count; i++)
			{
				Stroke stroke = strokes[i];
				if (this.IndexOf(stroke) != -1)
				{
					throw new ArgumentException(SR.Get("StrokeIsDuplicated"), "strokes");
				}
			}
			((List<Stroke>)base.Items).AddRange(strokes);
			this.RaiseStrokesChanged(strokes, null, count);
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x00103400 File Offset: 0x00101A00
		public void Replace(Stroke strokeToReplace, StrokeCollection strokesToReplaceWith)
		{
			if (strokeToReplace == null)
			{
				throw new ArgumentNullException(SR.Get("EmptyScToReplace"));
			}
			this.Replace(new StrokeCollection
			{
				strokeToReplace
			}, strokesToReplaceWith);
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00103438 File Offset: 0x00101A38
		public void Replace(StrokeCollection strokesToReplace, StrokeCollection strokesToReplaceWith)
		{
			if (strokesToReplace == null)
			{
				throw new ArgumentNullException(SR.Get("EmptyScToReplace"));
			}
			if (strokesToReplaceWith == null)
			{
				throw new ArgumentNullException(SR.Get("EmptyScToReplaceWith"));
			}
			if (strokesToReplace.Count == 0)
			{
				throw new ArgumentException(SR.Get("EmptyScToReplace"), "strokesToReplace")
				{
					Data = 
					{
						{
							"System.Windows.Ink.StrokeCollection",
							""
						}
					}
				};
			}
			int[] strokeIndexes = this.GetStrokeIndexes(strokesToReplace);
			if (strokeIndexes == null)
			{
				throw new ArgumentException(SR.Get("InvalidRemovedStroke"), "strokesToReplace")
				{
					Data = 
					{
						{
							"System.Windows.Ink.StrokeCollection",
							""
						}
					}
				};
			}
			for (int i = 0; i < strokesToReplaceWith.Count; i++)
			{
				Stroke stroke = strokesToReplaceWith[i];
				if (this.IndexOf(stroke) != -1)
				{
					throw new ArgumentException(SR.Get("StrokeIsDuplicated"), "strokesToReplaceWith");
				}
			}
			for (int j = strokeIndexes.Length - 1; j >= 0; j--)
			{
				((List<Stroke>)base.Items).RemoveAt(strokeIndexes[j]);
			}
			if (strokesToReplaceWith.Count > 0)
			{
				((List<Stroke>)base.Items).InsertRange(strokeIndexes[0], strokesToReplaceWith);
			}
			this.RaiseStrokesChanged(strokesToReplaceWith, strokesToReplace, strokeIndexes[0]);
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x00103555 File Offset: 0x00101B55
		internal void AddWithoutEvent(Stroke stroke)
		{
			((List<Stroke>)base.Items).Add(stroke);
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06002490 RID: 9360 RVA: 0x00103568 File Offset: 0x00101B68
		// (set) Token: 0x06002491 RID: 9361 RVA: 0x00103589 File Offset: 0x00101B89
		internal ExtendedPropertyCollection ExtendedProperties
		{
			get
			{
				if (this._extendedProperties == null)
				{
					this._extendedProperties = new ExtendedPropertyCollection();
				}
				return this._extendedProperties;
			}
			private set
			{
				if (value != null)
				{
					this._extendedProperties = value;
				}
			}
		}

		// Token: 0x14000165 RID: 357
		// (add) Token: 0x06002492 RID: 9362 RVA: 0x0010359C File Offset: 0x00101B9C
		// (remove) Token: 0x06002493 RID: 9363 RVA: 0x001035D4 File Offset: 0x00101BD4
		public event StrokeCollectionChangedEventHandler StrokesChanged;

		// Token: 0x14000166 RID: 358
		// (add) Token: 0x06002494 RID: 9364 RVA: 0x0010360C File Offset: 0x00101C0C
		// (remove) Token: 0x06002495 RID: 9365 RVA: 0x00103644 File Offset: 0x00101C44
		internal event StrokeCollectionChangedEventHandler StrokesChangedInternal;

		// Token: 0x14000167 RID: 359
		// (add) Token: 0x06002496 RID: 9366 RVA: 0x0010367C File Offset: 0x00101C7C
		// (remove) Token: 0x06002497 RID: 9367 RVA: 0x001036B4 File Offset: 0x00101CB4
		public event PropertyDataChangedEventHandler PropertyDataChanged;

		// Token: 0x14000168 RID: 360
		// (add) Token: 0x06002498 RID: 9368 RVA: 0x001036E9 File Offset: 0x00101CE9
		// (remove) Token: 0x06002499 RID: 9369 RVA: 0x00103702 File Offset: 0x00101D02
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			add
			{
				this._propertyChanged = (PropertyChangedEventHandler)Delegate.Combine(this._propertyChanged, value);
			}
			remove
			{
				this._propertyChanged = (PropertyChangedEventHandler)Delegate.Remove(this._propertyChanged, value);
			}
		}

		// Token: 0x14000169 RID: 361
		// (add) Token: 0x0600249A RID: 9370 RVA: 0x0010371B File Offset: 0x00101D1B
		// (remove) Token: 0x0600249B RID: 9371 RVA: 0x00103734 File Offset: 0x00101D34
		event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
		{
			add
			{
				this._collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Combine(this._collectionChanged, value);
			}
			remove
			{
				this._collectionChanged = (NotifyCollectionChangedEventHandler)Delegate.Remove(this._collectionChanged, value);
			}
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x00103750 File Offset: 0x00101D50
		protected virtual void OnStrokesChanged(StrokeCollectionChangedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			if (this.StrokesChangedInternal != null)
			{
				this.StrokesChangedInternal(this, e);
			}
			if (this.StrokesChanged != null)
			{
				this.StrokesChanged(this, e);
			}
			if (this._collectionChanged != null)
			{
				NotifyCollectionChangedEventArgs e2;
				if (base.Count == 0)
				{
					e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
				}
				else if (e.Added.Count == 0)
				{
					e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, e.Removed, e.Index);
				}
				else if (e.Removed.Count == 0)
				{
					e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, e.Added, e.Index);
				}
				else
				{
					e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, e.Added, e.Removed, e.Index);
				}
				this._collectionChanged(this, e2);
			}
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x00103824 File Offset: 0x00101E24
		protected virtual void OnPropertyDataChanged(PropertyDataChangedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e", SR.Get("EventArgIsNull"));
			}
			if (this.PropertyDataChanged != null)
			{
				this.PropertyDataChanged(this, e);
			}
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x00103853 File Offset: 0x00101E53
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this._propertyChanged != null)
			{
				this._propertyChanged(this, e);
			}
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x0010386C File Offset: 0x00101E6C
		private int OptimisticIndexOf(int startingIndex, Stroke stroke)
		{
			for (int i = startingIndex; i < base.Count; i++)
			{
				if (base[i] == stroke)
				{
					return i;
				}
			}
			for (int j = 0; j < startingIndex; j++)
			{
				if (base[j] == stroke)
				{
					return j;
				}
			}
			return -1;
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x001038B0 File Offset: 0x00101EB0
		private int[] GetStrokeIndexes(StrokeCollection strokes)
		{
			int[] array = new int[strokes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = int.MaxValue;
			}
			int num = 0;
			int num2 = -1;
			int num3 = 0;
			for (int j = 0; j < strokes.Count; j++)
			{
				num = this.OptimisticIndexOf(num, strokes[j]);
				if (num == -1)
				{
					return null;
				}
				if (num > num2)
				{
					array[num3++] = num;
					num2 = num;
				}
				else
				{
					int k = 0;
					while (k < array.Length)
					{
						if (num < array[k])
						{
							if (array[k] != 2147483647)
							{
								for (int l = array.Length - 1; l > k; l--)
								{
									array[l] = array[l - 1];
								}
							}
							array[k] = num;
							num3++;
							if (num > num2)
							{
								num2 = num;
								break;
							}
							break;
						}
						else
						{
							k++;
						}
					}
				}
			}
			return array;
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x00103980 File Offset: 0x00101F80
		private void RaiseStrokesChanged(StrokeCollection addedStrokes, StrokeCollection removedStrokes, int index)
		{
			StrokeCollectionChangedEventArgs e = new StrokeCollectionChangedEventArgs(addedStrokes, removedStrokes, index);
			this.OnPropertyChanged("Count");
			this.OnPropertyChanged("Item[]");
			this.OnStrokesChanged(e);
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x001039B3 File Offset: 0x00101FB3
		private void OnPropertyChanged(string propertyName)
		{
			this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x001039C4 File Offset: 0x00101FC4
		public Rect GetBounds()
		{
			Rect empty = Rect.Empty;
			foreach (Stroke stroke in this)
			{
				empty.Union(stroke.GetBounds());
			}
			return empty;
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x00103A1C File Offset: 0x0010201C
		public StrokeCollection HitTest(Point point)
		{
			return this.PointHitTest(point, new RectangleStylusShape(1.0, 1.0));
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x00103A3C File Offset: 0x0010203C
		public StrokeCollection HitTest(Point point, double diameter)
		{
			if (double.IsNaN(diameter) || diameter < DrawingAttributes.MinWidth || diameter > DrawingAttributes.MaxWidth)
			{
				throw new ArgumentOutOfRangeException("diameter", SR.Get("InvalidDiameter"));
			}
			return this.PointHitTest(point, new EllipseStylusShape(diameter, diameter));
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x00103A7C File Offset: 0x0010207C
		public StrokeCollection HitTest(IEnumerable<Point> lassoPoints, int percentageWithinLasso)
		{
			if (lassoPoints == null)
			{
				throw new ArgumentNullException("lassoPoints");
			}
			if (percentageWithinLasso < 0 || percentageWithinLasso > 100)
			{
				throw new ArgumentOutOfRangeException("percentageWithinLasso");
			}
			if (IEnumerablePointHelper.GetCount(lassoPoints) < 3)
			{
				return new StrokeCollection();
			}
			Lasso lasso = new SingleLoopLasso();
			lasso.AddPoints(lassoPoints);
			StrokeCollection strokeCollection = new StrokeCollection();
			foreach (Stroke stroke in this)
			{
				if (percentageWithinLasso == 0)
				{
					strokeCollection.Add(stroke);
				}
				else
				{
					StrokeInfo strokeInfo = null;
					try
					{
						strokeInfo = new StrokeInfo(stroke);
						StylusPointCollection stylusPoints = strokeInfo.StylusPoints;
						double num = strokeInfo.TotalWeight * (double)percentageWithinLasso / 100.0 - Stroke.PercentageTolerance;
						for (int i = 0; i < stylusPoints.Count; i++)
						{
							if (lasso.Contains((Point)stylusPoints[i]))
							{
								num -= strokeInfo.GetPointWeight(i);
								if (DoubleUtil.LessThanOrClose(num, 0.0))
								{
									strokeCollection.Add(stroke);
									break;
								}
							}
						}
					}
					finally
					{
						if (strokeInfo != null)
						{
							strokeInfo.Detach();
						}
					}
				}
			}
			return strokeCollection;
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x00103BB8 File Offset: 0x001021B8
		public StrokeCollection HitTest(Rect bounds, int percentageWithinBounds)
		{
			if (percentageWithinBounds < 0 || percentageWithinBounds > 100)
			{
				throw new ArgumentOutOfRangeException("percentageWithinBounds");
			}
			if (bounds.IsEmpty)
			{
				return new StrokeCollection();
			}
			StrokeCollection strokeCollection = new StrokeCollection();
			foreach (Stroke stroke in this)
			{
				if (stroke.HitTest(bounds, percentageWithinBounds))
				{
					strokeCollection.Add(stroke);
				}
			}
			return strokeCollection;
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x00103C34 File Offset: 0x00102234
		public StrokeCollection HitTest(IEnumerable<Point> path, StylusShape stylusShape)
		{
			if (stylusShape == null)
			{
				throw new ArgumentNullException("stylusShape");
			}
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (IEnumerablePointHelper.GetCount(path) == 0)
			{
				return new StrokeCollection();
			}
			ErasingStroke erasingStroke = new ErasingStroke(stylusShape, path);
			Rect bounds = erasingStroke.Bounds;
			if (bounds.IsEmpty)
			{
				return new StrokeCollection();
			}
			StrokeCollection strokeCollection = new StrokeCollection();
			foreach (Stroke stroke in this)
			{
				if (bounds.IntersectsWith(stroke.GetBounds()) && erasingStroke.HitTest(StrokeNodeIterator.GetIterator(stroke, stroke.DrawingAttributes)))
				{
					strokeCollection.Add(stroke);
				}
			}
			return strokeCollection;
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x00103CF4 File Offset: 0x001022F4
		public void Clip(IEnumerable<Point> lassoPoints)
		{
			if (lassoPoints == null)
			{
				throw new ArgumentNullException("lassoPoints");
			}
			int count = IEnumerablePointHelper.GetCount(lassoPoints);
			if (count == 0)
			{
				throw new ArgumentException(SR.Get("EmptyArray"));
			}
			if (count < 3)
			{
				base.Clear();
				return;
			}
			Lasso lasso = new SingleLoopLasso();
			lasso.AddPoints(lassoPoints);
			for (int i = 0; i < base.Count; i++)
			{
				Stroke stroke = base[i];
				StrokeCollection toReplace = stroke.Clip(stroke.HitTest(lasso));
				this.UpdateStrokeCollection(stroke, toReplace, ref i);
			}
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x00103D70 File Offset: 0x00102370
		public void Clip(Rect bounds)
		{
			if (!bounds.IsEmpty)
			{
				this.Clip(new Point[]
				{
					bounds.TopLeft,
					bounds.TopRight,
					bounds.BottomRight,
					bounds.BottomLeft
				});
			}
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x00103DCC File Offset: 0x001023CC
		public void Erase(IEnumerable<Point> lassoPoints)
		{
			if (lassoPoints == null)
			{
				throw new ArgumentNullException("lassoPoints");
			}
			int count = IEnumerablePointHelper.GetCount(lassoPoints);
			if (count == 0)
			{
				throw new ArgumentException(SR.Get("EmptyArray"));
			}
			if (count < 3)
			{
				return;
			}
			Lasso lasso = new SingleLoopLasso();
			lasso.AddPoints(lassoPoints);
			for (int i = 0; i < base.Count; i++)
			{
				Stroke stroke = base[i];
				StrokeCollection toReplace = stroke.Erase(stroke.HitTest(lasso));
				this.UpdateStrokeCollection(stroke, toReplace, ref i);
			}
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x00103E44 File Offset: 0x00102444
		public void Erase(Rect bounds)
		{
			if (!bounds.IsEmpty)
			{
				this.Erase(new Point[]
				{
					bounds.TopLeft,
					bounds.TopRight,
					bounds.BottomRight,
					bounds.BottomLeft
				});
			}
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x00103EA0 File Offset: 0x001024A0
		public void Erase(IEnumerable<Point> eraserPath, StylusShape eraserShape)
		{
			if (eraserShape == null)
			{
				throw new ArgumentNullException(SR.Get("SCEraseShape"));
			}
			if (eraserPath == null)
			{
				throw new ArgumentNullException(SR.Get("SCErasePath"));
			}
			if (IEnumerablePointHelper.GetCount(eraserPath) == 0)
			{
				return;
			}
			ErasingStroke erasingStroke = new ErasingStroke(eraserShape, eraserPath);
			for (int i = 0; i < base.Count; i++)
			{
				Stroke stroke = base[i];
				List<StrokeIntersection> list = new List<StrokeIntersection>();
				erasingStroke.EraseTest(StrokeNodeIterator.GetIterator(stroke, stroke.DrawingAttributes), list);
				StrokeCollection toReplace = stroke.Erase(list.ToArray());
				this.UpdateStrokeCollection(stroke, toReplace, ref i);
			}
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x00103F30 File Offset: 0x00102530
		public void Draw(DrawingContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			List<Stroke> list = new List<Stroke>();
			Dictionary<Color, List<Stroke>> dictionary = new Dictionary<Color, List<Stroke>>();
			for (int i = 0; i < base.Count; i++)
			{
				Stroke stroke = base[i];
				if (stroke.DrawingAttributes.IsHighlighter)
				{
					Color highlighterColor = StrokeRenderer.GetHighlighterColor(stroke.DrawingAttributes.Color);
					List<Stroke> list2;
					if (!dictionary.TryGetValue(highlighterColor, out list2))
					{
						list2 = new List<Stroke>();
						dictionary.Add(highlighterColor, list2);
					}
					list2.Add(stroke);
				}
				else
				{
					list.Add(stroke);
				}
			}
			foreach (List<Stroke> list3 in dictionary.Values)
			{
				context.PushOpacity(StrokeRenderer.HighlighterOpacity);
				try
				{
					foreach (Stroke stroke2 in list3)
					{
						stroke2.DrawInternal(context, StrokeRenderer.GetHighlighterAttributes(stroke2, stroke2.DrawingAttributes), false);
					}
				}
				finally
				{
					context.Pop();
				}
			}
			foreach (Stroke stroke3 in list)
			{
				stroke3.DrawInternal(context, stroke3.DrawingAttributes, false);
			}
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x001040B4 File Offset: 0x001026B4
		public IncrementalStrokeHitTester GetIncrementalStrokeHitTester(StylusShape eraserShape)
		{
			if (eraserShape == null)
			{
				throw new ArgumentNullException("eraserShape");
			}
			return new IncrementalStrokeHitTester(this, eraserShape);
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x001040CB File Offset: 0x001026CB
		public IncrementalLassoHitTester GetIncrementalLassoHitTester(int percentageWithinLasso)
		{
			if (percentageWithinLasso < 0 || percentageWithinLasso > 100)
			{
				throw new ArgumentOutOfRangeException("percentageWithinLasso");
			}
			return new IncrementalLassoHitTester(this, percentageWithinLasso);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x001040E8 File Offset: 0x001026E8
		private StrokeCollection PointHitTest(Point point, StylusShape shape)
		{
			StrokeCollection strokeCollection = new StrokeCollection();
			for (int i = 0; i < base.Count; i++)
			{
				Stroke stroke = base[i];
				if (stroke.HitTest(new Point[]
				{
					point
				}, shape))
				{
					strokeCollection.Add(stroke);
				}
			}
			return strokeCollection;
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x00104134 File Offset: 0x00102734
		private void UpdateStrokeCollection(Stroke original, StrokeCollection toReplace, ref int index)
		{
			if (toReplace.Count == 0)
			{
				base.Remove(original);
				index--;
				return;
			}
			if (toReplace.Count != 1 || toReplace[0] != original)
			{
				this.Replace(original, toReplace);
				index += toReplace.Count - 1;
			}
		}

		// Token: 0x0400177C RID: 6012
		public static readonly string InkSerializedFormat = "Ink Serialized Format";

		// Token: 0x04001780 RID: 6016
		private ExtendedPropertyCollection _extendedProperties;

		// Token: 0x04001781 RID: 6017
		private PropertyChangedEventHandler _propertyChanged;

		// Token: 0x04001782 RID: 6018
		private NotifyCollectionChangedEventHandler _collectionChanged;

		// Token: 0x04001783 RID: 6019
		private const string IndexerName = "Item[]";

		// Token: 0x04001784 RID: 6020
		private const string CountName = "Count";

		// Token: 0x020005BB RID: 1467
		internal class ReadOnlyStrokeCollection : StrokeCollection, ICollection<Stroke>, IEnumerable<Stroke>, IEnumerable, IList, ICollection
		{
			// Token: 0x06003A91 RID: 14993 RVA: 0x00151A78 File Offset: 0x00150078
			internal ReadOnlyStrokeCollection(StrokeCollection strokeCollection)
			{
				if (strokeCollection != null)
				{
					((List<Stroke>)base.Items).AddRange(strokeCollection);
				}
			}

			// Token: 0x06003A92 RID: 14994 RVA: 0x00151A94 File Offset: 0x00150094
			protected override void OnStrokesChanged(StrokeCollectionChangedEventArgs e)
			{
				throw new NotSupportedException(SR.Get("StrokeCollectionIsReadOnly"));
			}

			// Token: 0x17000C79 RID: 3193
			// (get) Token: 0x06003A93 RID: 14995 RVA: 0x00087B3A File Offset: 0x0008613A
			bool IList.IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000C7A RID: 3194
			// (get) Token: 0x06003A94 RID: 14996 RVA: 0x00087B3A File Offset: 0x0008613A
			bool ICollection<Stroke>.IsReadOnly
			{
				get
				{
					return true;
				}
			}
		}
	}
}
