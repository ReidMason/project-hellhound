using Godot;
using System;

public partial class HealthBar : Node
{
	[Export]
	private ProgressBar _healthBar;
	
	[Signal]
	public delegate void DeathEventHandler();
	
	private double _health = 10;
	private double _maxHealth = 10;
	
	private Action _onDeath;
	
	public void Initialise(Action onDeath)
	{
		_onDeath = onDeath;
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_healthBar.MaxValue = _maxHealth;
		_healthBar.MinValue = 0;
		_healthBar.Value = _health;
	}
	
	public void Damage(double amount)
	{
		_health = Math.Clamp(_health - amount, 0, _maxHealth);
		_healthBar.Value = _health;
		
		if (_health <= 0) {
			EmitSignal(SignalName.Death);
			_onDeath();
		}
	}
}
