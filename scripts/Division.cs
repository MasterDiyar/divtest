using Godot;
using System;
using System.Collections.Generic;

namespace DotsTest.scripts;

public partial class Division : Sprite2D
{
	public bool IsChoosed = false, CanPick = false;
	private Area2D area;
	private Line2D HpLine;
	private Timer timer, drawTimer;
	Vector2 WalkPoint;
	List<Vector2> QueuePoints = new List<Vector2>();
	private float Speed = 10, MaxHp = 100, Hp, Damage = 10;
	[Export] public int UserNum = 1;
	public int Fight = 0;
	public User Lord;
	public Map worldMap;
	public List<Division> FightingDivision = new List<Division>();

	public Action DivisionPicked;
	
	public override void _Ready()
	{
		worldMap = GetNode<Map>("../map");
		area= GetNode<Area2D>("Area2D");
		HpLine = GetNode<Line2D>("Line2D");
		timer = GetNode<Timer>("Timer");
		drawTimer = GetNode<Timer>("DrawTimer");
		timer.Timeout += TimerOnTimeout;
		area.MouseEntered += OnMouseEnter;
		area.MouseExited += OnMouseExit;
		area.AreaEntered += AreaOnAreaEntered;
		area.AreaExited += AreaOnAreaExited;
		WalkPoint = GlobalPosition;
		Lord = CommandPallete.GetUserByID(UserNum);
		Modulate = Lord.UserColor;
		Hp = MaxHp;
	}
	void TimerOnTimeout()
    {
	    foreach (var divs in FightingDivision)
	    {
		    divs.GetDamage(Damage/FightingDivision.Count);
	    }
    }

	private void AreaOnAreaEntered(Area2D area2D)
	{
		if (area2D.GetParent() is Division d)
		{
			FightingDivision.Add(d);
			WalkPoint = GlobalPosition;
			if (timer.IsStopped())
				timer.Start();
		}
	}

	private void AreaOnAreaExited(Area2D area2D)
	{
		if (area2D.GetParent() is Division d)
		{
			FightingDivision.Remove(d);
			if (FightingDivision.Count == 0)
				timer.Stop();
		}
	}

	private void OnMouseEnter() => CanPick = true;
	private void OnMouseExit() => CanPick = false;

	public void GetDamage(float damage)
	{
		Hp -= damage;
		HpLine.SetPointPosition(1, new Vector2(-5 +Hp/10, -6));
		if (Hp <= 0)
			QueueFree();
	}
	
	public override void _Process(double delta)
	{
		var d = (float)delta;
		if (CanPick && Input.IsActionJustPressed("lm")) {
			IsChoosed = GetMultiplayerAuthority() == Lord.Fraction;
			Scale = Vector2.One * 1.1f;
			DivisionPicked?.Invoke();
		}
		if (!CanPick && Input.IsActionJustPressed("lm")) {
			IsChoosed = false;
			Scale = Vector2.One;
		}

		if (IsChoosed && Input.IsActionJustPressed("rm") && !Input.IsActionJustPressed("srm"))
		{
			WalkPoint = GetGlobalMousePosition();
			QueuePoints.Clear();
			GD.Print("Only rm");
		}

		if (IsChoosed && Input.IsActionJustPressed("srm"))
		{
			QueuePoints.Add(GetGlobalMousePosition());
			if (GlobalPosition.DistanceTo(WalkPoint) < 0.5f)
				WalkPoint = QueuePoints[0];
		}
		
		if (GlobalPosition != WalkPoint) {
			var dir = WalkPoint - GlobalPosition;
			float dist = dir.Length();
			
			if (dist <= Speed * d) {
				GlobalPosition = WalkPoint;
				if (QueuePoints.Count > 0) {
					QueuePoints.RemoveAt(0);
					GD.Print(QueuePoints.Count);
					if (QueuePoints.Count > 0)
						WalkPoint = QueuePoints[0];
				}
			}
			else
				GlobalPosition += dir.Normalized() * Speed * d;
			
			worldMap.PaintRadius(GlobalPosition, 2, 8);
			worldMap.QueueRedraw();
		}
	}
}