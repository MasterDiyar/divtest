using Godot;
using System;

namespace DotsTest.scripts;
public partial class Map : Node2D
{
	[Export] private Texture2D texture; 
	[Export] int cellSize = 0;
	
	private Image img;
	private bool drawBorder = false;
	private int[,] MapSquare, PlayerBorders;
	
	public Color GetPixelColor( int x, int y) {
		img.Convert(Image.Format.Rgba8);
		return img.GetPixel(x, y);
	}
	
	private Color GetColorById(int id) => id switch
		{
			0 => Colors.Blue,     
			1 => Colors.Green,    
			2 => Colors.White,
			3 => Colors.Red,  
			8 => Colors.Yellow,
			9 => Colors.Orange,
			_ => Colors.Black 
		};

	bool SetMap()
	{
		if (img == null) return false;
		MapSquare = new int[img.GetWidth(),img.GetHeight()];
		for (var y = 0; y < img.GetWidth(); y++) {
			for (int x = 0; x < img.GetHeight(); x++) {
				var clr = GetPixelColor(x, y);
				if (clr.Equals(Colors.Blue))       MapSquare[x, y] = 0;
				else if (clr.Equals(Colors.Black)) MapSquare[x, y] = 1;
				else if (clr.Equals(Colors.White)) MapSquare[x, y] = 2;
				else if (clr.Equals(Colors.Red))   MapSquare[x, y] = 3;
			}
		} return true;
	}

	bool SetPlayerMap()
	{
		if (img == null) return false;
		PlayerBorders = new int[img.GetWidth(),img.GetHeight()];
		for (var y = 0; y < img.GetWidth(); y++) 
			for (int x = 0; x < img.GetHeight(); x++) 
				PlayerBorders[x, y] = (MapSquare[x,y]==0) ? 100 :((y > img.GetHeight() * 0.5f) ? 8 : 9);
		return true;
	}
	
	
	
	public override void _Ready()
	{
		img = texture.GetImage();
		if (SetMap() && SetPlayerMap())
			QueueRedraw();
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("crm"))
		{
			drawBorder = !drawBorder;
			QueueRedraw();
		}
	}
	
	
	
	public override void _Draw()
    {
     	for (int x = 0; x < img.GetWidth(); x++) {
     		for (int y = 0; y < img.GetHeight(); y++) {
     			Color c = GetColorById(MapSquare[x, y]);
     			DrawRect(
     				new Rect2(x * cellSize, y * cellSize, cellSize, cellSize),
     				c, filled: true
     			);
     		}
     	}
     	if ( drawBorder) DrawPlayerMap();
    }

	public void DrawPlayerMap()
	{
		for (int x = 0; x < img.GetWidth(); x++) {
			for (int y = 0; y < img.GetHeight(); y++) {
				Color c = GetColorById(PlayerBorders[x, y]);
				DrawRect(
					new Rect2(x * cellSize, y * cellSize, cellSize, cellSize),
					c, filled: true
				);
			}
		}
	}
	
	public void PaintRadius(Vector2 globalPos, int radius, int value)
	{
		int cx = (int)(globalPos.X / cellSize);
		int cy = (int)(globalPos.Y / cellSize);

		for (int x = -radius; x <= radius; x++) {
			for (int y = -radius; y <= radius; y++) {
				int mx = cx + x;
				int my = cy + y;

				if (x * x + y * y > radius * radius) continue;
				if (mx < 0 || my < 0 || mx >= img.GetWidth() || my >= img.GetHeight()) continue;

				PlayerBorders[mx, my] = value;
			}
		}
	}
}
