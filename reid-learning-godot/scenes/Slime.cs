using Godot;
using System;

public partial class Slime : CharacterBody2D
{		
	[Export]
	private HealthBar _healthBar;
	
	private float _speed = 50;
	
	public override void _Ready()
	{
		AddToGroup(CollisionGroups.Enemies);
		
		// _healthBar.Initialise(Die);
		_healthBar.Death += Die;
	}

	public override void _PhysicsProcess(double delta)
	{
		var player = GameManager.Instance.Player;
		if (player is null) return;

		var direction = GlobalPosition.DirectionTo(player.GlobalPosition);
		Velocity = direction * _speed;
		
		var collision = MoveAndCollide(Velocity * (float)delta);
		if (collision is not null && collision.GetCollider() is Player)
		{
			player.Damage(1);
		}
	}
	
	public void Damage(double amount)
	{
		_healthBar.Damage(amount);
	}
	
	private void Die()
	{
		QueueFree();
	}
}
