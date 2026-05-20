// DecompilerFi decompiler from Assembly-CSharp.dll class: BlurManager
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class BlurManager : MonoBehaviour
{
	public Camera cam;

	public BlurOptimized blur;

	public ColorCorrectionCurves color;

	public float maxBlurScale;

	internal float blurAmount = 1f;

	internal float desaturationAmount = 0.6f;

	private void Update()
	{
		if (!(blur == null))
		{
			float blurArmount = GetBlurArmount();
			blurAmount = Mathf.Lerp(blurAmount, blurArmount, Time.deltaTime * 10f);
			if (blurAmount < 0.03f)
			{
				cam.enabled = false;
				return;
			}
			cam.enabled = true;
			blur.blurSize = blurAmount * maxBlurScale;
			color.saturation = 1f - blurAmount * desaturationAmount;
		}
	}

	private float GetBlurArmount()
	{
		if (ContextMenuUI.IsOpen())
		{
			return 1f;
		}
		if (DeveloperTools.isOpen)
		{
			return 1f;
		}
		return UIBackgroundBlur.currentMax;
	}
}
