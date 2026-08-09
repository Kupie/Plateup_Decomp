using System;
using Kitchen;
using UnityEngine;
using UnityEngine.Scripting;

namespace Unity.Properties.Generated
{
	// Token: 0x0200064C RID: 1612
	internal class PropertyBagRegistry
	{
		// Token: 0x06001434 RID: 5172 RVA: 0x00052EC8 File Offset: 0x000510C8
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		[Preserve]
		public static void Initialize()
		{
			PropertyBag.Register<CViewDirectory>(new Kitchen_CViewDirectory_PropertyBag());
			PropertyBag.Register<Bounds>(new UnityEngine_Bounds_PropertyBag());
		}
	}
}
