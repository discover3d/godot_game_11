using Godot;
using System;

public partial class Player : Sprite2D
{
	private float _speed = 5f;

	public override void _Ready()
	{
	   
	}


	public override void _Process(double delta)
	{
		Movement(); 
	}

	void Movement(){
		if (Input.IsKeyPressed(Key.W)){
			this.Position += new Vector2(0,-_speed);
		}

		if (Input.IsKeyPressed(Key.A)){
			this.Position += new Vector2(-_speed,0f);
		}

		if (Input.IsKeyPressed(Key.S)){
			this.Position += new Vector2(0,_speed);
		}

		if (Input.IsKeyPressed(Key.D)){
			this.Position += new Vector2(_speed,0f);
		}
	}
}
