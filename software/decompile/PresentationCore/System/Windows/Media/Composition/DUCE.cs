using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using MS.Internal;
using MS.Internal.Interop;
using MS.Utility;
using MS.Win32;

namespace System.Windows.Media.Composition
{
	// Token: 0x0200040D RID: 1037
	internal class DUCE
	{
		// Token: 0x06002BBA RID: 11194 RVA: 0x0011C478 File Offset: 0x0011AA78
		internal unsafe static void CopyBytes(byte* pbTo, byte* pbFrom, int cbData)
		{
			for (int i = 0; i < cbData / 4; i++)
			{
				*(int*)(pbTo + (IntPtr)i * 4) = *(int*)(pbFrom + (IntPtr)i * 4);
			}
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x0011C4A8 File Offset: 0x0011AAA8
		internal unsafe static void NotifyPolicyChangeForNonInteractiveMode(bool forceRender, DUCE.Channel channel)
		{
			DUCE.MILCMD_PARTITION_NOTIFYPOLICYCHANGEFORNONINTERACTIVEMODE milcmd_PARTITION_NOTIFYPOLICYCHANGEFORNONINTERACTIVEMODE = new DUCE.MILCMD_PARTITION_NOTIFYPOLICYCHANGEFORNONINTERACTIVEMODE
			{
				Type = MILCMD.MilCmdPartitionNotifyPolicyChangeForNonInteractiveMode,
				ShouldRenderEvenWhenNoDisplayDevicesAreAvailable = (forceRender ? 1U : 0U)
			};
			channel.SendCommand((byte*)(&milcmd_PARTITION_NOTIFYPOLICYCHANGEFORNONINTERACTIVEMODE), sizeof(DUCE.MILCMD_PARTITION_NOTIFYPOLICYCHANGEFORNONINTERACTIVEMODE), false);
		}

		// Token: 0x04001DF9 RID: 7673
		internal const uint waitInfinite = 4294967295U;

		// Token: 0x0200040E RID: 1038
		internal interface IResource
		{
			// Token: 0x06002BBD RID: 11197
			DUCE.ResourceHandle AddRefOnChannel(DUCE.Channel channel);

			// Token: 0x06002BBE RID: 11198
			int GetChannelCount();

			// Token: 0x06002BBF RID: 11199
			DUCE.Channel GetChannel(int index);

			// Token: 0x06002BC0 RID: 11200
			void ReleaseOnChannel(DUCE.Channel channel);

			// Token: 0x06002BC1 RID: 11201
			DUCE.ResourceHandle GetHandle(DUCE.Channel channel);

			// Token: 0x06002BC2 RID: 11202
			DUCE.ResourceHandle Get3DHandle(DUCE.Channel channel);

			// Token: 0x06002BC3 RID: 11203
			void RemoveChildFromParent(DUCE.IResource parent, DUCE.Channel channel);
		}

		// Token: 0x0200040F RID: 1039
		internal sealed class Channel
		{
			// Token: 0x06002BC4 RID: 11204 RVA: 0x0011C4E8 File Offset: 0x0011AAE8
			public Channel(DUCE.Channel referenceChannel, bool isOutOfBandChannel, IntPtr pConnection, bool isSynchronous)
			{
				IntPtr hChannel = IntPtr.Zero;
				this._referenceChannel = referenceChannel;
				this._pConnection = pConnection;
				this._isOutOfBandChannel = isOutOfBandChannel;
				this._isSynchronous = isSynchronous;
				if (referenceChannel != null)
				{
					hChannel = referenceChannel._hChannel;
				}
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilConnection_CreateChannel(this._pConnection, hChannel, out this._hChannel));
			}

			// Token: 0x06002BC5 RID: 11205 RVA: 0x0011C53F File Offset: 0x0011AB3F
			internal void Commit()
			{
				if (this._hChannel == IntPtr.Zero)
				{
					return;
				}
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilConnection_CommitChannel(this._hChannel));
			}

			// Token: 0x06002BC6 RID: 11206 RVA: 0x0011C564 File Offset: 0x0011AB64
			internal void CloseBatch()
			{
				if (this._hChannel == IntPtr.Zero)
				{
					return;
				}
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilConnection_CloseBatch(this._hChannel));
			}

			// Token: 0x06002BC7 RID: 11207 RVA: 0x0011C589 File Offset: 0x0011AB89
			internal void SyncFlush()
			{
				if (this._hChannel == IntPtr.Zero)
				{
					return;
				}
				HRESULT.Check(MilCoreApi.MilComposition_SyncFlush(this._hChannel));
			}

			// Token: 0x06002BC8 RID: 11208 RVA: 0x0011C5B0 File Offset: 0x0011ABB0
			internal void Close()
			{
				if (this._hChannel != IntPtr.Zero)
				{
					HRESULT.Check(DUCE.UnsafeNativeMethods.MilConnection_CloseBatch(this._hChannel));
					HRESULT.Check(DUCE.UnsafeNativeMethods.MilConnection_CommitChannel(this._hChannel));
				}
				this._referenceChannel = null;
				if (this._hChannel != IntPtr.Zero)
				{
					HRESULT.Check(DUCE.UnsafeNativeMethods.MilConnection_DestroyChannel(this._hChannel));
					this._hChannel = IntPtr.Zero;
				}
			}

			// Token: 0x06002BC9 RID: 11209 RVA: 0x0011C623 File Offset: 0x0011AC23
			internal void Present()
			{
				HRESULT.Check(DUCE.UnsafeNativeMethods.WgxConnection_SameThreadPresent(this._pConnection));
			}

