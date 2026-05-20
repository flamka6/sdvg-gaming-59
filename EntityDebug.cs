// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityDebug
using System.Diagnostics;

public class EntityDebug : EntityComponent<BaseEntity>
{
	internal Stopwatch stopwatch = new Stopwatch();

	private void Update()
	{
		if (!base.baseEntity.IsValid() || !base.baseEntity.IsDebugging())
		{
			base.enabled = false;
		}
		else if (!stopwatch.IsRunning || !(stopwatch.Elapsed.TotalMilliseconds < 1000.0))
		{
			stopwatch.Reset();
			if (base.baseEntity.isClient)
			{
				base.baseEntity.DebugClient(1, 1f);
			}
		}
	}
}
