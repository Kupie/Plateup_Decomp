using System;
using System.Collections.Generic;
using Kitchen.Components;
using KitchenData;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x020003F9 RID: 1017
	public class PlayerEffectsComponent : MonoBehaviour
	{
		// Token: 0x06000B63 RID: 2915 RVA: 0x0003303C File Offset: 0x0003123C
		private void Start()
		{
			if (this.FootstepsVFX)
			{
				this.FootstepsVFX.Stop();
			}
			if (this.FootstepSound)
			{
				this.FootstepSound.Pitch = 0.9f + 0.2f * global::UnityEngine.Random.value;
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0003308A File Offset: 0x0003128A
		public void UpdateData(int process, bool is_interacting, bool is_holding, bool is_paused)
		{
			this.Process = process;
			this.PlayProcessSound = this.Process != 0 && is_interacting;
			this.IsPaused = is_paused;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000330AC File Offset: 0x000312AC
		public void UpdateMoving(bool is_moving)
		{
			this.IsMoving = is_moving;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000330B8 File Offset: 0x000312B8
		private AudioClip GetSound(int process)
		{
			foreach (PlayerEffectsComponent.ProcessAudioLookup processAudioLookup in this.Sounds)
			{
				if (processAudioLookup.Key.ID == process)
				{
					return processAudioLookup.Value;
				}
			}
			return null;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00033120 File Offset: 0x00031320
		private void Update()
		{
			if (this.IsPaused)
			{
				if (this.InteractionSound)
				{
					this.InteractionSound.Stop();
				}
				if (this.FootstepSound)
				{
					this.FootstepSound.Stop();
				}
				return;
			}
			if (this.Process != this.CurrentSoundProcess)
			{
				AudioClip sound = this.GetSound(this.Process);
				this.CurrentSoundProcess = this.Process;
				this.HasProcessSound = sound != null;
				if (this.HasProcessSound && this.InteractionSound)
				{
					this.InteractionSound.Clip = sound;
				}
			}
			if (this.HasProcessSound && this.PlayProcessSound)
			{
				if (this.InteractionSound)
				{
					this.InteractionSound.Play();
				}
			}
			else if (this.InteractionSound)
			{
				this.InteractionSound.Stop();
			}
			if (this.IsMoving)
			{
				if (!this.FootstepsActive && this.FootstepsVFX)
				{
					this.FootstepsVFX.Play();
				}
				if (this.FootstepSound)
				{
					this.FootstepSound.Play();
				}
			}
			else
			{
				if (this.FootstepsActive && this.FootstepsVFX)
				{
					this.FootstepsVFX.Stop();
				}
				if (this.FootstepSound)
				{
					this.FootstepSound.Stop();
				}
			}
			this.FootstepsActive = this.IsMoving;
		}

		// Token: 0x04000A61 RID: 2657
		[FormerlySerializedAs("Footsteps")]
		[Header("References")]
		[SerializeField]
		private VisualEffect FootstepsVFX;

		// Token: 0x04000A62 RID: 2658
		[SerializeField]
		private SoundSource FootstepSound;

		// Token: 0x04000A63 RID: 2659
		[SerializeField]
		private SoundSource PickupSound;

		// Token: 0x04000A64 RID: 2660
		[SerializeField]
		private SoundSource DropSound;

		// Token: 0x04000A65 RID: 2661
		[SerializeField]
		private SoundSource InteractionSound;

		// Token: 0x04000A66 RID: 2662
		[SerializeField]
		private List<PlayerEffectsComponent.ProcessAudioLookup> Sounds = new List<PlayerEffectsComponent.ProcessAudioLookup>();

		// Token: 0x04000A67 RID: 2663
		[Header("State")]
		private bool FootstepsActive;

		// Token: 0x04000A68 RID: 2664
		private bool PlayProcessSound;

		// Token: 0x04000A69 RID: 2665
		private int Process;

		// Token: 0x04000A6A RID: 2666
		private int CurrentSoundProcess;

		// Token: 0x04000A6B RID: 2667
		private bool HasProcessSound;

		// Token: 0x04000A6C RID: 2668
		private bool IsHolding;

		// Token: 0x04000A6D RID: 2669
		private bool IsMoving;

		// Token: 0x04000A6E RID: 2670
		private bool IsPaused;

		// Token: 0x020003FA RID: 1018
		[Serializable]
		public struct ProcessAudioLookup
		{
			// Token: 0x04000A6F RID: 2671
			public Process Key;

			// Token: 0x04000A70 RID: 2672
			public AudioClip Value;
		}
	}
}
