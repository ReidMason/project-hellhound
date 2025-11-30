using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export]
	private Timer _attackTimer;
	[Export]
	private Timer _iFrameTimer;
	[Export]
	private AnimatedSprite2D _animatedSprite;
	[Export]
	private PackedScene _knifeScene;
	[Export]
	private HealthBar _healthBar;
	
	public const float Speed = 100.0f;
	private float attackSpeed = 2f;
	private bool _isInvulnerable = false;

	public override void _Ready()
	{
		Keys.SetupInputMap();
		this.ZIndex = (int)ZIndexes.Player;
		
		_attackTimer.Timeout += OnAttackTimerTimeout;
		_attackTimer.WaitTime = attackSpeed;
		
		_iFrameTimer.Timeout += () => _isInvulnerable = false;
		
		_healthBar.Initialise(Die);
	}
	
	public void Damage(double amount)
	{
		if (_isInvulnerable) return;
		
		_healthBar.Damage(amount);
		_isInvulnerable = true;
		_iFrameTimer.Start();
	}
	
	private void Die()
	{
		QueueFree();
	}
	
	private void OnAttackTimerTimeout()
	{
		PerformAttack();
	}
	
	private void PerformAttack()
	{
		var knife = _knifeScene.Instantiate<Knife>();
		GetParent().AddChild(knife);

		var xOffset = _animatedSprite.FlipH ? -5 : 5;
		knife.Initialize(this, _animatedSprite.FlipH, xOffset, -5);
	}

	public void GetInput()
	{
		Velocity = GetVelocity();
	}
	
	private Vector2 GetVelocity()
	{
		return GetInputVector() * Speed;
	}
	
	private Vector2 GetInputVector()
	{
		return Input.GetVector(Keys.Left, Keys.Right, Keys.Up, Keys.Down);
	}

	private void Animate()
	{
		// TODO: Should probably use a state machine for this
		if (Velocity.X > 0)
		{
			_animatedSprite.FlipH = false;
		}
		else if (Velocity.X < 0)
		{
			_animatedSprite.FlipH = true;
		}
		
		if (Velocity.X != 0)
		{
			_animatedSprite.Play("run");
		}
		else
		{
			_animatedSprite.Play("idle");
		}
	}

	public override void _PhysicsProcess(double _)
	{
		GetInput();
		Animate();
		MoveAndSlide();
	}
}
