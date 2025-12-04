using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200045B RID: 1115
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-Interactive")]
	internal sealed class KeyboardWpfHexViewCreationListener : WpfHexViewCreationListener
	{
		// Token: 0x0600255D RID: 9565 RVA: 0x0009D9B5 File Offset: 0x0009BBB5
		[ImportingConstructor]
		private KeyboardWpfHexViewCreationListener([ImportMany] IEnumerable<Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>> keyProcessorProviders)
		{
			this.keyProcessorProviders = Orderer.Order<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>(keyProcessorProviders).ToArray<Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>>();
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x0009D9CE File Offset: 0x0009BBCE
		public override void HexViewCreated(WpfHexView hexView)
		{
			if (!hexView.Roles.Contains("hex-Interactive"))
			{
				return;
			}
			new HexKeyProcessorCollection(hexView, this.keyProcessorProviders);
		}

		// Token: 0x04000E75 RID: 3701
		private readonly Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>[] keyProcessorProviders;
	}
}
