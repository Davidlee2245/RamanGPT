using System;
using dnSpy.Contracts.Images;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x0200070B RID: 1803
	internal sealed class BookmarkInfo
	{
		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x0600369C RID: 13980 RVA: 0x000D6D15 File Offset: 0x000D4F15
		public BookmarkKind Kind { get; }

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x0600369D RID: 13981 RVA: 0x000D6D1D File Offset: 0x000D4F1D
		public ImageReference? ImageReference { get; }

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x0600369E RID: 13982 RVA: 0x000D6D25 File Offset: 0x000D4F25
		public string MarkerTypeName { get; }

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x0600369F RID: 13983 RVA: 0x000D6D2D File Offset: 0x000D4F2D
		public string SelectedMarkerTypeName { get; }

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x060036A0 RID: 13984 RVA: 0x000D6D35 File Offset: 0x000D4F35
		public IClassificationType ClassificationType { get; }

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x060036A1 RID: 13985 RVA: 0x000D6D3D File Offset: 0x000D4F3D
		public int ZIndex { get; }

		// Token: 0x060036A2 RID: 13986 RVA: 0x000D6D45 File Offset: 0x000D4F45
		public BookmarkInfo(BookmarkKind kind, string markerTypeName, string selectedMarkerTypeName, IClassificationType classificationType, int zIndex)
		{
			this.Kind = kind;
			this.ImageReference = new ImageReference?(BookmarkImageUtilities.GetImage(kind));
			this.MarkerTypeName = markerTypeName;
			this.SelectedMarkerTypeName = selectedMarkerTypeName;
			this.ClassificationType = classificationType;
			this.ZIndex = zIndex;
		}
	}
}
