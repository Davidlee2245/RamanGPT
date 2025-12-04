using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000444 RID: 1092
	[Export(typeof(HexReferenceHandlerService))]
	internal sealed class HexReferenceHandlerServiceImpl : HexReferenceHandlerService
	{
		// Token: 0x060024BA RID: 9402 RVA: 0x0009AE34 File Offset: 0x00099034
		[ImportingConstructor]
		private HexReferenceHandlerServiceImpl([ImportMany] IEnumerable<Lazy<HexReferenceHandler, IOrderable>> hexReferenceHandlers, [ImportMany] IEnumerable<Lazy<HexReferenceConverter>> hexReferenceConverters)
		{
			this.hexReferenceHandlers = Orderer.Order<HexReferenceHandler, IOrderable>(hexReferenceHandlers).ToArray<Lazy<HexReferenceHandler, IOrderable>>();
			this.hexReferenceConverters = hexReferenceConverters.ToArray<Lazy<HexReferenceConverter>>();
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x0009AE5C File Offset: 0x0009905C
		public override bool Handle(HexView hexView, object reference, IList<string> tags)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			object newRef = this.ConvertReference(hexView, reference);
			if (newRef == null)
			{
				return false;
			}
			if (tags == null)
			{
				tags = Array.Empty<string>();
			}
			Lazy<HexReferenceHandler, IOrderable>[] array = this.hexReferenceHandlers;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Value.Handle(hexView, newRef, tags))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x0009AEC8 File Offset: 0x000990C8
		private object ConvertReference(HexView hexView, object reference)
		{
			Lazy<HexReferenceConverter>[] array = this.hexReferenceConverters;
			for (int i = 0; i < array.Length; i++)
			{
				object newRef = array[i].Value.Convert(hexView, reference);
				if (newRef != reference)
				{
					return newRef;
				}
			}
			return reference;
		}

		// Token: 0x04000E44 RID: 3652
		private readonly Lazy<HexReferenceHandler, IOrderable>[] hexReferenceHandlers;

		// Token: 0x04000E45 RID: 3653
		private readonly Lazy<HexReferenceConverter>[] hexReferenceConverters;
	}
}
