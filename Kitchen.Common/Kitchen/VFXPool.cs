using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000528 RID: 1320
	public class VFXPool : SerializedMonoBehaviour
	{
		// Token: 0x06000F94 RID: 3988 RVA: 0x0004195B File Offset: 0x0003FB5B
		private void OnEnable()
		{
			VFXPool.Pool = this;
			base.StartCoroutine(this.UpdateContainerInUse());
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x00041970 File Offset: 0x0003FB70
		private IEnumerator UpdateContainerInUse()
		{
			for (;;)
			{
				this.ActiveContainer = ((this.ActiveContainer == this.ContainerA) ? this.ContainerB : this.ContainerA);
				try
				{
					foreach (object obj in this.ActiveContainer)
					{
						global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning(ex);
				}
				yield return new WaitForSeconds(5f);
			}
			yield break;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0004197F File Offset: 0x0003FB7F
		public void CommitToPool(Transform container)
		{
			container.parent = this.ActiveContainer;
		}

		// Token: 0x04000D32 RID: 3378
		public static VFXPool Pool;

		// Token: 0x04000D33 RID: 3379
		[SerializeField]
		private Transform ContainerA;

		// Token: 0x04000D34 RID: 3380
		[SerializeField]
		private Transform ContainerB;

		// Token: 0x04000D35 RID: 3381
		private Transform ActiveContainer;
	}
}
