using UnityEngine;

namespace StarterAssets
{
    public class BoxingStats : MonoBehaviour
    {
        [Header("Stats: HP & Stamina")]
        public float maxHP = 100f;
        public float currentHP;
        public float maxStamina = 100f;
        public float currentStamina;

        [Header("Stamina Costs & Regen")]
        public float punchStaminaCost = 15f;    
        public float staminaRegenRate = 20f; 
        
        [Header("Dash Settings")]
        public float dashStaminaCost = 15f;
        public float dashDuration = 0.2f;
        public float dashSpeed = 1.5f;
        public float dashCooldown = 0.5f;

        [Header("Offense Stats")]
        public float punchDamage = 5f;
        
        private void Start()
        {
            currentHP = maxHP;
            currentStamina = maxStamina;
        }

        // Hàm này được gọi liên tục để tính toán thể lực
        public void HandleStaminaRegen(bool isIdle)
        {
            float hpPercentage = currentHP / maxHP;
            float currentMaxStamina = maxStamina * hpPercentage;

            // Chỉ hồi thể lực khi đứng yên (Idle)
            if (isIdle)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
            }

            currentStamina = Mathf.Clamp(currentStamina, 0f, currentMaxStamina);
        }

        // Trừ thể lực an toàn, trả về True nếu đủ thể lực
        public bool TryUseStamina(float amount)
        {
            if (currentStamina >= amount)
            {
                currentStamina -= amount;
                return true;
            }
            return false;
        }

        public void ConsumeStamina(float amount)
        {
            currentStamina -= amount;
            if (currentStamina < 0) currentStamina = 0;
        }
        
        public bool IsExhausted()
        {
            return currentStamina <= 0;
        }
    }
}