using Godot;
using System;

namespace DotsTest.scripts;
public partial class Camera : Camera2D
{
	[Export] float Speed = 100;

	public override void _Process(double delta) =>
		Movement((float)delta);
	
	void Movement(float delta)
	{
		var angle = Vector2.Zero;
		if (Input.IsActionPressed("w"))
			angle += Vector2.Up;
		if (Input.IsActionPressed("s"))
			angle += Vector2.Down;
		if (Input.IsActionPressed("a"))
			angle += Vector2.Left;
		if (Input.IsActionPressed("d"))
			angle += Vector2.Right;
			            
		Position += angle.Normalized() * Speed * delta;

		if (Input.IsActionPressed("um"))
			Zoom = Zoom * 5 * delta;
		if (Input.IsActionPressed("dm"))
			Zoom = Zoom * 1/5f * delta;
	}
}
