using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000475 RID: 1141
	public class TestSnapshot : MonoBehaviour
	{
		// Token: 0x06000C9B RID: 3227 RVA: 0x0003954F File Offset: 0x0003774F
		private void Start()
		{
			this.Display.GetComponent<MeshRenderer>().material.SetTexture("_Image", PrefabSnapshot.GetSnapshot(this.Target, false));
		}

		// Token: 0x04000BDD RID: 3037
		public GameObject Target;

		// Token: 0x04000BDE RID: 3038
		public GameObject Display;
	}
}
