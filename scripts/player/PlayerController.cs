using Godot;
using RPG3D.Autoloads;
using RPG3D.Components;
using System;

namespace RPG3D.Player
{
    /// <summary>
    /// Mengawal pergerakan fizikal pemain dalam dunia 3D (Berjalan, Lari Pecut, Lompat)
    /// relatif kepada arah pandangan kamera.
    /// </summary>
    public partial class PlayerController : CharacterBody3D
    {
        [ExportGroup("Movement Settings")]
        [Export] public float WalkSpeed { get; set; } = 5.0f;
        [Export] public float SprintSpeed { get; set; } = 8.5f;
        [Export] public float JumpVelocity { get; set; } = 6.0f;
        [Export] public float RotationSpeed { get; set; } = 12.0f;
        [ExportGroup("Combat Settings")]
        [Export] public float AttackCooldown { get; set; } = 0.5f;

        // Rujukan nod anak
        private Node3D _cameraRig;
        private Node3D _visualModel;
        private Node3D _weaponPivot;
        private HitboxComponent _weaponHitbox;
        private float _attackTimer = 0.0f;

        // Komponen RPG pemain
        public HealthStatsComponent Stats { get; private set; }
        public InventoryComponent Inventory { get; private set; }

        // Ambil nilai graviti lalai daripada tetapan projek Godot
        private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

        public override void _Ready()
        {
            _cameraRig = GetNode<Node3D>("CameraRig");
            _visualModel = GetNode<Node3D>("VisualModel");

            Stats = GetNode<HealthStatsComponent>("HealthStatsComponent");
            Inventory = GetNode<InventoryComponent>("InventoryComponent");
            _weaponPivot = GetNode<Node3D>("VisualModel/WeaponPivot");
            _weaponHitbox = GetNode<HitboxComponent>("VisualModel/WeaponPivot/HitboxComponent");

            // Pemain menerima EXP secara automatik apabila mana-mana musuh dikalahkan
            EventBus.Instance.EnemyDefeated += OnEnemyDefeated;

            // Apabila HP mencapai 0, tamatkan permainan (Game Over)
            Stats.Died += OnPlayerDied;
        }

        public override void _ExitTree()
        {
            EventBus.Instance.EnemyDefeated -= OnEnemyDefeated;
        }

        private void OnEnemyDefeated(string enemyId, int expReward)
        {
            Stats?.AddExp(expReward);
        }

        public override void _PhysicsProcess(double delta)
        {
            float dt = (float)delta;
            Vector3 velocity = Velocity;

            if (_attackTimer > 0.0f)
            {
                _attackTimer -= dt;
            }

            // 1. Aplikasikan Graviti apabila berada di udara
            if (!IsOnFloor())
            {
                velocity.Y -= _gravity * dt;
            }

            // Jika permainan sedang dijeda, dalam dialog, atau dalam menu, hentikan input pergerakan
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            {
                velocity.X = Mathf.MoveToward(velocity.X, 0, WalkSpeed);
                velocity.Z = Mathf.MoveToward(velocity.Z, 0, WalkSpeed);
                Velocity = velocity;
                MoveAndSlide();
                return;
            }

            // 2. Kawalan Lompatan
            if (Input.IsActionJustPressed("jump") && IsOnFloor())
            {
                velocity.Y = JumpVelocity;
            }

            // 3. Dapatkan Input Arah (WASD / Anak Panah)
            Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");

            // Kira arah pergerakan relatif kepada putaran mendatar (Yaw) CameraRig
            Basis cameraBasis = _cameraRig.GlobalTransform.Basis;
            Vector3 direction = (cameraBasis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
            direction.Y = 0; // Pastikan pergerakan kekal mendatar

            // Tentukan kelajuan (Berjalan atau Lari Pecut)
            float currentSpeed = Input.IsActionPressed("sprint") ? SprintSpeed : WalkSpeed;

            if (direction != Vector3.Zero)
            {
                velocity.X = direction.X * currentSpeed;
                velocity.Z = direction.Z * currentSpeed;

                // Putar model visual watak secara lancar menghadap arah pergerakan
                float targetAngle = Mathf.Atan2(-direction.X, -direction.Z);
                Vector3 currentRot = _visualModel.Rotation;
                currentRot.Y = Mathf.LerpAngle(currentRot.Y, targetAngle, RotationSpeed * dt);
                _visualModel.Rotation = currentRot;
            }
            else
            {
                // Perlahankan pergerakan sehingga berhenti
                velocity.X = Mathf.MoveToward(Velocity.X, 0, currentSpeed);
                velocity.Z = Mathf.MoveToward(Velocity.Z, 0, currentSpeed);
            }

            Velocity = velocity;
            MoveAndSlide();
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            // Serangan jarak dekat (Klik Kiri)
            if (@event.IsActionPressed("attack") &&
                GameManager.Instance.CurrentState == GameManager.GameState.Playing &&
                _attackTimer <= 0.0f && !Stats.IsDead)
            {
                PerformAttack();
            }

            // Butang kecemasan (ESC) untuk membebaskan kursor tetikus semasa ujian
            if (@event.IsActionPressed("ui_cancel"))
            {
                if (GameManager.Instance.CurrentState == GameManager.GameState.Playing)
                    GameManager.Instance.SetGameState(GameManager.GameState.Paused);
                else if (GameManager.Instance.CurrentState == GameManager.GameState.Paused)
                    GameManager.Instance.SetGameState(GameManager.GameState.Playing);
            }
        }

        private void PerformAttack()
        {
            _attackTimer = AttackCooldown;

            AudioManager.Instance?.PlaySwordSwing();

            _weaponHitbox.Damage = Stats.CurrentAttack;
            _weaponHitbox.OwnerBody = this;
            _weaponHitbox.ActivateForDuration(0.2f);

            // Animasi ayunan pedang (slash) menggunakan Tween
            Vector3 originalRot = _weaponPivot.Rotation;
            Tween slash = CreateTween();
            slash.TweenProperty(_weaponPivot, "rotation", new Vector3(originalRot.X, originalRot.Y, originalRot.Z - Mathf.DegToRad(90.0f)), 0.1f);
            slash.TweenProperty(_weaponPivot, "rotation", originalRot, 0.15f);
        }

        private void OnPlayerDied()
        {
            EventBus.Instance.EmitSignal(EventBus.SignalName.NotificationRequested, "You have fallen in battle!");
            GameManager.Instance.SetGameState(GameManager.GameState.GameOver);
        }
    }
}
