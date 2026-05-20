// DecompilerFi decompiler from Assembly-CSharp.dll class: Performance
using System.Diagnostics;

public class Performance : SingletonComponent<Performance>
{
	public static ProfileData profiler_Cycle = new ProfileData("Cycle", "How long a full cycle takes");

	public static ProfileData profiler_Physics = new ProfileData("Physics", "How long physics takes");

	public static ProfileData profiler_Animator = new ProfileData("Animator", "How long animators and particles take");

	public static ProfileData profiler_Update = new ProfileData("Update", "How long Update took to call");

	public static ProfileData profiler_LateUpdate = new ProfileData("LateUpdate", "How long LateUpdate took to call");

	public static ProfileData profiler_Skinning = new ProfileData("Skinning/Audio", "Skinning and a bunch of other stuff that happens between LateUpdate and rendering start");

	public static int frameRate = 0;

	internal PerformanceEnd performanceEnd;

	private int frames;

	private Stopwatch fpsTimer = Stopwatch.StartNew();

	public static float AverageCycle(int frames)
	{
		return profiler_Cycle.Average(frames);
	}

	public static float AverageRendering(int frames)
	{
		float num = 0f;
		CameraProfiler.ProfileFields profileFields = CameraProfiler.Get(CameraProfiler.Category.Main);
		num += profileFields.profileTotal.Average(frames);
		profileFields = CameraProfiler.Get(CameraProfiler.Category.Effect);
		return num + profileFields.profileTotal.Average(frames);
	}

	public static float AverageLogic(int frames)
	{
		return AverageCycle(frames) - AverageRendering(frames);
	}

	public static float AveragePhysics(int frames)
	{
		return profiler_Physics.Average(frames);
	}

	public static float AverageAnimation(int frames)
	{
		return profiler_Animator.Average(frames);
	}

	public static float AverageUpdate(int frames)
	{
		return profiler_Update.Average(frames);
	}

	public static float AverageLateUpdate(int frames)
	{
		return profiler_LateUpdate.Average(frames);
	}

	public static float AverageSkinningAndAudio(int frames)
	{
		return profiler_Skinning.Average(frames);
	}

	private void Update()
	{
		profiler_Physics.Stop();
		profiler_Cycle.Stop();
		profiler_Cycle.Cycle();
		profiler_Physics.Cycle();
		profiler_Animator.Cycle();
		profiler_Update.Cycle();
		profiler_LateUpdate.Cycle();
		profiler_Skinning.Cycle();
		profiler_Cycle.Start();
		profiler_Update.Start();
		FPSTimer();
	}

	private void LateUpdate()
	{
		profiler_Animator.Stop();
		profiler_LateUpdate.Start();
	}

	private void FPSTimer()
	{
		frames++;
		if (!(fpsTimer.Elapsed.TotalSeconds < 1.0))
		{
			fpsTimer.Reset();
			fpsTimer.Start();
			frameRate = frames;
			frames = 0;
		}
	}
}
