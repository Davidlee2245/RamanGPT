using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002FF RID: 767
	internal static class SpaceReservationManagerDefinitions
	{
		// Token: 0x040009FE RID: 2558
		[Export(typeof(SpaceReservationManagerDefinition))]
		[Name("currentline")]
		[Order(Before = "smarttag")]
		private static readonly SpaceReservationManagerDefinition currentLineSpaceReservationManagerDefinition;

		// Token: 0x040009FF RID: 2559
		[Export(typeof(SpaceReservationManagerDefinition))]
		[Name("smarttag")]
		[Order(Before = "quickinfo", After = "currentline")]
		private static readonly SpaceReservationManagerDefinition smartTagSpaceReservationManagerDefinition;

		// Token: 0x04000A00 RID: 2560
		[Export(typeof(SpaceReservationManagerDefinition))]
		[Name("quickinfo")]
		[Order(Before = "signaturehelp", After = "smarttag")]
		private static readonly SpaceReservationManagerDefinition quickInfoSpaceReservationManagerDefinition;

		// Token: 0x04000A01 RID: 2561
		[Export(typeof(SpaceReservationManagerDefinition))]
		[Name("signaturehelp")]
		[Order(Before = "completion", After = "quickinfo")]
		private static readonly SpaceReservationManagerDefinition signatureHelpSpaceReservationManagerDefinition;

		// Token: 0x04000A02 RID: 2562
		[Export(typeof(SpaceReservationManagerDefinition))]
		[Name("completion")]
		[Order(After = "signaturehelp")]
		private static readonly SpaceReservationManagerDefinition completionSpaceReservationManagerDefinition;
	}
}
