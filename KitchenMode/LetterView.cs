using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000335 RID: 821
	public class LetterView : MonoBehaviour
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x000264B8 File Offset: 0x000246B8
		private void Start()
		{
			this.Delay = global::UnityEngine.Random.Range(this.MinDelay, this.MaxDelay);
			this.Animator.speed = global::UnityEngine.Random.Range(0.9f, 1.1f);
			this.Animator.enabled = false;
			this.Letter.SetActive(false);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00026510 File Offset: 0x00024710
		private void Update()
		{
			if (this.IsPlaying)
			{
				return;
			}
			this.Delay -= Time.deltaTime;
			if (this.Delay < 0f)
			{
				this.Letter.SetActive(true);
				this.IsPlaying = true;
				this.Animator.enabled = true;
			}
		}

		// Token: 0x040008A9 RID: 2217
		public Animator Animator;

		// Token: 0x040008AA RID: 2218
		public GameObject Letter;

		// Token: 0x040008AB RID: 2219
		public float MinDelay;

		// Token: 0x040008AC RID: 2220
		public float MaxDelay = 2f;

		// Token: 0x040008AD RID: 2221
		private float Delay;

		// Token: 0x040008AE RID: 2222
		private bool IsPlaying;
	}
}
