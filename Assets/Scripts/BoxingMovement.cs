using UnityEngine;

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(BoxingCombat))] // Cần biết trạng thái Đấm của file Combat
    public class BoxingMovement : MonoBehaviour
    {
        [Header("Player Movement")]
        public float MoveSpeed = 0.75f;
        public float SpeedChangeRate = 10.0f;

        [Header("Targeting System")]
        public Transform OpponentTarget;
        public float trackingDeadzone = 12.0f;
        public float trackingSmoothSpeed = 4.0f;

        [Header("Cinemachine")]
        public GameObject CinemachineCameraTarget;
        public float TopClamp = 70.0f;
        public float BottomClamp = -30.0f;

        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;
        private float _speed;
        private float _animationBlend;

        private Animator _animator;
        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private BoxingCombat _combat; // Gọi file Combat để hỏi xem "Có đang đấm không?"

        private int _animIDSpeed;
        private int _animIDMotionSpeed;

        private void Start()
        {
            _animator = GetComponent<Animator>();
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
            _combat = GetComponent<BoxingCombat>(); // Lấy dữ liệu

            _animIDSpeed = Animator.StringToHash("Speed");
            _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        }

        private void Update()
        {
            if (_animator == null) return;
            Move();         
        }

        private void LateUpdate()
        {
            CameraRotation();
        }

        private void CameraRotation()
        {
            _cinemachineTargetPitch = 15.0f; 

            if (OpponentTarget != null)
            {
                Vector3 directionToEnemy = OpponentTarget.position - transform.position;
                directionToEnemy.y = 0;
                
                float idealYaw = Quaternion.LookRotation(directionToEnemy).eulerAngles.y;
                
                float angleDifference = Mathf.DeltaAngle(_cinemachineTargetYaw, idealYaw);
                
                if (Mathf.Abs(angleDifference) > trackingDeadzone)
                {
                    float targetEdgeYaw = idealYaw - (Mathf.Sign(angleDifference) * trackingDeadzone);
                    
                    _cinemachineTargetYaw = Mathf.LerpAngle(_cinemachineTargetYaw, targetEdgeYaw, Time.deltaTime * trackingSmoothSpeed);
                }
            }
            else
            {
                _cinemachineTargetYaw = transform.eulerAngles.y;
            }
            
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0.0f);
        }

        private void Move()
        {
            if (OpponentTarget != null)
            {
                Vector3 aimDirection = (OpponentTarget.position - transform.position).normalized;
                aimDirection.y = 0f; 
                transform.rotation = Quaternion.LookRotation(aimDirection);
            }

            // Hỏi file Combat xem có đang đấm không, đấm thì cấm đi
            float targetSpeed = _combat.isAttacking ? 0.0f : MoveSpeed;
            
            // NẾU KIỆT SỨC: Giảm tốc độ di chuyển xuống còn 50%
            if (GetComponent<BoxingStats>().IsExhausted())
            {
                targetSpeed *= 0.5f; 
            }

            if (_input.move == Vector2.zero) targetSpeed = 0.0f;
            
            if (_input.move == Vector2.zero) targetSpeed = 0.0f;

            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;
            
            if (currentHorizontalSpeed < targetSpeed - 0.1f || currentHorizontalSpeed > targetSpeed + 0.1f)
            {
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * (_input.analogMovement ? _input.move.magnitude : 1f), Time.deltaTime * SpeedChangeRate);
            }
            else _speed = targetSpeed;

            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);
            if (_animationBlend < 0.01f) _animationBlend = 0f;

            Vector3 targetDirection = _combat.isAttacking ? Vector3.zero : (transform.right * _input.move.x + transform.forward * _input.move.y);
            _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, -2.0f, 0.0f) * Time.deltaTime);

            _animator.SetFloat(_animIDSpeed, _animationBlend);
            _animator.SetFloat(_animIDMotionSpeed, 1f);
            _animator.SetFloat("InputX", _combat.isAttacking ? 0 : _input.move.x, 0.1f, Time.deltaTime);
            _animator.SetFloat("InputY", _combat.isAttacking ? 0 : _input.move.y, 0.1f, Time.deltaTime);
        }
    }
}