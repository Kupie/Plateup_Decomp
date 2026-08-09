using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000510 RID: 1296
	public class FixedWorldRotation : MonoBehaviour
	{
		// Token: 0x06000F3E RID: 3902 RVA: 0x0004088A File Offset: 0x0003EA8A
		private void LateUpdate()
		{
			base.transform.rotation = Quaternion.identity;
		}
	}
}
