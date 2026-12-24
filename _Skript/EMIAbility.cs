using UnityEngine;

public class EMIAbility : MonoBehaviour
{
    [Header("Настройки способности")]
    public GameObject emiPrefab;
    public float cooldown = 5f;
    public KeyCode abilityKey = KeyCode.Q;
    
    private float nextUseTime = 0f;
    
    void Update()
    {
        if (Input.GetKeyDown(abilityKey) && Time.time >= nextUseTime)
        {
            UseAbility();
            nextUseTime = Time.time + cooldown;
        }
    }
    
    void UseAbility()
    {
        Debug.Log("⚡ ЭМИ-ВСПЫШКА!");
        
        if (emiPrefab != null)
        {
            Instantiate(emiPrefab, transform.position, Quaternion.identity);
        }
    }
}