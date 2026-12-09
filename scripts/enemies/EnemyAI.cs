using Godot;
using RPG3D.Autoloads;
using RPG3D.Components;
using System;

namespace RPG3D.Enemies
{
    /// <summary>
    /// AI musuh asas menggunakan State Machine ringkas (Idle, Chase, Attack, Dead).
    /// Berpindah ke arah pemain, menyerang dalam julat, dan memberi EXP apabila mati.
    /// </summary>
    public partial class EnemyAI : CharacterBody3D
    {
        public enum AIState { Idle, Chase, Attack, Dead }

        [ExportGroup("Enemy Identity")]
        [Export] public string EnemyId { get; set; } = "enemy_slime";
        [Export] public int ExpReward { get; set; } = 50;

        [ExportGroup("AI Settings")]
        [Export] public float MoveSpeed { get; set; } = 3.0f;
        [Export] public float DetectionRange { get; set; } = 10.0f;
        [Export] public float AttackRange { get; set; } = 1.8f;
        [Export] public float AttackCooldown { get; set; } = 1.5f;

        private AIState _state = AIState.Idle;
        private Player.PlayerController _player;
        private HealthStatsComponent _stats;
        private HurtboxComponent _hurtbox;
        private HitboxComponent _hitbox;
        private Node3D _visualModel;
        private StandardMaterial3D _material;
        private float _attackTimer = 0.0f;
        private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

        public override void _Ready()
        {
            _stats = GetNode<HealthStatsComponent>("HealthStatsComponent");
            _hurtbox = GetNode<HurtboxComponent>("HurtboxComponent");
            _hitbox = GetNode<HitboxComponent>("HitboxComponent");
            _visualModel = GetNode<Node3D>("VisualModel");

            _material = _visualModel.GetChild<MeshInstance3D>(0).GetActiveMaterial(0) as StandardMaterial3D;

            _stats.Died += OnDied;
            _hurtbox.HitReceived += OnHitReceived;
        }

        public override void _PhysicsProcess(double delta)
        {
            float dt = (float)delta;
            Vector3 velocity = Velocity;

            if (_state == AIState.Dead)
            {
                Velocity = velocity;
                MoveAndSlide();
                return;
            }

            // Graviti
            if (!IsOnFloor())
            {
                velocity.Y -= _gravity * dt;
            }

            // Kemas kini timer serangan
            if (_attackTimer > 0.0f)
            {
                _attackTimer -= dt;
            }

            switch (_state)
            {
                case AIState.Idle:
                    velocity.X = 0;
                    velocity.Z = 0;
                    TryFindPlayer();
                    if (_player != null && GlobalPosition.DistanceTo(_player.GlobalPosition) <= DetectionRange)
                    {
                        _state = AIState.Chase;
                    }
                    break;

                case AIState.Chase:
                    if (_player == null || GlobalPosition.DistanceTo(_player.GlobalPosition) > DetectionRange * 1.3f)
                    {
                        _state = AIState.Idle;
                        break;
                    }

                    if (GlobalPosition.DistanceTo(_player.GlobalPosition) <= AttackRange)
                    {
                        _state = AIState.Attack;
                        break;
                    }

                    MoveTowardPlayer(velocity, dt);
                    break;

                case AIState.Attack:
                    velocity.X = 0;
                    velocity.Z = 0;
                    FacePlayer();

                    if (_player == null || GlobalPosition.DistanceTo(_player.GlobalPosition) > AttackRange * 1.3f)
                    {
                        _state = AIState.Chase;
                        break;
                    }

                    if (_attackTimer <= 0.0f)
                    {
                        PerformAttack();
                        _attackTimer = AttackCooldown;
                    }
                    break;
            }

            Velocity = velocity;
            MoveAndSlide();
        }

        private void TryFindPlayer()
        {
            var players = GetTree().GetNodesInGroup("player");
            if (players.Count > 0 && players[0] is Player.PlayerController controller)
            {
                _player = controller;
            }
        }

        private void MoveTowardPlayer(Vector3 velocity, float dt)
        {
            Vector3 direction = (_player.GlobalPosition - GlobalPosition);
            direction.Y = 0;
            direction = direction.Normalized();

            velocity.X = direction.X * MoveSpeed;
            velocity.Z = direction.Z * MoveSpeed;

            RotateVisualModelSmoothly(direction, dt);
        }

        private void RotateVisualModelSmoothly(Vector3 direction, float dt)
        {
            float targetAngle = Mathf.Atan2(-direction.X, -direction.Z);
            Vector3 rot = _visualModel.Rotation;
            rot.Y = Mathf.LerpAngle(rot.Y, targetAngle, 10.0f * dt);
            _visualModel.Rotation = rot;
        }

        private void FacePlayer()
        {
            Vector3 direction = (_player.GlobalPosition - GlobalPosition);
            direction.Y = 0;
            RotateVisualModelSmoothly(direction.Normalized(), 0.15f);
        }

        private void PerformAttack()
        {
            _hitbox.Damage = _stats.CurrentAttack;
            _hitbox.OwnerBody = this;
            _hitbox.ActivateForDuration(0.2f);

            // Lompatan pendek ke arah pemain semasa menyerang (lunge)
            Tween lunge = CreateTween();
            Vector3 forward = -_visualModel.GlobalTransform.Basis.Z;
            Vector3 originalPos = _visualModel.Position;
            lunge.TweenProperty(_visualModel, "position", originalPos + forward * 0.4f, 0.1f);
            lunge.TweenProperty(_visualModel, "position", originalPos, 0.15f);
        }

        private void OnHitReceived(float damage, Vector3 knockbackDirection, float knockbackForce)
        {
            // Terima knockback
            Velocity += new Vector3(knockbackDirection.X, 0, knockbackDirection.Z) * knockbackForce;

            // Kelip merah seketika
            if (_material != null)
            {
                _material.Emission = new Color(1.0f, 0.2f, 0.2f);
                _material.EmissionEnergyMultiplier = 1.5f;
                FlashRecovery();
            }
        }

        private async void FlashRecovery()
        {
            await ToSignal(GetTree().CreateTimer(0.15f), SceneTreeTimer.SignalName.Timeout);
            if (IsInsideTree() && _material != null)
            {
                _material.Emission = new Color(0, 0, 0);
                _material.EmissionEnergyMultiplier = 0.0f;
            }
        }

        private void OnDied()
        {
            _state = AIState.Dead;

            // Matikan semua collision
            CollisionLayer = 0;
            CollisionMask = 0;

            // Beritahu dunia bahawa musuh telah dikalahkan
            EventBus.Instance.EmitSignal(EventBus.SignalName.EnemyDefeated, EnemyId, ExpReward);
            EventBus.Instance.EmitSignal(EventBus.SignalName.NotificationRequested, $"Defeated Forest Slime (+{ExpReward} EXP)!");

            // Animasi mengecut dan pudar, kemudian padam nod
            Tween deathTween = CreateTween();
            deathTween.TweenProperty(_visualModel, "scale", Vector3.Zero, 0.5f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.In);
            deathTween.Parallel().TweenProperty(_visualModel, "transparency", 1.0f, 0.5f);
            deathTween.TweenCallback(Callable.From(QueueFree));
        }
    }
}
