using System;
using System.IO;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Navigation;
using MS.Internal;
using MS.Internal.IO.Packaging;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008B3 RID: 2227
	public sealed class PixelShader : Animatable, DUCE.IResource
	{
		// Token: 0x060057FB RID: 22523 RVA: 0x001A7A1E File Offset: 0x001A601E
		public void SetStreamSource(Stream source)
		{
			base.WritePreamble();
			this.LoadPixelShaderFromStreamIntoMemory(source);
			base.WritePostscript();
		}

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x060057FC RID: 22524 RVA: 0x001A7A33 File Offset: 0x001A6033
		// (set) Token: 0x060057FD RID: 22525 RVA: 0x001A7A3B File Offset: 0x001A603B
		internal short ShaderMajorVersion { get; private set; }

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x060057FE RID: 22526 RVA: 0x001A7A44 File Offset: 0x001A6044
		// (set) Token: 0x060057FF RID: 22527 RVA: 0x001A7A4C File Offset: 0x001A604C
		internal short ShaderMinorVersion { get; private set; }

		// Token: 0x140001D3 RID: 467
		// (add) Token: 0x06005800 RID: 22528 RVA: 0x001A7A55 File Offset: 0x001A6055
		// (remove) Token: 0x06005801 RID: 22529 RVA: 0x001A7A62 File Offset: 0x001A6062
		public static event EventHandler InvalidPixelShaderEncountered
		{
			add
			{
				MediaContext.CurrentMediaContext.InvalidPixelShaderEncountered += value;
			}
			remove
			{
				MediaContext.CurrentMediaContext.InvalidPixelShaderEncountered -= value;
			}
		}

		// Token: 0x06005802 RID: 22530 RVA: 0x001A7A70 File Offset: 0x001A6070
		private void UriSourcePropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			Uri uri = (Uri)e.NewValue;
			Stream stream = null;
			try
			{
				if (uri != null)
				{
					if (!uri.IsAbsoluteUri)
					{
						uri = BaseUriHelper.GetResolvedUri(BaseUriHelper.BaseUri, uri);
					}
					if (!uri.IsFile && !PackUriHelper.IsPackUri(uri))
					{
						throw new ArgumentException(SR.Get("Effect_SourceUriMustBeFileOrPack"));
					}
					stream = WpfWebRequestHelper.CreateRequestAndGetResponseStream(uri);
				}
				this.LoadPixelShaderFromStreamIntoMemory(stream);
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
				}
			}
		}

		// Token: 0x06005803 RID: 22531 RVA: 0x001A7AF4 File Offset: 0x001A60F4
		private void LoadPixelShaderFromStreamIntoMemory(Stream source)
		{
			this._shaderBytecode = new SecurityCriticalData<byte[]>(null);
			if (source != null)
			{
				if (!source.CanSeek)
				{
					throw new InvalidOperationException(SR.Get("Effect_ShaderSeekableStream"));
				}
				int num = (int)source.Length;
				if (num % 4 != 0)
				{
					throw new InvalidOperationException(SR.Get("Effect_ShaderBytecodeSize"));
				}
				BinaryReader binaryReader = new BinaryReader(source);
				this._shaderBytecode = new SecurityCriticalData<byte[]>(new byte[num]);
				binaryReader.Read(this._shaderBytecode.Value, 0, num);
				if (this._shaderBytecode.Value != null && this._shaderBytecode.Value.Length > 3)
				{
					this.ShaderMajorVersion = (short)this._shaderBytecode.Value[1];
					this.ShaderMinorVersion = (short)this._shaderBytecode.Value[0];
				}
				else
				{
					this.ShaderMajorVersion = (this.ShaderMinorVersion = 0);
				}
			}
			base.RegisterForAsyncUpdateResource();
			if (this._shaderBytecodeChanged != null)
			{
				this._shaderBytecodeChanged(this, null);
			}
		}

		// Token: 0x06005804 RID: 22532 RVA: 0x001A7BE4 File Offset: 0x001A61E4
		private unsafe void ManualUpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			checked
			{
				if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
				{
					DUCE.MILCMD_PIXELSHADER milcmd_PIXELSHADER;
					milcmd_PIXELSHADER.Type = MILCMD.MilCmdPixelShader;
					milcmd_PIXELSHADER.Handle = this._duceResource.GetHandle(channel);
					milcmd_PIXELSHADER.PixelShaderBytecodeSize = ((this._shaderBytecode.Value == null) ? 0U : ((uint)this._shaderBytecode.Value.Length));
					milcmd_PIXELSHADER.ShaderRenderMode = this.ShaderRenderMode;
					milcmd_PIXELSHADER.CompileSoftwareShader = CompositionResourceManager.BooleanToUInt32(this.ShaderMajorVersion != 3 || this.ShaderMinorVersion != 0);
					channel.BeginCommand(unchecked((byte*)(&milcmd_PIXELSHADER)), sizeof(DUCE.MILCMD_PIXELSHADER), (int)milcmd_PIXELSHADER.PixelShaderBytecodeSize);
					if (milcmd_PIXELSHADER.PixelShaderBytecodeSize > 0U)
					{
						byte[] array;
						byte* pbCommandData;
						if ((array = this._shaderBytecode.Value) == null || array.Length == 0)
						{
							pbCommandData = null;
						}
						else
						{
							pbCommandData = &array[0];
						}
						channel.AppendCommandData(pbCommandData, (int)milcmd_PIXELSHADER.PixelShaderBytecodeSize);
						array = null;
					}
					channel.EndCommand();
				}
			}
		}

		// Token: 0x06005805 RID: 22533 RVA: 0x001A7CCC File Offset: 0x001A62CC
		protected override void CloneCore(Freezable sourceFreezable)
		{
			PixelShader shader = (PixelShader)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(shader);
		}

		// Token: 0x06005806 RID: 22534 RVA: 0x001A7CF0 File Offset: 0x001A62F0
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			PixelShader shader = (PixelShader)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(shader);
		}

		// Token: 0x06005807 RID: 22535 RVA: 0x001A7D14 File Offset: 0x001A6314
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			PixelShader shader = (PixelShader)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(shader);
		}

		// Token: 0x06005808 RID: 22536 RVA: 0x001A7D38 File Offset: 0x001A6338
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			PixelShader shader = (PixelShader)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(shader);
		}

		// Token: 0x06005809 RID: 22537 RVA: 0x001A7D5C File Offset: 0x001A635C
		private void CopyCommon(PixelShader shader)
		{
			byte[] value = shader._shaderBytecode.Value;
			byte[] array = null;
			if (value != null)
			{
				array = new byte[value.Length];
				value.CopyTo(array, 0);
			}
			this._shaderBytecode = new SecurityCriticalData<byte[]>(array);
		}

		// Token: 0x140001D4 RID: 468
		// (add) Token: 0x0600580A RID: 22538 RVA: 0x001A7D98 File Offset: 0x001A6398
		// (remove) Token: 0x0600580B RID: 22539 RVA: 0x001A7DD0 File Offset: 0x001A63D0
		internal event EventHandler _shaderBytecodeChanged;

		// Token: 0x0600580C RID: 22540 RVA: 0x001A7E05 File Offset: 0x001A6405
		public new PixelShader Clone()
		{
			return (PixelShader)base.Clone();
		}

		// Token: 0x0600580D RID: 22541 RVA: 0x001A7E12 File Offset: 0x001A6412
		public new PixelShader CloneCurrentValue()
		{
			return (PixelShader)base.CloneCurrentValue();
		}

		// Token: 0x0600580E RID: 22542 RVA: 0x001A7E1F File Offset: 0x001A641F
		private static void UriSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			PixelShader pixelShader = (PixelShader)d;
			pixelShader.UriSourcePropertyChangedHook(e);
			pixelShader.PropertyChanged(PixelShader.UriSourceProperty);
		}

		// Token: 0x0600580F RID: 22543 RVA: 0x001A7E38 File Offset: 0x001A6438
		private static void ShaderRenderModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PixelShader)d).PropertyChanged(PixelShader.ShaderRenderModeProperty);
		}

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06005810 RID: 22544 RVA: 0x001A7E4A File Offset: 0x001A644A
		// (set) Token: 0x06005811 RID: 22545 RVA: 0x001A7E5C File Offset: 0x001A645C
		public Uri UriSource
		{
			get
			{
				return (Uri)base.GetValue(PixelShader.UriSourceProperty);
			}
			set
			{
				base.SetValueInternal(PixelShader.UriSourceProperty, value);
			}
		}

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06005812 RID: 22546 RVA: 0x001A7E6A File Offset: 0x001A646A
		// (set) Token: 0x06005813 RID: 22547 RVA: 0x001A7E7C File Offset: 0x001A647C
		public ShaderRenderMode ShaderRenderMode
		{
			get
			{
				return (ShaderRenderMode)base.GetValue(PixelShader.ShaderRenderModeProperty);
			}
			set
			{
				base.SetValueInternal(PixelShader.ShaderRenderModeProperty, value);
			}
		}

		// Token: 0x06005814 RID: 22548 RVA: 0x001A7E8F File Offset: 0x001A648F
		protected override Freezable CreateInstanceCore()
		{
			return new PixelShader();
		}

		// Token: 0x06005815 RID: 22549 RVA: 0x001A7E96 File Offset: 0x001A6496
		internal override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			this.ManualUpdateResource(channel, skipOnChannelCheck);
			base.UpdateResource(channel, skipOnChannelCheck);
		}

		// Token: 0x06005816 RID: 22550 RVA: 0x001A7EA8 File Offset: 0x001A64A8
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_PIXELSHADER))
				{
					this.AddRefOnChannelAnimations(channel);
					this.UpdateResource(channel, true);
				}
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06005817 RID: 22551 RVA: 0x001A7F0C File Offset: 0x001A650C
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.ReleaseOnChannel(channel))
				{
					this.ReleaseOnChannelAnimations(channel);
				}
			}
		}

		// Token: 0x06005818 RID: 22552 RVA: 0x001A7F54 File Offset: 0x001A6554
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06005819 RID: 22553 RVA: 0x001A7F98 File Offset: 0x001A6598
		int DUCE.IResource.GetChannelCount()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600581A RID: 22554 RVA: 0x001A7FA5 File Offset: 0x001A65A5
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x0600581B RID: 22555 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600581C RID: 22556 RVA: 0x001A7FB4 File Offset: 0x001A65B4
		static PixelShader()
		{
			Type typeFromHandle = typeof(PixelShader);
			PixelShader.UriSourceProperty = Animatable.RegisterProperty("UriSource", typeof(Uri), typeFromHandle, null, new PropertyChangedCallback(PixelShader.UriSourcePropertyChanged), null, false, null);
			PixelShader.ShaderRenderModeProperty = Animatable.RegisterProperty("ShaderRenderMode", typeof(ShaderRenderMode), typeFromHandle, ShaderRenderMode.Auto, new PropertyChangedCallback(PixelShader.ShaderRenderModePropertyChanged), new ValidateValueCallback(ValidateEnums.IsShaderRenderModeValid), false, null);
		}

		// Token: 0x040030C3 RID: 12483
		private SecurityCriticalData<byte[]> _shaderBytecode;

		// Token: 0x040030C5 RID: 12485
		public static readonly DependencyProperty UriSourceProperty;

		// Token: 0x040030C6 RID: 12486
		public static readonly DependencyProperty ShaderRenderModeProperty;

		// Token: 0x040030C7 RID: 12487
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040030C8 RID: 12488
		internal static Uri s_UriSource;

		// Token: 0x040030C9 RID: 12489
		internal const ShaderRenderMode c_ShaderRenderMode = ShaderRenderMode.Auto;
	}
}
