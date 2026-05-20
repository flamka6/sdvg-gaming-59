// DecompilerFi decompiler from Assembly-CSharp.dll class: PerformanceText
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class PerformanceText : MonoBehaviour
{
	public Text text;

	private Stopwatch fpsTimer = Stopwatch.StartNew();

	protected void Update()
	{
		if (ConsoleGlobal.perf == 0)
		{
			this.text.enabled = false;
		}
		else if (!(fpsTimer.Elapsed.TotalSeconds < 0.20000000298023224))
		{
			this.text.enabled = true;
			fpsTimer.Reset();
			fpsTimer.Start();
			string text = string.Empty;
			CameraProfiler.ProfileFields profileFields = CameraProfiler.Get(CameraProfiler.Category.Main);
			if (ConsoleGlobal.perf > 1)
			{
				int num = 60;
				text += string.Format("Cycle:       {0}\n", Performance.AverageCycle(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format("Rendering:   {0}\n", Performance.AverageRendering(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format("Logic:       {0}\n", Performance.AverageLogic(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - physics      {0}\n", Performance.AveragePhysics(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - animator     {0}\n", Performance.AverageAnimation(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - update       {0}\n", Performance.AverageUpdate(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - lateupdate   {0}\n", Performance.AverageLateUpdate(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - skin+audio   {0}\n", Performance.AverageSkinningAndAudio(num).ToString("0.0").PadLeft(5, ' '));
				text += "\n";
				text += "Main Camera\n";
				text += string.Format(" - total    {1} ({0} - {2})\n", profileFields.profileTotal.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileTotal.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileTotal.Max(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - cull     {1} ({0} - {2})\n", profileFields.profileCull.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileCull.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileCull.Max(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - render   {1} ({0} - {2})\n", profileFields.profileRender.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileRender.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileRender.Max(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - effects  {1} ({0} - {2})\n", profileFields.profileImageEffects.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileImageEffects.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileImageEffects.Max(num).ToString("0.0").PadLeft(5, ' '));
				profileFields = CameraProfiler.Get(CameraProfiler.Category.Effect);
				text += "\nEffect Cameras\n";
				text += string.Format(" - total    {1} ({0} - {2})\n", profileFields.profileTotal.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileTotal.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileTotal.Max(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - cull     {1} ({0} - {2})\n", profileFields.profileCull.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileCull.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileCull.Max(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - render   {1} ({0} - {2})\n", profileFields.profileRender.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileRender.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileRender.Max(num).ToString("0.0").PadLeft(5, ' '));
				text += string.Format(" - effects  {1} ({0} - {2})\n", profileFields.profileImageEffects.Min(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileImageEffects.Average(num).ToString("0.0").PadLeft(5, ' '), profileFields.profileImageEffects.Max(num).ToString("0.0").PadLeft(5, ' '));
				text += "\n";
			}
			text = text + Performance.frameRate + " FPS";
			this.text.text = text;
		}
	}
}
