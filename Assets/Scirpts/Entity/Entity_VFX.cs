using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    protected SpriteRenderer sr;
    private Entity entity;
    
    [Header("On  Damage VFX")] 
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageVfxDuration = .2f;
    private Material originalMaterial;
    private Coroutine onDamageVfxCoroutine;

    [Header("On Damage VFX")] 
    [SerializeField] private Color hitVfxColor = Color.white;
    [SerializeField] private GameObject hitVfx;
    [SerializeField] private GameObject critHitVfx;
    
    [Header("Element Colors")]
    [SerializeField] private Color chillVfx = Color.cyan;
    [SerializeField] private Color fireVfx = Color.red;
    [SerializeField] private Color lightningVfx = Color.yellow;
    private Color originalHitVfxColor;
    private Coroutine statusVfxCo;
    
    private void Awake()
    {
        entity = GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
        originalHitVfxColor = hitVfxColor;
    }

    public void PlayOnStatusVfx(float duration, ElementalType element)
    {
        if (statusVfxCo != null) StopCoroutine(statusVfxCo);
        if (element == ElementalType.Ice) statusVfxCo = StartCoroutine(PlayStatusVfxCo(duration, chillVfx));
        if (element == ElementalType.Fire) statusVfxCo = StartCoroutine(PlayStatusVfxCo(duration, fireVfx));
        if (element == ElementalType.Lightning) statusVfxCo = StartCoroutine(PlayStatusVfxCo(duration, lightningVfx));
    }

    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }

    private IEnumerator PlayStatusVfxCo(float duration, Color color)
    {
        float tickInterval = .2f;
        float Timer = 0;

        Color lightColor = color * 1.2f;
        Color darkColor = color * 0.8f;

        bool toggle = false;
        while (Timer < duration)
        {
            sr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;
            
            yield return new WaitForSeconds(tickInterval);
            Timer += tickInterval;
        }

        sr.color = Color.white;
    }

    public void CreateOnHitVfx(Transform target, bool isCrit, ElementalType element)
    {
        GameObject hitPrefab = isCrit ? critHitVfx : hitVfx;
        GameObject vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);
        //vfx.GetComponentInChildren<SpriteRenderer>().color = GetElementColor(element);

        if (entity.facingDir == -1 && isCrit) vfx.transform.Rotate(0, 180, 0);
    }

    public Color GetElementColor(ElementalType element)
    {
        switch (element)
        {
            case ElementalType.Ice:
                return chillVfx;
            case ElementalType.Fire:
                return fireVfx;
            case ElementalType.Lightning:
                return lightningVfx;
            default:
                return originalHitVfxColor;
        }
    }

    public void PlayOnDamageVFx()
    {
        if(onDamageVfxCoroutine != null)
            StopCoroutine(onDamageVfxCoroutine); // Only stop the damage flash, NOT the status VFX

        onDamageVfxCoroutine = StartCoroutine(OnDamageVFxCo());
    }

    private IEnumerator OnDamageVFxCo()
    {
        sr.material = onDamageMaterial;
        yield return new WaitForSeconds(onDamageVfxDuration);
        sr.material = originalMaterial;
    }
}
