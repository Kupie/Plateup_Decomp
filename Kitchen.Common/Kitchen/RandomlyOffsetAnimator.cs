using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200051C RID: 1308
	public class RandomlyOffsetAnimator : MonoBehaviour
	{
		// Token: 0x06000F71 RID: 3953 RVA: 0x0004143F File Offset: 0x0003F63F
		public void Start()
		{
			if (this.Animator != null)
			{
				this.Animator.speed = global::UnityEngine.Random.Range(0.9f, 1.1f);
			}
		}

		// Token: 0x04000D15 RID: 3349
		public Animator Animator;
	}
}
