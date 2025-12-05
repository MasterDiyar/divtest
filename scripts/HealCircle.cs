using Godot;
using System;
using System.Collections.Generic;

namespace DotsTest.scripts;
public partial class HealCircle : Area2D
{
	List<Division> Divisions = new List<Division>();
	private Timer timer;
	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
		AreaExited += OnAreaExited;
		timer = GetNode<Timer>("Timer");
		timer.Timeout += TimerOnTimeout;
		
	}

	private void TimerOnTimeout()
	{
		Divisions.ForEach(a => a.GetDamage(-5));
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area.GetParent() is Division div)
		{
			Divisions.Add(div);
		}
		if (timer.IsStopped())timer.Start();
	}

	private void OnAreaExited(Area2D area)
	{
		if (area.GetParent() is Division div)
		{
			Divisions.Remove(div);
		}
		if (Divisions.Count == 0) timer.Stop();
	}


	public override void _Process(double delta)
	{
	}
}
