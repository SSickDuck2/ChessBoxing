using UnityEngine;

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(BoxingStats))] 
    public class EnemyAI : MonoBehaviour
    {
        // Thêm trạng thái Đi dạo (Circling)
        public enum AIState { Chasing, Circling, Attacking, Stunned }
        
        [Header("AI Settings")]
        public AIState currentState = AIState.Chasing;
        public Transform playerTarget;
        public float attackRange = 1.5f;   
        public float moveSpeed = 1.5f;     
        
        [Header("Xoay người & Delay")]
        public float turnSpeed = 3f; // Tốc độ xoay người (Càng nhỏ càng lù đù)
        public float visionAngle = 60f; // Góc nhìn của AI. Nếu Player ra khỏi góc này, AI sẽ bị Delay
        public float lostSightDelay = 0.5f; // Thời gian AI đứng khựng lại khi mất dấu Player
        private bool isConfused = false; // Biến kiểm tra xem AI có đang bị khựng không

        [Header("Đi dạo (Circling) Settings")]
        public float circlingSpeed = 1f;
        public float circlingTimeMin = 1f;
        public float circlingTimeMax = 3f;
        private float circlingTimer = 0f;
        private int circlingDirection = 1; // 1 = Phải, -1 = Trái

        [Header("Decision Timers")]
        public float attackCooldown = 2.0f; 
        private float lastAttackTime;

        [Header("Hitboxes")]
        public Hitbox leftGlove;
        public Hitbox rightGlove;

        private Animator _animator;
        private CharacterController _controller;
        private BoxingStats _stats;

        private void Start()
        {
            _animator = GetComponent<Animator>();
            _controller = GetComponent<CharacterController>();
            _stats = GetComponent<BoxingStats>();
            
            SetupHitboxes("Player");
        }

        private void Update()
        {
            if (_stats.currentHP <= 0) 
            {
                _animator.SetBool("isDead", true);
                return; 
            }
            

            HandleFacingPlayer();

            if (currentState == AIState.Stunned || isConfused) return;

            switch (currentState)
            {
                case AIState.Chasing: DoChasing(); break;
                case AIState.Circling: DoCircling(); break;
                case AIState.Attacking: DoAttacking(); break;
            }
            
            bool canRegenStamina = (currentState != AIState.Attacking);
            _stats.HandleStaminaRegen(canRegenStamina);
        }

        private void SetupHitboxes(string targetTag)
        {
            if (leftGlove != null)
            {
                leftGlove.targetTag = targetTag;
                leftGlove.SetBoxingStats(_stats);
            }
            if (rightGlove != null)
            {
                rightGlove.targetTag = targetTag;
                rightGlove.SetBoxingStats(_stats);
            }
        }

        // ==========================================
        // CƠ CHẾ NHẬN SÁT THƯƠNG 
        // ==========================================
        public void TakeDamage(float damage)
        {
            _stats.currentHP -= damage;
            _animator.CrossFade("Light Hit to Head", 0.05f);
            
            currentState = AIState.Stunned;
            isConfused = false; // Reset trạng thái lú lẫn nếu bị đấm trúng
            
            CancelInvoke(nameof(RecoverFromStun));
            Invoke(nameof(RecoverFromStun), 0.6f); 
            
            if (_stats.currentHP <= 0) 
            {
                _stats.currentHP = 0;
                _animator.SetBool("isDead", true);
                FindObjectOfType<ChessBoxingManager>().PlayerWinsMatch("Enemy Knocked Out!");
            }
        }

        private void RecoverFromStun() 
        {
            if (_stats.currentHP > 0) currentState = AIState.Chasing; 
        }

        // ==========================================
        // XỬ LÝ XOAY NGƯỜI CÓ DELAY
        // ==========================================
        private void HandleFacingPlayer()
        {
            if (playerTarget == null) return;

            Vector3 directionToPlayer = (playerTarget.position - transform.position).normalized;
            directionToPlayer.y = 0;

            // Tính góc giữa hướng AI đang nhìn và hướng của Player
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

            // Nếu Player đột ngột ra khỏi tầm nhìn (ví dụ lướt qua mặt) và AI chưa bị lú
            if (angleToPlayer > visionAngle && !isConfused && currentState != AIState.Stunned)
            {
                isConfused = true;
                _animator.SetFloat("Speed", 0f); // Đứng khựng lại
                Invoke(nameof(RecoverFromConfusion), lostSightDelay);
            }

            // Nếu không bị lú lẫn, từ từ xoay mặt về phía Player
            if (!isConfused && directionToPlayer != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(directionToPlayer), Time.deltaTime * turnSpeed);
            }
        }

        private void RecoverFromConfusion()
        {
            isConfused = false;
        }

        // ==========================================
        // CÁC HÀNH VI CỦA AI
        // ==========================================
        private void DoChasing()
        {
            float distance = Vector3.Distance(transform.position, playerTarget.position);

            if (distance <= attackRange)
            {
                // Nếu vào tầm, random xem nên Đánh hay Đi dạo thăm dò
                if (Random.value > 0.5f && Time.time > lastAttackTime + attackCooldown) 
                {
                    currentState = AIState.Attacking;
                }
                else 
                {
                    StartCircling();
                }
            }
            else
            {
                // Tiến lại gần
                Vector3 moveDir = transform.forward * moveSpeed;
                _controller.Move(moveDir * Time.deltaTime + new Vector3(0, -9.81f, 0) * Time.deltaTime);
                _animator.SetFloat("Speed", moveSpeed);
            }
        }

        private void StartCircling()
        {
            currentState = AIState.Circling;
            circlingTimer = Random.Range(circlingTimeMin, circlingTimeMax);
            circlingDirection = Random.value > 0.5f ? 1 : -1; // Random đi sang trái hoặc phải
        }

        private void DoCircling()
        {
            circlingTimer -= Time.deltaTime;
            
            // AI di chuyển ngang (Strafe) quanh Player
            Vector3 moveDir = transform.right * circlingDirection * circlingSpeed;
            
            // Nếu Player tiến lại quá gần, lùi lại một chút
            if (Vector3.Distance(transform.position, playerTarget.position) < attackRange * 0.8f)
            {
                moveDir -= transform.forward * (circlingSpeed * 0.5f);
            }

            _controller.Move(moveDir * Time.deltaTime + new Vector3(0, -9.81f, 0) * Time.deltaTime);
            
            // Truyền biến vào Animator
            _animator.SetFloat("Speed", circlingSpeed * 0.5f); // Tạm dùng animation đi bộ chậm

            if (circlingTimer <= 0f)
            {
                currentState = AIState.Chasing; // Hết giờ đi dạo thì quay lại săn đuổi/đánh
            }
        }

        private void DoAttacking()
        {
            _animator.SetFloat("Speed", 0f);

            if (Time.time > lastAttackTime + attackCooldown)
            {
                if (_stats.TryUseStamina(_stats.punchStaminaCost))
                {
                    _animator.SetTrigger("Punch1"); 
                    lastAttackTime = Time.time;
                }
                else currentState = AIState.Circling; // Hết thể lực thì lùi ra đi dạo
            }

            // Nếu người chơi chạy xa quá, đuổi theo
            float distance = Vector3.Distance(transform.position, playerTarget.position);
            if (distance > attackRange + 0.5f) currentState = AIState.Chasing;
        }

        public void EndPunch() { }

        public void EnableRightHitbox() { if (rightGlove != null) rightGlove.EnableHitbox(); }
        public void DisableRightHitbox() { if (rightGlove != null) rightGlove.DisableHitbox(); }
        public void EnableLeftHitbox() { if (leftGlove != null) leftGlove.EnableHitbox(); }
        public void DisableLeftHitbox() { if (leftGlove != null) leftGlove.DisableHitbox(); }
    }
}