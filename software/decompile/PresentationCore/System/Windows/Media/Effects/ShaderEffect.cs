using System;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008B6 RID: 2230
	public abstract class ShaderEffect : Effect
	{
		// Token: 0x0600581E RID: 22558 RVA: 0x001A8030 File Offset: 0x001A6630
		internal override Rect GetRenderBounds(Rect contentBounds)
		{
			Point point = default(Point);
			Point point2 = default(Point);
			point.X = contentBounds.TopLeft.X - this.PaddingLeft;
			point.Y = contentBounds.TopLeft.Y - this.PaddingTop;
			point2.X = contentBounds.BottomRight.X + this.PaddingRight;
			point2.Y = contentBounds.BottomRight.Y + this.PaddingBottom;
			return new Rect(point, point2);
		}

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x0600581F RID: 22559 RVA: 0x001A80C8 File Offset: 0x001A66C8
		// (set) Token: 0x06005820 RID: 22560 RVA: 0x001A80D8 File Offset: 0x001A66D8
		protected double PaddingTop
		{
			get
			{
				base.ReadPreamble();
				return this._topPadding;
			}
			set
			{
				base.WritePreamble();
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", value, SR.Get("Effect_ShaderEffectPadding"));
				}
				this._topPadding = value;
				base.RegisterForAsyncUpdateResource();
				base.WritePostscript();
			}
		}

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06005821 RID: 22561 RVA: 0x001A8125 File Offset: 0x001A6725
		// (set) Token: 0x06005822 RID: 22562 RVA: 0x001A8134 File Offset: 0x001A6734
		protected double PaddingBottom
		{
			get
			{
				base.ReadPreamble();
				return this._bottomPadding;
			}
			set
			{
				base.WritePreamble();
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", value, SR.Get("Effect_ShaderEffectPadding"));
				}
				this._bottomPadding = value;
				base.RegisterForAsyncUpdateResource();
				base.WritePostscript();
			}
		}

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06005823 RID: 22563 RVA: 0x001A8181 File Offset: 0x001A6781
		// (set) Token: 0x06005824 RID: 22564 RVA: 0x001A8190 File Offset: 0x001A6790
		protected double PaddingLeft
		{
			get
			{
				base.ReadPreamble();
				return this._leftPadding;
			}
			set
			{
				base.WritePreamble();
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", value, SR.Get("Effect_ShaderEffectPadding"));
				}
				this._leftPadding = value;
				base.RegisterForAsyncUpdateResource();
				base.WritePostscript();
			}
		}

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06005825 RID: 22565 RVA: 0x001A81DD File Offset: 0x001A67DD
		// (set) Token: 0x06005826 RID: 22566 RVA: 0x001A81EC File Offset: 0x001A67EC
		protected double PaddingRight
		{
			get
			{
				base.ReadPreamble();
				return this._rightPadding;
			}
			set
			{
				base.WritePreamble();
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", value, SR.Get("Effect_ShaderEffectPadding"));
				}
				this._rightPadding = value;
				base.RegisterForAsyncUpdateResource();
				base.WritePostscript();
			}
		}

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06005827 RID: 22567 RVA: 0x001A8239 File Offset: 0x001A6839
		// (set) Token: 0x06005828 RID: 22568 RVA: 0x001A8247 File Offset: 0x001A6847
		protected int DdxUvDdyUvRegisterIndex
		{
			get
			{
				base.ReadPreamble();
				return this._ddxUvDdyUvRegisterIndex;
			}
			set
			{
				base.WritePreamble();
				this._ddxUvDdyUvRegisterIndex = value;
				base.WritePostscript();
			}
		}

		// Token: 0x06005829 RID: 22569 RVA: 0x001A825C File Offset: 0x001A685C
		private void PixelShaderPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			PixelShader pixelShader = (PixelShader)e.OldValue;
			if (pixelShader != null)
			{
				pixelShader._shaderBytecodeChanged -= this.OnPixelShaderBytecodeChanged;
			}
			PixelShader pixelShader2 = (PixelShader)e.NewValue;
			if (pixelShader2 != null)
			{
				pixelShader2._shaderBytecodeChanged += this.OnPixelShaderBytecodeChanged;
			}
			this.OnPixelShaderBytecodeChanged(this.PixelShader, null);
		}

		// Token: 0x0600582A RID: 22570 RVA: 0x001A82BC File Offset: 0x001A68BC
		private void OnPixelShaderBytecodeChanged(object sender, EventArgs e)
		{
			PixelShader pixelShader = (PixelShader)sender;
			if (pixelShader != null && pixelShader.ShaderMajorVersion == 2 && pixelShader.ShaderMinorVersion == 0 && this.UsesPS30OnlyRegisters())
			{
				throw new InvalidOperationException(SR.Get("Effect_20ShaderUsing30Registers"));
			}
		}

		// Token: 0x0600582B RID: 22571 RVA: 0x001A82FC File Offset: 0x001A68FC
		private bool UsesPS30OnlyRegisters()
		{
			if (this._intCount > 0U || this._intRegisters != null || this._boolCount > 0U || this._boolRegisters != null)
			{
				return true;
			}
			if (this._floatRegisters != null)
			{
				for (int i = 32; i < this._floatRegisters.Count; i++)
				{
					if (this._floatRegisters[i] != null)
					{
						return true;
					}
				}
			}
			if (this._samplerData != null)
			{
				for (int j = 4; j < this._samplerData.Count; j++)
				{
					if (this._samplerData[j] != null)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600582C RID: 22572 RVA: 0x001A839C File Offset: 0x001A699C
		protected void UpdateShaderValue(DependencyProperty dp)
		{
			if (dp != null)
			{
				base.WritePreamble();
				object value = base.GetValue(dp);
				PropertyMetadata metadata = dp.GetMetadata(this);
				if (metadata != null)
				{
					PropertyChangedCallback propertyChangedCallback = metadata.PropertyChangedCallback;
					if (propertyChangedCallback != null)
					{
						propertyChangedCallback(this, new DependencyPropertyChangedEventArgs(dp, value, value));
					}
				}
				base.WritePostscript();
			}
		}

		// Token: 0x0600582D RID: 22573 RVA: 0x001A83E4 File Offset: 0x001A69E4
		protected static PropertyChangedCallback PixelShaderConstantCallback(int floatRegisterIndex)
		{
			return delegate(DependencyObject obj, DependencyPropertyChangedEventArgs args)
			{
				ShaderEffect shaderEffect = obj as ShaderEffect;
				if (shaderEffect != null)
				{
					shaderEffect.UpdateShaderConstant(args.Property, args.NewValue, floatRegisterIndex);
				}
			};
		}

		// Token: 0x0600582E RID: 22574 RVA: 0x001A83FD File Offset: 0x001A69FD
		protected static PropertyChangedCallback PixelShaderSamplerCallback(int samplerRegisterIndex)
		{
			return ShaderEffect.PixelShaderSamplerCallback(samplerRegisterIndex, SamplingMode.Auto);
		}

		// Token: 0x0600582F RID: 22575 RVA: 0x001A8406 File Offset: 0x001A6A06
		protected static PropertyChangedCallback PixelShaderSamplerCallback(int samplerRegisterIndex, SamplingMode samplingMode)
		{
			return delegate(DependencyObject obj, DependencyPropertyChangedEventArgs args)
			{
				ShaderEffect shaderEffect = obj as ShaderEffect;
				if (shaderEffect != null && args.IsAValueChange)
				{
					shaderEffect.UpdateShaderSampler(args.Property, args.NewValue, samplerRegisterIndex, samplingMode);
				}
			};
		}

		// Token: 0x06005830 RID: 22576 RVA: 0x001A8426 File Offset: 0x001A6A26
		protected static DependencyProperty RegisterPixelShaderSamplerProperty(string dpName, Type ownerType, int samplerRegisterIndex)
		{
			return ShaderEffect.RegisterPixelShaderSamplerProperty(dpName, ownerType, samplerRegisterIndex, SamplingMode.Auto);
		}

		// Token: 0x06005831 RID: 22577 RVA: 0x001A8431 File Offset: 0x001A6A31
		protected static DependencyProperty RegisterPixelShaderSamplerProperty(string dpName, Type ownerType, int samplerRegisterIndex, SamplingMode samplingMode)
		{
			return DependencyProperty.Register(dpName, typeof(Brush), ownerType, new UIPropertyMetadata(Effect.ImplicitInput, ShaderEffect.PixelShaderSamplerCallback(samplerRegisterIndex, samplingMode)));
		}

		// Token: 0x06005832 RID: 22578 RVA: 0x001A8458 File Offset: 0x001A6A58
		private void UpdateShaderConstant(DependencyProperty dp, object newValue, int registerIndex)
		{
			base.WritePreamble();
			Type left = ShaderEffect.DetermineShaderConstantType(dp.PropertyType, this.PixelShader);
			if (left == null)
			{
				throw new InvalidOperationException(SR.Get("Effect_ShaderConstantType", new object[]
				{
					dp.PropertyType.Name
				}));
			}
			int num = 32;
			string name = "Effect_Shader20ConstantRegisterLimit";
			if (this.PixelShader != null && this.PixelShader.ShaderMajorVersion >= 3)
			{
				if (left == typeof(float))
				{
					num = 224;
					name = "Effect_Shader30FloatConstantRegisterLimit";
				}
				else if (left == typeof(int))
				{
					num = 16;
					name = "Effect_Shader30IntConstantRegisterLimit";
				}
				else if (left == typeof(bool))
				{
					num = 16;
					name = "Effect_Shader30BoolConstantRegisterLimit";
				}
			}
			if (registerIndex >= num || registerIndex < 0)
			{
				throw new ArgumentException(SR.Get(name), "dp");
			}
			if (left == typeof(float))
			{
				MilColorF value;
				ShaderEffect.ConvertValueToMilColorF(newValue, out value);
				ShaderEffect.StashInPosition<MilColorF>(ref this._floatRegisters, registerIndex, value, num, ref this._floatCount);
			}
			else if (left == typeof(int))
			{
				MilColorI value2;
				ShaderEffect.ConvertValueToMilColorI(newValue, out value2);
				ShaderEffect.StashInPosition<MilColorI>(ref this._intRegisters, registerIndex, value2, num, ref this._intCount);
			}
			else if (left == typeof(bool))
			{
				ShaderEffect.StashInPosition<bool>(ref this._boolRegisters, registerIndex, (bool)newValue, num, ref this._boolCount);
			}
			base.PropertyChanged(dp);
			base.WritePostscript();
		}

		// Token: 0x06005833 RID: 22579 RVA: 0x001A85D4 File Offset: 0x001A6BD4
		private void UpdateShaderSampler(DependencyProperty dp, object newValue, int registerIndex, SamplingMode samplingMode)
		{
			base.WritePreamble();
			if (newValue != null && !typeof(VisualBrush).IsInstanceOfType(newValue) && !typeof(BitmapCacheBrush).IsInstanceOfType(newValue) && !typeof(ImplicitInputBrush).IsInstanceOfType(newValue) && !typeof(ImageBrush).IsInstanceOfType(newValue))
			{
				throw new ArgumentException(SR.Get("Effect_ShaderSamplerType"), "dp");
			}
			int num = 4;
			string name = "Effect_Shader20SamplerRegisterLimit";
			if (this.PixelShader != null && this.PixelShader.ShaderMajorVersion >= 3)
			{
				num = 8;
				name = "Effect_Shader30SamplerRegisterLimit";
			}
			if (registerIndex >= num || registerIndex < 0)
			{
				throw new ArgumentException(SR.Get(name));
			}
			ShaderEffect.SamplerData newSampler = new ShaderEffect.SamplerData
			{
				_brush = (Brush)newValue,
				_samplingMode = samplingMode
			};
			this.StashSamplerDataInPosition(registerIndex, newSampler, num);
			base.PropertyChanged(dp);
			base.WritePostscript();
		}

		// Token: 0x06005834 RID: 22580 RVA: 0x001A86B8 File Offset: 0x001A6CB8
		private static void StashInPosition<T>(ref List<T?> list, int position, T value, int maxIndex, ref uint count) where T : struct
		{
			if (list == null)
			{
				list = new List<T?>(maxIndex);
			}
			if (list.Count <= position)
			{
				int num = position - list.Count + 1;
				for (int i = 0; i < num; i++)
				{
					list.Add(null);
				}
			}
			if (list[position] == null)
			{
				count += 1U;
			}
			list[position] = new T?(value);
		}

		// Token: 0x06005835 RID: 22581 RVA: 0x001A872C File Offset: 0x001A6D2C
		private void StashSamplerDataInPosition(int position, ShaderEffect.SamplerData newSampler, int maxIndex)
		{
			if (this._samplerData == null)
			{
				this._samplerData = new List<ShaderEffect.SamplerData?>(maxIndex);
			}
			if (this._samplerData.Count <= position)
			{
				int num = position - this._samplerData.Count + 1;
				for (int i = 0; i < num; i++)
				{
					this._samplerData.Add(null);
				}
			}
			if (this._samplerData[position] == null)
			{
				this._samplerCount += 1U;
			}
			if (base.Dispatcher != null)
			{
				ShaderEffect.SamplerData? samplerData = this._samplerData[position];
				Brush resource = null;
				if (samplerData != null)
				{
					resource = samplerData.Value._brush;
				}
				Brush brush = newSampler._brush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = ((DUCE.IResource)this).GetChannelCount();
					for (int j = 0; j < channelCount; j++)
					{
						DUCE.Channel channel = ((DUCE.IResource)this).GetChannel(j);
						base.ReleaseResource(resource, channel);
						base.AddRefResource(brush, channel);
					}
				}
			}
			this._samplerData[position] = new ShaderEffect.SamplerData?(newSampler);
		}

		// Token: 0x06005836 RID: 22582 RVA: 0x001A8860 File Offset: 0x001A6E60
		private unsafe void ManualUpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			checked
			{
				if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
				{
					if (this.PixelShader == null)
					{
						throw new InvalidOperationException(SR.Get("Effect_ShaderPixelShaderSet"));
					}
					DUCE.MILCMD_SHADEREFFECT milcmd_SHADEREFFECT;
					milcmd_SHADEREFFECT.Type = MILCMD.MilCmdShaderEffect;
					milcmd_SHADEREFFECT.Handle = this._duceResource.GetHandle(channel);
					milcmd_SHADEREFFECT.TopPadding = this._topPadding;
					milcmd_SHADEREFFECT.BottomPadding = this._bottomPadding;
					milcmd_SHADEREFFECT.LeftPadding = this._leftPadding;
					milcmd_SHADEREFFECT.RightPadding = this._rightPadding;
					milcmd_SHADEREFFECT.DdxUvDdyUvRegisterIndex = this.DdxUvDdyUvRegisterIndex;
					milcmd_SHADEREFFECT.hPixelShader = ((DUCE.IResource)this.PixelShader).GetHandle(channel);
					milcmd_SHADEREFFECT.ShaderConstantFloatRegistersSize = 2U * this._floatCount;
					milcmd_SHADEREFFECT.DependencyPropertyFloatValuesSize = 16U * this._floatCount;
					milcmd_SHADEREFFECT.ShaderConstantIntRegistersSize = 2U * this._intCount;
					milcmd_SHADEREFFECT.DependencyPropertyIntValuesSize = 16U * this._intCount;
					milcmd_SHADEREFFECT.ShaderConstantBoolRegistersSize = 2U * this._boolCount;
					milcmd_SHADEREFFECT.DependencyPropertyBoolValuesSize = 4U * this._boolCount;
					milcmd_SHADEREFFECT.ShaderSamplerRegistrationInfoSize = 8U * this._samplerCount;
					milcmd_SHADEREFFECT.DependencyPropertySamplerValuesSize = (uint)(unchecked((long)sizeof(DUCE.ResourceHandle)) * (long)(unchecked((ulong)this._samplerCount)));
					channel.BeginCommand(unchecked((byte*)(&milcmd_SHADEREFFECT)), sizeof(DUCE.MILCMD_SHADEREFFECT), (int)(milcmd_SHADEREFFECT.ShaderConstantFloatRegistersSize + milcmd_SHADEREFFECT.DependencyPropertyFloatValuesSize + milcmd_SHADEREFFECT.ShaderConstantIntRegistersSize + milcmd_SHADEREFFECT.DependencyPropertyIntValuesSize + milcmd_SHADEREFFECT.ShaderConstantBoolRegistersSize + milcmd_SHADEREFFECT.DependencyPropertyBoolValuesSize + milcmd_SHADEREFFECT.ShaderSamplerRegistrationInfoSize + milcmd_SHADEREFFECT.DependencyPropertySamplerValuesSize));
					this.AppendRegisters<MilColorF>(channel, this._floatRegisters);
					if (this._floatRegisters != null)
					{
						for (int i = 0; i < this._floatRegisters.Count; i++)
						{
							MilColorF? milColorF = this._floatRegisters[i];
							if (milColorF != null)
							{
								MilColorF value = milColorF.Value;
								channel.AppendCommandData(unchecked((byte*)(&value)), sizeof(MilColorF));
							}
						}
					}
					this.AppendRegisters<MilColorI>(channel, this._intRegisters);
					if (this._intRegisters != null)
					{
						for (int j = 0; j < this._intRegisters.Count; j++)
						{
							MilColorI? milColorI = this._intRegisters[j];
							if (milColorI != null)
							{
								MilColorI value2 = milColorI.Value;
								channel.AppendCommandData(unchecked((byte*)(&value2)), sizeof(MilColorI));
							}
						}
					}
					this.AppendRegisters<bool>(channel, this._boolRegisters);
					if (this._boolRegisters != null)
					{
						for (int k = 0; k < this._boolRegisters.Count; k++)
						{
							bool? flag = this._boolRegisters[k];
							if (flag != null)
							{
								int num = flag.Value ? 1 : 0;
								channel.AppendCommandData(unchecked((byte*)(&num)), 4);
							}
						}
					}
					if (this._samplerCount > 0U)
					{
						int count = this._samplerData.Count;
						for (int l = 0; l < count; l++)
						{
							ShaderEffect.SamplerData? samplerData = this._samplerData[l];
							unchecked
							{
								if (samplerData != null)
								{
									ref ShaderEffect.SamplerData value3 = samplerData.Value;
									channel.AppendCommandData((byte*)(&l), 4);
									int samplingMode = (int)value3._samplingMode;
									channel.AppendCommandData((byte*)(&samplingMode), 4);
								}
							}
						}
					}
					if (this._samplerCount > 0U)
					{
						for (int m = 0; m < this._samplerData.Count; m++)
						{
							ShaderEffect.SamplerData? samplerData2 = this._samplerData[m];
							if (samplerData2 != null)
							{
								ShaderEffect.SamplerData value4 = samplerData2.Value;
								DUCE.ResourceHandle resourceHandle = (value4._brush != null) ? ((DUCE.IResource)value4._brush).GetHandle(channel) : DUCE.ResourceHandle.Null;
								channel.AppendCommandData(unchecked((byte*)(&resourceHandle)), sizeof(DUCE.ResourceHandle));
							}
						}
					}
					channel.EndCommand();
				}
			}
		}

		// Token: 0x06005837 RID: 22583 RVA: 0x001A8BC4 File Offset: 0x001A71C4
		private unsafe void AppendRegisters<T>(DUCE.Channel channel, List<T?> list) where T : struct
		{
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i] != null)
					{
						short num = (short)i;
						channel.AppendCommandData((byte*)(&num), 2);
					}
				}
			}
		}

		// Token: 0x06005838 RID: 22584 RVA: 0x001A8C04 File Offset: 0x001A7204
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SHADEREFFECT))
			{
				if (this._samplerCount > 0U)
				{
					int count = this._samplerData.Count;
					for (int i = 0; i < count; i++)
					{
						ShaderEffect.SamplerData? samplerData = this._samplerData[i];
						if (samplerData != null)
						{
							DUCE.IResource brush = samplerData.Value._brush;
							if (brush != null)
							{
								brush.AddRefOnChannel(channel);
							}
						}
					}
				}
				PixelShader pixelShader = this.PixelShader;
				if (pixelShader != null)
				{
					((DUCE.IResource)pixelShader).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06005839 RID: 22585 RVA: 0x001A8CA4 File Offset: 0x001A72A4
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				if (this._samplerCount > 0U)
				{
					int count = this._samplerData.Count;
					for (int i = 0; i < count; i++)
					{
						ShaderEffect.SamplerData? samplerData = this._samplerData[i];
						if (samplerData != null)
						{
							DUCE.IResource brush = samplerData.Value._brush;
							if (brush != null)
							{
								brush.ReleaseOnChannel(channel);
							}
						}
					}
				}
				PixelShader pixelShader = this.PixelShader;
				if (pixelShader != null)
				{
					((DUCE.IResource)pixelShader).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x0600583A RID: 22586 RVA: 0x001A8D28 File Offset: 0x001A7328
		internal static Type DetermineShaderConstantType(Type type, PixelShader pixelShader)
		{
			Type result = null;
			if (type == typeof(double) || type == typeof(float) || type == typeof(Color) || type == typeof(Point) || type == typeof(Size) || type == typeof(Vector) || type == typeof(Point3D) || type == typeof(Vector3D) || type == typeof(Point4D))
			{
				result = typeof(float);
			}
			else if (pixelShader != null && pixelShader.ShaderMajorVersion >= 3)
			{
				if (type == typeof(int) || type == typeof(uint) || type == typeof(byte) || type == typeof(sbyte) || type == typeof(long) || type == typeof(ulong) || type == typeof(short) || type == typeof(ushort) || type == typeof(char))
				{
					result = typeof(int);
				}
				else if (type == typeof(bool))
				{
					result = typeof(bool);
				}
			}
			return result;
		}

		// Token: 0x0600583B RID: 22587 RVA: 0x001A8ED0 File Offset: 0x001A74D0
		internal static void ConvertValueToMilColorF(object value, out MilColorF newVal)
		{
			Type type = value.GetType();
			if (type == typeof(double) || type == typeof(float))
			{
				float a = (type == typeof(double)) ? ((float)((double)value)) : ((float)value);
				newVal.r = (newVal.g = (newVal.b = (newVal.a = a)));
				return;
			}
			if (type == typeof(Color))
			{
				Color color = (Color)value;
				newVal.r = (float)color.R / 255f;
				newVal.g = (float)color.G / 255f;
				newVal.b = (float)color.B / 255f;
				newVal.a = (float)color.A / 255f;
				return;
			}
			if (type == typeof(Point))
			{
				Point point = (Point)value;
				newVal.r = (float)point.X;
				newVal.g = (float)point.Y;
				newVal.b = 1f;
				newVal.a = 1f;
				return;
			}
			if (type == typeof(Size))
			{
				Size size = (Size)value;
				newVal.r = (float)size.Width;
				newVal.g = (float)size.Height;
				newVal.b = 1f;
				newVal.a = 1f;
				return;
			}
			if (type == typeof(Vector))
			{
				Vector vector = (Vector)value;
				newVal.r = (float)vector.X;
				newVal.g = (float)vector.Y;
				newVal.b = 1f;
				newVal.a = 1f;
				return;
			}
			if (type == typeof(Point3D))
			{
				Point3D point3D = (Point3D)value;
				newVal.r = (float)point3D.X;
				newVal.g = (float)point3D.Y;
				newVal.b = (float)point3D.Z;
				newVal.a = 1f;
				return;
			}
			if (type == typeof(Vector3D))
			{
				Vector3D vector3D = (Vector3D)value;
				newVal.r = (float)vector3D.X;
				newVal.g = (float)vector3D.Y;
				newVal.b = (float)vector3D.Z;
				newVal.a = 1f;
				return;
			}
			if (type == typeof(Point4D))
			{
				Point4D point4D = (Point4D)value;
				newVal.r = (float)point4D.X;
				newVal.g = (float)point4D.Y;
				newVal.b = (float)point4D.Z;
				newVal.a = (float)point4D.W;
				return;
			}
			newVal.r = (newVal.b = (newVal.g = (newVal.a = 1f)));
		}

		// Token: 0x0600583C RID: 22588 RVA: 0x001A91B8 File Offset: 0x001A77B8
		internal static void ConvertValueToMilColorI(object value, out MilColorI newVal)
		{
			Type type = value.GetType();
			int a;
			if (type == typeof(long))
			{
				a = (int)((long)value);
			}
			else if (type == typeof(ulong))
			{
				a = (int)((ulong)value);
			}
			else if (type == typeof(uint))
			{
				a = (int)((uint)value);
			}
			else if (type == typeof(short))
			{
				a = (int)((short)value);
			}
			else if (type == typeof(ushort))
			{
				a = (int)((ushort)value);
			}
			else if (type == typeof(byte))
			{
				a = (int)((byte)value);
			}
			else if (type == typeof(sbyte))
			{
				a = (int)((sbyte)value);
			}
			else if (type == typeof(char))
			{
				a = (int)((char)value);
			}
			else
			{
				a = (int)value;
			}
			newVal.r = (newVal.g = (newVal.b = (newVal.a = a)));
		}

		// Token: 0x0600583D RID: 22589 RVA: 0x001A92DC File Offset: 0x001A78DC
		protected override void CloneCore(Freezable sourceFreezable)
		{
			ShaderEffect effect = (ShaderEffect)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(effect);
		}

		// Token: 0x0600583E RID: 22590 RVA: 0x001A9300 File Offset: 0x001A7900
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			ShaderEffect effect = (ShaderEffect)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(effect);
		}

		// Token: 0x0600583F RID: 22591 RVA: 0x001A9324 File Offset: 0x001A7924
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			ShaderEffect effect = (ShaderEffect)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(effect);
		}

		// Token: 0x06005840 RID: 22592 RVA: 0x001A9348 File Offset: 0x001A7948
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			ShaderEffect effect = (ShaderEffect)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(effect);
		}

		// Token: 0x06005841 RID: 22593 RVA: 0x001A936C File Offset: 0x001A796C
		private void CopyCommon(ShaderEffect effect)
		{
			this._topPadding = effect._topPadding;
			this._bottomPadding = effect._bottomPadding;
			this._leftPadding = effect._leftPadding;
			this._rightPadding = effect._rightPadding;
			if (this._floatRegisters != null)
			{
				this._floatRegisters = new List<MilColorF?>(effect._floatRegisters);
			}
			if (this._samplerData != null)
			{
				this._samplerData = new List<ShaderEffect.SamplerData?>(effect._samplerData);
			}
			this._floatCount = effect._floatCount;
			this._samplerCount = effect._samplerCount;
			this._ddxUvDdyUvRegisterIndex = effect._ddxUvDdyUvRegisterIndex;
		}

		// Token: 0x06005842 RID: 22594 RVA: 0x001A93FF File Offset: 0x001A79FF
		public new ShaderEffect Clone()
		{
			return (ShaderEffect)base.Clone();
		}

		// Token: 0x06005843 RID: 22595 RVA: 0x001A940C File Offset: 0x001A7A0C
		public new ShaderEffect CloneCurrentValue()
		{
			return (ShaderEffect)base.CloneCurrentValue();
		}

		// Token: 0x06005844 RID: 22596 RVA: 0x001A941C File Offset: 0x001A7A1C
		private static void PixelShaderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ShaderEffect shaderEffect = (ShaderEffect)d;
			shaderEffect.PixelShaderPropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			PixelShader resource = (PixelShader)e.OldValue;
			PixelShader resource2 = (PixelShader)e.NewValue;
			if (shaderEffect.Dispatcher != null)
			{
				DUCE.IResource resource3 = shaderEffect;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						shaderEffect.ReleaseResource(resource, channel);
						shaderEffect.AddRefResource(resource2, channel);
					}
				}
			}
			shaderEffect.PropertyChanged(ShaderEffect.PixelShaderProperty);
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06005845 RID: 22597 RVA: 0x001A94DC File Offset: 0x001A7ADC
		// (set) Token: 0x06005846 RID: 22598 RVA: 0x001A94EE File Offset: 0x001A7AEE
		protected PixelShader PixelShader
		{
			get
			{
				return (PixelShader)base.GetValue(ShaderEffect.PixelShaderProperty);
			}
			set
			{
				base.SetValueInternal(ShaderEffect.PixelShaderProperty, value);
			}
		}

		// Token: 0x06005847 RID: 22599 RVA: 0x001A94FC File Offset: 0x001A7AFC
		protected override Freezable CreateInstanceCore()
		{
			return (Freezable)Activator.CreateInstance(base.GetType());
		}

		// Token: 0x06005848 RID: 22600 RVA: 0x001A950E File Offset: 0x001A7B0E
		internal override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			this.ManualUpdateResource(channel, skipOnChannelCheck);
			base.UpdateResource(channel, skipOnChannelCheck);
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x001A9520 File Offset: 0x001A7B20
		private DUCE.ResourceHandle GeneratedAddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SHADEREFFECT))
			{
				PixelShader pixelShader = this.PixelShader;
				if (pixelShader != null)
				{
					((DUCE.IResource)pixelShader).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600584A RID: 22602 RVA: 0x001A956C File Offset: 0x001A7B6C
		private void GeneratedReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				PixelShader pixelShader = this.PixelShader;
				if (pixelShader != null)
				{
					((DUCE.IResource)pixelShader).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x0600584B RID: 22603 RVA: 0x001A959F File Offset: 0x001A7B9F
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x001A95AD File Offset: 0x001A7BAD
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600584D RID: 22605 RVA: 0x001A95BA File Offset: 0x001A7BBA
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x0600584E RID: 22606 RVA: 0x001A95C8 File Offset: 0x001A7BC8
		static ShaderEffect()
		{
			Type typeFromHandle = typeof(ShaderEffect);
			ShaderEffect.PixelShaderProperty = Animatable.RegisterProperty("PixelShader", typeof(PixelShader), typeFromHandle, null, new PropertyChangedCallback(ShaderEffect.PixelShaderPropertyChanged), null, false, null);
		}

		// Token: 0x040030D3 RID: 12499
		private const SamplingMode _defaultSamplingMode = SamplingMode.Auto;

		// Token: 0x040030D4 RID: 12500
		private double _topPadding;

		// Token: 0x040030D5 RID: 12501
		private double _bottomPadding;

		// Token: 0x040030D6 RID: 12502
		private double _leftPadding;

		// Token: 0x040030D7 RID: 12503
		private double _rightPadding;

		// Token: 0x040030D8 RID: 12504
		private List<MilColorF?> _floatRegisters;

		// Token: 0x040030D9 RID: 12505
		private List<MilColorI?> _intRegisters;

		// Token: 0x040030DA RID: 12506
		private List<bool?> _boolRegisters;

		// Token: 0x040030DB RID: 12507
		private List<ShaderEffect.SamplerData?> _samplerData;

		// Token: 0x040030DC RID: 12508
		private uint _floatCount;

		// Token: 0x040030DD RID: 12509
		private uint _intCount;

		// Token: 0x040030DE RID: 12510
		private uint _boolCount;

		// Token: 0x040030DF RID: 12511
		private uint _samplerCount;

		// Token: 0x040030E0 RID: 12512
		private int _ddxUvDdyUvRegisterIndex = -1;

		// Token: 0x040030E1 RID: 12513
		private const int PS_2_0_FLOAT_REGISTER_LIMIT = 32;

		// Token: 0x040030E2 RID: 12514
		private const int PS_3_0_FLOAT_REGISTER_LIMIT = 224;

		// Token: 0x040030E3 RID: 12515
		private const int PS_3_0_INT_REGISTER_LIMIT = 16;

		// Token: 0x040030E4 RID: 12516
		private const int PS_3_0_BOOL_REGISTER_LIMIT = 16;

		// Token: 0x040030E5 RID: 12517
		private const int PS_2_0_SAMPLER_LIMIT = 4;

		// Token: 0x040030E6 RID: 12518
		private const int PS_3_0_SAMPLER_LIMIT = 8;

		// Token: 0x040030E7 RID: 12519
		protected static readonly DependencyProperty PixelShaderProperty;

		// Token: 0x040030E8 RID: 12520
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x020008B7 RID: 2231
		private struct SamplerData
		{
			// Token: 0x040030E9 RID: 12521
			public Brush _brush;

			// Token: 0x040030EA RID: 12522
			public SamplingMode _samplingMode;
		}
	}
}
