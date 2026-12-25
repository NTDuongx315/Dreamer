using TMPro;
using UnityEngine;

public class UI_SkillTree : MonoBehaviour
{
    [SerializeField] private int skillPoint;
    [SerializeField] private TextMeshProUGUI skillPointText;
    [SerializeField] private UI_TreeConnectHandler[] parentNodes;
    private UI_TreeNode[] allNodes;
    public Player_SkillManager skillManager { get; private set; }

    private void Start()
    {
        UpdateAllConnections();
        UpdateSkillPointsUI();
    }

    private void UpdateSkillPointsUI()
    {
        skillPointText.text = skillPoint.ToString();
    }

    public void UnlockDefaultSkills()
    {
        allNodes = GetComponentsInChildren<UI_TreeNode>(true);
        skillManager = FindAnyObjectByType<Player_SkillManager>();
        
        foreach(var node in allNodes)
            node.UnlockDefaultSkill();
    }

    [ContextMenu("Tay Tuy")]
    public void RefundAllSkills()
    {
        UI_TreeNode[] nodes = GetComponentsInChildren<UI_TreeNode>();
        foreach (var node in nodes) node.Refund();
    }
    public bool EnoughPoint(int cost) => skillPoint >= cost;
    public void RemoveSkillPoint(int cost)
    {
        skillPoint -= cost;
        UpdateSkillPointsUI();
    }

    public void AddSkillPoint(int points)
    {
        skillPoint += points;
        UpdateSkillPointsUI();
    }

    [ContextMenu("Update")]
    public void UpdateAllConnections()
    {
        foreach (var node in parentNodes)
        {
            node.UpdateAllConnections(); 
        }
    }
}
