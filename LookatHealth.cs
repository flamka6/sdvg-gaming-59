// DecompilerFi decompiler from Assembly-CSharp.dll class: LookatHealth
using UnityEngine;
using UnityEngine.UI;

public class LookatHealth : MonoBehaviour
{
	public GameObject container;

	public Text textHealth;

	public Text textStability;

	public Image healthBar;

	public Image healthBarBG;

	public Color barBGColorNormal;

	public Color barBGColorUnstable;

	internal BaseEntity previousLookingAt;

	internal float idealWidth;

	internal Animator anim;

	private void Start()
	{
		anim = GetComponent<Animator>();
		Vector2 sizeDelta = healthBar.rectTransform.sizeDelta;
		idealWidth = sizeDelta.x;
	}

	private void Update()
	{
		bool flag = UpdateInfo();
		if (!flag)
		{
			previousLookingAt = null;
			anim.ResetTrigger("updated");
		}
		anim.SetBool("visible", flag);
	}

	private bool UpdateInfo()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return false;
		}
		if (BasePlayer.LocalPlayer.IsDead())
		{
			return false;
		}
		BaseEntity lookingAtEntity = BasePlayer.LocalPlayer.lookingAtEntity;
		if (!lookingAtEntity.IsValid())
		{
			return false;
		}
		BaseCombatEntity baseCombatEntity = lookingAtEntity as BaseCombatEntity;
		if (baseCombatEntity == null)
		{
			return false;
		}
		if (!baseCombatEntity.DisplayHealthInfo())
		{
			return false;
		}
		if (previousLookingAt != null && previousLookingAt != lookingAtEntity)
		{
			anim.SetTrigger("updated");
		}
		previousLookingAt = lookingAtEntity;
		textHealth.text = $"{Mathf.RoundToInt(baseCombatEntity.Health())} / {Mathf.RoundToInt(baseCombatEntity.MaxHealth())}";
		healthBar.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, idealWidth * (baseCombatEntity.Health() / baseCombatEntity.MaxHealth()));
		float num = lookingAtEntity.Stability();
		if (num < 0f)
		{
			textStability.text = string.Empty;
			healthBarBG.color = barBGColorNormal;
		}
		else
		{
			healthBarBG.color = Color.Lerp(barBGColorUnstable, barBGColorNormal, num);
			textStability.text = $"{Mathf.RoundToInt(num * 100f)}% STABLE";
		}
		return true;
	}
}
