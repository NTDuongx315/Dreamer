using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class Skill_SwordThrow : Skill_Base
{
    private Skill_ObjectSword currentSword;
    private float currentThrowPower;
    
    [Header("Sword Upgrade")]
    [SerializeField] private GameObject swordPrefab;
    [Range(0,10)]
    [SerializeField] private float throwPower = 5;
    
    [Header("Pierce Sword")]
    [SerializeField] private GameObject pierceSwordPrefab;
    public int pierceAmount = 3;
    [Range(0, 10)]
    [SerializeField]  private float pierceThrowPower = 5;
    
    [Header("Spin Sword")]
    [SerializeField] private GameObject spinSwordPrefab;
    public int maxDistance = 5;
    public int attackPerSecond = 4;
    public float maxSpinDuration;
    [Range(0, 10)]
    [SerializeField] private float spinThrowPower = 5;
    
    [Header("Sword Bounce")]
    [SerializeField] private GameObject swordBouncePrefab;
    public int bounceCount = 5;
    public float bounceSpeed = 15;
    [Range(0, 10)]
    [SerializeField] private float bounceThrowPower = 5;
    
    [Header("Trajectory predictions")]
    [SerializeField] private GameObject predictionDot;
    [SerializeField] private int numberOfDots = 20;
    [SerializeField] private float spaceBetweenDots = .5f;
    private float swordGravity = 3.5f;
    private Transform[] dots;
    private Vector2 confirmedDirection;

    protected override void Awake()
    {
        base.Awake();
        swordGravity = swordPrefab.GetComponent<Rigidbody2D>().gravityScale;
        dots = GenerateDots();
    }

    public override bool CanUseSkill()
    {
        UpdateThrowPower();
        
        if (currentSword != null)
        {
            currentSword.GetSwordBackToPlayer();
            return false;
        }
        return base.CanUseSkill();
    }

    public void ThrowSword()
    {
        GameObject newSword = Instantiate(GetSwordPrefab(), dots[1].position, Quaternion.identity);
        
        currentSword = newSword.GetComponent<Skill_ObjectSword>();
        currentSword.SetupSword(this, GetThrowPower());
        
        SetSkillOnCooldown();
    }

    private GameObject GetSwordPrefab()
    {
        if (Unlocked(SkillUpgradeType.SwordThrow))
            return swordPrefab;
        if (Unlocked(SkillUpgradeType.SwordThrow_Pierce))
            return pierceSwordPrefab;
        if (Unlocked(SkillUpgradeType.SwordThrow_Spin))
            return spinSwordPrefab;
        if (Unlocked(SkillUpgradeType.SwordThrow_Bounce))
            return swordBouncePrefab;

        return null;
    }
    
    private void UpdateThrowPower()
    {
        switch (upgradeType)
        {
            case SkillUpgradeType.SwordThrow:
                currentThrowPower = throwPower;
                break;
            case SkillUpgradeType.SwordThrow_Pierce:
                currentThrowPower = pierceThrowPower;
                break;
            case SkillUpgradeType.SwordThrow_Spin:
                currentThrowPower = spinThrowPower;
                break;
            case SkillUpgradeType.SwordThrow_Bounce:
                currentThrowPower = bounceThrowPower;
                break;
        }
    }

    private Vector2 GetThrowPower() => confirmedDirection * (currentThrowPower * 10);

    public void PredictedTrajectory(Vector2 direction)
    {
        for (int i = 0; i < numberOfDots; i++)
        {
            dots[i].position = GetTrajectorypoint(direction, i * spaceBetweenDots);
        }
    }

    private Vector2 GetTrajectorypoint(Vector2 direction, float time)
    {
        float scalePower = currentThrowPower * 10;
        
        //This gives the initial velocity - which is the starting speed and direction of the throw
        Vector2 initialVelocity = direction * scalePower;

        //Gravity pulls the sword down over time. The longer it's in the air, the more it drops (công thức bài toán ném xiên trong vật lí)
        Vector2 gravityEffect = 0.5f * Physics2D.gravity * swordGravity * (time * time);
        
        //Calculate how far the sword will travel after time by combining the initial throw direction with gravity pull.
        Vector2 predictedPoint = (initialVelocity * time) + gravityEffect;
        Vector2 playerPosition = transform.root.position;
        return playerPosition + predictedPoint;
    }

    public void ConfirmTrajectory(Vector2 direction) => confirmedDirection = direction;

    public void EnableDots(bool enable)
    {
        foreach (Transform t in dots)
            t.gameObject.SetActive(enable);
    }

    private Transform[] GenerateDots()
    {
        Transform[] newDots = new Transform[numberOfDots];
        for (int i = 0; i < numberOfDots; i++)
        {
            newDots[i] = Instantiate(predictionDot, transform.position, Quaternion.identity, transform).transform;
            newDots[i].gameObject.SetActive(false);
        }
        return newDots;
    }
}