			// Token: 0x06002BCA RID: 11210 RVA: 0x0011C638 File Offset: 0x0011AC38
			internal bool CreateOrAddRefOnChannel(object instance, ref DUCE.ResourceHandle handle, DUCE.ResourceType resourceType)
			{
				bool isNull = handle.IsNull;
				Invariant.Assert(this._hChannel != IntPtr.Zero);
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilResource_CreateOrAddRefOnChannel(this._hChannel, resourceType, ref handle));
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.PERF_LOW))
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.CreateOrAddResourceOnChannel, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.PERF_LOW, new object[]
					{
						PerfService.GetPerfElementID(instance),
						this._hChannel,
						(uint)handle,
						(uint)resourceType
					});
				}
				return isNull;
			}

			// Token: 0x06002BCB RID: 11211 RVA: 0x0011C6D8 File Offset: 0x0011ACD8
			internal DUCE.ResourceHandle DuplicateHandle(DUCE.ResourceHandle original, DUCE.Channel targetChannel)
			{
				DUCE.ResourceHandle @null = DUCE.ResourceHandle.Null;
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilResource_DuplicateHandle(this._hChannel, original, targetChannel._hChannel, ref @null));
				return @null;
			}

			// Token: 0x06002BCC RID: 11212 RVA: 0x0011C708 File Offset: 0x0011AD08
			internal bool ReleaseOnChannel(DUCE.ResourceHandle handle)
			{
				Invariant.Assert(this._hChannel != IntPtr.Zero);
				int num;
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilResource_ReleaseOnChannel(this._hChannel, handle, out num));
				if (num != 0 && EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.PERF_LOW))
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.ReleaseOnChannel, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.PERF_LOW, new object[]
					{
						this._hChannel,
						(uint)handle
					});
				}
				return num != 0;
			}

			// Token: 0x06002BCD RID: 11213 RVA: 0x0011C78C File Offset: 0x0011AD8C
			internal uint GetRefCount(DUCE.ResourceHandle handle)
			{
				Invariant.Assert(this._hChannel != IntPtr.Zero);
				uint result;
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilResource_GetRefCountOnChannel(this._hChannel, handle, out result));
				return result;
			}

			// Token: 0x17000871 RID: 2161
			// (get) Token: 0x06002BCE RID: 11214 RVA: 0x0011C7C2 File Offset: 0x0011ADC2
			internal bool IsConnected
			{
				get
				{
					return MediaContext.CurrentMediaContext.IsConnected;
				}
			}

			// Token: 0x17000872 RID: 2162
			// (get) Token: 0x06002BCF RID: 11215 RVA: 0x0011C7D0 File Offset: 0x0011ADD0
			internal ChannelMarshalType MarshalType
			{
				get
				{
					Invariant.Assert(this._hChannel != IntPtr.Zero);
					ChannelMarshalType result;
					HRESULT.Check(DUCE.UnsafeNativeMethods.MilChannel_GetMarshalType(this._hChannel, out result));
					return result;
				}
			}

			// Token: 0x17000873 RID: 2163
			// (get) Token: 0x06002BD0 RID: 11216 RVA: 0x0011C805 File Offset: 0x0011AE05
			internal bool IsSynchronous
			{
				get
				{
					return this._isSynchronous;
				}
			}

			// Token: 0x17000874 RID: 2164
			// (get) Token: 0x06002BD1 RID: 11217 RVA: 0x0011C80D File Offset: 0x0011AE0D
			internal bool IsOutOfBandChannel
			{
				get
				{
					return this._isOutOfBandChannel;
				}
			}

			// Token: 0x06002BD2 RID: 11218 RVA: 0x0011C815 File Offset: 0x0011AE15
			internal unsafe void SendCommand(byte* pCommandData, int cSize)
			{
				this.SendCommand(pCommandData, cSize, false);
			}

			// Token: 0x06002BD3 RID: 11219 RVA: 0x0011C820 File Offset: 0x0011AE20
			internal unsafe void SendCommand(byte* pCommandData, int cSize, bool sendInSeparateBatch)
			{
				Invariant.Assert(pCommandData != null && cSize > 0);
				if (this._hChannel == IntPtr.Zero)
				{
					return;
				}
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilResource_SendCommand(pCommandData, checked((uint)cSize), sendInSeparateBatch, this._hChannel));
			}

			// Token: 0x06002BD4 RID: 11220 RVA: 0x0011C85A File Offset: 0x0011AE5A
			internal unsafe void BeginCommand(byte* pbCommandData, int cbSize, int cbExtra)
			{
				Invariant.Assert(cbSize > 0);
				if (this._hChannel == IntPtr.Zero)
				{
					return;
				}
				HRESULT.Check(checked(DUCE.UnsafeNativeMethods.MilChannel_BeginCommand(this._hChannel, pbCommandData, (uint)cbSize, (uint)cbExtra)));
			}

			// Token: 0x06002BD5 RID: 11221 RVA: 0x0011C88D File Offset: 0x0011AE8D
			internal unsafe void AppendCommandData(byte* pbCommandData, int cbSize)
			{
				Invariant.Assert(pbCommandData != null && cbSize > 0);
				if (this._hChannel == IntPtr.Zero)
				{
					return;
				}
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilChannel_AppendCommandData(this._hChannel, pbCommandData, checked((uint)cbSize)));
			}

			// Token: 0x06002BD6 RID: 11222 RVA: 0x0011C8C6 File Offset: 0x0011AEC6
			internal void EndCommand()
			{
				if (this._hChannel == IntPtr.Zero)
				{
					return;
				}
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilChannel_EndCommand(this._hChannel));
			}

			// Token: 0x06002BD7 RID: 11223 RVA: 0x0011C8EB File Offset: 0x0011AEEB
			internal void SendCommandBitmapSource(DUCE.ResourceHandle imageHandle, BitmapSourceSafeMILHandle pBitmapSource)
			{
				Invariant.Assert(pBitmapSource != null && !pBitmapSource.IsInvalid);
				Invariant.Assert(this._hChannel != IntPtr.Zero);
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilResource_SendCommandBitmapSource(imageHandle, pBitmapSource, this._hChannel));
			}

			// Token: 0x06002BD8 RID: 11224 RVA: 0x0011C928 File Offset: 0x0011AF28
			internal void SendCommandMedia(DUCE.ResourceHandle mediaHandle, SafeMediaHandle pMedia, bool notifyUceDirect)
			{
				Invariant.Assert(pMedia != null && !pMedia.IsInvalid);
				Invariant.Assert(this._hChannel != IntPtr.Zero);
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilResource_SendCommandMedia(mediaHandle, pMedia, this._hChannel, notifyUceDirect));
			}

			// Token: 0x06002BD9 RID: 11225 RVA: 0x0011C966 File Offset: 0x0011AF66
			internal void SetNotificationWindow(IntPtr hwnd, WindowMessage message)
			{
				Invariant.Assert(this._hChannel != IntPtr.Zero);
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilChannel_SetNotificationWindow(this._hChannel, hwnd, message));
			}

			// Token: 0x06002BDA RID: 11226 RVA: 0x0011C990 File Offset: 0x0011AF90
			internal void WaitForNextMessage()
			{
				int num;
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilComposition_WaitForNextMessage(this._hChannel, 0, null, 1, uint.MaxValue, out num));
			}

			// Token: 0x06002BDB RID: 11227 RVA: 0x0011C9B4 File Offset: 0x0011AFB4
			internal bool PeekNextMessage(out DUCE.MilMessage.Message message)
			{
				Invariant.Assert(this._hChannel != IntPtr.Zero);
				int num;
				HRESULT.Check(DUCE.UnsafeNativeMethods.MilComposition_PeekNextMessage(this._hChannel, out message, (IntPtr)sizeof(DUCE.MilMessage.Message), out num));
				return num != 0;
			}

			// Token: 0x04001DFA RID: 7674
			private IntPtr _hChannel;

			// Token: 0x04001DFB RID: 7675
			private DUCE.Channel _referenceChannel;

			// Token: 0x04001DFC RID: 7676
			private bool _isSynchronous;

			// Token: 0x04001DFD RID: 7677
			private bool _isOutOfBandChannel;

			// Token: 0x04001DFE RID: 7678
			private IntPtr _pConnection;
		}

		// Token: 0x02000411 RID: 1041
		[StructLayout(LayoutKind.Explicit)]
		internal struct ResourceHandle
		{
			// Token: 0x06002BEC RID: 11244 RVA: 0x0011CF6C File Offset: 0x0011B56C
			public static explicit operator uint(DUCE.ResourceHandle r)
			{
				return r._handle;
			}

			// Token: 0x06002BED RID: 11245 RVA: 0x0011CF74 File Offset: 0x0011B574
			public ResourceHandle(uint handle)
			{
				this._handle = handle;
			}

			// Token: 0x17000877 RID: 2167
			// (get) Token: 0x06002BEE RID: 11246 RVA: 0x0011CF7D File Offset: 0x0011B57D
			public bool IsNull
			{
				get
				{
					return this._handle == 0U;
				}
			}

			// Token: 0x04001E03 RID: 7683
			public static readonly DUCE.ResourceHandle Null = new DUCE.ResourceHandle(0U);

			// Token: 0x04001E04 RID: 7684
			[FieldOffset(0)]
			private uint _handle;
		}

		// Token: 0x02000412 RID: 1042
		internal static class CompositionNode
		{
			// Token: 0x06002BF0 RID: 11248 RVA: 0x0011CF98 File Offset: 0x0011B598
			internal unsafe static void SetTransform(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hTransform, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETTRANSFORM milcmd_VISUAL_SETTRANSFORM;
				milcmd_VISUAL_SETTRANSFORM.Type = MILCMD.MilCmdVisualSetTransform;
				milcmd_VISUAL_SETTRANSFORM.Handle = hCompositionNode;
				milcmd_VISUAL_SETTRANSFORM.hTransform = hTransform;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETTRANSFORM), sizeof(DUCE.MILCMD_VISUAL_SETTRANSFORM));
			}

			// Token: 0x06002BF1 RID: 11249 RVA: 0x0011CFD0 File Offset: 0x0011B5D0
			internal unsafe static void SetEffect(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hEffect, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETEFFECT milcmd_VISUAL_SETEFFECT;
				milcmd_VISUAL_SETEFFECT.Type = MILCMD.MilCmdVisualSetEffect;
				milcmd_VISUAL_SETEFFECT.Handle = hCompositionNode;
				milcmd_VISUAL_SETEFFECT.hEffect = hEffect;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETEFFECT), sizeof(DUCE.MILCMD_VISUAL_SETEFFECT));
			}

			// Token: 0x06002BF2 RID: 11250 RVA: 0x0011D008 File Offset: 0x0011B608
			internal unsafe static void SetCacheMode(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hCacheMode, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETCACHEMODE milcmd_VISUAL_SETCACHEMODE;
				milcmd_VISUAL_SETCACHEMODE.Type = MILCMD.MilCmdVisualSetCacheMode;
				milcmd_VISUAL_SETCACHEMODE.Handle = hCompositionNode;
				milcmd_VISUAL_SETCACHEMODE.hCacheMode = hCacheMode;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETCACHEMODE), sizeof(DUCE.MILCMD_VISUAL_SETCACHEMODE));
			}

			// Token: 0x06002BF3 RID: 11251 RVA: 0x0011D040 File Offset: 0x0011B640
			internal unsafe static void SetOffset(DUCE.ResourceHandle hCompositionNode, double offsetX, double offsetY, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETOFFSET milcmd_VISUAL_SETOFFSET;
				milcmd_VISUAL_SETOFFSET.Type = MILCMD.MilCmdVisualSetOffset;
				milcmd_VISUAL_SETOFFSET.Handle = hCompositionNode;
				milcmd_VISUAL_SETOFFSET.offsetX = offsetX;
				milcmd_VISUAL_SETOFFSET.offsetY = offsetY;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETOFFSET), sizeof(DUCE.MILCMD_VISUAL_SETOFFSET));
			}

			// Token: 0x06002BF4 RID: 11252 RVA: 0x0011D080 File Offset: 0x0011B680
			internal unsafe static void SetContent(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hContent, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETCONTENT milcmd_VISUAL_SETCONTENT;
				milcmd_VISUAL_SETCONTENT.Type = MILCMD.MilCmdVisualSetContent;
				milcmd_VISUAL_SETCONTENT.Handle = hCompositionNode;
				milcmd_VISUAL_SETCONTENT.hContent = hContent;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETCONTENT), sizeof(DUCE.MILCMD_VISUAL_SETCONTENT));
			}

			// Token: 0x06002BF5 RID: 11253 RVA: 0x0011D0B8 File Offset: 0x0011B6B8
			internal unsafe static void SetAlpha(DUCE.ResourceHandle hCompositionNode, double alpha, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETALPHA milcmd_VISUAL_SETALPHA;
				milcmd_VISUAL_SETALPHA.Type = MILCMD.MilCmdVisualSetAlpha;
				milcmd_VISUAL_SETALPHA.Handle = hCompositionNode;
				milcmd_VISUAL_SETALPHA.alpha = alpha;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETALPHA), sizeof(DUCE.MILCMD_VISUAL_SETALPHA));
			}

			// Token: 0x06002BF6 RID: 11254 RVA: 0x0011D0F0 File Offset: 0x0011B6F0
			internal unsafe static void SetAlphaMask(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hAlphaMaskBrush, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETALPHAMASK milcmd_VISUAL_SETALPHAMASK;
				milcmd_VISUAL_SETALPHAMASK.Type = MILCMD.MilCmdVisualSetAlphaMask;
				milcmd_VISUAL_SETALPHAMASK.Handle = hCompositionNode;
				milcmd_VISUAL_SETALPHAMASK.hAlphaMask = hAlphaMaskBrush;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETALPHAMASK), sizeof(DUCE.MILCMD_VISUAL_SETALPHAMASK));
			}

			// Token: 0x06002BF7 RID: 11255 RVA: 0x0011D128 File Offset: 0x0011B728
			internal unsafe static void SetScrollableAreaClip(DUCE.ResourceHandle hCompositionNode, Rect? clip, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETSCROLLABLEAREACLIP milcmd_VISUAL_SETSCROLLABLEAREACLIP;
				milcmd_VISUAL_SETSCROLLABLEAREACLIP.Type = MILCMD.MilCmdVisualSetScrollableAreaClip;
				milcmd_VISUAL_SETSCROLLABLEAREACLIP.Handle = hCompositionNode;
				milcmd_VISUAL_SETSCROLLABLEAREACLIP.IsEnabled = ((clip != null) ? 1U : 0U);
				if (clip != null)
				{
					milcmd_VISUAL_SETSCROLLABLEAREACLIP.Clip = clip.Value;
				}
				else
				{
					milcmd_VISUAL_SETSCROLLABLEAREACLIP.Clip = Rect.Empty;
				}
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETSCROLLABLEAREACLIP), sizeof(DUCE.MILCMD_VISUAL_SETSCROLLABLEAREACLIP));
			}

			// Token: 0x06002BF8 RID: 11256 RVA: 0x0011D190 File Offset: 0x0011B790
			internal unsafe static void SetClip(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hClip, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETCLIP milcmd_VISUAL_SETCLIP;
				milcmd_VISUAL_SETCLIP.Type = MILCMD.MilCmdVisualSetClip;
				milcmd_VISUAL_SETCLIP.Handle = hCompositionNode;
				milcmd_VISUAL_SETCLIP.hClip = hClip;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETCLIP), sizeof(DUCE.MILCMD_VISUAL_SETCLIP));
			}

			// Token: 0x06002BF9 RID: 11257 RVA: 0x0011D1C8 File Offset: 0x0011B7C8
			internal unsafe static void SetRenderOptions(DUCE.ResourceHandle hCompositionNode, MilRenderOptions renderOptions, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_SETRENDEROPTIONS milcmd_VISUAL_SETRENDEROPTIONS;
				milcmd_VISUAL_SETRENDEROPTIONS.Type = MILCMD.MilCmdVisualSetRenderOptions;
				milcmd_VISUAL_SETRENDEROPTIONS.Handle = hCompositionNode;
				milcmd_VISUAL_SETRENDEROPTIONS.renderOptions = renderOptions;
				channel.SendCommand((byte*)(&milcmd_VISUAL_SETRENDEROPTIONS), sizeof(DUCE.MILCMD_VISUAL_SETRENDEROPTIONS));
			}

			// Token: 0x06002BFA RID: 11258 RVA: 0x0011D200 File Offset: 0x0011B800
			internal unsafe static void RemoveChild(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hChild, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_REMOVECHILD milcmd_VISUAL_REMOVECHILD;
				milcmd_VISUAL_REMOVECHILD.Type = MILCMD.MilCmdVisualRemoveChild;
				milcmd_VISUAL_REMOVECHILD.Handle = hCompositionNode;
				milcmd_VISUAL_REMOVECHILD.hChild = hChild;
				channel.SendCommand((byte*)(&milcmd_VISUAL_REMOVECHILD), sizeof(DUCE.MILCMD_VISUAL_REMOVECHILD));
			}

			// Token: 0x06002BFB RID: 11259 RVA: 0x0011D238 File Offset: 0x0011B838
			internal unsafe static void RemoveAllChildren(DUCE.ResourceHandle hCompositionNode, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_REMOVEALLCHILDREN milcmd_VISUAL_REMOVEALLCHILDREN;
				milcmd_VISUAL_REMOVEALLCHILDREN.Type = MILCMD.MilCmdVisualRemoveAllChildren;
				milcmd_VISUAL_REMOVEALLCHILDREN.Handle = hCompositionNode;
				channel.SendCommand((byte*)(&milcmd_VISUAL_REMOVEALLCHILDREN), sizeof(DUCE.MILCMD_VISUAL_REMOVEALLCHILDREN));
			}

			// Token: 0x06002BFC RID: 11260 RVA: 0x0011D268 File Offset: 0x0011B868
			internal unsafe static void InsertChildAt(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hChild, uint iPosition, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL_INSERTCHILDAT milcmd_VISUAL_INSERTCHILDAT;
				milcmd_VISUAL_INSERTCHILDAT.Type = MILCMD.MilCmdVisualInsertChildAt;
				milcmd_VISUAL_INSERTCHILDAT.Handle = hCompositionNode;
				milcmd_VISUAL_INSERTCHILDAT.hChild = hChild;
				milcmd_VISUAL_INSERTCHILDAT.index = iPosition;
				channel.SendCommand((byte*)(&milcmd_VISUAL_INSERTCHILDAT), sizeof(DUCE.MILCMD_VISUAL_INSERTCHILDAT));
			}

			// Token: 0x06002BFD RID: 11261 RVA: 0x0011D2A8 File Offset: 0x0011B8A8
			internal unsafe static void SetGuidelineCollection(DUCE.ResourceHandle hCompositionNode, DoubleCollection guidelinesX, DoubleCollection guidelinesY, DUCE.Channel channel)
			{
				int num = (guidelinesX == null) ? 0 : guidelinesX.Count;
				int num2 = (guidelinesY == null) ? 0 : guidelinesY.Count;
				checked
				{
					int num3 = num + num2;
					DUCE.MILCMD_VISUAL_SETGUIDELINECOLLECTION milcmd_VISUAL_SETGUIDELINECOLLECTION;
					milcmd_VISUAL_SETGUIDELINECOLLECTION.Type = MILCMD.MilCmdVisualSetGuidelineCollection;
					milcmd_VISUAL_SETGUIDELINECOLLECTION.Handle = hCompositionNode;
					milcmd_VISUAL_SETGUIDELINECOLLECTION.countX = (ushort)num;
					milcmd_VISUAL_SETGUIDELINECOLLECTION.countY = (ushort)num2;
					if (num == 0 && num2 == 0)
					{
						channel.SendCommand(unchecked((byte*)(&milcmd_VISUAL_SETGUIDELINECOLLECTION)), sizeof(DUCE.MILCMD_VISUAL_SETGUIDELINECOLLECTION));
						return;
					}
					double[] array = new double[num3];
					if (num != 0)
					{
						guidelinesX.CopyTo(array, 0);
						Array.Sort<double>(array, 0, num);
					}
					if (num2 != 0)
					{
						guidelinesY.CopyTo(array, num);
						Array.Sort<double>(array, num, num2);
					}
					float[] array2 = new float[num3];
					for (int i = 0; i < num3; i++)
					{
						array2[i] = (float)array[i];
					}
					channel.BeginCommand(unchecked((byte*)(&milcmd_VISUAL_SETGUIDELINECOLLECTION)), sizeof(DUCE.MILCMD_VISUAL_SETGUIDELINECOLLECTION), 4 * num3);
					float[] array3;
					float* pbCommandData;
					if ((array3 = array2) == null || array3.Length == 0)
					{
						pbCommandData = null;
					}
					else
					{
						pbCommandData = &array3[0];
					}
					channel.AppendCommandData((byte*)pbCommandData, 4 * num3);
					array3 = null;
					channel.EndCommand();
				}
			}
		}

		// Token: 0x02000588 RID: 1416
		internal struct MultiChannelResource
		{
			// Token: 0x060038D5 RID: 14549 RVA: 0x0014B304 File Offset: 0x00149904
			public bool CreateOrAddRefOnChannel(object instance, DUCE.Channel channel, DUCE.ResourceType type)
			{
				DUCE.ResourceHandle value;
				bool flag = this._map.Get(channel, out value);
				bool result = channel.CreateOrAddRefOnChannel(instance, ref value, type);
				if (!flag)
				{
					this._map.Set(channel, value);
				}
				return result;
			}

			// Token: 0x060038D6 RID: 14550 RVA: 0x0014B33C File Offset: 0x0014993C
			public DUCE.ResourceHandle DuplicateHandle(DUCE.Channel sourceChannel, DUCE.Channel targetChannel)
			{
				DUCE.ResourceHandle resourceHandle = DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle @null = DUCE.ResourceHandle.Null;
				this._map.Get(sourceChannel, out @null);
				resourceHandle = sourceChannel.DuplicateHandle(@null, targetChannel);
				if (!resourceHandle.IsNull)
				{
					this._map.Set(targetChannel, resourceHandle);
				}
				return resourceHandle;
			}

			// Token: 0x060038D7 RID: 14551 RVA: 0x0014B384 File Offset: 0x00149984
			public bool ReleaseOnChannel(DUCE.Channel channel)
			{
				DUCE.ResourceHandle handle;
				this._map.Get(channel, out handle);
				if (channel.ReleaseOnChannel(handle))
				{
					this._map.Remove(channel);
					return true;
				}
				return false;
			}

			// Token: 0x060038D8 RID: 14552 RVA: 0x0014B3BC File Offset: 0x001499BC
			public DUCE.ResourceHandle GetHandle(DUCE.Channel channel)
			{
				DUCE.ResourceHandle @null;
				if (channel != null)
				{
					this._map.Get(channel, out @null);
				}
				else
				{
					@null = DUCE.ResourceHandle.Null;
				}
				return @null;
			}

			// Token: 0x060038D9 RID: 14553 RVA: 0x0014B3E4 File Offset: 0x001499E4
			public bool IsOnChannel(DUCE.Channel channel)
			{
				return !this.GetHandle(channel).IsNull;
			}

			// Token: 0x17000BB5 RID: 2997
			// (get) Token: 0x060038DA RID: 14554 RVA: 0x0014B403 File Offset: 0x00149A03
			public bool IsOnAnyChannel
			{
				get
				{
					return !this._map.IsEmpty();
				}
			}

			// Token: 0x060038DB RID: 14555 RVA: 0x0014B413 File Offset: 0x00149A13
			public int GetChannelCount()
			{
				return this._map.Count();
			}

			// Token: 0x060038DC RID: 14556 RVA: 0x0014B420 File Offset: 0x00149A20
			public DUCE.Channel GetChannel(int index)
			{
				return this._map.Get(index) as DUCE.Channel;
			}

			// Token: 0x060038DD RID: 14557 RVA: 0x0014B434 File Offset: 0x00149A34
			public uint GetRefCountOnChannel(DUCE.Channel channel)
			{
				DUCE.ResourceHandle handle;
				this._map.Get(channel, out handle);
				return channel.GetRefCount(handle);
			}

			// Token: 0x040024CD RID: 9421
			private DUCE.Map _map;
		}

		// Token: 0x0200058B RID: 1419
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_D3DIMAGE_PRESENT
		{
			// Token: 0x040024D1 RID: 9425
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040024D2 RID: 9426
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040024D3 RID: 9427
			[FieldOffset(8)]
			internal ulong hEvent;
		}

		// Token: 0x0200058D RID: 1421
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_D3DIMAGE
		{
			// Token: 0x04002563 RID: 9571
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002564 RID: 9572
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002565 RID: 9573
			[FieldOffset(8)]
			internal ulong pInteropDeviceBitmap;

			// Token: 0x04002566 RID: 9574
			[FieldOffset(16)]
			internal ulong pSoftwareBitmap;
		}

		// Token: 0x0200058E RID: 1422
		internal enum ResourceType
		{
			// Token: 0x04002568 RID: 9576
			TYPE_NULL,
			// Token: 0x04002569 RID: 9577
			TYPE_MEDIAPLAYER,
			// Token: 0x0400256A RID: 9578
			TYPE_ROTATION3D,
			// Token: 0x0400256B RID: 9579
			TYPE_AXISANGLEROTATION3D,
			// Token: 0x0400256C RID: 9580
			TYPE_QUATERNIONROTATION3D,
			// Token: 0x0400256D RID: 9581
			TYPE_CAMERA,
			// Token: 0x0400256E RID: 9582
			TYPE_PROJECTIONCAMERA,
			// Token: 0x0400256F RID: 9583
			TYPE_PERSPECTIVECAMERA,
			// Token: 0x04002570 RID: 9584
			TYPE_ORTHOGRAPHICCAMERA,
			// Token: 0x04002571 RID: 9585
			TYPE_MATRIXCAMERA,
			// Token: 0x04002572 RID: 9586
			TYPE_MODEL3D,
			// Token: 0x04002573 RID: 9587
			TYPE_MODEL3DGROUP,
			// Token: 0x04002574 RID: 9588
			TYPE_LIGHT,
			// Token: 0x04002575 RID: 9589
			TYPE_AMBIENTLIGHT,
			// Token: 0x04002576 RID: 9590
			TYPE_DIRECTIONALLIGHT,
			// Token: 0x04002577 RID: 9591
			TYPE_POINTLIGHTBASE,
			// Token: 0x04002578 RID: 9592
			TYPE_POINTLIGHT,
			// Token: 0x04002579 RID: 9593
			TYPE_SPOTLIGHT,
			// Token: 0x0400257A RID: 9594
			TYPE_GEOMETRYMODEL3D,
			// Token: 0x0400257B RID: 9595
			TYPE_GEOMETRY3D,
			// Token: 0x0400257C RID: 9596
			TYPE_MESHGEOMETRY3D,
			// Token: 0x0400257D RID: 9597
			TYPE_MATERIAL,
			// Token: 0x0400257E RID: 9598
			TYPE_MATERIALGROUP,
			// Token: 0x0400257F RID: 9599
			TYPE_DIFFUSEMATERIAL,
			// Token: 0x04002580 RID: 9600
			TYPE_SPECULARMATERIAL,
			// Token: 0x04002581 RID: 9601
			TYPE_EMISSIVEMATERIAL,
			// Token: 0x04002582 RID: 9602
			TYPE_TRANSFORM3D,
			// Token: 0x04002583 RID: 9603
			TYPE_TRANSFORM3DGROUP,
			// Token: 0x04002584 RID: 9604
			TYPE_AFFINETRANSFORM3D,
			// Token: 0x04002585 RID: 9605
			TYPE_TRANSLATETRANSFORM3D,
			// Token: 0x04002586 RID: 9606
			TYPE_SCALETRANSFORM3D,
			// Token: 0x04002587 RID: 9607
			TYPE_ROTATETRANSFORM3D,
			// Token: 0x04002588 RID: 9608
			TYPE_MATRIXTRANSFORM3D,
			// Token: 0x04002589 RID: 9609
			TYPE_PIXELSHADER,
			// Token: 0x0400258A RID: 9610
			TYPE_IMPLICITINPUTBRUSH,
			// Token: 0x0400258B RID: 9611
			TYPE_EFFECT,
			// Token: 0x0400258C RID: 9612
			TYPE_BLUREFFECT,
			// Token: 0x0400258D RID: 9613
			TYPE_DROPSHADOWEFFECT,
			// Token: 0x0400258E RID: 9614
			TYPE_SHADEREFFECT,
			// Token: 0x0400258F RID: 9615
			TYPE_VISUAL,
			// Token: 0x04002590 RID: 9616
			TYPE_VIEWPORT3DVISUAL,
			// Token: 0x04002591 RID: 9617
			TYPE_VISUAL3D,
			// Token: 0x04002592 RID: 9618
			TYPE_GLYPHRUN,
			// Token: 0x04002593 RID: 9619
			TYPE_RENDERDATA,
			// Token: 0x04002594 RID: 9620
			TYPE_DRAWINGCONTEXT,
			// Token: 0x04002595 RID: 9621
			TYPE_RENDERTARGET,
			// Token: 0x04002596 RID: 9622
			TYPE_HWNDRENDERTARGET,
			// Token: 0x04002597 RID: 9623
			TYPE_GENERICRENDERTARGET,
			// Token: 0x04002598 RID: 9624
			TYPE_ETWEVENTRESOURCE,
			// Token: 0x04002599 RID: 9625
			TYPE_DOUBLERESOURCE,
			// Token: 0x0400259A RID: 9626
			TYPE_COLORRESOURCE,
			// Token: 0x0400259B RID: 9627
			TYPE_POINTRESOURCE,
			// Token: 0x0400259C RID: 9628
			TYPE_RECTRESOURCE,
			// Token: 0x0400259D RID: 9629
			TYPE_SIZERESOURCE,
			// Token: 0x0400259E RID: 9630
			TYPE_MATRIXRESOURCE,
			// Token: 0x0400259F RID: 9631
			TYPE_POINT3DRESOURCE,
			// Token: 0x040025A0 RID: 9632
			TYPE_VECTOR3DRESOURCE,
			// Token: 0x040025A1 RID: 9633
			TYPE_QUATERNIONRESOURCE,
			// Token: 0x040025A2 RID: 9634
			TYPE_IMAGESOURCE,
			// Token: 0x040025A3 RID: 9635
			TYPE_DRAWINGIMAGE,
			// Token: 0x040025A4 RID: 9636
			TYPE_TRANSFORM,
			// Token: 0x040025A5 RID: 9637
			TYPE_TRANSFORMGROUP,
			// Token: 0x040025A6 RID: 9638
			TYPE_TRANSLATETRANSFORM,
			// Token: 0x040025A7 RID: 9639
			TYPE_SCALETRANSFORM,
			// Token: 0x040025A8 RID: 9640
			TYPE_SKEWTRANSFORM,
			// Token: 0x040025A9 RID: 9641
			TYPE_ROTATETRANSFORM,
			// Token: 0x040025AA RID: 9642
			TYPE_MATRIXTRANSFORM,
			// Token: 0x040025AB RID: 9643
			TYPE_GEOMETRY,
			// Token: 0x040025AC RID: 9644
			TYPE_LINEGEOMETRY,
			// Token: 0x040025AD RID: 9645
			TYPE_RECTANGLEGEOMETRY,
			// Token: 0x040025AE RID: 9646
			TYPE_ELLIPSEGEOMETRY,
			// Token: 0x040025AF RID: 9647
			TYPE_GEOMETRYGROUP,
			// Token: 0x040025B0 RID: 9648
			TYPE_COMBINEDGEOMETRY,
			// Token: 0x040025B1 RID: 9649
			TYPE_PATHGEOMETRY,
			// Token: 0x040025B2 RID: 9650
			TYPE_BRUSH,
			// Token: 0x040025B3 RID: 9651
			TYPE_SOLIDCOLORBRUSH,
			// Token: 0x040025B4 RID: 9652
			TYPE_GRADIENTBRUSH,
			// Token: 0x040025B5 RID: 9653
			TYPE_LINEARGRADIENTBRUSH,
			// Token: 0x040025B6 RID: 9654
			TYPE_RADIALGRADIENTBRUSH,
			// Token: 0x040025B7 RID: 9655
			TYPE_TILEBRUSH,
			// Token: 0x040025B8 RID: 9656
			TYPE_IMAGEBRUSH,
			// Token: 0x040025B9 RID: 9657
			TYPE_DRAWINGBRUSH,
			// Token: 0x040025BA RID: 9658
			TYPE_VISUALBRUSH,
			// Token: 0x040025BB RID: 9659
			TYPE_BITMAPCACHEBRUSH,
			// Token: 0x040025BC RID: 9660
			TYPE_DASHSTYLE,
			// Token: 0x040025BD RID: 9661
			TYPE_PEN,
			// Token: 0x040025BE RID: 9662
			TYPE_DRAWING,
			// Token: 0x040025BF RID: 9663
			TYPE_GEOMETRYDRAWING,
			// Token: 0x040025C0 RID: 9664
			TYPE_GLYPHRUNDRAWING,
			// Token: 0x040025C1 RID: 9665
			TYPE_IMAGEDRAWING,
			// Token: 0x040025C2 RID: 9666
			TYPE_VIDEODRAWING,
			// Token: 0x040025C3 RID: 9667
			TYPE_DRAWINGGROUP,
			// Token: 0x040025C4 RID: 9668
			TYPE_GUIDELINESET,
			// Token: 0x040025C5 RID: 9669
			TYPE_CACHEMODE,
			// Token: 0x040025C6 RID: 9670
			TYPE_BITMAPCACHE,
			// Token: 0x040025C7 RID: 9671
			TYPE_BITMAPSOURCE,
			// Token: 0x040025C8 RID: 9672
			TYPE_DOUBLEBUFFEREDBITMAP,
			// Token: 0x040025C9 RID: 9673
			TYPE_D3DIMAGE
		}

		// Token: 0x020005A6 RID: 1446
		internal struct ChannelSet
		{
			// Token: 0x0400262E RID: 9774
			internal DUCE.Channel Channel;

			// Token: 0x0400262F RID: 9775
			internal DUCE.Channel OutOfBandChannel;
		}

		// Token: 0x020005A7 RID: 1447
		internal static class CompositionTarget
		{
			// Token: 0x06003A1E RID: 14878 RVA: 0x0014F13C File Offset: 0x0014D73C
			internal unsafe static void HwndInitialize(DUCE.ResourceHandle hCompositionTarget, IntPtr hWnd, int nWidth, int nHeight, bool softwareOnly, int dpiAwarenessContext, DpiScale dpiScale, DUCE.Channel channel)
			{
				DUCE.MILCMD_HWNDTARGET_CREATE milcmd_HWNDTARGET_CREATE;
				milcmd_HWNDTARGET_CREATE.Type = MILCMD.MilCmdHwndTargetCreate;
				milcmd_HWNDTARGET_CREATE.Handle = hCompositionTarget;
				UIntPtr value = new UIntPtr(hWnd.ToPointer());
				milcmd_HWNDTARGET_CREATE.hwnd = (ulong)value;
				milcmd_HWNDTARGET_CREATE.width = (uint)nWidth;
				milcmd_HWNDTARGET_CREATE.height = (uint)nHeight;
				milcmd_HWNDTARGET_CREATE.clearColor.b = 0f;
				milcmd_HWNDTARGET_CREATE.clearColor.r = 0f;
				milcmd_HWNDTARGET_CREATE.clearColor.g = 0f;
				milcmd_HWNDTARGET_CREATE.clearColor.a = 1f;
				milcmd_HWNDTARGET_CREATE.flags = 12U;
				if (softwareOnly)
				{
					milcmd_HWNDTARGET_CREATE.flags |= 1U;
				}
				bool? enableMultiMonitorDisplayClipping = CoreCompatibilityPreferences.EnableMultiMonitorDisplayClipping;
				if (enableMultiMonitorDisplayClipping != null)
				{
					milcmd_HWNDTARGET_CREATE.flags |= 32768U;
					if (!enableMultiMonitorDisplayClipping.Value)
					{
						milcmd_HWNDTARGET_CREATE.flags |= 16384U;
					}
				}
				milcmd_HWNDTARGET_CREATE.hBitmap = DUCE.ResourceHandle.Null;
				milcmd_HWNDTARGET_CREATE.stride = 0U;
				milcmd_HWNDTARGET_CREATE.ePixelFormat = 0U;
				milcmd_HWNDTARGET_CREATE.hSection = 0UL;
				milcmd_HWNDTARGET_CREATE.masterDevice = 0UL;
				milcmd_HWNDTARGET_CREATE.DpiAwarenessContext = dpiAwarenessContext;
				milcmd_HWNDTARGET_CREATE.DpiX = dpiScale.DpiScaleX;
				milcmd_HWNDTARGET_CREATE.DpiY = dpiScale.DpiScaleY;
				channel.SendCommand((byte*)(&milcmd_HWNDTARGET_CREATE), sizeof(DUCE.MILCMD_HWNDTARGET_CREATE), false);
			}

			// Token: 0x06003A1F RID: 14879 RVA: 0x0014F280 File Offset: 0x0014D880
			internal unsafe static void ProcessDpiChanged(DUCE.ResourceHandle hCompositionTarget, DpiScale dpiScale, bool afterParent, DUCE.Channel channel)
			{
				DUCE.MILCMD_HWNDTARGET_DPICHANGED milcmd_HWNDTARGET_DPICHANGED;
				milcmd_HWNDTARGET_DPICHANGED.Type = MILCMD.MilCmdHwndTargetDpiChanged;
				milcmd_HWNDTARGET_DPICHANGED.Handle = hCompositionTarget;
				milcmd_HWNDTARGET_DPICHANGED.DpiX = dpiScale.DpiScaleX;
				milcmd_HWNDTARGET_DPICHANGED.DpiY = dpiScale.DpiScaleY;
				milcmd_HWNDTARGET_DPICHANGED.AfterParent = (afterParent ? 1U : 0U);
				channel.SendCommand((byte*)(&milcmd_HWNDTARGET_DPICHANGED), sizeof(DUCE.MILCMD_HWNDTARGET_DPICHANGED), false);
			}

			// Token: 0x06003A20 RID: 14880 RVA: 0x0014F2D8 File Offset: 0x0014D8D8
			internal unsafe static void PrintInitialize(DUCE.ResourceHandle hCompositionTarget, IntPtr pRenderTarget, int nWidth, int nHeight, DUCE.Channel channel)
			{
				DUCE.MILCMD_GENERICTARGET_CREATE milcmd_GENERICTARGET_CREATE;
				milcmd_GENERICTARGET_CREATE.Type = MILCMD.MilCmdGenericTargetCreate;
				milcmd_GENERICTARGET_CREATE.Handle = hCompositionTarget;
				milcmd_GENERICTARGET_CREATE.hwnd = 0UL;
				milcmd_GENERICTARGET_CREATE.pRenderTarget = (ulong)((long)pRenderTarget);
				milcmd_GENERICTARGET_CREATE.width = (uint)nWidth;
				milcmd_GENERICTARGET_CREATE.height = (uint)nHeight;
				milcmd_GENERICTARGET_CREATE.dummy = 0U;
				channel.SendCommand((byte*)(&milcmd_GENERICTARGET_CREATE), sizeof(DUCE.MILCMD_GENERICTARGET_CREATE), false);
			}

			// Token: 0x06003A21 RID: 14881 RVA: 0x0014F338 File Offset: 0x0014D938
			internal unsafe static void SetClearColor(DUCE.ResourceHandle hCompositionTarget, Color color, DUCE.Channel channel)
			{
				DUCE.MILCMD_TARGET_SETCLEARCOLOR milcmd_TARGET_SETCLEARCOLOR;
				milcmd_TARGET_SETCLEARCOLOR.Type = MILCMD.MilCmdTargetSetClearColor;
				milcmd_TARGET_SETCLEARCOLOR.Handle = hCompositionTarget;
				milcmd_TARGET_SETCLEARCOLOR.clearColor.b = color.ScB;
				milcmd_TARGET_SETCLEARCOLOR.clearColor.r = color.ScR;
				milcmd_TARGET_SETCLEARCOLOR.clearColor.g = color.ScG;
				milcmd_TARGET_SETCLEARCOLOR.clearColor.a = color.ScA;
				channel.SendCommand((byte*)(&milcmd_TARGET_SETCLEARCOLOR), sizeof(DUCE.MILCMD_TARGET_SETCLEARCOLOR));
			}

			// Token: 0x06003A22 RID: 14882 RVA: 0x0014F3B4 File Offset: 0x0014D9B4
			internal unsafe static void SetRenderingMode(DUCE.ResourceHandle hCompositionTarget, MILRTInitializationFlags nRenderingMode, DUCE.Channel channel)
			{
				DUCE.MILCMD_TARGET_SETFLAGS milcmd_TARGET_SETFLAGS;
				milcmd_TARGET_SETFLAGS.Type = MILCMD.MilCmdTargetSetFlags;
				milcmd_TARGET_SETFLAGS.Handle = hCompositionTarget;
				milcmd_TARGET_SETFLAGS.flags = (uint)nRenderingMode;
				channel.SendCommand((byte*)(&milcmd_TARGET_SETFLAGS), sizeof(DUCE.MILCMD_TARGET_SETFLAGS));
			}

			// Token: 0x06003A23 RID: 14883 RVA: 0x0014F3EC File Offset: 0x0014D9EC
			internal unsafe static void SetRoot(DUCE.ResourceHandle hCompositionTarget, DUCE.ResourceHandle hRoot, DUCE.Channel channel)
			{
				DUCE.MILCMD_TARGET_SETROOT milcmd_TARGET_SETROOT;
				milcmd_TARGET_SETROOT.Type = MILCMD.MilCmdTargetSetRoot;
				milcmd_TARGET_SETROOT.Handle = hCompositionTarget;
				milcmd_TARGET_SETROOT.hRoot = hRoot;
				channel.SendCommand((byte*)(&milcmd_TARGET_SETROOT), sizeof(DUCE.MILCMD_TARGET_SETROOT));
			}

			// Token: 0x06003A24 RID: 14884 RVA: 0x0014F424 File Offset: 0x0014DA24
			internal unsafe static void UpdateWindowSettings(DUCE.ResourceHandle hCompositionTarget, NativeMethods.RECT windowRect, Color colorKey, float constantAlpha, MILWindowLayerType windowLayerType, MILTransparencyFlags transparencyMode, bool isChild, bool isRTL, bool renderingEnabled, int disableCookie, DUCE.Channel channel)
			{
				DUCE.MILCMD_TARGET_UPDATEWINDOWSETTINGS milcmd_TARGET_UPDATEWINDOWSETTINGS;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.Type = MILCMD.MilCmdTargetUpdateWindowSettings;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.Handle = hCompositionTarget;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.renderingEnabled = (renderingEnabled ? 1U : 0U);
				milcmd_TARGET_UPDATEWINDOWSETTINGS.disableCookie = (uint)disableCookie;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.windowRect = windowRect;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.colorKey.b = colorKey.ScB;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.colorKey.r = colorKey.ScR;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.colorKey.g = colorKey.ScG;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.colorKey.a = colorKey.ScA;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.constantAlpha = constantAlpha;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.transparencyMode = transparencyMode;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.windowLayerType = windowLayerType;
				milcmd_TARGET_UPDATEWINDOWSETTINGS.isChild = (isChild ? 1U : 0U);
				milcmd_TARGET_UPDATEWINDOWSETTINGS.isRTL = (isRTL ? 1U : 0U);
				channel.SendCommand((byte*)(&milcmd_TARGET_UPDATEWINDOWSETTINGS), sizeof(DUCE.MILCMD_TARGET_UPDATEWINDOWSETTINGS));
			}

			// Token: 0x06003A25 RID: 14885 RVA: 0x0014F4F8 File Offset: 0x0014DAF8
			internal unsafe static void Invalidate(DUCE.ResourceHandle hCompositionTarget, ref NativeMethods.RECT pRect, DUCE.Channel channel)
			{
				DUCE.MILCMD_TARGET_INVALIDATE milcmd_TARGET_INVALIDATE;
				milcmd_TARGET_INVALIDATE.Type = MILCMD.MilCmdTargetInvalidate;
				milcmd_TARGET_INVALIDATE.Handle = hCompositionTarget;
				milcmd_TARGET_INVALIDATE.rc = pRect;
				channel.SendCommand((byte*)(&milcmd_TARGET_INVALIDATE), sizeof(DUCE.MILCMD_TARGET_INVALIDATE), false);
				channel.CloseBatch();
				channel.Commit();
			}
		}

		// Token: 0x020005AF RID: 1455
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_BITMAP_INVALIDATE
		{
			// Token: 0x04002650 RID: 9808
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002651 RID: 9809
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002652 RID: 9810
			[FieldOffset(8)]
			internal uint UseDirtyRect;

			// Token: 0x04002653 RID: 9811
			[FieldOffset(12)]
			internal NativeMethods.RECT DirtyRect;
		}

		// Token: 0x020005D6 RID: 1494
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_BITMAPCACHE
		{
			// Token: 0x040026DA RID: 9946
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040026DB RID: 9947
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040026DC RID: 9948
			[FieldOffset(8)]
			internal double RenderAtScale;

			// Token: 0x040026DD RID: 9949
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hRenderAtScaleAnimations;

			// Token: 0x040026DE RID: 9950
			[FieldOffset(20)]
			internal uint SnapsToDevicePixels;

			// Token: 0x040026DF RID: 9951
			[FieldOffset(24)]
			internal uint EnableClearType;
		}

		// Token: 0x020005DC RID: 1500
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_BITMAPCACHEBRUSH
		{
			// Token: 0x040026ED RID: 9965
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040026EE RID: 9966
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040026EF RID: 9967
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x040026F0 RID: 9968
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x040026F1 RID: 9969
			[FieldOffset(20)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x040026F2 RID: 9970
			[FieldOffset(24)]
			internal DUCE.ResourceHandle hRelativeTransform;

			// Token: 0x040026F3 RID: 9971
			[FieldOffset(28)]
			internal DUCE.ResourceHandle hBitmapCache;

			// Token: 0x040026F4 RID: 9972
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hInternalTarget;
		}

		// Token: 0x020005F3 RID: 1523
		internal struct Resource
		{
			// Token: 0x06003D24 RID: 15652 RVA: 0x00158368 File Offset: 0x00156968
			public Resource(DUCE.ResourceHandle h)
			{
				this._handle = h;
			}

			// Token: 0x06003D25 RID: 15653 RVA: 0x00158371 File Offset: 0x00156971
			public bool CreateOrAddRefOnChannel(object instance, DUCE.Channel channel, DUCE.ResourceType type)
			{
				return channel.CreateOrAddRefOnChannel(instance, ref this._handle, type);
			}

			// Token: 0x06003D26 RID: 15654 RVA: 0x00158381 File Offset: 0x00156981
			public bool ReleaseOnChannel(DUCE.Channel channel)
			{
				if (channel.ReleaseOnChannel(this._handle))
				{
					this._handle = DUCE.ResourceHandle.Null;
					return true;
				}
				return false;
			}

			// Token: 0x06003D27 RID: 15655 RVA: 0x0015839F File Offset: 0x0015699F
			public bool IsOnChannel(DUCE.Channel channel)
			{
				return !this._handle.IsNull;
			}

			// Token: 0x17000D5E RID: 3422
			// (get) Token: 0x06003D28 RID: 15656 RVA: 0x001583AF File Offset: 0x001569AF
			public DUCE.ResourceHandle Handle
			{
				get
				{
					return this._handle;
				}
			}

			// Token: 0x04002785 RID: 10117
			public static readonly DUCE.Resource Null = new DUCE.Resource(DUCE.ResourceHandle.Null);

			// Token: 0x04002786 RID: 10118
			private DUCE.ResourceHandle _handle;
		}

		// Token: 0x020005F6 RID: 1526
		internal static class MilMessage
		{
			// Token: 0x020005F7 RID: 1527
			[StructLayout(LayoutKind.Explicit, Pack = 1)]
			internal struct Message
			{
				// Token: 0x04002793 RID: 10131
				[FieldOffset(0)]
				internal DUCE.MilMessage.Type Type;

				// Token: 0x04002794 RID: 10132
				[FieldOffset(4)]
				internal int Reserved;

				// Token: 0x04002795 RID: 10133
				[FieldOffset(8)]
				internal DUCE.MilMessage.CapsData Caps;

				// Token: 0x04002796 RID: 10134
				[FieldOffset(8)]
				internal DUCE.MilMessage.PartitionIsZombieStatus HRESULTFailure;

				// Token: 0x04002797 RID: 10135
				[FieldOffset(8)]
				internal DUCE.MilMessage.Presented Presented;

				// Token: 0x04002798 RID: 10136
				[FieldOffset(8)]
				internal DUCE.MilMessage.SyncModeStatus SyncModeStatus;
			}

			// Token: 0x020005F8 RID: 1528
			internal enum Type
			{
				// Token: 0x0400279A RID: 10138
				Invalid,
				// Token: 0x0400279B RID: 10139
				SyncFlushReply,
				// Token: 0x0400279C RID: 10140
				Caps = 4,
				// Token: 0x0400279D RID: 10141
				PartitionIsZombie = 6,
				// Token: 0x0400279E RID: 10142
				SyncModeStatus = 9,
				// Token: 0x0400279F RID: 10143
				Presented,
				// Token: 0x040027A0 RID: 10144
				BadPixelShader = 16,
				// Token: 0x040027A1 RID: 10145
				ForceDWORD = -1
			}

			// Token: 0x020005F9 RID: 1529
			[StructLayout(LayoutKind.Explicit, Pack = 1)]
			internal struct PartitionIsZombieStatus
			{
				// Token: 0x040027A2 RID: 10146
				[FieldOffset(0)]
				internal int HRESULTFailureCode;
			}

			// Token: 0x020005FA RID: 1530
			[StructLayout(LayoutKind.Explicit, Pack = 1)]
			internal struct CapsData
			{
				// Token: 0x040027A3 RID: 10147
				[FieldOffset(0)]
				internal int CommonMinimumCaps;

				// Token: 0x040027A4 RID: 10148
				[FieldOffset(4)]
				internal uint DisplayUniqueness;

				// Token: 0x040027A5 RID: 10149
				[FieldOffset(8)]
				internal MilGraphicsAccelerationCaps Caps;
			}

			// Token: 0x020005FC RID: 1532
			[StructLayout(LayoutKind.Explicit, Pack = 1)]
			internal struct SyncModeStatus
			{
				// Token: 0x040027B0 RID: 10160
				[FieldOffset(0)]
				internal int Enabled;
			}

			// Token: 0x020005FD RID: 1533
			[StructLayout(LayoutKind.Explicit, Pack = 1)]
			internal struct Presented
			{
				// Token: 0x040027B1 RID: 10161
				[FieldOffset(0)]
				internal MIL_PRESENTATION_RESULTS PresentationResults;

				// Token: 0x040027B2 RID: 10162
				[FieldOffset(4)]
				internal int RefreshRate;

				// Token: 0x040027B3 RID: 10163
				[FieldOffset(8)]
				internal long PresentationTime;
			}
		}

		// Token: 0x020005FE RID: 1534
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_CHANNEL_REQUESTTIER
		{
			// Token: 0x040027B4 RID: 10164
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040027B5 RID: 10165
			[FieldOffset(4)]
			internal uint ReturnCommonMinimum;
		}

		// Token: 0x020005FF RID: 1535
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PARTITION_SETVBLANKSYNCMODE
		{
			// Token: 0x040027B6 RID: 10166
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040027B7 RID: 10167
			[FieldOffset(4)]
			internal uint Enable;
		}

		// Token: 0x02000602 RID: 1538
		internal static class ETWEvent
		{
			// Token: 0x06003D34 RID: 15668 RVA: 0x001585F8 File Offset: 0x00156BF8
			internal unsafe static void RaiseEvent(DUCE.ResourceHandle hEtwEvent, uint id, DUCE.Channel channel)
			{
				DUCE.MILCMD_ETWEVENTRESOURCE milcmd_ETWEVENTRESOURCE;
				milcmd_ETWEVENTRESOURCE.Type = MILCMD.MilCmdEtwEventResource;
				milcmd_ETWEVENTRESOURCE.Handle = hEtwEvent;
				milcmd_ETWEVENTRESOURCE.id = id;
				channel.SendCommand((byte*)(&milcmd_ETWEVENTRESOURCE), sizeof(DUCE.MILCMD_ETWEVENTRESOURCE));
			}
		}

		// Token: 0x02000603 RID: 1539
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PARTITION_NOTIFYPRESENT
		{
			// Token: 0x040027BD RID: 10173
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040027BE RID: 10174
			[FieldOffset(4)]
			internal ulong FrameTime;
		}

		// Token: 0x02000604 RID: 1540
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PARTITION_REGISTERFORNOTIFICATIONS
		{
			// Token: 0x040027BF RID: 10175
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040027C0 RID: 10176
			[FieldOffset(4)]
			internal uint Enable;
		}

		// Token: 0x02000612 RID: 1554
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_COMBINEDGEOMETRY
		{
			// Token: 0x04002803 RID: 10243
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002804 RID: 10244
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002805 RID: 10245
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002806 RID: 10246
			[FieldOffset(12)]
			internal GeometryCombineMode GeometryCombineMode;

			// Token: 0x04002807 RID: 10247
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hGeometry1;

			// Token: 0x04002808 RID: 10248
			[FieldOffset(20)]
			internal DUCE.ResourceHandle hGeometry2;
		}

		// Token: 0x0200061A RID: 1562
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DASHSTYLE
		{
			// Token: 0x04002811 RID: 10257
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002812 RID: 10258
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002813 RID: 10259
			[FieldOffset(8)]
			internal double Offset;

			// Token: 0x04002814 RID: 10260
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hOffsetAnimations;

			// Token: 0x04002815 RID: 10261
			[FieldOffset(20)]
			internal uint DashesSize;
		}

		// Token: 0x0200061F RID: 1567
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DRAWINGBRUSH
		{
			// Token: 0x04002830 RID: 10288
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002831 RID: 10289
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002832 RID: 10290
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x04002833 RID: 10291
			[FieldOffset(16)]
			internal Rect Viewport;

			// Token: 0x04002834 RID: 10292
			[FieldOffset(48)]
			internal Rect Viewbox;

			// Token: 0x04002835 RID: 10293
			[FieldOffset(80)]
			internal double CacheInvalidationThresholdMinimum;

			// Token: 0x04002836 RID: 10294
			[FieldOffset(88)]
			internal double CacheInvalidationThresholdMaximum;

			// Token: 0x04002837 RID: 10295
			[FieldOffset(96)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x04002838 RID: 10296
			[FieldOffset(100)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002839 RID: 10297
			[FieldOffset(104)]
			internal DUCE.ResourceHandle hRelativeTransform;

			// Token: 0x0400283A RID: 10298
			[FieldOffset(108)]
			internal BrushMappingMode ViewportUnits;

			// Token: 0x0400283B RID: 10299
			[FieldOffset(112)]
			internal BrushMappingMode ViewboxUnits;

			// Token: 0x0400283C RID: 10300
			[FieldOffset(116)]
			internal DUCE.ResourceHandle hViewportAnimations;

			// Token: 0x0400283D RID: 10301
			[FieldOffset(120)]
			internal DUCE.ResourceHandle hViewboxAnimations;

			// Token: 0x0400283E RID: 10302
			[FieldOffset(124)]
			internal Stretch Stretch;

			// Token: 0x0400283F RID: 10303
			[FieldOffset(128)]
			internal TileMode TileMode;

			// Token: 0x04002840 RID: 10304
			[FieldOffset(132)]
			internal AlignmentX AlignmentX;

			// Token: 0x04002841 RID: 10305
			[FieldOffset(136)]
			internal AlignmentY AlignmentY;

			// Token: 0x04002842 RID: 10306
			[FieldOffset(140)]
			internal CachingHint CachingHint;

			// Token: 0x04002843 RID: 10307
			[FieldOffset(144)]
			internal DUCE.ResourceHandle hDrawing;
		}

		// Token: 0x0200062A RID: 1578
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DRAWINGGROUP
		{
			// Token: 0x04002872 RID: 10354
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002873 RID: 10355
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002874 RID: 10356
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x04002875 RID: 10357
			[FieldOffset(16)]
			internal uint ChildrenSize;

			// Token: 0x04002876 RID: 10358
			[FieldOffset(20)]
			internal DUCE.ResourceHandle hClipGeometry;

			// Token: 0x04002877 RID: 10359
			[FieldOffset(24)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x04002878 RID: 10360
			[FieldOffset(28)]
			internal DUCE.ResourceHandle hOpacityMask;

			// Token: 0x04002879 RID: 10361
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x0400287A RID: 10362
			[FieldOffset(36)]
			internal DUCE.ResourceHandle hGuidelineSet;

			// Token: 0x0400287B RID: 10363
			[FieldOffset(40)]
			internal EdgeMode EdgeMode;

			// Token: 0x0400287C RID: 10364
			[FieldOffset(44)]
			internal BitmapScalingMode bitmapScalingMode;

			// Token: 0x0400287D RID: 10365
			[FieldOffset(48)]
			internal ClearTypeHint ClearTypeHint;
		}

		// Token: 0x0200062C RID: 1580
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DRAWINGIMAGE
		{
			// Token: 0x04002880 RID: 10368
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002881 RID: 10369
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002882 RID: 10370
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hDrawing;
		}

		// Token: 0x02000631 RID: 1585
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_ELLIPSEGEOMETRY
		{
			// Token: 0x04002890 RID: 10384
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002891 RID: 10385
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002892 RID: 10386
			[FieldOffset(8)]
			internal double RadiusX;

			// Token: 0x04002893 RID: 10387
			[FieldOffset(16)]
			internal double RadiusY;

			// Token: 0x04002894 RID: 10388
			[FieldOffset(24)]
			internal Point Center;

			// Token: 0x04002895 RID: 10389
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002896 RID: 10390
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hRadiusXAnimations;

			// Token: 0x04002897 RID: 10391
			[FieldOffset(48)]
			internal DUCE.ResourceHandle hRadiusYAnimations;

			// Token: 0x04002898 RID: 10392
			[FieldOffset(52)]
			internal DUCE.ResourceHandle hCenterAnimations;
		}

		// Token: 0x0200064E RID: 1614
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_GEOMETRYDRAWING
		{
			// Token: 0x040028DF RID: 10463
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040028E0 RID: 10464
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040028E1 RID: 10465
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hBrush;

			// Token: 0x040028E2 RID: 10466
			[FieldOffset(12)]
			internal DUCE.ResourceHandle hPen;

			// Token: 0x040028E3 RID: 10467
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hGeometry;
		}

		// Token: 0x0200064F RID: 1615
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_GEOMETRYGROUP
		{
			// Token: 0x040028E4 RID: 10468
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040028E5 RID: 10469
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040028E6 RID: 10470
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x040028E7 RID: 10471
			[FieldOffset(12)]
			internal FillRule FillRule;

			// Token: 0x040028E8 RID: 10472
			[FieldOffset(16)]
			internal uint ChildrenSize;
		}

		// Token: 0x02000656 RID: 1622
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_GLYPHRUN_CREATE
		{
			// Token: 0x04002902 RID: 10498
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002903 RID: 10499
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002904 RID: 10500
			[FieldOffset(8)]
			internal ulong pIDWriteFont;

			// Token: 0x04002905 RID: 10501
			[FieldOffset(16)]
			internal ushort GlyphRunFlags;

			// Token: 0x04002906 RID: 10502
			[FieldOffset(20)]
			internal MilPoint2F Origin;

			// Token: 0x04002907 RID: 10503
			[FieldOffset(28)]
			internal float MuSize;

			// Token: 0x04002908 RID: 10504
			[FieldOffset(32)]
			internal Rect ManagedBounds;

			// Token: 0x04002909 RID: 10505
			[FieldOffset(64)]
			internal ushort GlyphCount;

			// Token: 0x0400290A RID: 10506
			[FieldOffset(68)]
			internal ushort BidiLevel;

			// Token: 0x0400290B RID: 10507
			[FieldOffset(72)]
			internal ushort DWriteTextMeasuringMethod;

			// Token: 0x0400290C RID: 10508
			[FieldOffset(75)]
			private byte BYTEPacking0;
		}

		// Token: 0x02000657 RID: 1623
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_GLYPHRUNDRAWING
		{
			// Token: 0x0400290D RID: 10509
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400290E RID: 10510
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400290F RID: 10511
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hGlyphRun;

			// Token: 0x04002910 RID: 10512
			[FieldOffset(12)]
			internal DUCE.ResourceHandle hForegroundBrush;
		}

		// Token: 0x02000662 RID: 1634
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_GUIDELINESET
		{
			// Token: 0x0400293E RID: 10558
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400293F RID: 10559
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002940 RID: 10560
			[FieldOffset(8)]
			internal uint GuidelinesXSize;

			// Token: 0x04002941 RID: 10561
			[FieldOffset(12)]
			internal uint GuidelinesYSize;

			// Token: 0x04002942 RID: 10562
			[FieldOffset(16)]
			internal uint IsDynamic;
		}

		// Token: 0x02000669 RID: 1641
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_IMAGEBRUSH
		{
			// Token: 0x04002952 RID: 10578
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002953 RID: 10579
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002954 RID: 10580
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x04002955 RID: 10581
			[FieldOffset(16)]
			internal Rect Viewport;

			// Token: 0x04002956 RID: 10582
			[FieldOffset(48)]
			internal Rect Viewbox;

			// Token: 0x04002957 RID: 10583
			[FieldOffset(80)]
			internal double CacheInvalidationThresholdMinimum;

			// Token: 0x04002958 RID: 10584
			[FieldOffset(88)]
			internal double CacheInvalidationThresholdMaximum;

			// Token: 0x04002959 RID: 10585
			[FieldOffset(96)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x0400295A RID: 10586
			[FieldOffset(100)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x0400295B RID: 10587
			[FieldOffset(104)]
			internal DUCE.ResourceHandle hRelativeTransform;

			// Token: 0x0400295C RID: 10588
			[FieldOffset(108)]
			internal BrushMappingMode ViewportUnits;

			// Token: 0x0400295D RID: 10589
			[FieldOffset(112)]
			internal BrushMappingMode ViewboxUnits;

			// Token: 0x0400295E RID: 10590
			[FieldOffset(116)]
			internal DUCE.ResourceHandle hViewportAnimations;

			// Token: 0x0400295F RID: 10591
			[FieldOffset(120)]
			internal DUCE.ResourceHandle hViewboxAnimations;

			// Token: 0x04002960 RID: 10592
			[FieldOffset(124)]
			internal Stretch Stretch;

			// Token: 0x04002961 RID: 10593
			[FieldOffset(128)]
			internal TileMode TileMode;

			// Token: 0x04002962 RID: 10594
			[FieldOffset(132)]
			internal AlignmentX AlignmentX;

			// Token: 0x04002963 RID: 10595
			[FieldOffset(136)]
			internal AlignmentY AlignmentY;

			// Token: 0x04002964 RID: 10596
			[FieldOffset(140)]
			internal CachingHint CachingHint;

			// Token: 0x04002965 RID: 10597
			[FieldOffset(144)]
			internal DUCE.ResourceHandle hImageSource;
		}

		// Token: 0x0200066A RID: 1642
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_IMAGEDRAWING
		{
			// Token: 0x04002966 RID: 10598
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002967 RID: 10599
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002968 RID: 10600
			[FieldOffset(8)]
			internal Rect Rect;

			// Token: 0x04002969 RID: 10601
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hImageSource;

			// Token: 0x0400296A RID: 10602
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hRectAnimations;
		}

		// Token: 0x02000671 RID: 1649
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_LINEARGRADIENTBRUSH
		{
			// Token: 0x04002985 RID: 10629
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002986 RID: 10630
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002987 RID: 10631
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x04002988 RID: 10632
			[FieldOffset(16)]
			internal Point StartPoint;

			// Token: 0x04002989 RID: 10633
			[FieldOffset(32)]
			internal Point EndPoint;

			// Token: 0x0400298A RID: 10634
			[FieldOffset(48)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x0400298B RID: 10635
			[FieldOffset(52)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x0400298C RID: 10636
			[FieldOffset(56)]
			internal DUCE.ResourceHandle hRelativeTransform;

			// Token: 0x0400298D RID: 10637
			[FieldOffset(60)]
			internal ColorInterpolationMode ColorInterpolationMode;

			// Token: 0x0400298E RID: 10638
			[FieldOffset(64)]
			internal BrushMappingMode MappingMode;

			// Token: 0x0400298F RID: 10639
			[FieldOffset(68)]
			internal GradientSpreadMethod SpreadMethod;

			// Token: 0x04002990 RID: 10640
			[FieldOffset(72)]
			internal uint GradientStopsSize;

			// Token: 0x04002991 RID: 10641
			[FieldOffset(76)]
			internal DUCE.ResourceHandle hStartPointAnimations;

			// Token: 0x04002992 RID: 10642
			[FieldOffset(80)]
			internal DUCE.ResourceHandle hEndPointAnimations;
		}

		// Token: 0x02000672 RID: 1650
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MIL_GRADIENTSTOP
		{
			// Token: 0x04002993 RID: 10643
			[FieldOffset(0)]
			internal double Position;

			// Token: 0x04002994 RID: 10644
			[FieldOffset(8)]
			internal MilColorF Color;
		}

		// Token: 0x02000674 RID: 1652
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_LINEGEOMETRY
		{
			// Token: 0x04002999 RID: 10649
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400299A RID: 10650
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400299B RID: 10651
			[FieldOffset(8)]
			internal Point StartPoint;

			// Token: 0x0400299C RID: 10652
			[FieldOffset(24)]
			internal Point EndPoint;

			// Token: 0x0400299D RID: 10653
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x0400299E RID: 10654
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hStartPointAnimations;

			// Token: 0x0400299F RID: 10655
			[FieldOffset(48)]
			internal DUCE.ResourceHandle hEndPointAnimations;
		}

		// Token: 0x02000675 RID: 1653
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_MATRIXTRANSFORM
		{
			// Token: 0x040029A0 RID: 10656
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040029A1 RID: 10657
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040029A2 RID: 10658
			[FieldOffset(8)]
			internal MilMatrix3x2D Matrix;

			// Token: 0x040029A3 RID: 10659
			[FieldOffset(56)]
			internal DUCE.ResourceHandle hMatrixAnimations;
		}

		// Token: 0x02000681 RID: 1665
		internal class ShareableDUCEMultiChannelResource
		{
			// Token: 0x04002A01 RID: 10753
			public DUCE.MultiChannelResource _duceResource;
		}

		// Token: 0x0200068F RID: 1679
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PATHGEOMETRY
		{
			// Token: 0x04002A33 RID: 10803
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002A34 RID: 10804
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002A35 RID: 10805
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002A36 RID: 10806
			[FieldOffset(12)]
			internal FillRule FillRule;

			// Token: 0x04002A37 RID: 10807
			[FieldOffset(16)]
			internal uint FiguresSize;
		}

		// Token: 0x02000695 RID: 1685
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PEN
		{
			// Token: 0x04002A4D RID: 10829
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002A4E RID: 10830
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002A4F RID: 10831
			[FieldOffset(8)]
			internal double Thickness;

			// Token: 0x04002A50 RID: 10832
			[FieldOffset(16)]
			internal double MiterLimit;

			// Token: 0x04002A51 RID: 10833
			[FieldOffset(24)]
			internal DUCE.ResourceHandle hBrush;

			// Token: 0x04002A52 RID: 10834
			[FieldOffset(28)]
			internal DUCE.ResourceHandle hThicknessAnimations;

			// Token: 0x04002A53 RID: 10835
			[FieldOffset(32)]
			internal PenLineCap StartLineCap;

			// Token: 0x04002A54 RID: 10836
			[FieldOffset(36)]
			internal PenLineCap EndLineCap;

			// Token: 0x04002A55 RID: 10837
			[FieldOffset(40)]
			internal PenLineCap DashCap;

			// Token: 0x04002A56 RID: 10838
			[FieldOffset(44)]
			internal PenLineJoin LineJoin;

			// Token: 0x04002A57 RID: 10839
			[FieldOffset(48)]
			internal DUCE.ResourceHandle hDashStyle;
		}

		// Token: 0x0200069B RID: 1691
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_RADIALGRADIENTBRUSH
		{
			// Token: 0x04002A81 RID: 10881
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002A82 RID: 10882
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002A83 RID: 10883
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x04002A84 RID: 10884
			[FieldOffset(16)]
			internal Point Center;

			// Token: 0x04002A85 RID: 10885
			[FieldOffset(32)]
			internal double RadiusX;

			// Token: 0x04002A86 RID: 10886
			[FieldOffset(40)]
			internal double RadiusY;

			// Token: 0x04002A87 RID: 10887
			[FieldOffset(48)]
			internal Point GradientOrigin;

			// Token: 0x04002A88 RID: 10888
			[FieldOffset(64)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x04002A89 RID: 10889
			[FieldOffset(68)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002A8A RID: 10890
			[FieldOffset(72)]
			internal DUCE.ResourceHandle hRelativeTransform;

			// Token: 0x04002A8B RID: 10891
			[FieldOffset(76)]
			internal ColorInterpolationMode ColorInterpolationMode;

			// Token: 0x04002A8C RID: 10892
			[FieldOffset(80)]
			internal BrushMappingMode MappingMode;

			// Token: 0x04002A8D RID: 10893
			[FieldOffset(84)]
			internal GradientSpreadMethod SpreadMethod;

			// Token: 0x04002A8E RID: 10894
			[FieldOffset(88)]
			internal uint GradientStopsSize;

			// Token: 0x04002A8F RID: 10895
			[FieldOffset(92)]
			internal DUCE.ResourceHandle hCenterAnimations;

			// Token: 0x04002A90 RID: 10896
			[FieldOffset(96)]
			internal DUCE.ResourceHandle hRadiusXAnimations;

			// Token: 0x04002A91 RID: 10897
			[FieldOffset(100)]
			internal DUCE.ResourceHandle hRadiusYAnimations;

			// Token: 0x04002A92 RID: 10898
			[FieldOffset(104)]
			internal DUCE.ResourceHandle hGradientOriginAnimations;
		}

		// Token: 0x0200069C RID: 1692
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_RECTANGLEGEOMETRY
		{
			// Token: 0x04002A93 RID: 10899
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002A94 RID: 10900
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002A95 RID: 10901
			[FieldOffset(8)]
			internal double RadiusX;

			// Token: 0x04002A96 RID: 10902
			[FieldOffset(16)]
			internal double RadiusY;

			// Token: 0x04002A97 RID: 10903
			[FieldOffset(24)]
			internal Rect Rect;

			// Token: 0x04002A98 RID: 10904
			[FieldOffset(56)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002A99 RID: 10905
			[FieldOffset(60)]
			internal DUCE.ResourceHandle hRadiusXAnimations;

			// Token: 0x04002A9A RID: 10906
			[FieldOffset(64)]
			internal DUCE.ResourceHandle hRadiusYAnimations;

			// Token: 0x04002A9B RID: 10907
			[FieldOffset(68)]
			internal DUCE.ResourceHandle hRectAnimations;
		}

		// Token: 0x020006A1 RID: 1697
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_RENDERDATA
		{
			// Token: 0x04002AA5 RID: 10917
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002AA6 RID: 10918
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002AA7 RID: 10919
			[FieldOffset(8)]
			internal uint cbData;
		}

		// Token: 0x020006C2 RID: 1730
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_ROTATETRANSFORM
		{
			// Token: 0x04002B07 RID: 11015
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B08 RID: 11016
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B09 RID: 11017
			[FieldOffset(8)]
			internal double Angle;

			// Token: 0x04002B0A RID: 11018
			[FieldOffset(16)]
			internal double CenterX;

			// Token: 0x04002B0B RID: 11019
			[FieldOffset(24)]
			internal double CenterY;

			// Token: 0x04002B0C RID: 11020
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hAngleAnimations;

			// Token: 0x04002B0D RID: 11021
			[FieldOffset(36)]
			internal DUCE.ResourceHandle hCenterXAnimations;

			// Token: 0x04002B0E RID: 11022
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hCenterYAnimations;
		}

		// Token: 0x020006C4 RID: 1732
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SCALETRANSFORM
		{
			// Token: 0x04002B11 RID: 11025
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B12 RID: 11026
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B13 RID: 11027
			[FieldOffset(8)]
			internal double ScaleX;

			// Token: 0x04002B14 RID: 11028
			[FieldOffset(16)]
			internal double ScaleY;

			// Token: 0x04002B15 RID: 11029
			[FieldOffset(24)]
			internal double CenterX;

			// Token: 0x04002B16 RID: 11030
			[FieldOffset(32)]
			internal double CenterY;

			// Token: 0x04002B17 RID: 11031
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hScaleXAnimations;

			// Token: 0x04002B18 RID: 11032
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hScaleYAnimations;

			// Token: 0x04002B19 RID: 11033
			[FieldOffset(48)]
			internal DUCE.ResourceHandle hCenterXAnimations;

			// Token: 0x04002B1A RID: 11034
			[FieldOffset(52)]
			internal DUCE.ResourceHandle hCenterYAnimations;
		}

		// Token: 0x020006C6 RID: 1734
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SKEWTRANSFORM
		{
			// Token: 0x04002B24 RID: 11044
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B25 RID: 11045
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B26 RID: 11046
			[FieldOffset(8)]
			internal double AngleX;

			// Token: 0x04002B27 RID: 11047
			[FieldOffset(16)]
			internal double AngleY;

			// Token: 0x04002B28 RID: 11048
			[FieldOffset(24)]
			internal double CenterX;

			// Token: 0x04002B29 RID: 11049
			[FieldOffset(32)]
			internal double CenterY;

			// Token: 0x04002B2A RID: 11050
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hAngleXAnimations;

			// Token: 0x04002B2B RID: 11051
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hAngleYAnimations;

			// Token: 0x04002B2C RID: 11052
			[FieldOffset(48)]
			internal DUCE.ResourceHandle hCenterXAnimations;

			// Token: 0x04002B2D RID: 11053
			[FieldOffset(52)]
			internal DUCE.ResourceHandle hCenterYAnimations;
		}

		// Token: 0x020006CA RID: 1738
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SOLIDCOLORBRUSH
		{
			// Token: 0x04002B34 RID: 11060
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B35 RID: 11061
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B36 RID: 11062
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x04002B37 RID: 11063
			[FieldOffset(16)]
			internal MilColorF Color;

			// Token: 0x04002B38 RID: 11064
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x04002B39 RID: 11065
			[FieldOffset(36)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002B3A RID: 11066
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hRelativeTransform;

			// Token: 0x04002B3B RID: 11067
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hColorAnimations;
		}

		// Token: 0x020006DD RID: 1757
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TRANSFORMGROUP
		{
			// Token: 0x04002B55 RID: 11093
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B56 RID: 11094
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B57 RID: 11095
			[FieldOffset(8)]
			internal uint ChildrenSize;
		}

		// Token: 0x020006DE RID: 1758
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TRANSLATETRANSFORM
		{
			// Token: 0x04002B58 RID: 11096
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B59 RID: 11097
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B5A RID: 11098
			[FieldOffset(8)]
			internal double X;

			// Token: 0x04002B5B RID: 11099
			[FieldOffset(16)]
			internal double Y;

			// Token: 0x04002B5C RID: 11100
			[FieldOffset(24)]
			internal DUCE.ResourceHandle hXAnimations;

			// Token: 0x04002B5D RID: 11101
			[FieldOffset(28)]
			internal DUCE.ResourceHandle hYAnimations;
		}

		// Token: 0x020006DF RID: 1759
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VIDEODRAWING
		{
			// Token: 0x04002B5E RID: 11102
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B5F RID: 11103
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B60 RID: 11104
			[FieldOffset(8)]
			internal Rect Rect;

			// Token: 0x04002B61 RID: 11105
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hPlayer;

			// Token: 0x04002B62 RID: 11106
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hRectAnimations;
		}

		// Token: 0x020006E1 RID: 1761
		internal struct Map<ValueType>
		{
			// Token: 0x06004442 RID: 17474 RVA: 0x0016CE23 File Offset: 0x0016B423
			public bool IsEmpty()
			{
				return this._first._key == null && this._others == null;
			}

			// Token: 0x06004443 RID: 17475 RVA: 0x0016CE40 File Offset: 0x0016B440
			private int Find(object key)
			{
				int result = -2;
				if (this._first._key != null)
				{
					if (this._first._key == key)
					{
						result = -1;
					}
					else if (this._others != null)
					{
						for (int i = 0; i < this._others.Count; i++)
						{
							if (this._others[i]._key == key)
							{
								result = i;
								break;
							}
						}
					}
				}
				return result;
			}

			// Token: 0x06004444 RID: 17476 RVA: 0x0016CEA8 File Offset: 0x0016B4A8
			public void Set(object key, ValueType value)
			{
				int num = this.Find(key);
				if (num == -1)
				{
					this._first._value = value;
					return;
				}
				if (num != -2)
				{
					this._others[num] = new DUCE.Map<ValueType>.Entry(key, value);
					return;
				}
				if (this._first._key == null)
				{
					this._first = new DUCE.Map<ValueType>.Entry(key, value);
					return;
				}
				if (this._others == null)
				{
					this._others = new List<DUCE.Map<ValueType>.Entry>(2);
				}
				this._others.Add(new DUCE.Map<ValueType>.Entry(key, value));
			}

			// Token: 0x06004445 RID: 17477 RVA: 0x0016CF28 File Offset: 0x0016B528
			public bool Remove(object key)
			{
				int num = this.Find(key);
				if (num == -1)
				{
					if (this._others != null)
					{
						int num2 = this._others.Count - 1;
						this._first = this._others[num2];
						if (num2 == 0)
						{
							this._others = null;
						}
						else
						{
							this._others.RemoveAt(num2);
						}
					}
					else
					{
						this._first = default(DUCE.Map<ValueType>.Entry);
					}
					return true;
				}
				if (num >= 0)
				{
					if (this._others.Count == 1)
					{
						this._others = null;
					}
					else
					{
						this._others.RemoveAt(num);
					}
					return true;
				}
				return false;
			}

			// Token: 0x06004446 RID: 17478 RVA: 0x0016CFBC File Offset: 0x0016B5BC
			public bool Get(object key, out ValueType value)
			{
				int num = this.Find(key);
				value = default(ValueType);
				if (num == -1)
				{
					value = this._first._value;
					return true;
				}
				if (num >= 0)
				{
					value = this._others[num]._value;
					return true;
				}
				return false;
			}

			// Token: 0x06004447 RID: 17479 RVA: 0x0016D00D File Offset: 0x0016B60D
			public int Count()
			{
				if (this._first._key == null)
				{
					return 0;
				}
				if (this._others == null)
				{
					return 1;
				}
				return this._others.Count + 1;
			}

			// Token: 0x06004448 RID: 17480 RVA: 0x0016D035 File Offset: 0x0016B635
			public object Get(int index)
			{
				if (index >= this.Count())
				{
					return null;
				}
				if (index == 0)
				{
					return this._first._key;
				}
				return this._others[index - 1]._key;
			}

			// Token: 0x04002B64 RID: 11108
			private const int FOUND_IN_INLINE_STORAGE = -1;

			// Token: 0x04002B65 RID: 11109
			private const int NOT_FOUND = -2;

			// Token: 0x04002B66 RID: 11110
			private DUCE.Map<ValueType>.Entry _first;

			// Token: 0x04002B67 RID: 11111
			private List<DUCE.Map<ValueType>.Entry> _others;

			// Token: 0x020008BE RID: 2238
			private struct Entry
			{
				// Token: 0x0600586D RID: 22637 RVA: 0x001A97BE File Offset: 0x001A7DBE
				public Entry(object k, ValueType v)
				{
					this._key = k;
					this._value = v;
				}

				// Token: 0x04003106 RID: 12550
				public object _key;

				// Token: 0x04003107 RID: 12551
				public ValueType _value;
			}
		}

		// Token: 0x020006E7 RID: 1767
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUALBRUSH
		{
			// Token: 0x04002B85 RID: 11141
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002B86 RID: 11142
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002B87 RID: 11143
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x04002B88 RID: 11144
			[FieldOffset(16)]
			internal Rect Viewport;

			// Token: 0x04002B89 RID: 11145
			[FieldOffset(48)]
			internal Rect Viewbox;

			// Token: 0x04002B8A RID: 11146
			[FieldOffset(80)]
			internal double CacheInvalidationThresholdMinimum;

			// Token: 0x04002B8B RID: 11147
			[FieldOffset(88)]
			internal double CacheInvalidationThresholdMaximum;

			// Token: 0x04002B8C RID: 11148
			[FieldOffset(96)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x04002B8D RID: 11149
			[FieldOffset(100)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x04002B8E RID: 11150
			[FieldOffset(104)]
			internal DUCE.ResourceHandle hRelativeTransform;

			// Token: 0x04002B8F RID: 11151
			[FieldOffset(108)]
			internal BrushMappingMode ViewportUnits;

			// Token: 0x04002B90 RID: 11152
			[FieldOffset(112)]
			internal BrushMappingMode ViewboxUnits;

			// Token: 0x04002B91 RID: 11153
			[FieldOffset(116)]
			internal DUCE.ResourceHandle hViewportAnimations;

			// Token: 0x04002B92 RID: 11154
			[FieldOffset(120)]
			internal DUCE.ResourceHandle hViewboxAnimations;

			// Token: 0x04002B93 RID: 11155
			[FieldOffset(124)]
			internal Stretch Stretch;

			// Token: 0x04002B94 RID: 11156
			[FieldOffset(128)]
			internal TileMode TileMode;

			// Token: 0x04002B95 RID: 11157
			[FieldOffset(132)]
			internal AlignmentX AlignmentX;

			// Token: 0x04002B96 RID: 11158
			[FieldOffset(136)]
			internal AlignmentY AlignmentY;

			// Token: 0x04002B97 RID: 11159
			[FieldOffset(140)]
			internal CachingHint CachingHint;

			// Token: 0x04002B98 RID: 11160
			[FieldOffset(144)]
			internal DUCE.ResourceHandle hVisual;
		}

		// Token: 0x020006FC RID: 1788
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_AMBIENTLIGHT
		{
			// Token: 0x04002BBF RID: 11199
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002BC0 RID: 11200
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002BC1 RID: 11201
			[FieldOffset(8)]
			internal MilColorF color;

			// Token: 0x04002BC2 RID: 11202
			[FieldOffset(24)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002BC3 RID: 11203
			[FieldOffset(28)]
			internal DUCE.ResourceHandle hColorAnimations;
		}

		// Token: 0x020006FF RID: 1791
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_AXISANGLEROTATION3D
		{
			// Token: 0x04002BCD RID: 11213
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002BCE RID: 11214
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002BCF RID: 11215
			[FieldOffset(8)]
			internal double angle;

			// Token: 0x04002BD0 RID: 11216
			[FieldOffset(16)]
			internal MilPoint3F axis;

			// Token: 0x04002BD1 RID: 11217
			[FieldOffset(28)]
			internal DUCE.ResourceHandle hAxisAnimations;

			// Token: 0x04002BD2 RID: 11218
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hAngleAnimations;
		}

		// Token: 0x02000704 RID: 1796
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DIFFUSEMATERIAL
		{
			// Token: 0x04002BDE RID: 11230
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002BDF RID: 11231
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002BE0 RID: 11232
			[FieldOffset(8)]
			internal MilColorF color;

			// Token: 0x04002BE1 RID: 11233
			[FieldOffset(24)]
			internal MilColorF ambientColor;

			// Token: 0x04002BE2 RID: 11234
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hbrush;
		}

		// Token: 0x02000706 RID: 1798
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DIRECTIONALLIGHT
		{
			// Token: 0x04002BE6 RID: 11238
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002BE7 RID: 11239
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002BE8 RID: 11240
			[FieldOffset(8)]
			internal MilColorF color;

			// Token: 0x04002BE9 RID: 11241
			[FieldOffset(24)]
			internal MilPoint3F direction;

			// Token: 0x04002BEA RID: 11242
			[FieldOffset(36)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002BEB RID: 11243
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hColorAnimations;

			// Token: 0x04002BEC RID: 11244
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hDirectionAnimations;
		}

		// Token: 0x02000708 RID: 1800
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_EMISSIVEMATERIAL
		{
			// Token: 0x04002BF2 RID: 11250
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002BF3 RID: 11251
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002BF4 RID: 11252
			[FieldOffset(8)]
			internal MilColorF color;

			// Token: 0x04002BF5 RID: 11253
			[FieldOffset(24)]
			internal DUCE.ResourceHandle hbrush;
		}

		// Token: 0x0200070C RID: 1804
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_GEOMETRYMODEL3D
		{
			// Token: 0x04002BFF RID: 11263
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C00 RID: 11264
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C01 RID: 11265
			[FieldOffset(8)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002C02 RID: 11266
			[FieldOffset(12)]
			internal DUCE.ResourceHandle hgeometry;

			// Token: 0x04002C03 RID: 11267
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hmaterial;

			// Token: 0x04002C04 RID: 11268
			[FieldOffset(20)]
			internal DUCE.ResourceHandle hbackMaterial;
		}

		// Token: 0x02000710 RID: 1808
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_MATERIALGROUP
		{
			// Token: 0x04002C0E RID: 11278
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C0F RID: 11279
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C10 RID: 11280
			[FieldOffset(8)]
			internal uint ChildrenSize;
		}

		// Token: 0x02000712 RID: 1810
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_MATRIXCAMERA
		{
			// Token: 0x04002C16 RID: 11286
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C17 RID: 11287
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C18 RID: 11288
			[FieldOffset(8)]
			internal D3DMATRIX viewMatrix;

			// Token: 0x04002C19 RID: 11289
			[FieldOffset(72)]
			internal D3DMATRIX projectionMatrix;

			// Token: 0x04002C1A RID: 11290
			[FieldOffset(136)]
			internal DUCE.ResourceHandle htransform;
		}

		// Token: 0x02000713 RID: 1811
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_MATRIXTRANSFORM3D
		{
			// Token: 0x04002C1B RID: 11291
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C1C RID: 11292
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C1D RID: 11293
			[FieldOffset(8)]
			internal D3DMATRIX matrix;
		}

		// Token: 0x02000714 RID: 1812
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_MESHGEOMETRY3D
		{
			// Token: 0x04002C1E RID: 11294
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C1F RID: 11295
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C20 RID: 11296
			[FieldOffset(8)]
			internal uint PositionsSize;

			// Token: 0x04002C21 RID: 11297
			[FieldOffset(12)]
			internal uint NormalsSize;

			// Token: 0x04002C22 RID: 11298
			[FieldOffset(16)]
			internal uint TextureCoordinatesSize;

			// Token: 0x04002C23 RID: 11299
			[FieldOffset(20)]
			internal uint TriangleIndicesSize;
		}

		// Token: 0x02000717 RID: 1815
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_MODEL3DGROUP
		{
			// Token: 0x04002C2D RID: 11309
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C2E RID: 11310
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C2F RID: 11311
			[FieldOffset(8)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002C30 RID: 11312
			[FieldOffset(12)]
			internal uint ChildrenSize;
		}

		// Token: 0x0200071E RID: 1822
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_ORTHOGRAPHICCAMERA
		{
			// Token: 0x04002C44 RID: 11332
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C45 RID: 11333
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C46 RID: 11334
			[FieldOffset(8)]
			internal double nearPlaneDistance;

			// Token: 0x04002C47 RID: 11335
			[FieldOffset(16)]
			internal double farPlaneDistance;

			// Token: 0x04002C48 RID: 11336
			[FieldOffset(24)]
			internal double width;

			// Token: 0x04002C49 RID: 11337
			[FieldOffset(32)]
			internal MilPoint3F position;

			// Token: 0x04002C4A RID: 11338
			[FieldOffset(44)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002C4B RID: 11339
			[FieldOffset(48)]
			internal MilPoint3F lookDirection;

			// Token: 0x04002C4C RID: 11340
			[FieldOffset(60)]
			internal DUCE.ResourceHandle hNearPlaneDistanceAnimations;

			// Token: 0x04002C4D RID: 11341
			[FieldOffset(64)]
			internal MilPoint3F upDirection;

			// Token: 0x04002C4E RID: 11342
			[FieldOffset(76)]
			internal DUCE.ResourceHandle hFarPlaneDistanceAnimations;

			// Token: 0x04002C4F RID: 11343
			[FieldOffset(80)]
			internal DUCE.ResourceHandle hPositionAnimations;

			// Token: 0x04002C50 RID: 11344
			[FieldOffset(84)]
			internal DUCE.ResourceHandle hLookDirectionAnimations;

			// Token: 0x04002C51 RID: 11345
			[FieldOffset(88)]
			internal DUCE.ResourceHandle hUpDirectionAnimations;

			// Token: 0x04002C52 RID: 11346
			[FieldOffset(92)]
			internal DUCE.ResourceHandle hWidthAnimations;
		}

		// Token: 0x02000720 RID: 1824
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PERSPECTIVECAMERA
		{
			// Token: 0x04002C56 RID: 11350
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C57 RID: 11351
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C58 RID: 11352
			[FieldOffset(8)]
			internal double nearPlaneDistance;

			// Token: 0x04002C59 RID: 11353
			[FieldOffset(16)]
			internal double farPlaneDistance;

			// Token: 0x04002C5A RID: 11354
			[FieldOffset(24)]
			internal double fieldOfView;

			// Token: 0x04002C5B RID: 11355
			[FieldOffset(32)]
			internal MilPoint3F position;

			// Token: 0x04002C5C RID: 11356
			[FieldOffset(44)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002C5D RID: 11357
			[FieldOffset(48)]
			internal MilPoint3F lookDirection;

			// Token: 0x04002C5E RID: 11358
			[FieldOffset(60)]
			internal DUCE.ResourceHandle hNearPlaneDistanceAnimations;

			// Token: 0x04002C5F RID: 11359
			[FieldOffset(64)]
			internal MilPoint3F upDirection;

			// Token: 0x04002C60 RID: 11360
			[FieldOffset(76)]
			internal DUCE.ResourceHandle hFarPlaneDistanceAnimations;

			// Token: 0x04002C61 RID: 11361
			[FieldOffset(80)]
			internal DUCE.ResourceHandle hPositionAnimations;

			// Token: 0x04002C62 RID: 11362
			[FieldOffset(84)]
			internal DUCE.ResourceHandle hLookDirectionAnimations;

			// Token: 0x04002C63 RID: 11363
			[FieldOffset(88)]
			internal DUCE.ResourceHandle hUpDirectionAnimations;

			// Token: 0x04002C64 RID: 11364
			[FieldOffset(92)]
			internal DUCE.ResourceHandle hFieldOfViewAnimations;
		}

		// Token: 0x02000724 RID: 1828
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_POINTLIGHT
		{
			// Token: 0x04002C74 RID: 11380
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C75 RID: 11381
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C76 RID: 11382
			[FieldOffset(8)]
			internal MilColorF color;

			// Token: 0x04002C77 RID: 11383
			[FieldOffset(24)]
			internal double range;

			// Token: 0x04002C78 RID: 11384
			[FieldOffset(32)]
			internal double constantAttenuation;

			// Token: 0x04002C79 RID: 11385
			[FieldOffset(40)]
			internal double linearAttenuation;

			// Token: 0x04002C7A RID: 11386
			[FieldOffset(48)]
			internal double quadraticAttenuation;

			// Token: 0x04002C7B RID: 11387
			[FieldOffset(56)]
			internal MilPoint3F position;

			// Token: 0x04002C7C RID: 11388
			[FieldOffset(68)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002C7D RID: 11389
			[FieldOffset(72)]
			internal DUCE.ResourceHandle hColorAnimations;

			// Token: 0x04002C7E RID: 11390
			[FieldOffset(76)]
			internal DUCE.ResourceHandle hPositionAnimations;

			// Token: 0x04002C7F RID: 11391
			[FieldOffset(80)]
			internal DUCE.ResourceHandle hRangeAnimations;

			// Token: 0x04002C80 RID: 11392
			[FieldOffset(84)]
			internal DUCE.ResourceHandle hConstantAttenuationAnimations;

			// Token: 0x04002C81 RID: 11393
			[FieldOffset(88)]
			internal DUCE.ResourceHandle hLinearAttenuationAnimations;

			// Token: 0x04002C82 RID: 11394
			[FieldOffset(92)]
			internal DUCE.ResourceHandle hQuadraticAttenuationAnimations;
		}

		// Token: 0x02000725 RID: 1829
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_QUATERNIONROTATION3D
		{
			// Token: 0x04002C83 RID: 11395
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002C84 RID: 11396
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002C85 RID: 11397
			[FieldOffset(8)]
			internal MilQuaternionF quaternion;

			// Token: 0x04002C86 RID: 11398
			[FieldOffset(24)]
			internal DUCE.ResourceHandle hQuaternionAnimations;
		}

		// Token: 0x0200072A RID: 1834
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_ROTATETRANSFORM3D
		{
			// Token: 0x04002CA3 RID: 11427
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002CA4 RID: 11428
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002CA5 RID: 11429
			[FieldOffset(8)]
			internal double centerX;

			// Token: 0x04002CA6 RID: 11430
			[FieldOffset(16)]
			internal double centerY;

			// Token: 0x04002CA7 RID: 11431
			[FieldOffset(24)]
			internal double centerZ;

			// Token: 0x04002CA8 RID: 11432
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hCenterXAnimations;

			// Token: 0x04002CA9 RID: 11433
			[FieldOffset(36)]
			internal DUCE.ResourceHandle hCenterYAnimations;

			// Token: 0x04002CAA RID: 11434
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hCenterZAnimations;

			// Token: 0x04002CAB RID: 11435
			[FieldOffset(44)]
			internal DUCE.ResourceHandle hrotation;
		}

		// Token: 0x0200072C RID: 1836
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SCALETRANSFORM3D
		{
			// Token: 0x04002CBF RID: 11455
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002CC0 RID: 11456
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002CC1 RID: 11457
			[FieldOffset(8)]
			internal double scaleX;

			// Token: 0x04002CC2 RID: 11458
			[FieldOffset(16)]
			internal double scaleY;

			// Token: 0x04002CC3 RID: 11459
			[FieldOffset(24)]
			internal double scaleZ;

			// Token: 0x04002CC4 RID: 11460
			[FieldOffset(32)]
			internal double centerX;

			// Token: 0x04002CC5 RID: 11461
			[FieldOffset(40)]
			internal double centerY;

			// Token: 0x04002CC6 RID: 11462
			[FieldOffset(48)]
			internal double centerZ;

			// Token: 0x04002CC7 RID: 11463
			[FieldOffset(56)]
			internal DUCE.ResourceHandle hScaleXAnimations;

			// Token: 0x04002CC8 RID: 11464
			[FieldOffset(60)]
			internal DUCE.ResourceHandle hScaleYAnimations;

			// Token: 0x04002CC9 RID: 11465
			[FieldOffset(64)]
			internal DUCE.ResourceHandle hScaleZAnimations;

			// Token: 0x04002CCA RID: 11466
			[FieldOffset(68)]
			internal DUCE.ResourceHandle hCenterXAnimations;

			// Token: 0x04002CCB RID: 11467
			[FieldOffset(72)]
			internal DUCE.ResourceHandle hCenterYAnimations;

			// Token: 0x04002CCC RID: 11468
			[FieldOffset(76)]
			internal DUCE.ResourceHandle hCenterZAnimations;
		}

		// Token: 0x0200072E RID: 1838
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SPECULARMATERIAL
		{
			// Token: 0x04002CD4 RID: 11476
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002CD5 RID: 11477
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002CD6 RID: 11478
			[FieldOffset(8)]
			internal MilColorF color;

			// Token: 0x04002CD7 RID: 11479
			[FieldOffset(24)]
			internal double specularPower;

			// Token: 0x04002CD8 RID: 11480
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hbrush;
		}

		// Token: 0x02000730 RID: 1840
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SPOTLIGHT
		{
			// Token: 0x04002CE0 RID: 11488
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002CE1 RID: 11489
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002CE2 RID: 11490
			[FieldOffset(8)]
			internal MilColorF color;

			// Token: 0x04002CE3 RID: 11491
			[FieldOffset(24)]
			internal double range;

			// Token: 0x04002CE4 RID: 11492
			[FieldOffset(32)]
			internal double constantAttenuation;

			// Token: 0x04002CE5 RID: 11493
			[FieldOffset(40)]
			internal double linearAttenuation;

			// Token: 0x04002CE6 RID: 11494
			[FieldOffset(48)]
			internal double quadraticAttenuation;

			// Token: 0x04002CE7 RID: 11495
			[FieldOffset(56)]
			internal double outerConeAngle;

			// Token: 0x04002CE8 RID: 11496
			[FieldOffset(64)]
			internal double innerConeAngle;

			// Token: 0x04002CE9 RID: 11497
			[FieldOffset(72)]
			internal MilPoint3F position;

			// Token: 0x04002CEA RID: 11498
			[FieldOffset(84)]
			internal DUCE.ResourceHandle htransform;

			// Token: 0x04002CEB RID: 11499
			[FieldOffset(88)]
			internal MilPoint3F direction;

			// Token: 0x04002CEC RID: 11500
			[FieldOffset(100)]
			internal DUCE.ResourceHandle hColorAnimations;

			// Token: 0x04002CED RID: 11501
			[FieldOffset(104)]
			internal DUCE.ResourceHandle hPositionAnimations;

			// Token: 0x04002CEE RID: 11502
			[FieldOffset(108)]
			internal DUCE.ResourceHandle hRangeAnimations;

			// Token: 0x04002CEF RID: 11503
			[FieldOffset(112)]
			internal DUCE.ResourceHandle hConstantAttenuationAnimations;

			// Token: 0x04002CF0 RID: 11504
			[FieldOffset(116)]
			internal DUCE.ResourceHandle hLinearAttenuationAnimations;

			// Token: 0x04002CF1 RID: 11505
			[FieldOffset(120)]
			internal DUCE.ResourceHandle hQuadraticAttenuationAnimations;

			// Token: 0x04002CF2 RID: 11506
			[FieldOffset(124)]
			internal DUCE.ResourceHandle hDirectionAnimations;

			// Token: 0x04002CF3 RID: 11507
			[FieldOffset(128)]
			internal DUCE.ResourceHandle hOuterConeAngleAnimations;

			// Token: 0x04002CF4 RID: 11508
			[FieldOffset(132)]
			internal DUCE.ResourceHandle hInnerConeAngleAnimations;
		}

		// Token: 0x02000733 RID: 1843
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TRANSFORM3DGROUP
		{
			// Token: 0x04002CFD RID: 11517
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002CFE RID: 11518
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002CFF RID: 11519
			[FieldOffset(8)]
			internal uint ChildrenSize;
		}

		// Token: 0x02000735 RID: 1845
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TRANSLATETRANSFORM3D
		{
			// Token: 0x04002D0A RID: 11530
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002D0B RID: 11531
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002D0C RID: 11532
			[FieldOffset(8)]
			internal double offsetX;

			// Token: 0x04002D0D RID: 11533
			[FieldOffset(16)]
			internal double offsetY;

			// Token: 0x04002D0E RID: 11534
			[FieldOffset(24)]
			internal double offsetZ;

			// Token: 0x04002D0F RID: 11535
			[FieldOffset(32)]
			internal DUCE.ResourceHandle hOffsetXAnimations;

			// Token: 0x04002D10 RID: 11536
			[FieldOffset(36)]
			internal DUCE.ResourceHandle hOffsetYAnimations;

			// Token: 0x04002D11 RID: 11537
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hOffsetZAnimations;
		}

		// Token: 0x02000738 RID: 1848
		internal static class Viewport3DVisualNode
		{
			// Token: 0x060047E9 RID: 18409 RVA: 0x00177698 File Offset: 0x00175C98
			internal unsafe static void SetCamera(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hCamera, DUCE.Channel channel)
			{
				DUCE.MILCMD_VIEWPORT3DVISUAL_SETCAMERA milcmd_VIEWPORT3DVISUAL_SETCAMERA;
				milcmd_VIEWPORT3DVISUAL_SETCAMERA.Type = MILCMD.MilCmdViewport3DVisualSetCamera;
				milcmd_VIEWPORT3DVISUAL_SETCAMERA.Handle = hCompositionNode;
				milcmd_VIEWPORT3DVISUAL_SETCAMERA.hCamera = hCamera;
				channel.SendCommand((byte*)(&milcmd_VIEWPORT3DVISUAL_SETCAMERA), sizeof(DUCE.MILCMD_VIEWPORT3DVISUAL_SETCAMERA));
			}

			// Token: 0x060047EA RID: 18410 RVA: 0x001776D0 File Offset: 0x00175CD0
			internal unsafe static void SetViewport(DUCE.ResourceHandle hCompositionNode, Rect viewport, DUCE.Channel channel)
			{
				DUCE.MILCMD_VIEWPORT3DVISUAL_SETVIEWPORT milcmd_VIEWPORT3DVISUAL_SETVIEWPORT;
				milcmd_VIEWPORT3DVISUAL_SETVIEWPORT.Type = MILCMD.MilCmdViewport3DVisualSetViewport;
				milcmd_VIEWPORT3DVISUAL_SETVIEWPORT.Handle = hCompositionNode;
				milcmd_VIEWPORT3DVISUAL_SETVIEWPORT.Viewport = viewport;
				channel.SendCommand((byte*)(&milcmd_VIEWPORT3DVISUAL_SETVIEWPORT), sizeof(DUCE.MILCMD_VIEWPORT3DVISUAL_SETVIEWPORT));
			}

			// Token: 0x060047EB RID: 18411 RVA: 0x00177708 File Offset: 0x00175D08
			internal unsafe static void Set3DChild(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hVisual3D, DUCE.Channel channel)
			{
				DUCE.MILCMD_VIEWPORT3DVISUAL_SET3DCHILD milcmd_VIEWPORT3DVISUAL_SET3DCHILD;
				milcmd_VIEWPORT3DVISUAL_SET3DCHILD.Type = MILCMD.MilCmdViewport3DVisualSet3DChild;
				milcmd_VIEWPORT3DVISUAL_SET3DCHILD.Handle = hCompositionNode;
				milcmd_VIEWPORT3DVISUAL_SET3DCHILD.hChild = hVisual3D;
				channel.SendCommand((byte*)(&milcmd_VIEWPORT3DVISUAL_SET3DCHILD), sizeof(DUCE.MILCMD_VIEWPORT3DVISUAL_SET3DCHILD));
			}
		}

		// Token: 0x02000739 RID: 1849
		internal static class Visual3DNode
		{
			// Token: 0x060047EC RID: 18412 RVA: 0x00177740 File Offset: 0x00175D40
			internal unsafe static void RemoveChild(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hChild, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL3D_REMOVECHILD milcmd_VISUAL3D_REMOVECHILD;
				milcmd_VISUAL3D_REMOVECHILD.Type = MILCMD.MilCmdVisual3DRemoveChild;
				milcmd_VISUAL3D_REMOVECHILD.Handle = hCompositionNode;
				milcmd_VISUAL3D_REMOVECHILD.hChild = hChild;
				channel.SendCommand((byte*)(&milcmd_VISUAL3D_REMOVECHILD), sizeof(DUCE.MILCMD_VISUAL3D_REMOVECHILD));
			}

			// Token: 0x060047ED RID: 18413 RVA: 0x00177778 File Offset: 0x00175D78
			internal unsafe static void RemoveAllChildren(DUCE.ResourceHandle hCompositionNode, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL3D_REMOVEALLCHILDREN milcmd_VISUAL3D_REMOVEALLCHILDREN;
				milcmd_VISUAL3D_REMOVEALLCHILDREN.Type = MILCMD.MilCmdVisual3DRemoveAllChildren;
				milcmd_VISUAL3D_REMOVEALLCHILDREN.Handle = hCompositionNode;
				channel.SendCommand((byte*)(&milcmd_VISUAL3D_REMOVEALLCHILDREN), sizeof(DUCE.MILCMD_VISUAL3D_REMOVEALLCHILDREN));
			}

			// Token: 0x060047EE RID: 18414 RVA: 0x001777A8 File Offset: 0x00175DA8
			internal unsafe static void InsertChildAt(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hChild, uint iPosition, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL3D_INSERTCHILDAT milcmd_VISUAL3D_INSERTCHILDAT;
				milcmd_VISUAL3D_INSERTCHILDAT.Type = MILCMD.MilCmdVisual3DInsertChildAt;
				milcmd_VISUAL3D_INSERTCHILDAT.Handle = hCompositionNode;
				milcmd_VISUAL3D_INSERTCHILDAT.hChild = hChild;
				milcmd_VISUAL3D_INSERTCHILDAT.index = iPosition;
				channel.SendCommand((byte*)(&milcmd_VISUAL3D_INSERTCHILDAT), sizeof(DUCE.MILCMD_VISUAL3D_INSERTCHILDAT));
			}

			// Token: 0x060047EF RID: 18415 RVA: 0x001777E8 File Offset: 0x00175DE8
			internal unsafe static void SetContent(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hContent, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL3D_SETCONTENT milcmd_VISUAL3D_SETCONTENT;
				milcmd_VISUAL3D_SETCONTENT.Type = MILCMD.MilCmdVisual3DSetContent;
				milcmd_VISUAL3D_SETCONTENT.Handle = hCompositionNode;
				milcmd_VISUAL3D_SETCONTENT.hContent = hContent;
				channel.SendCommand((byte*)(&milcmd_VISUAL3D_SETCONTENT), sizeof(DUCE.MILCMD_VISUAL3D_SETCONTENT));
			}

			// Token: 0x060047F0 RID: 18416 RVA: 0x00177820 File Offset: 0x00175E20
			internal unsafe static void SetTransform(DUCE.ResourceHandle hCompositionNode, DUCE.ResourceHandle hTransform, DUCE.Channel channel)
			{
				DUCE.MILCMD_VISUAL3D_SETTRANSFORM milcmd_VISUAL3D_SETTRANSFORM;
				milcmd_VISUAL3D_SETTRANSFORM.Type = MILCMD.MilCmdVisual3DSetTransform;
				milcmd_VISUAL3D_SETTRANSFORM.Handle = hCompositionNode;
				milcmd_VISUAL3D_SETTRANSFORM.hTransform = hTransform;
				channel.SendCommand((byte*)(&milcmd_VISUAL3D_SETTRANSFORM), sizeof(DUCE.MILCMD_VISUAL3D_SETTRANSFORM));
			}
		}

		// Token: 0x020007AB RID: 1963
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_COLORRESOURCE
		{
			// Token: 0x04002DFE RID: 11774
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002DFF RID: 11775
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002E00 RID: 11776
			[FieldOffset(8)]
			internal MilColorF Value;
		}

		// Token: 0x020007D7 RID: 2007
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DOUBLERESOURCE
		{
			// Token: 0x04002E36 RID: 11830
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002E37 RID: 11831
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002E38 RID: 11832
			[FieldOffset(8)]
			internal double Value;
		}

		// Token: 0x0200080B RID: 2059
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_MATRIXRESOURCE
		{
			// Token: 0x04002E80 RID: 11904
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002E81 RID: 11905
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002E82 RID: 11906
			[FieldOffset(8)]
			internal MilMatrix3x2D Value;
		}

		// Token: 0x02000815 RID: 2069
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_POINT3DRESOURCE
		{
			// Token: 0x04002E98 RID: 11928
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002E99 RID: 11929
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002E9A RID: 11930
			[FieldOffset(8)]
			internal MilPoint3F Value;
		}

		// Token: 0x02000817 RID: 2071
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_POINTRESOURCE
		{
			// Token: 0x04002EA2 RID: 11938
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002EA3 RID: 11939
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002EA4 RID: 11940
			[FieldOffset(8)]
			internal Point Value;
		}

		// Token: 0x0200081E RID: 2078
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_QUATERNIONRESOURCE
		{
			// Token: 0x04002EB3 RID: 11955
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002EB4 RID: 11956
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002EB5 RID: 11957
			[FieldOffset(8)]
			internal MilQuaternionF Value;
		}

		// Token: 0x02000821 RID: 2081
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_RECTRESOURCE
		{
			// Token: 0x04002EBD RID: 11965
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002EBE RID: 11966
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002EBF RID: 11967
			[FieldOffset(8)]
			internal Rect Value;
		}

		// Token: 0x02000831 RID: 2097
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SIZERESOURCE
		{
			// Token: 0x04002EEA RID: 12010
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002EEB RID: 12011
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002EEC RID: 12012
			[FieldOffset(8)]
			internal Size Value;
		}

		// Token: 0x0200084E RID: 2126
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VECTOR3DRESOURCE
		{
			// Token: 0x04002F1C RID: 12060
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04002F1D RID: 12061
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04002F1E RID: 12062
			[FieldOffset(8)]
			internal MilPoint3F Value;
		}

		// Token: 0x0200089D RID: 2205
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DOUBLEBUFFEREDBITMAP
		{
			// Token: 0x04003048 RID: 12360
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003049 RID: 12361
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400304A RID: 12362
			[FieldOffset(8)]
			internal ulong SwDoubleBufferedBitmap;

			// Token: 0x0400304B RID: 12363
			[FieldOffset(16)]
			internal uint UseBackBuffer;
		}

		// Token: 0x0200089E RID: 2206
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DOUBLEBUFFEREDBITMAP_COPYFORWARD
		{
			// Token: 0x0400304C RID: 12364
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400304D RID: 12365
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400304E RID: 12366
			[FieldOffset(8)]
			internal ulong CopyCompletedEvent;
		}

		// Token: 0x020008AA RID: 2218
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_BLUREFFECT
		{
			// Token: 0x0400307B RID: 12411
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400307C RID: 12412
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400307D RID: 12413
			[FieldOffset(8)]
			internal double Radius;

			// Token: 0x0400307E RID: 12414
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hRadiusAnimations;

			// Token: 0x0400307F RID: 12415
			[FieldOffset(20)]
			internal KernelType KernelType;

			// Token: 0x04003080 RID: 12416
			[FieldOffset(24)]
			internal RenderingBias RenderingBias;
		}

		// Token: 0x020008AD RID: 2221
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_DROPSHADOWEFFECT
		{
			// Token: 0x0400309C RID: 12444
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400309D RID: 12445
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400309E RID: 12446
			[FieldOffset(8)]
			internal double ShadowDepth;

			// Token: 0x0400309F RID: 12447
			[FieldOffset(16)]
			internal MilColorF Color;

			// Token: 0x040030A0 RID: 12448
			[FieldOffset(32)]
			internal double Direction;

			// Token: 0x040030A1 RID: 12449
			[FieldOffset(40)]
			internal double Opacity;

			// Token: 0x040030A2 RID: 12450
			[FieldOffset(48)]
			internal double BlurRadius;

			// Token: 0x040030A3 RID: 12451
			[FieldOffset(56)]
			internal DUCE.ResourceHandle hShadowDepthAnimations;

			// Token: 0x040030A4 RID: 12452
			[FieldOffset(60)]
			internal DUCE.ResourceHandle hColorAnimations;

			// Token: 0x040030A5 RID: 12453
			[FieldOffset(64)]
			internal DUCE.ResourceHandle hDirectionAnimations;

			// Token: 0x040030A6 RID: 12454
			[FieldOffset(68)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x040030A7 RID: 12455
			[FieldOffset(72)]
			internal DUCE.ResourceHandle hBlurRadiusAnimations;

			// Token: 0x040030A8 RID: 12456
			[FieldOffset(76)]
			internal RenderingBias RenderingBias;
		}

		// Token: 0x020008B1 RID: 2225
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_IMPLICITINPUTBRUSH
		{
			// Token: 0x040030B3 RID: 12467
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040030B4 RID: 12468
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040030B5 RID: 12469
			[FieldOffset(8)]
			internal double Opacity;

			// Token: 0x040030B6 RID: 12470
			[FieldOffset(16)]
			internal DUCE.ResourceHandle hOpacityAnimations;

			// Token: 0x040030B7 RID: 12471
			[FieldOffset(20)]
			internal DUCE.ResourceHandle hTransform;

			// Token: 0x040030B8 RID: 12472
			[FieldOffset(24)]
			internal DUCE.ResourceHandle hRelativeTransform;
		}

		// Token: 0x020008B4 RID: 2228
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PIXELSHADER
		{
			// Token: 0x040030CA RID: 12490
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040030CB RID: 12491
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040030CC RID: 12492
			[FieldOffset(8)]
			internal ShaderRenderMode ShaderRenderMode;

			// Token: 0x040030CD RID: 12493
			[FieldOffset(12)]
			internal uint PixelShaderBytecodeSize;

			// Token: 0x040030CE RID: 12494
			[FieldOffset(16)]
			internal uint CompileSoftwareShader;
		}

		// Token: 0x020008BB RID: 2235
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_SHADEREFFECT
		{
			// Token: 0x040030F2 RID: 12530
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x040030F3 RID: 12531
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x040030F4 RID: 12532
			[FieldOffset(8)]
			internal double TopPadding;

			// Token: 0x040030F5 RID: 12533
			[FieldOffset(16)]
			internal double BottomPadding;

			// Token: 0x040030F6 RID: 12534
			[FieldOffset(24)]
			internal double LeftPadding;

			// Token: 0x040030F7 RID: 12535
			[FieldOffset(32)]
			internal double RightPadding;

			// Token: 0x040030F8 RID: 12536
			[FieldOffset(40)]
			internal DUCE.ResourceHandle hPixelShader;

			// Token: 0x040030F9 RID: 12537
			[FieldOffset(44)]
			internal int DdxUvDdyUvRegisterIndex;

			// Token: 0x040030FA RID: 12538
			[FieldOffset(48)]
			internal uint ShaderConstantFloatRegistersSize;

			// Token: 0x040030FB RID: 12539
			[FieldOffset(52)]
			internal uint DependencyPropertyFloatValuesSize;

			// Token: 0x040030FC RID: 12540
			[FieldOffset(56)]
			internal uint ShaderConstantIntRegistersSize;

			// Token: 0x040030FD RID: 12541
			[FieldOffset(60)]
			internal uint DependencyPropertyIntValuesSize;

			// Token: 0x040030FE RID: 12542
			[FieldOffset(64)]
			internal uint ShaderConstantBoolRegistersSize;

			// Token: 0x040030FF RID: 12543
			[FieldOffset(68)]
			internal uint DependencyPropertyBoolValuesSize;

			// Token: 0x04003100 RID: 12544
			[FieldOffset(72)]
			internal uint ShaderSamplerRegistrationInfoSize;

			// Token: 0x04003101 RID: 12545
			[FieldOffset(76)]
			internal uint DependencyPropertySamplerValuesSize;
		}

		// Token: 0x020008BD RID: 2237
		private static class UnsafeNativeMethods
		{
			// Token: 0x0600585A RID: 22618
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilResource_CreateOrAddRefOnChannel(IntPtr pChannel, DUCE.ResourceType resourceType, ref DUCE.ResourceHandle hResource);

			// Token: 0x0600585B RID: 22619
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilResource_DuplicateHandle(IntPtr pSourceChannel, DUCE.ResourceHandle original, IntPtr pTargetChannel, ref DUCE.ResourceHandle duplicate);

			// Token: 0x0600585C RID: 22620
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilConnection_CreateChannel(IntPtr pTransport, IntPtr hChannel, out IntPtr channelHandle);

			// Token: 0x0600585D RID: 22621
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilConnection_DestroyChannel(IntPtr channelHandle);

			// Token: 0x0600585E RID: 22622
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilChannel_CloseBatch")]
			internal static extern int MilConnection_CloseBatch(IntPtr channelHandle);

			// Token: 0x0600585F RID: 22623
			[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilChannel_CommitChannel")]
			internal static extern int MilConnection_CommitChannel(IntPtr channelHandle);

			// Token: 0x06005860 RID: 22624
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int WgxConnection_SameThreadPresent(IntPtr pConnection);

			// Token: 0x06005861 RID: 22625
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilChannel_GetMarshalType(IntPtr channelHandle, out ChannelMarshalType marshalType);

			// Token: 0x06005862 RID: 22626
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilResource_SendCommand(byte* pbData, uint cbSize, bool sendInSeparateBatch, IntPtr pChannel);

			// Token: 0x06005863 RID: 22627
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilChannel_BeginCommand(IntPtr pChannel, byte* pbData, uint cbSize, uint cbExtra);

			// Token: 0x06005864 RID: 22628
			[DllImport("wpfgfx_cor3.dll")]
			internal unsafe static extern int MilChannel_AppendCommandData(IntPtr pChannel, byte* pbData, uint cbSize);

			// Token: 0x06005865 RID: 22629
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilChannel_EndCommand(IntPtr pChannel);

			// Token: 0x06005866 RID: 22630
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilResource_SendCommandMedia(DUCE.ResourceHandle handle, SafeMediaHandle pMedia, IntPtr pChannel, bool notifyUceDirect);

			// Token: 0x06005867 RID: 22631
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilResource_SendCommandBitmapSource(DUCE.ResourceHandle handle, BitmapSourceSafeMILHandle pBitmapSource, IntPtr pChannel);

			// Token: 0x06005868 RID: 22632
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilResource_ReleaseOnChannel(IntPtr pChannel, DUCE.ResourceHandle hResource, out int deleted);

			// Token: 0x06005869 RID: 22633
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilChannel_SetNotificationWindow(IntPtr pChannel, IntPtr hwnd, WindowMessage message);

			// Token: 0x0600586A RID: 22634
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilComposition_WaitForNextMessage(IntPtr pChannel, int nCount, IntPtr[] handles, int bWaitAll, uint waitTimeout, out int waitReturn);

			// Token: 0x0600586B RID: 22635
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilComposition_PeekNextMessage(IntPtr pChannel, out DUCE.MilMessage.Message message, IntPtr messageSize, out int messageRetrieved);

			// Token: 0x0600586C RID: 22636
			[DllImport("wpfgfx_cor3.dll")]
			internal static extern int MilResource_GetRefCountOnChannel(IntPtr pChannel, DUCE.ResourceHandle hResource, out uint refCount);
		}

		// Token: 0x020008BF RID: 2239
		internal struct Map
		{
			// Token: 0x0600586E RID: 22638 RVA: 0x001A97CE File Offset: 0x001A7DCE
			public bool IsEmpty()
			{
				return this._head._key == null;
			}

			// Token: 0x0600586F RID: 22639 RVA: 0x001A97E0 File Offset: 0x001A7DE0
			private int Find(object key)
			{
				int result = -2;
				if (this._head._key != null)
				{
					if (this._head._key == key)
					{
						result = -1;
					}
					else if (this._head._value.IsNull)
					{
						List<DUCE.Map.Entry> list = (List<DUCE.Map.Entry>)this._head._key;
						for (int i = 0; i < list.Count; i++)
						{
							if (list[i]._key == key)
							{
								result = i;
								break;
							}
						}
					}
				}
				return result;
			}

			// Token: 0x06005870 RID: 22640 RVA: 0x001A9858 File Offset: 0x001A7E58
			public void Set(object key, DUCE.ResourceHandle value)
			{
				int num = this.Find(key);
				if (num == -1)
				{
					this._head._value = value;
					return;
				}
				if (num != -2)
				{
					((List<DUCE.Map.Entry>)this._head._key)[num] = new DUCE.Map.Entry(key, value);
					return;
				}
				if (this._head._key == null)
				{
					this._head = new DUCE.Map.Entry(key, value);
					return;
				}
				if (!this._head._value.IsNull)
				{
					this._head._key = new List<DUCE.Map.Entry>(2)
					{
						this._head,
						new DUCE.Map.Entry(key, value)
					};
					this._head._value = DUCE.ResourceHandle.Null;
					return;
				}
				((List<DUCE.Map.Entry>)this._head._key).Add(new DUCE.Map.Entry(key, value));
			}

			// Token: 0x06005871 RID: 22641 RVA: 0x001A992C File Offset: 0x001A7F2C
			public bool Remove(object key)
			{
				int num = this.Find(key);
				if (num == -1)
				{
					this._head = default(DUCE.Map.Entry);
					return true;
				}
				if (num >= 0)
				{
					List<DUCE.Map.Entry> list = (List<DUCE.Map.Entry>)this._head._key;
					if (this.Count() == 2)
					{
						this._head = list[1 - num];
					}
					else
					{
						list.RemoveAt(num);
					}
					return true;
				}
				return false;
			}

			// Token: 0x06005872 RID: 22642 RVA: 0x001A998C File Offset: 0x001A7F8C
			public bool Get(object key, out DUCE.ResourceHandle value)
			{
				int num = this.Find(key);
				value = DUCE.ResourceHandle.Null;
				if (num == -1)
				{
					value = this._head._value;
					return true;
				}
				if (num >= 0)
				{
					value = ((List<DUCE.Map.Entry>)this._head._key)[num]._value;
					return true;
				}
				return false;
			}

			// Token: 0x06005873 RID: 22643 RVA: 0x001A99EB File Offset: 0x001A7FEB
			public int Count()
			{
				if (this._head._key == null)
				{
					return 0;
				}
				if (!this._head._value.IsNull)
				{
					return 1;
				}
				return ((List<DUCE.Map.Entry>)this._head._key).Count;
			}

			// Token: 0x06005874 RID: 22644 RVA: 0x001A9A28 File Offset: 0x001A8028
			public object Get(int index)
			{
				if (index >= this.Count() || index < 0)
				{
					return null;
				}
				if (this.Count() == 1)
				{
					return this._head._key;
				}
				return ((List<DUCE.Map.Entry>)this._head._key)[index]._key;
			}

			// Token: 0x04003108 RID: 12552
			private const int FOUND_IN_INLINE_STORAGE = -1;

			// Token: 0x04003109 RID: 12553
			private const int NOT_FOUND = -2;

			// Token: 0x0400310A RID: 12554
			private DUCE.Map.Entry _head;

			// Token: 0x020008C0 RID: 2240
			private struct Entry
			{
				// Token: 0x06005875 RID: 22645 RVA: 0x001A9A74 File Offset: 0x001A8074
				public Entry(object k, DUCE.ResourceHandle v)
				{
					this._key = k;
					this._value = v;
				}

				// Token: 0x0400310B RID: 12555
				public object _key;

				// Token: 0x0400310C RID: 12556
				public DUCE.ResourceHandle _value;
			}
		}

		// Token: 0x020008C1 RID: 2241
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETTRANSFORM
		{
			// Token: 0x0400310D RID: 12557
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400310E RID: 12558
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400310F RID: 12559
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hTransform;
		}

		// Token: 0x020008C2 RID: 2242
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETEFFECT
		{
			// Token: 0x04003110 RID: 12560
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003111 RID: 12561
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003112 RID: 12562
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hEffect;
		}

		// Token: 0x020008C3 RID: 2243
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETCACHEMODE
		{
			// Token: 0x04003113 RID: 12563
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003114 RID: 12564
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003115 RID: 12565
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hCacheMode;
		}

		// Token: 0x020008C4 RID: 2244
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETOFFSET
		{
			// Token: 0x04003116 RID: 12566
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003117 RID: 12567
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003118 RID: 12568
			[FieldOffset(8)]
			internal double offsetX;

			// Token: 0x04003119 RID: 12569
			[FieldOffset(16)]
			internal double offsetY;
		}

		// Token: 0x020008C5 RID: 2245
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETCONTENT
		{
			// Token: 0x0400311A RID: 12570
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400311B RID: 12571
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400311C RID: 12572
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hContent;
		}

		// Token: 0x020008C6 RID: 2246
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETALPHA
		{
			// Token: 0x0400311D RID: 12573
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400311E RID: 12574
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400311F RID: 12575
			[FieldOffset(8)]
			internal double alpha;
		}

		// Token: 0x020008C7 RID: 2247
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETALPHAMASK
		{
			// Token: 0x04003120 RID: 12576
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003121 RID: 12577
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003122 RID: 12578
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hAlphaMask;
		}

		// Token: 0x020008C8 RID: 2248
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETSCROLLABLEAREACLIP
		{
			// Token: 0x04003123 RID: 12579
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003124 RID: 12580
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003125 RID: 12581
			[FieldOffset(8)]
			internal Rect Clip;

			// Token: 0x04003126 RID: 12582
			[FieldOffset(40)]
			internal uint IsEnabled;
		}

		// Token: 0x020008C9 RID: 2249
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETCLIP
		{
			// Token: 0x04003127 RID: 12583
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003128 RID: 12584
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003129 RID: 12585
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hClip;
		}

		// Token: 0x020008CA RID: 2250
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETRENDEROPTIONS
		{
			// Token: 0x0400312A RID: 12586
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400312B RID: 12587
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400312C RID: 12588
			[FieldOffset(8)]
			internal MilRenderOptions renderOptions;
		}

		// Token: 0x020008CB RID: 2251
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_REMOVECHILD
		{
			// Token: 0x0400312D RID: 12589
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400312E RID: 12590
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400312F RID: 12591
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hChild;
		}

		// Token: 0x020008CC RID: 2252
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_REMOVEALLCHILDREN
		{
			// Token: 0x04003130 RID: 12592
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003131 RID: 12593
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;
		}

		// Token: 0x020008CD RID: 2253
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_INSERTCHILDAT
		{
			// Token: 0x04003132 RID: 12594
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003133 RID: 12595
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003134 RID: 12596
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hChild;

			// Token: 0x04003135 RID: 12597
			[FieldOffset(12)]
			internal uint index;
		}

		// Token: 0x020008CE RID: 2254
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL_SETGUIDELINECOLLECTION
		{
			// Token: 0x04003136 RID: 12598
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003137 RID: 12599
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003138 RID: 12600
			[FieldOffset(8)]
			internal ushort countX;

			// Token: 0x04003139 RID: 12601
			[FieldOffset(12)]
			internal ushort countY;

			// Token: 0x0400313A RID: 12602
			[FieldOffset(15)]
			private byte BYTEPacking0;
		}

		// Token: 0x020008CF RID: 2255
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VIEWPORT3DVISUAL_SETCAMERA
		{
			// Token: 0x0400313B RID: 12603
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400313C RID: 12604
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400313D RID: 12605
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hCamera;
		}

		// Token: 0x020008D0 RID: 2256
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VIEWPORT3DVISUAL_SETVIEWPORT
		{
			// Token: 0x0400313E RID: 12606
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400313F RID: 12607
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003140 RID: 12608
			[FieldOffset(8)]
			internal Rect Viewport;
		}

		// Token: 0x020008D1 RID: 2257
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VIEWPORT3DVISUAL_SET3DCHILD
		{
			// Token: 0x04003141 RID: 12609
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003142 RID: 12610
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003143 RID: 12611
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hChild;
		}

		// Token: 0x020008D2 RID: 2258
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL3D_REMOVECHILD
		{
			// Token: 0x04003144 RID: 12612
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003145 RID: 12613
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003146 RID: 12614
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hChild;
		}

		// Token: 0x020008D3 RID: 2259
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL3D_REMOVEALLCHILDREN
		{
			// Token: 0x04003147 RID: 12615
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003148 RID: 12616
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;
		}

		// Token: 0x020008D4 RID: 2260
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL3D_INSERTCHILDAT
		{
			// Token: 0x04003149 RID: 12617
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400314A RID: 12618
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400314B RID: 12619
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hChild;

			// Token: 0x0400314C RID: 12620
			[FieldOffset(12)]
			internal uint index;
		}

		// Token: 0x020008D5 RID: 2261
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL3D_SETCONTENT
		{
			// Token: 0x0400314D RID: 12621
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400314E RID: 12622
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400314F RID: 12623
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hContent;
		}

		// Token: 0x020008D6 RID: 2262
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_VISUAL3D_SETTRANSFORM
		{
			// Token: 0x04003150 RID: 12624
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003151 RID: 12625
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003152 RID: 12626
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hTransform;
		}

		// Token: 0x020008D7 RID: 2263
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_HWNDTARGET_CREATE
		{
			// Token: 0x04003153 RID: 12627
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003154 RID: 12628
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003155 RID: 12629
			[FieldOffset(8)]
			internal ulong hwnd;

			// Token: 0x04003156 RID: 12630
			[FieldOffset(16)]
			internal ulong hSection;

			// Token: 0x04003157 RID: 12631
			[FieldOffset(24)]
			internal ulong masterDevice;

			// Token: 0x04003158 RID: 12632
			[FieldOffset(32)]
			internal uint width;

			// Token: 0x04003159 RID: 12633
			[FieldOffset(36)]
			internal uint height;

			// Token: 0x0400315A RID: 12634
			[FieldOffset(40)]
			internal MilColorF clearColor;

			// Token: 0x0400315B RID: 12635
			[FieldOffset(56)]
			internal uint flags;

			// Token: 0x0400315C RID: 12636
			[FieldOffset(60)]
			internal DUCE.ResourceHandle hBitmap;

			// Token: 0x0400315D RID: 12637
			[FieldOffset(64)]
			internal uint stride;

			// Token: 0x0400315E RID: 12638
			[FieldOffset(68)]
			internal uint ePixelFormat;

			// Token: 0x0400315F RID: 12639
			[FieldOffset(72)]
			internal int DpiAwarenessContext;

			// Token: 0x04003160 RID: 12640
			[FieldOffset(76)]
			internal double DpiX;

			// Token: 0x04003161 RID: 12641
			[FieldOffset(84)]
			internal double DpiY;
		}

		// Token: 0x020008D8 RID: 2264
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_HWNDTARGET_DPICHANGED
		{
			// Token: 0x04003162 RID: 12642
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003163 RID: 12643
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003164 RID: 12644
			[FieldOffset(8)]
			internal double DpiX;

			// Token: 0x04003165 RID: 12645
			[FieldOffset(16)]
			internal double DpiY;

			// Token: 0x04003166 RID: 12646
			[FieldOffset(24)]
			internal uint AfterParent;
		}

		// Token: 0x020008D9 RID: 2265
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_GENERICTARGET_CREATE
		{
			// Token: 0x04003167 RID: 12647
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003168 RID: 12648
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003169 RID: 12649
			[FieldOffset(8)]
			internal ulong hwnd;

			// Token: 0x0400316A RID: 12650
			[FieldOffset(16)]
			internal ulong pRenderTarget;

			// Token: 0x0400316B RID: 12651
			[FieldOffset(24)]
			internal uint width;

			// Token: 0x0400316C RID: 12652
			[FieldOffset(28)]
			internal uint height;

			// Token: 0x0400316D RID: 12653
			[FieldOffset(32)]
			internal uint dummy;
		}

		// Token: 0x020008DA RID: 2266
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TARGET_SETCLEARCOLOR
		{
			// Token: 0x0400316E RID: 12654
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400316F RID: 12655
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003170 RID: 12656
			[FieldOffset(8)]
			internal MilColorF clearColor;
		}

		// Token: 0x020008DB RID: 2267
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TARGET_SETFLAGS
		{
			// Token: 0x04003171 RID: 12657
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003172 RID: 12658
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003173 RID: 12659
			[FieldOffset(8)]
			internal uint flags;
		}

		// Token: 0x020008DC RID: 2268
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TARGET_SETROOT
		{
			// Token: 0x04003174 RID: 12660
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003175 RID: 12661
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003176 RID: 12662
			[FieldOffset(8)]
			internal DUCE.ResourceHandle hRoot;
		}

		// Token: 0x020008DD RID: 2269
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TARGET_UPDATEWINDOWSETTINGS
		{
			// Token: 0x04003177 RID: 12663
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003178 RID: 12664
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003179 RID: 12665
			[FieldOffset(8)]
			internal NativeMethods.RECT windowRect;

			// Token: 0x0400317A RID: 12666
			[FieldOffset(24)]
			internal MILWindowLayerType windowLayerType;

			// Token: 0x0400317B RID: 12667
			[FieldOffset(28)]
			internal MILTransparencyFlags transparencyMode;

			// Token: 0x0400317C RID: 12668
			[FieldOffset(32)]
			internal float constantAlpha;

			// Token: 0x0400317D RID: 12669
			[FieldOffset(36)]
			internal uint isChild;

			// Token: 0x0400317E RID: 12670
			[FieldOffset(40)]
			internal uint isRTL;

			// Token: 0x0400317F RID: 12671
			[FieldOffset(44)]
			internal uint renderingEnabled;

			// Token: 0x04003180 RID: 12672
			[FieldOffset(48)]
			internal MilColorF colorKey;

			// Token: 0x04003181 RID: 12673
			[FieldOffset(64)]
			internal uint disableCookie;

			// Token: 0x04003182 RID: 12674
			[FieldOffset(68)]
			internal uint gdiBlt;
		}

		// Token: 0x020008DE RID: 2270
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_TARGET_INVALIDATE
		{
			// Token: 0x04003183 RID: 12675
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003184 RID: 12676
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003185 RID: 12677
			[FieldOffset(8)]
			internal NativeMethods.RECT rc;
		}

		// Token: 0x020008DF RID: 2271
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_ETWEVENTRESOURCE
		{
			// Token: 0x04003186 RID: 12678
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x04003187 RID: 12679
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x04003188 RID: 12680
			[FieldOffset(8)]
			internal uint id;
		}

		// Token: 0x020008E0 RID: 2272
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_HWNDTARGET_SUPPRESSLAYERED
		{
			// Token: 0x04003189 RID: 12681
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400318A RID: 12682
			[FieldOffset(4)]
			internal DUCE.ResourceHandle Handle;

			// Token: 0x0400318B RID: 12683
			[FieldOffset(8)]
			internal uint Suppress;
		}

		// Token: 0x020008E1 RID: 2273
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct MILCMD_PARTITION_NOTIFYPOLICYCHANGEFORNONINTERACTIVEMODE
		{
			// Token: 0x0400318C RID: 12684
			[FieldOffset(0)]
			internal MILCMD Type;

			// Token: 0x0400318D RID: 12685
			[FieldOffset(4)]
			internal uint ShouldRenderEvenWhenNoDisplayDevicesAreAvailable;
		}
	}
}
