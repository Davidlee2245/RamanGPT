using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200037D RID: 893
	internal static class SpaceReservationManagerDefinitions
	{
		// Token: 0x04000B23 RID: 2851
		[Export(typeof(HexSpaceReservationManagerDefinition))]
		[Name("QuickInfoSpaceReservationManagerName")]
		private static readonly HexSpaceReservationManagerDefinition quickInfoSpaceReservationManagerDefinition;
	}
}
