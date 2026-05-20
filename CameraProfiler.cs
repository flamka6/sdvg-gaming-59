// DecompilerFi decompiler from Assembly-CSharp.dll class: CameraProfiler
using UnityEngine;

public class CameraProfiler : ListComponent<CameraProfiler>
{
	public enum Category
	{
		Main,
		Effect
	}

	public class ProfileFields
	{
		public ProfileData profileTotal = new ProfileData("Total", string.Empty);

		public ProfileData profileCull = new ProfileData("Cull", string.Empty);

		public ProfileData profileRender = new ProfileData("Render", string.Empty);

		public ProfileData profileImageEffects = new ProfileData("Effects", string.Empty);
	}

	public Category category;

	internal static ProfileFields[] profile = new ProfileFields[2]
	{
		new ProfileFields(),
		new ProfileFields()
	};

	public static ProfileFields Get(Category cat)
	{
		return profile[(int)cat];
	}

	private void Update()
	{
		profile[(int)category].profileTotal.Cycle();
		profile[(int)category].profileCull.Cycle();
		profile[(int)category].profileRender.Cycle();
		profile[(int)category].profileImageEffects.Cycle();
	}

	private void OnPreCull()
	{
		Performance.profiler_Skinning.Stop();
		profile[(int)category].profileTotal.Start();
		profile[(int)category].profileCull.Start();
	}

	private void OnPreRender()
	{
		profile[(int)category].profileCull.Stop();
		profile[(int)category].profileRender.Start();
	}

	private void OnPostRender()
	{
		profile[(int)category].profileRender.Stop();
		profile[(int)category].profileImageEffects.Start();
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		Graphics.Blit(src, dest);
		profile[(int)category].profileImageEffects.Stop();
		profile[(int)category].profileTotal.Stop();
	}
}
