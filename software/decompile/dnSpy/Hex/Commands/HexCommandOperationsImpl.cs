using System;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.HexGroups;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.MVVM.Dialogs;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004DC RID: 1244
	internal sealed class HexCommandOperationsImpl : HexCommandOperations
	{
		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x000A763F File Offset: 0x000A583F
		public override HexView HexView { get; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002841 RID: 10305 RVA: 0x000A7648 File Offset: 0x000A5848
		private HexBufferFileService HexBufferFileService
		{
			get
			{
				HexBufferFileService result;
				if ((result = this.__hexBufferFileService) == null)
				{
					result = (this.__hexBufferFileService = this.hexBufferFileServiceFactory.Value.Create(this.HexView.Buffer));
				}
				return result;
			}
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x000A7684 File Offset: 0x000A5884
		public HexCommandOperationsImpl(IMessageBoxService messageBoxService, Lazy<HexEditorGroupFactoryService> hexEditorGroupFactoryService, Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory, HexView hexView)
		{
			if (messageBoxService == null)
			{
				throw new ArgumentNullException("messageBoxService");
			}
			this.messageBoxService = messageBoxService;
			if (hexEditorGroupFactoryService == null)
			{
				throw new ArgumentNullException("hexEditorGroupFactoryService");
			}
			this.hexEditorGroupFactoryService = hexEditorGroupFactoryService;
			if (hexBufferFileServiceFactory == null)
			{
				throw new ArgumentNullException("hexBufferFileServiceFactory");
			}
			this.hexBufferFileServiceFactory = hexBufferFileServiceFactory;
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
			hexView.Closed += this.HexView_Closed;
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x000A7703 File Offset: 0x000A5903
		private void HexView_Closed(object sender, EventArgs e)
		{
			this.HexView.Closed -= this.HexView_Closed;
			HexCommandOperationsFactoryServiceImpl.RemoveFromProperties(this);
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x000A7722 File Offset: 0x000A5922
		private Dispatcher CurrentDispatcher
		{
			get
			{
				WpfHexView wpfHexView = this.HexView as WpfHexView;
				return ((wpfHexView != null) ? wpfHexView.VisualElement.Dispatcher : null) ?? Dispatcher.CurrentDispatcher;
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06002845 RID: 10309 RVA: 0x000A774C File Offset: 0x000A594C
		private Window OwnerWindow
		{
			get
			{
				WpfHexView wpfHexView = this.HexView as WpfHexView;
				if (wpfHexView != null)
				{
					Window window = Window.GetWindow(wpfHexView.VisualElement);
					if (window != null)
					{
						return window;
					}
				}
				return System.Windows.Application.Current.MainWindow;
			}
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x000A7784 File Offset: 0x000A5984
		public override void GoToPosition(PositionKind positionKind)
		{
			HexBufferPoint origPos = this.HexView.Caret.Position.Position.ActivePosition.BufferPosition;
			HexBufferPoint selectPos = this.HexView.Selection.IsEmpty ? origPos : ((this.HexView.Selection.AnchorPoint < this.HexView.Selection.ActivePoint) ? this.HexView.Selection.AnchorPoint : (this.HexView.Selection.AnchorPoint - 1));
			GoToPositionVM data = new GoToPositionVM((ulong)this.HexView.Buffer.ReadUInt32(origPos));
			data.PositionKind = positionKind;
			bool? flag = new GoToPositionDlg
			{
				DataContext = data,
				Owner = this.OwnerWindow
			}.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return;
			}
			HexPosition pos = this.Filter(this.ToBufferPosition(origPos, data.OffsetVM.Value, data.PositionKind));
			HexBufferPoint newPos = new HexBufferPoint(this.HexView.Buffer, pos);
			if (!data.SelectToNewPosition)
			{
				this.MoveTo(newPos, newPos, newPos, false);
				return;
			}
			HexCommandOperationsImpl.SelectionInfo info = HexCommandOperationsImpl.UserValueToSelection(selectPos, newPos);
			this.MoveTo(new HexBufferPoint(this.HexView.Buffer, info.Anchor), new HexBufferPoint(this.HexView.Buffer, info.Active), new HexBufferPoint(this.HexView.Buffer, info.Caret), true);
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x000A7934 File Offset: 0x000A5B34
		private HexPosition Filter(HexPosition position)
		{
			if (position < this.HexView.BufferLines.StartPosition)
			{
				return this.HexView.BufferLines.StartPosition;
			}
			if (position > this.HexView.BufferLines.EndPosition)
			{
				return this.HexView.BufferLines.EndPosition;
			}
			return position;
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000A7994 File Offset: 0x000A5B94
		private HexPosition ToBufferPosition(HexPosition origPosition, ulong position, PositionKind positionKind)
		{
			switch (positionKind)
			{
			case PositionKind.Absolute:
				return this.HexView.BufferLines.ToPhysicalPosition(position);
			case PositionKind.File:
			{
				PeHeaders peHeaders = this.TryGetPeHeaders(origPosition);
				if (peHeaders == null)
				{
					return position;
				}
				return peHeaders.FilePositionToBufferPosition(position);
			}
			case PositionKind.RVA:
			{
				PeHeaders peHeaders2 = this.TryGetPeHeaders(origPosition);
				if (peHeaders2 == null)
				{
					return position;
				}
				return peHeaders2.RvaToBufferPosition((uint)position);
			}
			case PositionKind.CurrentPosition:
				return (origPosition + position).ToUInt64();
			default:
				throw new ArgumentOutOfRangeException("positionKind");
			}
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x000A7A27 File Offset: 0x000A5C27
		private HexBufferFile TryGetFile(HexPosition position)
		{
			return this.HexBufferFileService.GetFile(position, false);
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x000A7A36 File Offset: 0x000A5C36
		private PeHeaders TryGetPeHeaders(HexPosition position)
		{
			HexBufferFile hexBufferFile = this.TryGetFile(position);
			if (hexBufferFile == null)
			{
				return null;
			}
			return hexBufferFile.GetHeaders<PeHeaders>();
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x000A7A4A File Offset: 0x000A5C4A
		private DotNetMetadataHeaders TryGetMetadataHeaders(HexPosition position)
		{
			HexBufferFile hexBufferFile = this.TryGetFile(position);
			if (hexBufferFile == null)
			{
				return null;
			}
			return hexBufferFile.GetHeaders<DotNetMetadataHeaders>();
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x000A7A60 File Offset: 0x000A5C60
		public override void GoToMetadata(GoToMetadataKind mdKind)
		{
			HexBufferPoint origPos = this.HexView.Caret.Position.Position.ActivePosition.BufferPosition;
			DotNetMetadataHeaders mdHeaders = this.TryGetMetadataHeaders(origPos);
			if (mdHeaders == null)
			{
				return;
			}
			PeHeaders peHeaders = this.TryGetPeHeaders(origPos);
			if (peHeaders == null && mdKind == GoToMetadataKind.MemberRva)
			{
				mdKind = GoToMetadataKind.Table;
			}
			GoToMetadataVM data = new GoToMetadataVM(this.HexView.Buffer, mdHeaders, peHeaders, this.HexView.Buffer.ReadUInt32(origPos));
			data.GoToMetadataKind = mdKind;
			bool? flag = new GoToMetadataDlg
			{
				DataContext = data,
				Owner = this.OwnerWindow
			}.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return;
			}
			HexSpan? span = this.GetGoToMetadataSpan(mdHeaders, peHeaders, data.OffsetTokenValue, data.GoToMetadataKind);
			if (span == null)
			{
				return;
			}
			HexCommandOperationsImpl.SelectionInfo info = HexCommandOperationsImpl.UserValueToSelection(span.Value.End, span.Value.Start);
			this.MoveTo(new HexBufferPoint(this.HexView.Buffer, info.Anchor), new HexBufferPoint(this.HexView.Buffer, info.Active), new HexBufferPoint(this.HexView.Buffer, info.Caret), false);
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x000A7BC0 File Offset: 0x000A5DC0
		private HexSpan? GetGoToMetadataSpan(DotNetMetadataHeaders mdHeaders, PeHeaders peHeaders, uint offsetTokenValue, GoToMetadataKind mdKind)
		{
			switch (mdKind)
			{
			case GoToMetadataKind.Blob:
				if (mdHeaders.BlobStream == null)
				{
					return null;
				}
				return new HexSpan?(new HexSpan(mdHeaders.BlobStream.Span.Span.Start + offsetTokenValue, 0UL));
			case GoToMetadataKind.Strings:
				if (mdHeaders.StringsStream == null)
				{
					return null;
				}
				return new HexSpan?(new HexSpan(mdHeaders.StringsStream.Span.Span.Start + offsetTokenValue, 0UL));
			case GoToMetadataKind.US:
				if (mdHeaders.USStream == null)
				{
					return null;
				}
				return new HexSpan?(new HexSpan(mdHeaders.USStream.Span.Span.Start + (offsetTokenValue & 16777215U), 0UL));
			case GoToMetadataKind.GUID:
				if (mdHeaders.GUIDStream == null)
				{
					return null;
				}
				return new HexSpan?(new HexSpan(mdHeaders.GUIDStream.Span.Span.Start + (offsetTokenValue - 1U) * 16U, 16UL));
			case GoToMetadataKind.Table:
			{
				MDTable mdTable = HexCommandOperationsImpl.GetMDTable(mdHeaders, offsetTokenValue);
				if (mdTable == null)
				{
					return null;
				}
				return new HexSpan?(new HexSpan(mdTable.Span.Start + ((offsetTokenValue & 16777215U) - 1U) * mdTable.RowSize, (ulong)mdTable.RowSize));
			}
			case GoToMetadataKind.MemberRva:
			{
				if (peHeaders == null)
				{
					return null;
				}
				MDTable mdTable = HexCommandOperationsImpl.GetMDTable(mdHeaders, offsetTokenValue);
				if (mdTable == null)
				{
					return null;
				}
				if (mdTable.Table != Table.Method && mdTable.Table != Table.FieldRVA)
				{
					return null;
				}
				HexPosition pos = mdTable.Span.Start + ((offsetTokenValue & 16777215U) - 1U) * mdTable.RowSize;
				uint rva = this.HexView.Buffer.ReadUInt32(pos);
				return new HexSpan?(new HexSpan(peHeaders.RvaToBufferPosition(rva), 0UL));
			}
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x000A7E00 File Offset: 0x000A6000
		private static MDTable GetMDTable(DotNetMetadataHeaders mdHeaders, uint token)
		{
			TablesHeap tablesStream = mdHeaders.TablesStream;
			if (tablesStream == null)
			{
				return null;
			}
			uint table = token >> 24;
			if (table >= (uint)tablesStream.MDTables.Count)
			{
				return null;
			}
			MDTable mdTable = tablesStream.MDTables[(int)table];
			if (mdTable == null || !mdTable.IsValidRID(token & 16777215U))
			{
				return null;
			}
			return mdTable;
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x000A7E50 File Offset: 0x000A6050
		private bool MoveTo(HexBufferPoint start, HexBufferPoint end, HexBufferPoint caret, bool select)
		{
			if (!this.HexView.BufferLines.IsValidPosition(start) || !this.HexView.BufferLines.IsValidPosition(end) || !this.HexView.BufferLines.IsValidPosition(caret))
			{
				return false;
			}
			this.HexView.Caret.MoveTo(caret);
			HexSpanSelectionFlags flags = (this.HexView.Caret.Position.Position.ActiveColumn == HexColumnType.Values) ? HexSpanSelectionFlags.Values : HexSpanSelectionFlags.Ascii;
			HexBufferSpan span = (start <= end) ? new HexBufferSpan(start, end) : new HexBufferSpan(end, start);
			this.HexView.ViewScroller.EnsureSpanVisible(span, flags, EnsureSpanVisibleOptions.ShowStart);
			this.HexView.Caret.EnsureVisible();
			if (select)
			{
				this.HexView.Selection.Select(start, end, false);
			}
			else
			{
				this.HexView.Selection.Clear();
			}
			return true;
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x000A7F3C File Offset: 0x000A613C
		private static HexCommandOperationsImpl.SelectionInfo UserValueToSelection(HexPosition anchor, HexPosition active)
		{
			if (anchor <= active)
			{
				return new HexCommandOperationsImpl.SelectionInfo(anchor, HexPosition.Min(active + 1, HexPosition.MaxEndPosition), active);
			}
			return new HexCommandOperationsImpl.SelectionInfo(HexPosition.Min(anchor + 1, HexPosition.MaxEndPosition), active, active);
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x000A7F90 File Offset: 0x000A6190
		private static HexCommandOperationsImpl.SelectionInfo SelectionToUserValue(HexPosition anchor, HexPosition active)
		{
			if (anchor == active)
			{
				return new HexCommandOperationsImpl.SelectionInfo(anchor, active, active);
			}
			if (anchor < active)
			{
				return new HexCommandOperationsImpl.SelectionInfo(anchor, active - 1, active - 1);
			}
			return new HexCommandOperationsImpl.SelectionInfo(anchor - 1, active, active);
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000A7FEC File Offset: 0x000A61EC
		public override void Select()
		{
			HexPosition start;
			HexPosition end;
			if (this.HexView.Selection.IsEmpty)
			{
				start = this.HexView.Caret.Position.Position.ActivePosition.BufferPosition.Position;
				end = start;
			}
			else
			{
				HexCommandOperationsImpl.SelectionInfo info2 = HexCommandOperationsImpl.SelectionToUserValue(this.HexView.Selection.AnchorPoint, this.HexView.Selection.ActivePoint);
				start = info2.Anchor;
				end = info2.Active;
			}
			HexPosition logStart = this.HexView.BufferLines.ToLogicalPosition(start);
			HexPosition logEnd = this.HexView.BufferLines.ToLogicalPosition(end);
			SelectVM data = new SelectVM(logStart, logEnd);
			data.PositionKind = PositionKind.Absolute;
			data.PositionLengthKind = SelectPositionLengthKind.Position;
			bool? flag = new SelectDlg
			{
				DataContext = data,
				Owner = this.OwnerWindow
			}.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return;
			}
			HexPosition newStart = this.ToBufferPosition(logStart, data.StartVM.Value.ToUInt64(), data.PositionKind);
			HexPosition newEnd = this.GetEndPosition(logStart, newStart, data.EndVM.Value, data.PositionKind, data.PositionLengthKind);
			HexCommandOperationsImpl.SelectionInfo info3 = HexCommandOperationsImpl.UserValueToSelection(newStart, newEnd);
			this.MoveTo(new HexBufferPoint(this.HexView.Buffer, info3.Anchor), new HexBufferPoint(this.HexView.Buffer, info3.Active), new HexBufferPoint(this.HexView.Buffer, info3.Caret), true);
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x000A81A0 File Offset: 0x000A63A0
		private HexPosition GetEndPosition(HexPosition origPos, HexPosition startPos, HexPosition pos, PositionKind positionKind, SelectPositionLengthKind selectPosKind)
		{
			if (selectPosKind != SelectPositionLengthKind.Position)
			{
				if (selectPosKind != SelectPositionLengthKind.Length)
				{
					throw new InvalidOperationException();
				}
				if (pos == HexPosition.Zero)
				{
					return startPos;
				}
				return (startPos + pos - 1).ToUInt64();
			}
			else
			{
				if (positionKind <= PositionKind.RVA)
				{
					return this.ToBufferPosition(origPos, pos.ToUInt64(), positionKind);
				}
				if (positionKind != PositionKind.CurrentPosition)
				{
					throw new InvalidOperationException();
				}
				return (origPos + pos).ToUInt64();
			}
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x000A8224 File Offset: 0x000A6424
		public override void SaveSelection()
		{
			if (this.HexView.Selection.IsEmpty)
			{
				return;
			}
			SaveFileDialog dialog = new SaveFileDialog
			{
				Filter = PickFilenameConstants.AnyFilenameFilter,
				RestoreDirectory = true,
				ValidateNames = true
			};
			if (dialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			HexBufferSpan selectionSpan = this.HexView.Selection.StreamSelectionSpan;
			ProgressVM data = new ProgressVM(this.CurrentDispatcher, new HexBufferDataSaver(this.HexView.Buffer, selectionSpan, dialog.FileName));
			ProgressDlg progressDlg = new ProgressDlg();
			progressDlg.DataContext = data;
			progressDlg.Owner = this.OwnerWindow;
			HexCommandOperationsImpl.SelectionInfo info = HexCommandOperationsImpl.SelectionToUserValue(selectionSpan.Start, selectionSpan.End);
			progressDlg.Title = string.Format(dnSpy_Resources.HexEditorSaveSelection_Title, info.Anchor.ToUInt64(), info.Active.ToUInt64());
			bool? flag = progressDlg.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return;
			}
			if (!data.WasError)
			{
				return;
			}
			this.messageBoxService.Show(string.Format(dnSpy_Resources.AnErrorOccurred, data.ErrorMessage), MsgBoxButton.OK, null);
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x000A8360 File Offset: 0x000A6560
		public override void FillSelection()
		{
			if (this.HexView.Selection.IsEmpty)
			{
				return;
			}
			byte? res = this.messageBoxService.Ask<byte?>(dnSpy_Resources.FillSelection_Label, "0xFF", dnSpy_Resources.FillSelection_Title, delegate(string s)
			{
				string error;
				byte b2 = SimpleTypeConverter.ParseByte(s, 0, byte.MaxValue, out error);
				if (!string.IsNullOrEmpty(error))
				{
					return null;
				}
				return new byte?(b2);
			}, delegate(string s)
			{
				string error;
				SimpleTypeConverter.ParseByte(s, 0, byte.MaxValue, out error);
				return error;
			}, null);
			if (res == null)
			{
				return;
			}
			try
			{
				HexBufferSpan span = this.HexView.Selection.StreamSelectionSpan;
				byte[] data = new byte[span.IsFull ? ulong.MaxValue : span.Length.ToUInt64()];
				byte b = res.Value;
				if (b != 0)
				{
					if ((long)data.Length <= 2147483647L)
					{
						for (int i = 0; i < data.Length; i++)
						{
							data[i] = b;
						}
					}
					else
					{
						for (long j = 0L; j < (long)data.Length; j += 1L)
						{
							data[(int)(checked((IntPtr)j))] = b;
						}
					}
				}
				this.HexView.Buffer.Replace(span.Start, data);
			}
			catch (ArithmeticException)
			{
				this.messageBoxService.Show("Out of memory", MsgBoxButton.OK, null);
			}
			catch (OutOfMemoryException)
			{
				this.messageBoxService.Show("Out of memory", MsgBoxButton.OK, null);
			}
			this.HexView.Selection.Clear();
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x000A84DC File Offset: 0x000A66DC
		public override void EditLocalSettings()
		{
			LocalSettingsVM vm = new LocalSettingsVM(new LocalGroupOptions(this.HexView), this.hexEditorGroupFactoryService.Value.GetDefaultLocalOptions(this.HexView));
			bool? flag = new LocalSettingsDlg
			{
				DataContext = vm,
				Owner = this.OwnerWindow
			}.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return;
			}
			vm.TryGetLocalGroupOptions().WriteTo(this.HexView);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000A8557 File Offset: 0x000A6757
		public override void ResetLocalSettings()
		{
			this.hexEditorGroupFactoryService.Value.GetDefaultLocalOptions(this.HexView).WriteTo(this.HexView);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000A857B File Offset: 0x000A677B
		public override void ToggleUseRelativePositions()
		{
			this.HexView.Options.SetOptionValue<bool>(DefaultHexViewOptions.UseRelativePositionsId, !this.HexView.Options.UseRelativePositions());
		}

		// Token: 0x04000F8E RID: 3982
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x04000F8F RID: 3983
		private readonly Lazy<HexEditorGroupFactoryService> hexEditorGroupFactoryService;

		// Token: 0x04000F90 RID: 3984
		private readonly Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory;

		// Token: 0x04000F91 RID: 3985
		private HexBufferFileService __hexBufferFileService;

		// Token: 0x02000ADA RID: 2778
		private readonly struct SelectionInfo
		{
			// Token: 0x1700120B RID: 4619
			// (get) Token: 0x06004537 RID: 17719 RVA: 0x00101645 File Offset: 0x000FF845
			public HexPosition Anchor { get; }

			// Token: 0x1700120C RID: 4620
			// (get) Token: 0x06004538 RID: 17720 RVA: 0x0010164D File Offset: 0x000FF84D
			public HexPosition Active { get; }

			// Token: 0x1700120D RID: 4621
			// (get) Token: 0x06004539 RID: 17721 RVA: 0x00101655 File Offset: 0x000FF855
			public HexPosition Caret { get; }

			// Token: 0x0600453A RID: 17722 RVA: 0x0010165D File Offset: 0x000FF85D
			public SelectionInfo(HexPosition anchor, HexPosition active, HexPosition caret)
			{
				this.Anchor = anchor;
				this.Active = active;
				this.Caret = caret;
			}
		}
	}
}
