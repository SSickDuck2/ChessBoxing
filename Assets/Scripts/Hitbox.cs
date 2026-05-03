using UnityEngine;
using StarterAssets; // Gọi thư viện này để dùng được BoxingStats

public class Hitbox : MonoBehaviour
{
    public string targetTag; 
    private Collider hitboxCollider;
    
    // Khai báo biến để nhớ "Chủ nhân" của chiếc găng tay này
    private BoxingStats boxingStats;

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        if (hitboxCollider != null)
        {
            hitboxCollider.isTrigger = true; 
            DisableHitbox();
        }
    }

    // Hàm để thiết lập chủ nhân cho găng tay
    public void SetBoxingStats(BoxingStats stats)
    {
        boxingStats = stats;
    }

    public void EnableHitbox() { if (hitboxCollider != null) hitboxCollider.enabled = true; }
    public void DisableHitbox() { if (hitboxCollider != null) hitboxCollider.enabled = false; }

    private void OnTriggerEnter(Collider other)
    {
        if (boxingStats == null) return;

        Debug.Log($"<color=yellow>[VẬT LÝ]</color> Găng tay {gameObject.name} vừa sờ trúng: {other.name}");

        Transform rootHit = other.transform.root;

        if (!string.IsNullOrEmpty(targetTag) && (other.CompareTag(targetTag) || rootHit.CompareTag(targetTag)))
        {
            bool hasDealtDamage = false;
            
            float currentDamage = boxingStats.punchDamage;

            if (rootHit.CompareTag("Player") || other.CompareTag("Player"))
            {
                BoxingCombat playerCombat = other.GetComponentInParent<BoxingCombat>();
                if (playerCombat != null)
                {
                    playerCombat.TakeDamage(currentDamage);
                    hasDealtDamage = true;
                }
            }
            else if (rootHit.CompareTag("Enemy") || other.CompareTag("Enemy"))
            {
                rootHit.BroadcastMessage("TakeDamage", currentDamage, SendMessageOptions.DontRequireReceiver);
                hasDealtDamage = true;
            }

            if (hasDealtDamage) 
            {
                if (AudioManager.instance != null && AudioManager.instance.punchHitClip != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.punchHitClip);
                }
                
                DisableHitbox();
            }
        }
    }
}