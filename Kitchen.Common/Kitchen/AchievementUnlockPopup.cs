using System;
using System.Collections.Generic;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200013A RID: 314
	public class AchievementUnlockPopup : MonoBehaviour
	{
		// Token: 0x06000365 RID: 869 RVA: 0x0000E930 File Offset: 0x0000CB30
		private void Update()
		{
			Bounds orthoCameraBounds = ViewHelpers.GetOrthoCameraBounds(this.UICamera);
			base.transform.localPosition = new Vector3(orthoCameraBounds.max.x, orthoCameraBounds.min.y, 0f);
			if (AchievementUnlockPopup.AchievementQueue.Count > 0 && this.Animator.GetCurrentAnimatorStateInfo(0).shortNameHash == AchievementUnlockPopup.IdleState)
			{
				this.ShowNextAchievement();
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000E9A4 File Offset: 0x0000CBA4
		private void DebugAddAchievement()
		{
			List<AchievementConfiguration.AchievementData> achievements = GameData.Main.AchievementConfiguration.Achievements;
			AchievementUnlockPopup.AchievementQueue.Enqueue(achievements[global::UnityEngine.Random.Range(0, achievements.Count)].GameIdentifier);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
		private void ShowNextAchievement()
		{
			if (AchievementUnlockPopup.AchievementQueue.Count == 0)
			{
				return;
			}
			string text = AchievementUnlockPopup.AchievementQueue.Dequeue();
			this.SetAchievementData(text);
			this.Animator.Play(AchievementUnlockPopup.ShowTrigger);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000EA20 File Offset: 0x0000CC20
		private void SetAchievementData(string achievement_id)
		{
			if (this.AchievementName != null)
			{
				this.AchievementName.text = GameData.Main.GlobalLocalisation["ACH_UNLOCKED"];
			}
			if (this.AchievementDescription != null)
			{
				this.AchievementDescription.text = GameData.Main.GlobalLocalisation.GetAchievementName(achievement_id);
			}
		}

		// Token: 0x04000333 RID: 819
		public Camera UICamera;

		// Token: 0x04000334 RID: 820
		public Animator Animator;

		// Token: 0x04000335 RID: 821
		public TextMeshPro AchievementName;

		// Token: 0x04000336 RID: 822
		public TextMeshPro AchievementDescription;

		// Token: 0x04000337 RID: 823
		public static Queue<string> AchievementQueue = new Queue<string>();

		// Token: 0x04000338 RID: 824
		private static readonly int ShowTrigger = Animator.StringToHash("Show");

		// Token: 0x04000339 RID: 825
		private static readonly int IdleState = Animator.StringToHash("Idle");
	}
}
