using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200032C RID: 812
	internal class StrokeCollectionSerializer
	{
		// Token: 0x0600221C RID: 8732 RVA: 0x000F0940 File Offset: 0x000EEF40
		static StrokeCollectionSerializer()
		{
			TransformDescriptor transformDescriptor = new TransformDescriptor();
			transformDescriptor.Transform[0] = 1.0;
			transformDescriptor.Tag = KnownTagCache.KnownTagIndex.TransformIsotropicScale;
			transformDescriptor.Size = 1U;
			StrokeCollectionSerializer.IdentityTransformDescriptor = transformDescriptor;
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x000F09A9 File Offset: 0x000EEFA9
		private StrokeCollectionSerializer()
		{
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x000F09CE File Offset: 0x000EEFCE
		internal StrokeCollectionSerializer(StrokeCollection coreStrokes)
		{
			this._coreStrokes = coreStrokes;
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x000F09FC File Offset: 0x000EEFFC
		internal void DecodeISF(Stream inkData)
		{
			try
			{
				bool flag;
				bool flag2;
				uint num;
				this.ExamineStreamHeader(inkData, out flag, out flag2, out num);
				if (flag)
				{
					int num2 = StrokeCollectionSerializer.Base64HeaderBytes.Length;
					inkData.Position = (long)num2;
					List<char> list = new List<char>((int)inkData.Length);
					for (int num3 = inkData.ReadByte(); num3 != -1; num3 = inkData.ReadByte())
					{
						byte item = (byte)num3;
						list.Add((char)item);
					}
					if ((byte)list[list.Count - 1] == 0)
					{
						list.RemoveAt(list.Count - 1);
					}
					char[] array = list.ToArray();
					MemoryStream memoryStream = new MemoryStream(Convert.FromBase64CharArray(array, 0, array.Length));
					if (this.IsGIFData(memoryStream))
					{
						this.DecodeRawISF(SystemDrawingHelper.GetCommentFromGifStream(memoryStream));
					}
					else
					{
						this.DecodeRawISF(memoryStream);
					}
				}
				else if (flag2)
				{
					this.DecodeRawISF(SystemDrawingHelper.GetCommentFromGifStream(inkData));
				}
				else
				{
					this.DecodeRawISF(inkData);
				}
			}
			catch (ArgumentException)
			{
				throw new ArgumentException(SR.Get("IsfOperationFailed"), "stream");
			}
			catch (InvalidOperationException)
			{
				throw new ArgumentException(SR.Get("IsfOperationFailed"), "stream");
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException(SR.Get("IsfOperationFailed"), "stream");
			}
			catch (NullReferenceException)
			{
				throw new ArgumentException(SR.Get("IsfOperationFailed"), "stream");
			}
			catch (EndOfStreamException)
			{
				throw new ArgumentException(SR.Get("IsfOperationFailed"), "stream");
			}
			catch (OverflowException)
			{
				throw new ArgumentException(SR.Get("IsfOperationFailed"), "stream");
			}
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x000F0BB0 File Offset: 0x000EF1B0
		internal uint LoadStrokeIds(Stream isfStream, uint cbSize)
		{
			if (cbSize == 0U)
			{
				return 0U;
			}
			uint num2;
			uint num = SerializationHelper.Decode(isfStream, out num2);
			if (num > cbSize)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "isfStream");
			}
			uint num3 = cbSize - num;
			if (num2 == 0U)
			{
				return cbSize - num3;
			}
			num = num3;
			byte[] buffer = new byte[num];
			uint num4 = StrokeCollectionSerializer.ReliableRead(isfStream, buffer, num);
			if (num != num4)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Read different size from stream then expected"), "isfStream");
			}
			num3 -= num;
			if (num3 != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "isfStream");
			}
			return cbSize;
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x000F0C3C File Offset: 0x000EF23C
		private bool IsGIFData(Stream inkdata)
		{
			long position = inkdata.Position;
			bool result;
			try
			{
				result = ((byte)inkdata.ReadByte() == 71 && (byte)inkdata.ReadByte() == 73 && (byte)inkdata.ReadByte() == 70);
			}
			finally
			{
				inkdata.Position = position;
			}
			return result;
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x000F0C90 File Offset: 0x000EF290
		private void ExamineStreamHeader(Stream inkdata, out bool fBase64, out bool fGif, out uint cbData)
		{
			fGif = false;
			cbData = 0U;
			fBase64 = false;
			if (inkdata.Length >= 7L)
			{
				fBase64 = this.IsBase64Data(inkdata);
			}
			if (!fBase64 && inkdata.Length >= 3L)
			{
				fGif = this.IsGIFData(inkdata);
			}
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x000F0CC8 File Offset: 0x000EF2C8
		private void DecodeRawISF(Stream inputStream)
		{
			uint num = 0U;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			uint num2 = 0U;
			uint num3 = uint.MaxValue;
			uint num4 = 0U;
			uint num5 = uint.MaxValue;
			uint num6 = 0U;
			uint num7 = uint.MaxValue;
			uint num8 = 0U;
			uint num9 = uint.MaxValue;
			GuidList guidList = new GuidList();
			int num10 = 0;
			StylusPointDescription stylusPointDescription = null;
			Matrix transform = Matrix.Identity;
			this._strokeDescriptorTable = new List<StrokeDescriptor>();
			this._drawingAttributesTable = new List<DrawingAttributes>();
			this._transformTable = new List<TransformDescriptor>();
			this._metricTable = new List<MetricBlock>();
			if (this._coreStrokes.Count != 0 || this._coreStrokes.ExtendedProperties.Count != 0)
			{
				throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("ISF decoder cannot operate on non-empty ink container"));
			}
			uint num12;
			uint num11 = SerializationHelper.Decode(inputStream, out num12);
			if (num12 != 0U)
			{
				throw new ArgumentException(SR.Get("InvalidStream"));
			}
			uint num13;
			num11 = SerializationHelper.Decode(inputStream, out num13);
			if (num13 == 0U)
			{
				return;
			}
			while (0U < num13)
			{
				num = 0U;
				num11 = SerializationHelper.Decode(inputStream, out num12);
				KnownTagCache.KnownTagIndex knownTagIndex = (KnownTagCache.KnownTagIndex)num12;
				if (num13 >= num11)
				{
					num13 -= num11;
					switch (knownTagIndex)
					{
					case KnownTagCache.KnownTagIndex.Unknown:
						num = this.DecodeInkSpaceRectangle(inputStream, num13);
						break;
					case KnownTagCache.KnownTagIndex.GuidTable:
					case KnownTagCache.KnownTagIndex.DrawingAttributesTable:
					case KnownTagCache.KnownTagIndex.DrawingAttributesBlock:
					case KnownTagCache.KnownTagIndex.StrokeDescriptorTable:
					case KnownTagCache.KnownTagIndex.StrokeDescriptorBlock:
					case KnownTagCache.KnownTagIndex.Stroke:
					case KnownTagCache.KnownTagIndex.CompressionHeader:
					case KnownTagCache.KnownTagIndex.TransformTable:
					case KnownTagCache.KnownTagIndex.MetricTable:
					case KnownTagCache.KnownTagIndex.MetricBlock:
					case KnownTagCache.KnownTagIndex.PersistenceFormat:
					case KnownTagCache.KnownTagIndex.HimetricSize:
					case KnownTagCache.KnownTagIndex.StrokeIds:
					case KnownTagCache.KnownTagIndex.ExtendedTransformTable:
						num11 = SerializationHelper.Decode(inputStream, out num);
						if (num13 < num11 + num)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "inputStream");
						}
						num13 -= num11;
						switch (knownTagIndex)
						{
						case KnownTagCache.KnownTagIndex.GuidTable:
							num11 = guidList.Load(inputStream, num);
							break;
						case KnownTagCache.KnownTagIndex.DrawingAttributesTable:
							num11 = this.LoadDrawAttrsTable(inputStream, guidList, num);
							flag2 = true;
							break;
						case KnownTagCache.KnownTagIndex.DrawingAttributesBlock:
						{
							ExtendedPropertyCollection extendedPropertyCollection = new ExtendedPropertyCollection();
							extendedPropertyCollection.Add(KnownIds.DrawingFlags, DrawingFlags.Polyline);
							DrawingAttributes drawingAttributes = new DrawingAttributes(extendedPropertyCollection);
							num11 = DrawingAttributeSerializer.DecodeAsISF(inputStream, guidList, num, drawingAttributes);
							this._drawingAttributesTable.Add(drawingAttributes);
							flag2 = true;
							break;
						}
						case KnownTagCache.KnownTagIndex.StrokeDescriptorTable:
							num11 = this.DecodeStrokeDescriptorTable(inputStream, num);
							flag = true;
							break;
						case KnownTagCache.KnownTagIndex.StrokeDescriptorBlock:
							num11 = this.DecodeStrokeDescriptorBlock(inputStream, num);
							flag = true;
							break;
						case KnownTagCache.KnownTagIndex.Buttons:
						case KnownTagCache.KnownTagIndex.NoX:
						case KnownTagCache.KnownTagIndex.NoY:
						case KnownTagCache.KnownTagIndex.DrawingAttributesTableIndex:
						case KnownTagCache.KnownTagIndex.StrokePropertyList:
						case KnownTagCache.KnownTagIndex.PointProperty:
						case KnownTagCache.KnownTagIndex.StrokeDescriptorTableIndex:
							goto IL_521;
						case KnownTagCache.KnownTagIndex.Stroke:
						{
							StrokeDescriptor strokeDescriptor = null;
							if (flag)
							{
								if (num3 != num2 && (long)this._strokeDescriptorTable.Count <= (long)((ulong)num2))
								{
									throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
								}
								strokeDescriptor = this._strokeDescriptorTable[(int)num2];
							}
							if (num9 != num8)
							{
								if (flag4)
								{
									if ((long)this._transformTable.Count <= (long)((ulong)num8))
									{
										throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
									}
									transform = this.LoadTransform(this._transformTable[(int)num8]);
								}
								num9 = num8;
								transform.Scale(StrokeCollectionSerializer.HimetricToAvalonMultiplier, StrokeCollectionSerializer.HimetricToAvalonMultiplier);
							}
							MetricBlock block = null;
							if (flag3)
							{
								if (num7 != num6 && (long)this._metricTable.Count <= (long)((ulong)num6))
								{
									throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
								}
								block = this._metricTable[(int)num6];
							}
							DrawingAttributes drawingAttributes2 = null;
							if (flag2)
							{
								if (num5 != num4)
								{
									if ((long)this._drawingAttributesTable.Count <= (long)((ulong)num4))
									{
										throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
									}
									num5 = num4;
								}
								drawingAttributes2 = this._drawingAttributesTable[(int)num4].Clone();
							}
							if (drawingAttributes2 == null)
							{
								drawingAttributes2 = new DrawingAttributes();
							}
							if (num7 != num6 || num3 != num2)
							{
								stylusPointDescription = this.BuildStylusPointDescription(strokeDescriptor, block, guidList);
								num3 = num2;
								num7 = num6;
							}
							Stroke stroke;
							num11 = StrokeSerializer.DecodeStroke(inputStream, num, guidList, strokeDescriptor, stylusPointDescription, drawingAttributes2, transform, out stroke);
							if (stroke != null)
							{
								this._coreStrokes.AddWithoutEvent(stroke);
								num10++;
							}
							break;
						}
						case KnownTagCache.KnownTagIndex.CompressionHeader:
							inputStream.Seek((long)((ulong)num), SeekOrigin.Current);
							num11 = num;
							break;
						case KnownTagCache.KnownTagIndex.TransformTable:
							num11 = this.DecodeTransformTable(inputStream, num, false);
							flag4 = true;
							break;
						default:
							switch (knownTagIndex)
							{
							case KnownTagCache.KnownTagIndex.MetricTable:
								num11 = this.DecodeMetricTable(inputStream, num);
								flag3 = true;
								break;
							case KnownTagCache.KnownTagIndex.MetricBlock:
							{
								MetricBlock item;
								num11 = this.DecodeMetricBlock(inputStream, num, out item);
								this._metricTable.Clear();
								this._metricTable.Add(item);
								flag3 = true;
								break;
							}
							case KnownTagCache.KnownTagIndex.MetricTableIndex:
							case KnownTagCache.KnownTagIndex.Mantissa:
								goto IL_521;
							case KnownTagCache.KnownTagIndex.PersistenceFormat:
							{
								uint num14;
								num11 = SerializationHelper.Decode(inputStream, out num14);
								if (num14 == 0U)
								{
									this.CurrentPersistenceFormat = PersistenceFormat.InkSerializedFormat;
								}
								else if (1U == num14)
								{
									this.CurrentPersistenceFormat = PersistenceFormat.Gif;
								}
								break;
							}
							case KnownTagCache.KnownTagIndex.HimetricSize:
							{
								int num15;
								num11 = SerializationHelper.SignDecode(inputStream, out num15);
								if (num11 > num13)
								{
									throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
								}
								this._himetricSize.X = (double)num15;
								num11 += SerializationHelper.SignDecode(inputStream, out num15);
								this._himetricSize.Y = (double)num15;
								break;
							}
							case KnownTagCache.KnownTagIndex.StrokeIds:
								num11 = this.LoadStrokeIds(inputStream, num);
								break;
							case KnownTagCache.KnownTagIndex.ExtendedTransformTable:
								if (!flag4)
								{
									throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
								}
								num11 = this.DecodeTransformTable(inputStream, num, true);
								break;
							default:
								goto IL_521;
							}
							break;
						}
						if (num11 != num)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
						}
						break;
						IL_521:
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF tag logic"));
					case KnownTagCache.KnownTagIndex.Buttons:
					case KnownTagCache.KnownTagIndex.NoX:
					case KnownTagCache.KnownTagIndex.NoY:
					case KnownTagCache.KnownTagIndex.StrokePropertyList:
					case KnownTagCache.KnownTagIndex.PointProperty:
					case KnownTagCache.KnownTagIndex.TransformQuad:
					case KnownTagCache.KnownTagIndex.Mantissa:
						goto IL_5BC;
					case KnownTagCache.KnownTagIndex.DrawingAttributesTableIndex:
						num = SerializationHelper.Decode(inputStream, out num4);
						break;
					case KnownTagCache.KnownTagIndex.StrokeDescriptorTableIndex:
						num = SerializationHelper.Decode(inputStream, out num2);
						break;
					case KnownTagCache.KnownTagIndex.Transform:
					case KnownTagCache.KnownTagIndex.TransformIsotropicScale:
					case KnownTagCache.KnownTagIndex.TransformAnisotropicScale:
					case KnownTagCache.KnownTagIndex.TransformRotate:
					case KnownTagCache.KnownTagIndex.TransformTranslate:
					case KnownTagCache.KnownTagIndex.TransformScaleAndTranslate:
					{
						TransformDescriptor item2;
						num = this.DecodeTransformBlock(inputStream, knownTagIndex, num13, false, out item2);
						flag4 = true;
						this._transformTable.Clear();
						this._transformTable.Add(item2);
						break;
					}
					case KnownTagCache.KnownTagIndex.TransformTableIndex:
						num = SerializationHelper.Decode(inputStream, out num8);
						break;
					case KnownTagCache.KnownTagIndex.MetricTableIndex:
						num = SerializationHelper.Decode(inputStream, out num6);
						break;
					default:
						goto IL_5BC;
					}
					IL_682:
					if (num > num13)
					{
						throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
					}
					num13 -= num;
					continue;
					IL_5BC:
					if (knownTagIndex >= (KnownTagCache.KnownTagIndex)KnownIdCache.CustomGuidBaseIndex || (knownTagIndex >= (KnownTagCache.KnownTagIndex)KnownTagCache.KnownTagCount && (ulong)knownTagIndex < (ulong)KnownTagCache.KnownTagCount + (ulong)((long)KnownIdCache.OriginalISFIdTable.Length)))
					{
						num = num13;
						Guid guid = guidList.FindGuid(knownTagIndex);
						if (guid == Guid.Empty)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Global Custom Attribute tag embedded in ISF stream does not match guid table"), "inkdata");
						}
						object value;
						num11 = ExtendedPropertySerializer.DecodeAsISF(inputStream, num, guidList, knownTagIndex, ref guid, out value);
						if (num11 > num)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "inkdata");
						}
						this._coreStrokes.ExtendedProperties[guid] = value;
					}
					else
					{
						num11 = SerializationHelper.Decode(inputStream, out num);
						if (num13 < num11 + num)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
						}
						inputStream.Seek((long)((ulong)(num + num11)), SeekOrigin.Current);
					}
					num = num11;
					goto IL_682;
				}
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"));
			}
			if (num13 != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "inkdata");
			}
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x000F1390 File Offset: 0x000EF990
		private uint LoadDrawAttrsTable(Stream strm, GuidList guidList, uint cbSize)
		{
			this._drawingAttributesTable.Clear();
			uint num = cbSize;
			uint num2 = 0U;
			while (num > 0U)
			{
				uint num3 = SerializationHelper.Decode(strm, out num2);
				if (cbSize < num3)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num3;
				if (num < num2)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				DrawingAttributes drawingAttributes = new DrawingAttributes();
				drawingAttributes.DrawingFlags = DrawingFlags.Polyline;
				num3 = DrawingAttributeSerializer.DecodeAsISF(strm, guidList, num2, drawingAttributes);
				if (cbSize < num2)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				this._drawingAttributesTable.Add(drawingAttributes);
			}
			if (num != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			return cbSize;
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x000F1450 File Offset: 0x000EFA50
		private uint DecodeStrokeDescriptor(Stream strm, uint cbSize, out StrokeDescriptor descr)
		{
			descr = new StrokeDescriptor();
			if (cbSize == 0U)
			{
				return 0U;
			}
			uint num = cbSize;
			while (num > 0U)
			{
				uint num3;
				uint num2 = SerializationHelper.Decode(strm, out num3);
				KnownTagCache.KnownTagIndex knownTagIndex = (KnownTagCache.KnownTagIndex)num3;
				if (num2 > num)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				descr.Template.Add(knownTagIndex);
				if (KnownTagCache.KnownTagIndex.Buttons == knownTagIndex && num > 0U)
				{
					uint num4;
					num2 = SerializationHelper.Decode(strm, out num4);
					if (num2 > num)
					{
						throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
					}
					num -= num2;
					descr.Template.Add((KnownTagCache.KnownTagIndex)num4);
					while (num > 0U)
					{
						if (num4 <= 0U)
						{
							break;
						}
						uint item;
						num2 = SerializationHelper.Decode(strm, out item);
						if (num2 > num)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
						}
						num -= num2;
						num4 -= 1U;
						descr.Template.Add((KnownTagCache.KnownTagIndex)item);
					}
				}
				else if (KnownTagCache.KnownTagIndex.StrokePropertyList == knownTagIndex && num > 0U)
				{
					while (num > 0U)
					{
						uint item2;
						num2 = SerializationHelper.Decode(strm, out item2);
						if (num2 > num)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
						}
						num -= num2;
						descr.Template.Add((KnownTagCache.KnownTagIndex)item2);
					}
				}
			}
			if (num != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			return cbSize;
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x000F158C File Offset: 0x000EFB8C
		private uint DecodeStrokeDescriptorBlock(Stream strm, uint cbSize)
		{
			this._strokeDescriptorTable.Clear();
			if (cbSize == 0U)
			{
				return 0U;
			}
			StrokeDescriptor item;
			uint num = this.DecodeStrokeDescriptor(strm, cbSize, out item);
			if (num != cbSize)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			this._strokeDescriptorTable.Add(item);
			return num;
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x000F15D8 File Offset: 0x000EFBD8
		private uint DecodeStrokeDescriptorTable(Stream strm, uint cbSize)
		{
			this._strokeDescriptorTable.Clear();
			if (cbSize == 0U)
			{
				return 0U;
			}
			uint num = cbSize;
			while (num > 0U)
			{
				uint num3;
				uint num2 = SerializationHelper.Decode(strm, out num3);
				if (num2 > num)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				if (num3 > num)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				StrokeDescriptor item;
				num2 = this.DecodeStrokeDescriptor(strm, num3, out item);
				if (num2 != num3)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				this._strokeDescriptorTable.Add(item);
			}
			if (num != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			return cbSize;
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x000F168C File Offset: 0x000EFC8C
		private uint DecodeMetricTable(Stream strm, uint cbSize)
		{
			this._metricTable.Clear();
			if (cbSize == 0U)
			{
				return 0U;
			}
			uint num = cbSize;
			while (num > 0U)
			{
				uint num3;
				uint num2 = SerializationHelper.Decode(strm, out num3);
				if (num2 + num3 > num)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				MetricBlock item;
				num2 = this.DecodeMetricBlock(strm, num3, out item);
				if (num2 != num3)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				this._metricTable.Add(item);
			}
			if (num != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			return cbSize;
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x000F1728 File Offset: 0x000EFD28
		private uint DecodeMetricBlock(Stream strm, uint cbSize, out MetricBlock block)
		{
			block = new MetricBlock();
			if (cbSize == 0U)
			{
				return 0U;
			}
			uint num = cbSize;
			while (num > 0U)
			{
				uint tag;
				uint num2 = SerializationHelper.Decode(strm, out tag);
				if (num2 > num)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				uint num3;
				num2 = SerializationHelper.Decode(strm, out num3);
				if (num2 + num3 > num)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num2;
				MetricEntry metricEntry = new MetricEntry();
				metricEntry.Tag = (KnownTagCache.KnownTagIndex)tag;
				byte[] array = new byte[num3];
				uint num4 = StrokeCollectionSerializer.ReliableRead(strm, array, num3);
				num -= num4;
				if (num4 != num3)
				{
					break;
				}
				metricEntry.Data = array;
				block.AddMetricEntry(metricEntry);
			}
			if (num != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			return cbSize;
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x000F17F4 File Offset: 0x000EFDF4
		private uint DecodeTransformTable(Stream strm, uint cbSize, bool useDoubles)
		{
			if (!useDoubles)
			{
				this._transformTable.Clear();
			}
			if (cbSize == 0U)
			{
				return 0U;
			}
			uint num = cbSize;
			int num2 = 0;
			while (num > 0U)
			{
				uint num4;
				uint num3 = SerializationHelper.Decode(strm, out num4);
				KnownTagCache.KnownTagIndex tag = (KnownTagCache.KnownTagIndex)num4;
				if (num3 > num)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				num -= num3;
				TransformDescriptor transformDescriptor;
				num3 = this.DecodeTransformBlock(strm, tag, num, useDoubles, out transformDescriptor);
				num -= num3;
				if (useDoubles)
				{
					this._transformTable[num2] = transformDescriptor;
				}
				else
				{
					this._transformTable.Add(transformDescriptor);
				}
				num2++;
			}
			if (num != 0U)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			return cbSize;
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x000F1898 File Offset: 0x000EFE98
		internal static uint ReliableRead(Stream stream, byte[] buffer, uint requestedCount)
		{
			if (stream == null || buffer == null || (ulong)requestedCount > (ulong)((long)buffer.Length))
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid argument passed to ReliableRead"));
			}
			uint num;
			int num2;
			for (num = 0U; num < requestedCount; num += (uint)num2)
			{
				num2 = stream.Read(buffer, (int)num, (int)(requestedCount - num));
				if (num2 == 0)
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x000F18E0 File Offset: 0x000EFEE0
		private uint DecodeTransformBlock(Stream strm, KnownTagCache.KnownTagIndex tag, uint cbSize, bool useDoubles, out TransformDescriptor xform)
		{
			xform = new TransformDescriptor();
			xform.Tag = tag;
			if (cbSize == 0U)
			{
				return 0U;
			}
			BinaryReader binaryReader = new BinaryReader(strm);
			uint num;
			if (KnownTagCache.KnownTagIndex.TransformRotate == tag)
			{
				uint num2;
				num = SerializationHelper.Decode(strm, out num2);
				if (num > cbSize)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				xform.Transform[0] = num2;
				xform.Size = 1U;
			}
			else
			{
				if (tag == KnownTagCache.KnownTagIndex.TransformIsotropicScale)
				{
					xform.Size = 1U;
				}
				else if (tag == KnownTagCache.KnownTagIndex.TransformAnisotropicScale || tag == KnownTagCache.KnownTagIndex.TransformTranslate)
				{
					xform.Size = 2U;
				}
				else if (tag == KnownTagCache.KnownTagIndex.TransformScaleAndTranslate)
				{
					xform.Size = 4U;
				}
				else
				{
					xform.Size = 6U;
				}
				if (useDoubles)
				{
					num = xform.Size * Native.SizeOfDouble;
				}
				else
				{
					num = xform.Size * Native.SizeOfFloat;
				}
				if (num > cbSize)
				{
					throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
				}
				int num3 = 0;
				while ((long)num3 < (long)((ulong)xform.Size))
				{
					if (useDoubles)
					{
						xform.Transform[num3] = binaryReader.ReadDouble();
					}
					else
					{
						xform.Transform[num3] = (double)binaryReader.ReadSingle();
					}
					num3++;
				}
			}
			return num;
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x000F1A08 File Offset: 0x000F0008
		private uint DecodeInkSpaceRectangle(Stream strm, uint cbSize)
		{
			uint num = 0U;
			int num3;
			uint num2 = SerializationHelper.SignDecode(strm, out num3);
			if (num2 > cbSize)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			uint num4 = cbSize - num2;
			uint num5 = num + num2;
			this._inkSpaceRectangle.X = (double)num3;
			if (num5 > cbSize)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			num2 = SerializationHelper.SignDecode(strm, out num3);
			if (num2 > num4)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			num4 -= num2;
			uint num6 = num5 + num2;
			this._inkSpaceRectangle.Y = (double)num3;
			if (num6 > cbSize)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			num2 = SerializationHelper.SignDecode(strm, out num3);
			if (num2 > num4)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			num4 -= num2;
			uint num7 = num6 + num2;
			this._inkSpaceRectangle.Width = (double)num3 - this._inkSpaceRectangle.Left;
			if (num7 > cbSize)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			num2 = SerializationHelper.SignDecode(strm, out num3);
			if (num2 > num4)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			num4 -= num2;
			uint num8 = num7 + num2;
			this._inkSpaceRectangle.Height = (double)num3 - this._inkSpaceRectangle.Top;
			if (num8 > cbSize)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF data"), "strm");
			}
			return num8;
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x000F1B68 File Offset: 0x000F0168
		private Matrix LoadTransform(TransformDescriptor tdrd)
		{
			double m = 0.0;
			double num = 0.0;
			double m2 = 0.0;
			double num2 = 0.0;
			double offsetX = 0.0;
			double offsetY = 0.0;
			if (KnownTagCache.KnownTagIndex.TransformIsotropicScale == tdrd.Tag)
			{
				num2 = (m = tdrd.Transform[0]);
			}
			else if (KnownTagCache.KnownTagIndex.TransformRotate == tdrd.Tag)
			{
				double num3 = tdrd.Transform[0] / 100.0 * 0.017453292519943295;
				num2 = (m = Math.Cos(num3));
				num = Math.Sin(num3);
				if (num == 0.0 && num2 == 1.0)
				{
					m2 = 0.0;
				}
				else
				{
					m2 = -num2;
				}
			}
			else if (KnownTagCache.KnownTagIndex.TransformAnisotropicScale == tdrd.Tag)
			{
				m = tdrd.Transform[0];
				num2 = tdrd.Transform[1];
			}
			else if (KnownTagCache.KnownTagIndex.TransformTranslate == tdrd.Tag)
			{
				offsetX = tdrd.Transform[0];
				offsetY = tdrd.Transform[1];
			}
			else if (KnownTagCache.KnownTagIndex.TransformScaleAndTranslate == tdrd.Tag)
			{
				m = tdrd.Transform[0];
				num2 = tdrd.Transform[1];
				offsetX = tdrd.Transform[2];
				offsetY = tdrd.Transform[3];
			}
			else
			{
				m = tdrd.Transform[0];
				num = tdrd.Transform[1];
				m2 = tdrd.Transform[2];
				num2 = tdrd.Transform[3];
				offsetX = tdrd.Transform[4];
				offsetY = tdrd.Transform[5];
			}
			return new Matrix(m, num, m2, num2, offsetX, offsetY);
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x000F1CEC File Offset: 0x000F02EC
		private StylusPointPropertyInfo GetStylusPointPropertyInfo(Guid guid, KnownTagCache.KnownTagIndex tag, MetricBlock block)
		{
			bool flag = false;
			int minimum = 0;
			int maximum = 0;
			StylusPointPropertyUnit unit = StylusPointPropertyUnit.None;
			float resolution = 1f;
			for (int i = 0; i < 11; i++)
			{
				if (MetricEntry.MetricEntry_Optional[i].Tag == tag)
				{
					minimum = MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Minimum;
					maximum = MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Maximum;
					resolution = MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Resolution;
					unit = MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Unit;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				minimum = int.MinValue;
				maximum = int.MaxValue;
				unit = StylusPointPropertyUnit.None;
				resolution = 1f;
			}
			if (block != null)
			{
				for (MetricEntry metricEntry = block.GetMetricEntryList(); metricEntry != null; metricEntry = metricEntry.Next)
				{
					if (metricEntry.Tag == tag)
					{
						uint num = 0U;
						using (MemoryStream memoryStream = new MemoryStream(metricEntry.Data))
						{
							int num2;
							num += SerializationHelper.SignDecode(memoryStream, out num2);
							if (num >= metricEntry.Size)
							{
								break;
							}
							minimum = num2;
							num += SerializationHelper.SignDecode(memoryStream, out num2);
							if (num >= metricEntry.Size)
							{
								break;
							}
							maximum = num2;
							uint num3;
							num += SerializationHelper.Decode(memoryStream, out num3);
							unit = (StylusPointPropertyUnit)num3;
							if (num >= metricEntry.Size)
							{
								break;
							}
							using (BinaryReader binaryReader = new BinaryReader(memoryStream))
							{
								resolution = binaryReader.ReadSingle();
								num += Native.SizeOfFloat;
								break;
							}
						}
					}
				}
			}
			return new StylusPointPropertyInfo(new StylusPointProperty(guid, StylusPointPropertyIds.IsKnownButton(guid)), minimum, maximum, unit, resolution);
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x000F1EA4 File Offset: 0x000F04A4
		private StylusPointDescription BuildStylusPointDescription(StrokeDescriptor strd, MetricBlock block, GuidList guidList)
		{
			int i = 0;
			int num = 0;
			Guid[] array = null;
			List<KnownTagCache.KnownTagIndex> list = null;
			if (strd != null)
			{
				list = new List<KnownTagCache.KnownTagIndex>();
				while (i < strd.Template.Count)
				{
					KnownTagCache.KnownTagIndex knownTagIndex = strd.Template[i];
					if (KnownTagCache.KnownTagIndex.Buttons == knownTagIndex)
					{
						i++;
						uint num2 = (uint)strd.Template[i];
						i++;
						array = new Guid[num2];
						for (uint num3 = 0U; num3 < num2; num3 += 1U)
						{
							Guid guid = guidList.FindGuid(strd.Template[i]);
							if (guid == Guid.Empty)
							{
								throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Button guid tag embedded in ISF stream does not match guid table"), "strd");
							}
							array[(int)num3] = guid;
							i++;
						}
					}
					else
					{
						if (KnownTagCache.KnownTagIndex.StrokePropertyList == knownTagIndex)
						{
							break;
						}
						if (KnownTagCache.KnownTagIndex.NoX == knownTagIndex || KnownTagCache.KnownTagIndex.NoY == knownTagIndex)
						{
							throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid ISF with NoX or NoY specified"), "strd");
						}
						list.Add(strd.Template[i]);
						num++;
						i++;
					}
				}
			}
			List<StylusPointPropertyInfo> list2 = new List<StylusPointPropertyInfo>();
			list2.Add(this.GetStylusPointPropertyInfo(KnownIds.X, KnownIdCache.KnownGuidBaseIndex, block));
			list2.Add(this.GetStylusPointPropertyInfo(KnownIds.Y, KnownIdCache.KnownGuidBaseIndex + 1U, block));
			list2.Add(this.GetStylusPointPropertyInfo(KnownIds.NormalPressure, KnownIdCache.KnownGuidBaseIndex + 6U, block));
			int num4 = -1;
			if (list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					Guid guid2 = guidList.FindGuid(list[j]);
					if (guid2 == Guid.Empty)
					{
						throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Packet Description Property tag embedded in ISF stream does not match guid table"), "strd");
					}
					if (num4 == -1 && guid2 == StylusPointPropertyIds.NormalPressure)
					{
						num4 = j + 2;
					}
					else
					{
						list2.Add(this.GetStylusPointPropertyInfo(guid2, list[j], block));
					}
				}
				if (array != null)
				{
					for (int k = 0; k < array.Length; k++)
					{
						StylusPointPropertyInfo item = new StylusPointPropertyInfo(new StylusPointProperty(array[k], true));
						list2.Add(item);
					}
				}
			}
			return new StylusPointDescription(list2, num4);
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x000F20BC File Offset: 0x000F06BC
		internal void EncodeISF(Stream outputStream)
		{
			this._strokeLookupTable = new Dictionary<Stroke, StrokeCollectionSerializer.StrokeLookupEntry>(this._coreStrokes.Count);
			for (int i = 0; i < this._coreStrokes.Count; i++)
			{
				this._strokeLookupTable.Add(this._coreStrokes[i], new StrokeCollectionSerializer.StrokeLookupEntry());
			}
			this._strokeDescriptorTable = new List<StrokeDescriptor>(this._coreStrokes.Count);
			this._drawingAttributesTable = new List<DrawingAttributes>();
			this._metricTable = new List<MetricBlock>();
			this._transformTable = new List<TransformDescriptor>();
			using (MemoryStream memoryStream = new MemoryStream(this._coreStrokes.Count * 125))
			{
				GuidList guidList = this.BuildGuidList();
				uint num = 0U;
				uint num2 = 0U;
				byte compressionData = (this.CurrentCompressionMode == CompressionMode.NoCompression) ? AlgoModule.NoCompression : AlgoModule.DefaultCompression;
				foreach (Stroke stroke in this._coreStrokes)
				{
					this._strokeLookupTable[stroke].CompressionData = compressionData;
					int[][] isfreadyStrokeData;
					bool storePressure;
					stroke.StylusPoints.ToISFReadyArrays(out isfreadyStrokeData, out storePressure);
					this._strokeLookupTable[stroke].ISFReadyStrokeData = isfreadyStrokeData;
					this._strokeLookupTable[stroke].StorePressure = storePressure;
				}
				if (this._inkSpaceRectangle != default(Rect))
				{
					num2 = num;
					Rect inkSpaceRectangle = this._inkSpaceRectangle;
					num += SerializationHelper.Encode(memoryStream, 0U);
					int value = (int)inkSpaceRectangle.Left;
					num += SerializationHelper.SignEncode(memoryStream, value);
					value = (int)inkSpaceRectangle.Top;
					num += SerializationHelper.SignEncode(memoryStream, value);
					value = (int)inkSpaceRectangle.Right;
					num += SerializationHelper.SignEncode(memoryStream, value);
					value = (int)inkSpaceRectangle.Bottom;
					num += SerializationHelper.SignEncode(memoryStream, value);
					num2 = num - num2;
					if ((ulong)num != (ulong)memoryStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				if (this.CurrentPersistenceFormat != PersistenceFormat.InkSerializedFormat)
				{
					num2 = num;
					num += SerializationHelper.Encode(memoryStream, 28U);
					num += SerializationHelper.Encode(memoryStream, SerializationHelper.VarSize((uint)this.CurrentPersistenceFormat));
					num += SerializationHelper.Encode(memoryStream, (uint)this.CurrentPersistenceFormat);
					num2 = num - num2;
					if ((ulong)num != (ulong)memoryStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				num2 = num;
				num += guidList.Save(memoryStream);
				num2 = num - num2;
				if ((ulong)num != (ulong)memoryStream.Length)
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
				this.BuildTables(guidList);
				num2 = num;
				num += this.SerializeDrawingAttrsTable(memoryStream, guidList);
				num2 = num - num2;
				if ((ulong)num != (ulong)memoryStream.Length)
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
				num2 = num;
				num += this.SerializePacketDescrTable(memoryStream);
				num2 = num - num2;
				if ((ulong)num != (ulong)memoryStream.Length)
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
				num2 = num;
				num += this.SerializeMetricTable(memoryStream);
				num2 = num - num2;
				if ((ulong)num != (ulong)memoryStream.Length)
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
				num2 = num;
				num += this.SerializeTransformTable(memoryStream);
				num2 = num - num2;
				if ((ulong)num != (ulong)memoryStream.Length)
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
				if (this._coreStrokes.ExtendedProperties.Count > 0)
				{
					num2 = num;
					num += ExtendedPropertySerializer.EncodeAsISF(this._coreStrokes.ExtendedProperties, memoryStream, guidList, this.GetCompressionAlgorithm(), true);
					num2 = num - num2;
					if ((ulong)num != (ulong)memoryStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				num2 = num;
				num += StrokeCollectionSerializer.SaveStrokeIds(this._coreStrokes, memoryStream, false);
				num2 = num - num2;
				if ((ulong)num != (ulong)memoryStream.Length)
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
				this.StoreStrokeData(memoryStream, guidList, ref num, ref num2);
				long position = outputStream.Position;
				uint num3 = SerializationHelper.Encode(outputStream, 0U) + SerializationHelper.Encode(outputStream, num);
				outputStream.Write(memoryStream.GetBuffer(), 0, (int)num);
				if ((ulong)(num3 + num) != (ulong)(outputStream.Position - position))
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
			}
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x000F2510 File Offset: 0x000F0B10
		private void StoreStrokeData(Stream localStream, GuidList guidList, ref uint cumulativeEncodedSize, ref uint localEncodedSize)
		{
			uint num = 0U;
			uint num2 = 0U;
			uint num3 = 0U;
			uint num4 = 0U;
			StrokeIdGenerator.GetStrokeIds(this._coreStrokes);
			for (int i = 0; i < this._coreStrokes.Count; i++)
			{
				Stroke stroke = this._coreStrokes[i];
				if (num != this._strokeLookupTable[stroke].DrawingAttributesTableIndex)
				{
					localEncodedSize = cumulativeEncodedSize;
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, 9U);
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, this._strokeLookupTable[stroke].DrawingAttributesTableIndex);
					num = this._strokeLookupTable[stroke].DrawingAttributesTableIndex;
					localEncodedSize = cumulativeEncodedSize - localEncodedSize;
					uint num5 = localEncodedSize;
					if ((ulong)cumulativeEncodedSize != (ulong)localStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				if (num2 != this._strokeLookupTable[stroke].StrokeDescriptorTableIndex)
				{
					localEncodedSize = cumulativeEncodedSize;
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, 13U);
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, this._strokeLookupTable[stroke].StrokeDescriptorTableIndex);
					num2 = this._strokeLookupTable[stroke].StrokeDescriptorTableIndex;
					localEncodedSize = cumulativeEncodedSize - localEncodedSize;
					uint num6 = localEncodedSize;
					if ((ulong)cumulativeEncodedSize != (ulong)localStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				if (num3 != this._strokeLookupTable[stroke].MetricDescriptorTableIndex)
				{
					localEncodedSize = cumulativeEncodedSize;
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, 26U);
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, this._strokeLookupTable[stroke].MetricDescriptorTableIndex);
					num3 = this._strokeLookupTable[stroke].MetricDescriptorTableIndex;
					localEncodedSize = cumulativeEncodedSize - localEncodedSize;
					uint num7 = localEncodedSize;
					if ((ulong)cumulativeEncodedSize != (ulong)localStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				if (num4 != this._strokeLookupTable[stroke].TransformTableIndex)
				{
					localEncodedSize = cumulativeEncodedSize;
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, 23U);
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, this._strokeLookupTable[stroke].TransformTableIndex);
					num4 = this._strokeLookupTable[stroke].TransformTableIndex;
					localEncodedSize = cumulativeEncodedSize - localEncodedSize;
					uint num8 = localEncodedSize;
					if ((ulong)cumulativeEncodedSize != (ulong)localStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				using (MemoryStream memoryStream = new MemoryStream(stroke.StylusPoints.Count * 5))
				{
					localEncodedSize = cumulativeEncodedSize;
					uint num9 = StrokeSerializer.EncodeStroke(stroke, memoryStream, this.GetCompressionAlgorithm(), guidList, this._strokeLookupTable[stroke]);
					if ((ulong)num9 != (ulong)memoryStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Encoded stroke size != reported size"));
					}
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, 10U);
					cumulativeEncodedSize += SerializationHelper.Encode(localStream, num9);
					localStream.Write(memoryStream.GetBuffer(), 0, (int)num9);
					cumulativeEncodedSize += num9;
					localEncodedSize = cumulativeEncodedSize - localEncodedSize;
					uint num10 = localEncodedSize;
					if ((ulong)cumulativeEncodedSize != (ulong)localStream.Length)
					{
						throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
					}
				}
				if ((ulong)cumulativeEncodedSize != (ulong)localStream.Length)
				{
					throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage("Calculated ISF stream size != actual stream size"));
				}
			}
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x000F2848 File Offset: 0x000F0E48
		internal static uint SaveStrokeIds(StrokeCollection strokes, Stream strm, bool forceSave)
		{
			if (strokes.Count == 0)
			{
				return 0U;
			}
			int[] strokeIds = StrokeIdGenerator.GetStrokeIds(strokes);
			bool flag = true;
			if (!forceSave)
			{
				for (int i = 0; i < strokeIds.Length; i++)
				{
					if (strokeIds[i] != i + 1)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return 0U;
				}
			}
			uint num = SerializationHelper.Encode(strm, 30U);
			byte defaultCompression = AlgoModule.DefaultCompression;
			byte[] array = Compressor.CompressPacketData(strokeIds, ref defaultCompression);
			if (array != null)
			{
				num += SerializationHelper.Encode(strm, (uint)((long)array.Length + (long)((ulong)SerializationHelper.VarSize((uint)strokes.Count))));
				num += SerializationHelper.Encode(strm, (uint)strokes.Count);
				strm.Write(array, 0, array.Length);
				num += (uint)array.Length;
			}
			else
			{
				byte noCompression = AlgoModule.NoCompression;
				uint value = (uint)((long)strokes.Count * (long)((ulong)Native.SizeOfInt) + 1L + (long)((ulong)SerializationHelper.VarSize((uint)strokes.Count)));
				num += SerializationHelper.Encode(strm, value);
				num += SerializationHelper.Encode(strm, (uint)strokes.Count);
				strm.WriteByte(noCompression);
				num += 1U;
				BinaryWriter binaryWriter = new BinaryWriter(strm);
				for (int j = 0; j < strokeIds.Length; j++)
				{
					binaryWriter.Write(strokeIds[j]);
					num += Native.SizeOfInt;
				}
			}
			return num;
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000F296C File Offset: 0x000F0F6C
		private bool IsBase64Data(Stream data)
		{
			long position = data.Position;
			bool result;
			try
			{
				byte[] base64HeaderBytes = StrokeCollectionSerializer.Base64HeaderBytes;
				if (data.Length < (long)base64HeaderBytes.Length)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < base64HeaderBytes.Length; i++)
					{
						if ((byte)data.ReadByte() != base64HeaderBytes[i])
						{
							return false;
						}
					}
					result = true;
				}
			}
			finally
			{
				data.Position = position;
			}
			return result;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x000F29D4 File Offset: 0x000F0FD4
		private GuidList BuildGuidList()
		{
			GuidList guidList = new GuidList();
			ExtendedPropertyCollection extendedProperties = this._coreStrokes.ExtendedProperties;
			for (int i = 0; i < extendedProperties.Count; i++)
			{
				guidList.Add(extendedProperties[i].Id);
			}
			for (int j = 0; j < this._coreStrokes.Count; j++)
			{
				this.BuildStrokeGuidList(this._coreStrokes[j], guidList);
			}
			return guidList;
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x000F2A44 File Offset: 0x000F1044
		private void BuildStrokeGuidList(Stroke stroke, GuidList guidList)
		{
			int num;
			Guid[] unknownGuids = ExtendedPropertySerializer.GetUnknownGuids(stroke.DrawingAttributes.ExtendedProperties, out num);
			for (int i = 0; i < num; i++)
			{
				guidList.Add(unknownGuids[i]);
			}
			Guid[] stylusPointPropertyIds = stroke.StylusPoints.Description.GetStylusPointPropertyIds();
			for (int i = 0; i < stylusPointPropertyIds.Length; i++)
			{
				guidList.Add(stylusPointPropertyIds[i]);
			}
			if (stroke.ExtendedProperties.Count > 0)
			{
				for (int i = 0; i < stroke.ExtendedProperties.Count; i++)
				{
					guidList.Add(stroke.ExtendedProperties[i].Id);
				}
			}
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x000F2AE9 File Offset: 0x000F10E9
		private byte GetCompressionAlgorithm()
		{
			if (this.CurrentCompressionMode == CompressionMode.Compressed)
			{
				return AlgoModule.DefaultCompression;
			}
			return AlgoModule.NoCompression;
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x000F2B00 File Offset: 0x000F1100
		private uint SerializePacketDescrTable(Stream strm)
		{
			if (this._strokeDescriptorTable.Count == 0)
			{
				return 0U;
			}
			uint num = 0U;
			if (this._strokeDescriptorTable.Count == 1)
			{
				StrokeDescriptor strokeDescriptor = this._strokeDescriptorTable[0];
				if (strokeDescriptor.Template.Count == 0)
				{
					return 0U;
				}
				num += SerializationHelper.Encode(strm, 5U);
				num += this.EncodeStrokeDescriptor(strm, strokeDescriptor);
			}
			else
			{
				uint num2 = 0U;
				for (int i = 0; i < this._strokeDescriptorTable.Count; i++)
				{
					num2 += SerializationHelper.VarSize(this._strokeDescriptorTable[i].Size) + this._strokeDescriptorTable[i].Size;
				}
				num += SerializationHelper.Encode(strm, 4U);
				num += SerializationHelper.Encode(strm, num2);
				for (int i = 0; i < this._strokeDescriptorTable.Count; i++)
				{
					num += this.EncodeStrokeDescriptor(strm, this._strokeDescriptorTable[i]);
				}
			}
			return num;
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x000F2BE8 File Offset: 0x000F11E8
		private uint SerializeMetricTable(Stream strm)
		{
			uint num = 0U;
			if (this._metricTable.Count == 0)
			{
				return 0U;
			}
			for (int i = 0; i < this._metricTable.Count; i++)
			{
				num += this._metricTable[i].Size;
			}
			uint num2 = 0U;
			if (1U == num)
			{
				return 0U;
			}
			if (1 == this._metricTable.Count)
			{
				num2 += SerializationHelper.Encode(strm, 25U);
			}
			else
			{
				num2 += SerializationHelper.Encode(strm, 24U);
				num2 += SerializationHelper.Encode(strm, num);
			}
			for (int j = 0; j < this._metricTable.Count; j++)
			{
				MetricBlock metricBlock = this._metricTable[j];
				num2 += metricBlock.Pack(strm);
			}
			return num2;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x000F2C9C File Offset: 0x000F129C
		private uint EncodeStrokeDescriptor(Stream strm, StrokeDescriptor strd)
		{
			uint num = 0U;
			num += SerializationHelper.Encode(strm, strd.Size);
			for (int i = 0; i < strd.Template.Count; i++)
			{
				num += SerializationHelper.Encode(strm, (uint)strd.Template[i]);
			}
			return num;
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x000F2CE8 File Offset: 0x000F12E8
		private uint SerializeTransformTable(Stream strm)
		{
			if (this._transformTable.Count == 1 && this._transformTable[0].Size == 0U)
			{
				return 0U;
			}
			uint num = 0U;
			uint num2 = 0U;
			for (int i = 0; i < this._transformTable.Count; i++)
			{
				TransformDescriptor transformDescriptor = this._transformTable[i];
				uint num3 = SerializationHelper.VarSize((uint)transformDescriptor.Tag);
				num += num3;
				num2 += num3;
				if (KnownTagCache.KnownTagIndex.TransformRotate == transformDescriptor.Tag)
				{
					num3 = SerializationHelper.VarSize((uint)(transformDescriptor.Transform[0] + 0.5));
					num += num3;
					num2 += num3;
				}
				else
				{
					num3 = transformDescriptor.Size * Native.SizeOfFloat;
					num += num3;
					num2 += num3 * 2U;
				}
			}
			uint num4 = 0U;
			if (this._transformTable.Count == 1)
			{
				TransformDescriptor xform = this._transformTable[0];
				num4 = this.EncodeTransformDescriptor(strm, xform, false);
			}
			else
			{
				num4 += SerializationHelper.Encode(strm, 15U);
				num4 += SerializationHelper.Encode(strm, num);
				for (int j = 0; j < this._transformTable.Count; j++)
				{
					num4 += this.EncodeTransformDescriptor(strm, this._transformTable[j], false);
				}
			}
			num4 += SerializationHelper.Encode(strm, 31U);
			num4 += SerializationHelper.Encode(strm, num2);
			for (int k = 0; k < this._transformTable.Count; k++)
			{
				num4 += this.EncodeTransformDescriptor(strm, this._transformTable[k], true);
			}
			return num4;
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x000F2E64 File Offset: 0x000F1464
		private uint EncodeTransformDescriptor(Stream strm, TransformDescriptor xform, bool useDoubles)
		{
			uint num = SerializationHelper.Encode(strm, (uint)xform.Tag);
			if (KnownTagCache.KnownTagIndex.TransformRotate == xform.Tag)
			{
				uint value = (uint)(xform.Transform[0] + 0.5);
				num += SerializationHelper.Encode(strm, value);
			}
			else
			{
				BinaryWriter binaryWriter = new BinaryWriter(strm);
				int num2 = 0;
				while ((long)num2 < (long)((ulong)xform.Size))
				{
					if (useDoubles)
					{
						binaryWriter.Write(xform.Transform[num2]);
						num += Native.SizeOfDouble;
					}
					else
					{
						binaryWriter.Write((float)xform.Transform[num2]);
						num += Native.SizeOfFloat;
					}
					num2++;
				}
			}
			return num;
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x000F2EF8 File Offset: 0x000F14F8
		private uint SerializeDrawingAttrsTable(Stream stream, GuidList guidList)
		{
			uint num = 0U;
			uint num2 = 0U;
			if (1 == this._drawingAttributesTable.Count)
			{
				DrawingAttributes da = this._drawingAttributesTable[0];
				num += SerializationHelper.Encode(stream, 3U);
				using (MemoryStream memoryStream = new MemoryStream(16))
				{
					num2 = DrawingAttributeSerializer.EncodeAsISF(da, memoryStream, guidList, 0, true);
					num += SerializationHelper.Encode(stream, num2);
					uint num3 = Convert.ToUInt32(memoryStream.Position);
					num += num3;
					stream.Write(memoryStream.GetBuffer(), 0, Convert.ToInt32(num3));
					memoryStream.Dispose();
					return num;
				}
			}
			uint[] array = new uint[this._drawingAttributesTable.Count];
			MemoryStream[] array2 = new MemoryStream[this._drawingAttributesTable.Count];
			for (int i = 0; i < this._drawingAttributesTable.Count; i++)
			{
				DrawingAttributes da2 = this._drawingAttributesTable[i];
				array2[i] = new MemoryStream(16);
				array[i] = DrawingAttributeSerializer.EncodeAsISF(da2, array2[i], guidList, 0, true);
				num2 += SerializationHelper.VarSize(array[i]) + array[i];
			}
			num = SerializationHelper.Encode(stream, 2U);
			num += SerializationHelper.Encode(stream, num2);
			for (int j = 0; j < this._drawingAttributesTable.Count; j++)
			{
				DrawingAttributes drawingAttributes = this._drawingAttributesTable[j];
				num += SerializationHelper.Encode(stream, array[j]);
				uint num4 = Convert.ToUInt32(array2[j].Position);
				num += num4;
				stream.Write(array2[j].GetBuffer(), 0, Convert.ToInt32(num4));
				array2[j].Dispose();
			}
			return num;
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000F3098 File Offset: 0x000F1698
		private void BuildTables(GuidList guidList)
		{
			this._transformTable.Clear();
			this._strokeDescriptorTable.Clear();
			this._metricTable.Clear();
			this._drawingAttributesTable.Clear();
			for (int i = 0; i < this._coreStrokes.Count; i++)
			{
				Stroke stroke = this._coreStrokes[i];
				StrokeDescriptor strokeDescriptor;
				MetricBlock metricBlock;
				StrokeSerializer.BuildStrokeDescriptor(stroke, guidList, this._strokeLookupTable[stroke], out strokeDescriptor, out metricBlock);
				bool flag = false;
				for (int j = 0; j < this._strokeDescriptorTable.Count; j++)
				{
					if (strokeDescriptor.IsEqual(this._strokeDescriptorTable[j]))
					{
						flag = true;
						this._strokeLookupTable[stroke].StrokeDescriptorTableIndex = (uint)j;
						break;
					}
				}
				if (!flag)
				{
					this._strokeDescriptorTable.Add(strokeDescriptor);
					this._strokeLookupTable[stroke].StrokeDescriptorTableIndex = (uint)(this._strokeDescriptorTable.Count - 1);
				}
				flag = false;
				for (int k = 0; k < this._metricTable.Count; k++)
				{
					MetricBlock metricBlock2 = this._metricTable[k];
					SetType setType = SetType.SubSet;
					if (metricBlock2.CompareMetricBlock(metricBlock, ref setType))
					{
						if (setType == SetType.SuperSet)
						{
							this._metricTable[k] = metricBlock;
						}
						flag = true;
						this._strokeLookupTable[stroke].MetricDescriptorTableIndex = (uint)k;
						break;
					}
				}
				if (!flag)
				{
					this._metricTable.Add(metricBlock);
					this._strokeLookupTable[stroke].MetricDescriptorTableIndex = (uint)(this._metricTable.Count - 1);
				}
				flag = false;
				TransformDescriptor identityTransformDescriptor = StrokeCollectionSerializer.IdentityTransformDescriptor;
				for (int l = 0; l < this._transformTable.Count; l++)
				{
					if (identityTransformDescriptor.Compare(this._transformTable[l]))
					{
						flag = true;
						this._strokeLookupTable[stroke].TransformTableIndex = (uint)l;
						break;
					}
				}
				if (!flag)
				{
					this._transformTable.Add(identityTransformDescriptor);
					this._strokeLookupTable[stroke].TransformTableIndex = (uint)(this._transformTable.Count - 1);
				}
				flag = false;
				DrawingAttributes drawingAttributes = this._coreStrokes[i].DrawingAttributes;
				for (int m = 0; m < this._drawingAttributesTable.Count; m++)
				{
					if (drawingAttributes.Equals(this._drawingAttributesTable[m]))
					{
						flag = true;
						this._strokeLookupTable[stroke].DrawingAttributesTableIndex = (uint)m;
						break;
					}
				}
				if (!flag)
				{
					this._drawingAttributesTable.Add(drawingAttributes);
					this._strokeLookupTable[stroke].DrawingAttributesTableIndex = (uint)(this._drawingAttributesTable.Count - 1);
				}
			}
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x00087B63 File Offset: 0x00086163
		[Conditional("DEBUG_ISF")]
		private static void ISFDebugTrace(string message)
		{
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000F3329 File Offset: 0x000F1929
		internal static string ISFDebugMessage(string debugMessage)
		{
			return SR.Get("IsfOperationFailed");
		}

		// Token: 0x04001624 RID: 5668
		internal static readonly double AvalonToHimetricMultiplier = 26.458333333333332;

		// Token: 0x04001625 RID: 5669
		internal static readonly double HimetricToAvalonMultiplier = 0.03779527559055118;

		// Token: 0x04001626 RID: 5670
		internal static readonly TransformDescriptor IdentityTransformDescriptor;

		// Token: 0x04001627 RID: 5671
		internal PersistenceFormat CurrentPersistenceFormat;

		// Token: 0x04001628 RID: 5672
		internal CompressionMode CurrentCompressionMode;

		// Token: 0x04001629 RID: 5673
		internal List<int> StrokeIds;

		// Token: 0x0400162A RID: 5674
		private static readonly byte[] Base64HeaderBytes = new byte[]
		{
			98,
			97,
			115,
			101,
			54,
			52,
			58
		};

		// Token: 0x0400162B RID: 5675
		private StrokeCollection _coreStrokes;

		// Token: 0x0400162C RID: 5676
		private List<StrokeDescriptor> _strokeDescriptorTable;

		// Token: 0x0400162D RID: 5677
		private List<TransformDescriptor> _transformTable;

		// Token: 0x0400162E RID: 5678
		private List<DrawingAttributes> _drawingAttributesTable;

		// Token: 0x0400162F RID: 5679
		private List<MetricBlock> _metricTable;

		// Token: 0x04001630 RID: 5680
		private Vector _himetricSize = new Vector(0.0, 0.0);

		// Token: 0x04001631 RID: 5681
		private Rect _inkSpaceRectangle;

		// Token: 0x04001632 RID: 5682
		private Dictionary<Stroke, StrokeCollectionSerializer.StrokeLookupEntry> _strokeLookupTable;

		// Token: 0x0200036B RID: 875
		internal class StrokeLookupEntry
		{
			// Token: 0x0400176C RID: 5996
			internal uint MetricDescriptorTableIndex;

			// Token: 0x0400176D RID: 5997
			internal uint StrokeDescriptorTableIndex;

			// Token: 0x0400176E RID: 5998
			internal uint TransformTableIndex;

			// Token: 0x0400176F RID: 5999
			internal uint DrawingAttributesTableIndex;

			// Token: 0x04001770 RID: 6000
			internal byte CompressionData;

			// Token: 0x04001771 RID: 6001
			internal int[][] ISFReadyStrokeData;

			// Token: 0x04001772 RID: 6002
			internal bool StorePressure;
		}
	}
}
