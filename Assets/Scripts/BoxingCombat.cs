using UnityEngine;
using System.Collections;
#if ENABLE_INPUT_SYSTEM 
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    [RequireComponent(typeof(BoxingStats))]
    public class BoxingCombat : MonoBehaviour
    {
        [Header("Boxing Combat")]
        public float comboResetTime = 1.0f; 
        public float comboDelayTime = 0.05f;

        [Header("Hitboxes")]
        public Hitbox leftGlove;
        public Hitbox rightGlove;
        
        private int comboStep = 0;
        private float lastPunchEndTime = 0f;
        private float lastDashTime = -10f;
        
        public bool isAttacking { get; private set; }
        public bool isDashing { get; private set; } 
        private bool inputBuffered = false;

        private Animator _animator;
        private BoxingStats _stats; 
        private StarterAssetsInputs _input;
        private CharacterController _characterController; 

        private int _animIDDash; 
        private int _animIDHit;
        
        private int _animIDDashX; 
        private int _animIDDashY; 

        private void Start()
        {
            _animator = GetComponent<Animator>();
            _stats = GetComponent<BoxingStats>();
            _input = GetComponent<StarterAssetsInputs>();
            _characterController = GetComponent<CharacterController>();

            _animIDDash = Animator.StringToHash("Dash"); 
            _animIDHit = Animator.StringToHash("isHit");
            _animIDDashX = Animator.StringToHash("DashX"); 
            _animIDDashY = Animator.StringToHash("DashY"); 
            
            SetupHitboxes("Enemy"); 
        }

        private void Update()
        {
            if (_animator == null || _stats.currentHP <= 0) return;

            // ĐÃ XÓA ĐOẠN CODE CHỜ UMA Ở ĐÂY

            bool exhausted = _stats.IsExhausted();

            HandleDashing(exhausted); 
            HandleCombat(exhausted);
    
            bool canRegenStamina = !isAttacking && !isDashing;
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

        private void HandleDashing(bool exhausted)
        {
            bool dashInput = Keyboard.current != null && Keyboard.current.leftShiftKey.wasPressedThisFrame;
            
            if (dashInput && !isDashing && !exhausted && Time.time >= lastDashTime + _stats.dashCooldown)
            {
                if (_stats.TryUseStamina(_stats.dashStaminaCost))
                {
                    StartCoroutine(DashRoutine());
                }
            }
        }

        private IEnumerator DashRoutine()
        {
            isDashing = true;
            lastDashTime = Time.time;
            
            InterruptAttack(); 
            
            if (AudioManager.instance != null && AudioManager.instance.dashClip != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.dashClip);
            }
            
            Vector2 moveInput = _input.move;
            float animDashX = moveInput.x;
            float animDashY = moveInput.y;

            if (moveInput == Vector2.zero)
            {
                animDashX = 0f;
                animDashY = -1f; 
            }

            _animator.SetFloat(_animIDDashX, animDashX);
            _animator.SetFloat(_animIDDashY, animDashY);

            _animator.SetTrigger(_animIDDash);
            
            Vector3 dashDirection = transform.forward * -1f; 
            if (moveInput != Vector2.zero)
            {
                Vector3 inputDir = new Vector3(moveInput.x, 0, moveInput.y).normalized;
                dashDirection = transform.TransformDirection(inputDir); 
            }

            float startTime = Time.time;
            
            while (Time.time < startTime + _stats.dashDuration)
            {
                if (_characterController != null && _characterController.enabled)
                {
                    _characterController.Move(dashDirection * _stats.dashSpeed * Time.deltaTime);
                }
                yield return null; 
            }

            isDashing = false; 
        }

        private void HandleCombat(bool exhausted)
        {
            if (!isAttacking && Time.time - lastPunchEndTime > comboResetTime && comboStep > 0)
            {
                comboStep = 0;
                ClearAllPunchTriggers();
            }

            bool isPunchPressed = false;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) isPunchPressed = true;
            if (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame) isPunchPressed = true;

            if (isPunchPressed && !exhausted && !isDashing)
            {
                if (isAttacking) inputBuffered = true; 
                else if (_stats.TryUseStamina(_stats.punchStaminaCost)) ExecutePunch();
            }
        }

        private void ExecutePunch()
        {
            isAttacking = true;
            inputBuffered = false;

            comboStep++;
            if (comboStep > 3) comboStep = 1;

            ClearAllPunchTriggers();
            _animator.SetTrigger("Punch" + comboStep);

            CancelInvoke(nameof(EndPunch));
            Invoke(nameof(EndPunch), 1.5f);
        }

        public void EndPunch()
        {
            CancelInvoke(nameof(EndPunch)); 

            if (inputBuffered) TriggerBufferedPunch();
            else
            {
                isAttacking = false;
                lastPunchEndTime = Time.time;
            }
        }

        private void TriggerBufferedPunch()
        {
            if (!_stats.IsExhausted() && _stats.TryUseStamina(_stats.punchStaminaCost)) ExecutePunch();
            else
            {
                isAttacking = false;
                inputBuffered = false;
                lastPunchEndTime = Time.time;
            }
        }

        public void TakeDamage(float damage)
        {
            if (_stats.currentHP <= 0) return; 

            if (isDashing)
            {
                Debug.Log("DODGED!"); 
                return; 
            }
            
            ReceiveBodyHit(damage);
        }

        private void ReceiveBodyHit(float damage)
        {
            _stats.currentHP -= damage;
            InterruptAttack();

            Debug.Log($"<color=green>[PLAYER]</color> Vừa nhận {damage} sát thương! Máu còn: {_stats.currentHP}");
            
            if (_stats.currentHP <= 0) 
            {
                _stats.currentHP = 0;
                _animator.SetBool("isDead", true); 
                FindObjectOfType<ChessBoxingManager>().EnemyWinsMatch("You were Knocked Out!");
            }
            else 
            {
                _animator.CrossFade("Light Hit to Head", 0.05f); 
            }
        }

        public void InterruptAttack()
        {
            if (isAttacking || inputBuffered)
            {
                isAttacking = false;
                inputBuffered = false;
                CancelInvoke(nameof(EndPunch));
                CancelInvoke(nameof(TriggerBufferedPunch));
                ClearAllPunchTriggers();
            }
        }
        
        private void ClearAllPunchTriggers()
        {
            if (_animator != null)
            {
                _animator.ResetTrigger("Punch1");
                _animator.ResetTrigger("Punch2");
                _animator.ResetTrigger("Punch3");
            }
        }

        public void EnableRightHitbox() { if (rightGlove != null) rightGlove.EnableHitbox(); }
        public void DisableRightHitbox() { if (rightGlove != null) rightGlove.DisableHitbox(); }
        public void EnableLeftHitbox() { if (leftGlove != null) leftGlove.EnableHitbox(); } 
        public void DisableLeftHitbox() { if (leftGlove != null) leftGlove.DisableHitbox(); }
    }
}