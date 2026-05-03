using UnityEngine;

namespace StarterAssets
{
    public class GloveAttacher : MonoBehaviour
    {
        [Header("Prefabs")]
        public GameObject leftGlovePrefab;
        public GameObject rightGlovePrefab;

        [Header("Target Tag")]
        public string targetTag = "Enemy";

        [Header("Left Glove Offsets")]
        public Vector3 leftPosOffset;
        public Vector3 leftRotOffset;

        [Header("Right Glove Offsets")]
        public Vector3 rightPosOffset;
        public Vector3 rightRotOffset;

        private Animator _animator;
        private BoxingCombat _playerCombat;
        private EnemyAI _enemyAI;
        private bool glovesAttached = false;

        void Start()
        {
            _animator = GetComponent<Animator>();
            _playerCombat = GetComponent<BoxingCombat>();
            _enemyAI = GetComponent<EnemyAI>();
        }

        void Update()
        {
            if (!glovesAttached && _animator != null && _animator.isInitialized)
            {
                Transform leftHand = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
                if (leftHand != null)
                {
                    AttachGloves();
                    glovesAttached = true;
                }
            }
        }

        void AttachGloves()
        {
            Transform leftHand = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
            Transform rightHand = _animator.GetBoneTransform(HumanBodyBones.RightHand);

            // Lắp găng trái
            if (leftHand != null && leftGlovePrefab != null)
            {
                GameObject lGlove = Instantiate(leftGlovePrefab, leftHand);
                lGlove.transform.localPosition = leftPosOffset; // Dùng Offset thay vì Vector3.zero
                lGlove.transform.localRotation = Quaternion.Euler(leftRotOffset);
                
                SetupHitbox(lGlove, true);
            }

            // Lắp găng phải
            if (rightHand != null && rightGlovePrefab != null)
            {
                GameObject rGlove = Instantiate(rightGlovePrefab, rightHand);
                rGlove.transform.localPosition = rightPosOffset; // Dùng Offset thay vì Vector3.zero
                rGlove.transform.localRotation = Quaternion.Euler(rightRotOffset);

                SetupHitbox(rGlove, false);
            }
        }

        void SetupHitbox(GameObject glove, bool isLeft)
        {
            Hitbox hb = glove.GetComponent<Hitbox>();
            if (hb != null) hb.targetTag = targetTag;
            
            if (isLeft)
            {
                if (_playerCombat != null) _playerCombat.leftGlove = hb;
                if (_enemyAI != null) _enemyAI.leftGlove = hb;
            }
            else
            {
                if (_playerCombat != null) _playerCombat.rightGlove = hb;
                if (_enemyAI != null) _enemyAI.rightGlove = hb;
            }
        }
    }
}