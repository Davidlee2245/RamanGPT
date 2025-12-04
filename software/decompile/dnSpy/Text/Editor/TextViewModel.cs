using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000165 RID: 357
	internal sealed class TextViewModel : ITextViewModel, IPropertyOwner, IDisposable
	{
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00036EF2 File Offset: 0x000350F2
		public PropertyCollection Properties { get; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x00036EFA File Offset: 0x000350FA
		public ITextDataModel DataModel { get; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00036F02 File Offset: 0x00035102
		public ITextBuffer DataBuffer
		{
			get
			{
				return this.DataModel.DataBuffer;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00036F0F File Offset: 0x0003510F
		public ITextBuffer EditBuffer { get; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00036F17 File Offset: 0x00035117
		public ITextBuffer VisualBuffer
		{
			get
			{
				return this.EditBuffer;
			}
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00036F1F File Offset: 0x0003511F
		public TextViewModel(ITextDataModel textDataModel) : this(textDataModel, textDataModel.DataBuffer)
		{
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00036F2E File Offset: 0x0003512E
		public TextViewModel(ITextDataModel textDataModel, ITextBuffer editBuffer)
		{
			this.Properties = new PropertyCollection();
			if (textDataModel == null)
			{
				throw new ArgumentNullException("textDataModel");
			}
			this.DataModel = textDataModel;
			if (editBuffer == null)
			{
				throw new ArgumentNullException("editBuffer");
			}
			this.EditBuffer = editBuffer;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00036F6D File Offset: 0x0003516D
		public SnapshotPoint GetNearestPointInVisualBuffer(SnapshotPoint editBufferPoint)
		{
			return editBufferPoint;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00036F70 File Offset: 0x00035170
		public SnapshotPoint GetNearestPointInVisualSnapshot(SnapshotPoint editBufferPoint, ITextSnapshot targetVisualSnapshot, PointTrackingMode trackingMode)
		{
			return editBufferPoint.TranslateTo(targetVisualSnapshot, trackingMode);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00036F7B File Offset: 0x0003517B
		public bool IsPointInVisualBuffer(SnapshotPoint editBufferPoint, PositionAffinity affinity)
		{
			return true;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00036F7E File Offset: 0x0003517E
		public void Dispose()
		{
		}
	}
}
